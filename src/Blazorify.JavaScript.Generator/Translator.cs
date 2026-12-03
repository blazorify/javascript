using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Blazorify.JavaScript.Generator;

/// <summary>
/// Turns the static methods of one <c>[JavaScript]</c> class into ES module functions. Whatever it does not know
/// how to translate is refused with BJS001 at its location and translated as nothing.
/// </summary>
internal sealed class Translator {
	private static readonly DiagnosticDescriptor untranslatable = new(
		"BJS001",
		"Cannot be translated to JavaScript",
		"'{0}' cannot be translated to JavaScript",
		"Blazorify.JavaScript",
		DiagnosticSeverity.Error,
		true
	);

	private readonly SemanticModel model;
	private readonly List<Diagnostic> diagnostics = [];
	private readonly Dictionary<ILocalSymbol, String> aliases = new(SymbolEqualityComparer.Default);

	public Translator(SemanticModel model) {
		this.model = model;
	}

	public IReadOnlyList<Diagnostic> Diagnostics {
		get {
			return this.diagnostics;
		}
	}

	public String Translate(ClassDeclarationSyntax type) {
		var script = new StringBuilder();

		foreach (var member in type.Members) {
			switch (member) {
				case FieldDeclarationSyntax field when field.Modifiers.Any(SyntaxKind.StaticKeyword) || field.Modifiers.Any(SyntaxKind.ConstKeyword):
					var keyword = field.Modifiers.Any(SyntaxKind.ConstKeyword) || field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword) ? "const" : "let";

					foreach (var variable in field.Declaration.Variables) {
						var value = variable.Initializer is null ? String.Empty : $" = {this.Expression(variable.Initializer.Value)}";

						script.Append($"{keyword} {variable.Identifier.Text}{value};\n");
					}

					break;
				case MethodDeclarationSyntax { Body: not null } method when method.Modifiers.Any(SyntaxKind.StaticKeyword):
					var parameters = String.Join(", ", method.ParameterList.Parameters.Select(parameter => {
						return parameter.Identifier.Text;
					}));
					var export = method.Modifiers.Any(SyntaxKind.PublicKeyword) ? "export " : String.Empty;

					script.Append($"{export}function {method.Identifier.Text}({parameters}) {{\n");
					this.Statement(method.Body, 1, script);
					script.Append("}\n");

					break;
				default:
					this.Refuse(member, member is MethodDeclarationSyntax instance ? instance.Identifier.Text : member.ToString());

					break;
			}
		}

		return script.ToString();
	}

	private void Statement(StatementSyntax statement, Int32 depth, StringBuilder script) {
		var indent = new String('\t', depth);

		switch (statement) {
			case BlockSyntax block:
				foreach (var inner in block.Statements) {
					this.Statement(inner, depth, script);
				}

				break;
			case ReturnStatementSyntax { Expression: null }:
				script.Append($"{indent}return;\n");

				break;
			case ReturnStatementSyntax @return:
				script.Append($"{indent}return {this.Expression(@return.Expression, depth)};\n");

				break;
			case ExpressionStatementSyntax expression:
				script.Append($"{indent}{this.Expression(expression.Expression, depth)};\n");

				break;
			case IfStatementSyntax { Else: null } @if:
				script.Append($"{indent}if ({this.Expression(@if.Condition, depth)}) {{\n");
				this.Statement(@if.Statement, depth + 1, script);
				script.Append($"{indent}}}\n");

				break;
			case ForEachStatementSyntax loop:
				script.Append($"{indent}for (const {loop.Identifier.Text} of {this.Expression(loop.Expression, depth)}) {{\n");
				this.Statement(loop.Statement, depth + 1, script);
				script.Append($"{indent}}}\n");

				break;
			default:
				this.Refuse(statement, statement.ToString());

				break;
		}
	}

	private String Expression(ExpressionSyntax expression, Int32 depth = 0) {
		var symbol = this.model.GetSymbolInfo(expression).Symbol;

		switch (expression) {
			case LiteralExpressionSyntax { Token.Value: String text }:
				var quoted = new StringBuilder("'");

				foreach (var character in text) {
					quoted.Append(character switch {
						'\'' => "\\'",
						'\\' => "\\\\",
						'\n' => "\\n",
						'\r' => "\\r",
						'\t' => "\\t",
						'\u2028' => "\\u2028",
						'\u2029' => "\\u2029",
						_ => character.ToString(),
					});
				}

				return quoted.Append('\'').ToString();
			case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.NumericLiteralExpression):
				return Convert.ToString(literal.Token.Value, System.Globalization.CultureInfo.InvariantCulture);
			case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.TrueLiteralExpression):
				return "true";
			case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.FalseLiteralExpression):
				return "false";
			case IdentifierNameSyntax when symbol is IParameterSymbol parameter:
				return parameter.Name;
			case IdentifierNameSyntax when symbol is ILocalSymbol local:
				return this.aliases.TryGetValue(local, out var alias) ? alias : local.Name;
			case IdentifierNameSyntax when symbol is IFieldSymbol { IsStatic: true } field && this.IsOwn(field, expression):
				return field.Name;
			case IdentifierNameSyntax or MemberAccessExpressionSyntax when symbol is IPropertySymbol { IsStatic: true } && IsBrowser(symbol.ContainingType):
				// A member of Globals is a global in JavaScript, written bare whether or not C# qualified it.
				return symbol.Name;
			case IdentifierNameSyntax when symbol is IMethodSymbol { IsStatic: true } method && this.IsOwn(method, expression):
				return method.Name;
			case BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.LogicalOrExpression) || binary.IsKind(SyntaxKind.LogicalAndExpression):
				return $"{this.Expression(binary.Left, depth)} {binary.OperatorToken.Text} {this.Expression(binary.Right, depth)}";
			case AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression):
				return $"{this.Expression(assignment.Left, depth)} = {this.Expression(assignment.Right, depth)}";
			case IsPatternExpressionSyntax test:
				return this.Pattern(test.Expression, test.Pattern, depth);
			case SimpleLambdaExpressionSyntax { Block: not null } lambda:
				var body = new StringBuilder($"{lambda.Parameter.Identifier.Text} => {{\n");

				this.Statement(lambda.Block, depth + 1, body);

				return body.Append($"{new String('\t', depth)}}}").ToString();
			case ObjectCreationExpressionSyntax creation when symbol is IMethodSymbol constructor && IsBrowser(constructor.ContainingType):
				if (IsDictionary(constructor.ContainingType) && creation.ArgumentList is not { Arguments.Count: > 0 } && creation.Initializer is not null) {
					var properties = creation.Initializer.Expressions.Select(property => {
						if (property is not AssignmentExpressionSyntax { Left: IdentifierNameSyntax name } assigned) {
							return this.Refuse(property, property.ToString());
						}

						return $"{name.Identifier.Text}: {this.Expression(assigned.Right, depth)}";
					});

					return $"{{ {String.Join(", ", properties)} }}";
				}

				if (creation.Initializer is not null) {
					return this.Refuse(creation, creation.ToString());
				}

				var values = creation.ArgumentList?.Arguments.Select(argument => {
					return this.Expression(argument.Expression, depth);
				}) ?? [];

				return $"new {constructor.ContainingType.Name}({String.Join(", ", values)})";
			case MemberAccessExpressionSyntax access when symbol is IPropertySymbol or IMethodSymbol && IsBrowser(symbol.ContainingType):
				return $"{this.Expression(access.Expression, depth)}.{symbol.Name}";
			case InvocationExpressionSyntax invocation when symbol is IMethodSymbol method && (IsBrowser(method.ContainingType) || invocation.Expression is IdentifierNameSyntax):
				var arguments = invocation.ArgumentList.Arguments.Select(argument => {
					return this.Expression(argument.Expression, depth);
				});

				return $"{this.Expression(invocation.Expression, depth)}({String.Join(", ", arguments)})";
			default:
				return this.Refuse(expression, symbol is null ? expression.ToString() : $"{symbol.ContainingType?.Name}.{symbol.Name}".TrimStart('.'));
		}
	}

	/// <summary>
	/// <c>x is T</c> becomes <c>x instanceof T</c>. A variable the pattern declares is the same object, so it is
	/// written as <c>x</c> itself.
	/// </summary>
	private String Pattern(ExpressionSyntax tested, PatternSyntax pattern, Int32 depth) {
		switch (pattern) {
			case UnaryPatternSyntax { Pattern: var inner } negated when negated.OperatorToken.IsKind(SyntaxKind.NotKeyword):
				return $"!({this.Pattern(tested, inner, depth)})";
			case DeclarationPatternSyntax { Designation: SingleVariableDesignationSyntax designation } declaration when tested is IdentifierNameSyntax && this.model.GetTypeInfo(declaration.Type).Type is INamedTypeSymbol type && IsBrowser(type):
				var name = this.Expression(tested, depth);

				this.aliases[(ILocalSymbol)this.model.GetDeclaredSymbol(designation)!] = name;

				return $"{name} instanceof {type.Name}";
			default:
				return this.Refuse(pattern, pattern.ToString());
		}
	}

	private Boolean IsOwn(ISymbol member, SyntaxNode node) {
		return member.ContainingType.Equals(this.model.GetEnclosingSymbol(node.SpanStart)?.ContainingType, SymbolEqualityComparer.Default);
	}

	private String Refuse(SyntaxNode node, String what) {
		this.diagnostics.Add(Diagnostic.Create(untranslatable, node.GetLocation(), what));

		return String.Empty;
	}

	/// <summary>
	/// Only this library's browser types translate, under their JavaScript names; the BCL never does.
	/// </summary>
	private static Boolean IsBrowser(INamedTypeSymbol? type) {
		return type?.ContainingAssembly?.Name == "Blazorify.JavaScript";
	}

	private static Boolean IsDictionary(INamedTypeSymbol type) {
		return type.GetAttributes().Any(attribute => {
			return attribute.AttributeClass?.ToDisplayString() == "Blazorify.JavaScript.DictionaryAttribute";
		});
	}
}
