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
			if (member is not MethodDeclarationSyntax { Body: not null } method || !method.Modifiers.Any(SyntaxKind.StaticKeyword)) {
				this.Refuse(member, member is MethodDeclarationSyntax instance ? instance.Identifier.Text : member.ToString());

				continue;
			}

			var parameters = String.Join(", ", method.ParameterList.Parameters.Select(parameter => {
				return parameter.Identifier.Text;
			}));

			script.Append($"export function {method.Identifier.Text}({parameters}) {{\n");

			foreach (var statement in method.Body.Statements) {
				var line = statement switch {
					ReturnStatementSyntax { Expression: null } => "return;",
					ReturnStatementSyntax @return => $"return {this.Expression(@return.Expression)};",
					ExpressionStatementSyntax expression => $"{this.Expression(expression.Expression)};",
					_ => this.Refuse(statement, statement.ToString()),
				};

				script.Append($"\t{line}\n");
			}

			script.Append("}\n");
		}

		return script.ToString();
	}

	private String Expression(ExpressionSyntax expression) {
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
			case IdentifierNameSyntax when symbol is IParameterSymbol parameter:
				return parameter.Name;
			case IdentifierNameSyntax or MemberAccessExpressionSyntax when symbol is IPropertySymbol { IsStatic: true } && IsBrowser(symbol.ContainingType):
				// A member of Globals is a global in JavaScript, written bare whether or not C# qualified it.
				return symbol.Name;
			case IdentifierNameSyntax when symbol is IMethodSymbol { IsStatic: true } method && method.ContainingType.Equals(this.model.GetEnclosingSymbol(expression.SpanStart)?.ContainingType, SymbolEqualityComparer.Default):
				return method.Name;
			case MemberAccessExpressionSyntax access when symbol is IPropertySymbol or IMethodSymbol && IsBrowser(symbol.ContainingType):
				return $"{this.Expression(access.Expression)}.{symbol.Name}";
			case InvocationExpressionSyntax invocation when symbol is IMethodSymbol method && (IsBrowser(method.ContainingType) || invocation.Expression is IdentifierNameSyntax):
				var arguments = invocation.ArgumentList.Arguments.Select(argument => {
					return this.Expression(argument.Expression);
				});

				return $"{this.Expression(invocation.Expression)}({String.Join(", ", arguments)})";
			default:
				return this.Refuse(expression, symbol is null ? expression.ToString() : $"{symbol.ContainingType?.Name}.{symbol.Name}".TrimStart('.'));
		}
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
}
