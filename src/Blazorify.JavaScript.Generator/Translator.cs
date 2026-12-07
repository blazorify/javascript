using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace Blazorify.JavaScript.Generator;

/// <summary>
/// Turns one <c>[JavaScript]</c> class into an ES module: static fields and methods become module constants and
/// functions, nested classes become JavaScript classes. Whatever it does not know how to translate is refused with
/// BJS001 at its location and translated as nothing.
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
	private INamedTypeSymbol? module;

	public Translator(SemanticModel model) {
		this.model = model;
	}

	public IReadOnlyList<Diagnostic> Diagnostics {
		get {
			return this.diagnostics;
		}
	}

	public String Translate(ClassDeclarationSyntax type, Boolean classic) {
		var script = new StringBuilder();

		this.module = this.model.GetDeclaredSymbol(type);

		foreach (var member in type.Members) {
			switch (member) {
				case FieldDeclarationSyntax field when field.Modifiers.Any(SyntaxKind.StaticKeyword) || field.Modifiers.Any(SyntaxKind.ConstKeyword):
					var keyword = field.Modifiers.Any(SyntaxKind.ConstKeyword) || field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword) ? "const" : "let";

					foreach (var variable in field.Declaration.Variables) {
						var value = variable.Initializer is null ? String.Empty : $" = {this.Expression(variable.Initializer.Value, 0)}";

						script.Append($"{keyword} {variable.Identifier.ValueText}{value};\n");
					}

					break;
				case MethodDeclarationSyntax { Body: not null } method when method.Modifiers.Any(SyntaxKind.StaticKeyword):
					var export = method.Modifiers.Any(SyntaxKind.PublicKeyword) && !classic ? "export " : String.Empty;

					script.Append($"{export}{Async(method.Modifiers)}function {method.Identifier.ValueText}({this.Parameters(method.ParameterList)}) {{\n");
					this.Statement(method.Body, 1, script);
					script.Append("}\n");

					break;
				case ClassDeclarationSyntax nested when !nested.Modifiers.Any(SyntaxKind.StaticKeyword):
					this.Class(nested, script);

					break;
				case ConstructorDeclarationSyntax { Body: not null } constructor when constructor.Modifiers.Any(SyntaxKind.StaticKeyword):
					// A static constructor runs once, before the class is used; a module's top-level code runs once, as it
					// loads. It is written where it stands, among the declarations around it.
					this.Statement(constructor.Body, 0, script);

					break;
				default:
					this.Refuse(member, member is MethodDeclarationSyntax instance ? instance.Identifier.Text : member.ToString());

					break;
			}
		}

		if (!classic) {
			return script.ToString();
		}

		// A classic script shares the page's global scope; inside a function its declarations stay its own.
		var wrapped = new StringBuilder("(() => {\n");

		foreach (var line in script.ToString().TrimEnd('\n').Split('\n')) {
			wrapped.Append(line.Length == 0 ? "\n" : $"\t{line}\n");
		}

		return wrapped.Append("})();\n").ToString();
	}

	/// <summary>
	/// A nested class becomes a JavaScript class. Field initializers run first in its constructor, as in C#; a field
	/// without one is not written, so it starts <c>undefined</c> as an unset JavaScript property does.
	/// </summary>
	private void Class(ClassDeclarationSyntax type, StringBuilder script) {
		var constructor = type.Members.OfType<ConstructorDeclarationSyntax>().SingleOrDefault();
		var initializers = new StringBuilder();
		var fields = new StringBuilder();
		var members = new StringBuilder();

		foreach (var member in type.Members) {
			switch (member) {
				case FieldDeclarationSyntax field when field.Modifiers.Any(SyntaxKind.StaticKeyword) && !field.Modifiers.Any(SyntaxKind.ConstKeyword):
					foreach (var variable in field.Declaration.Variables) {
						var value = variable.Initializer is null ? String.Empty : $" = {this.Expression(variable.Initializer.Value, 1)}";

						fields.Append($"\tstatic {this.Name(this.model.GetDeclaredSymbol(variable)!)}{value};\n");
					}

					break;
				case FieldDeclarationSyntax field when !field.Modifiers.Any(SyntaxKind.StaticKeyword) && !field.Modifiers.Any(SyntaxKind.ConstKeyword):
					foreach (var variable in field.Declaration.Variables) {
						// A private field must be declared in the class body to exist; JavaScript has no other way to make one.
						if (this.model.GetDeclaredSymbol(variable) is { DeclaredAccessibility: Accessibility.Private } @private) {
							var value = variable.Initializer is null ? String.Empty : $" = {this.Expression(variable.Initializer.Value, 1)}";

							fields.Append($"\t{this.Name(@private)}{value};\n");
						} else if (variable.Initializer is not null) {
							initializers.Append($"\t\tthis.{variable.Identifier.ValueText} = {this.Expression(variable.Initializer.Value, 2)};\n");
						}
					}

					break;
				case ConstructorDeclarationSyntax { Body: not null, Initializer: null } when member == constructor:
					break;
				case PropertyDeclarationSyntax { AccessorList.Accessors: { Count: 1 } accessors } property when accessors[0] is { Body: not null } getter && getter.IsKind(SyntaxKind.GetAccessorDeclaration) && !property.Modifiers.Any(SyntaxKind.StaticKeyword):
					members.Append($"\tget {this.Name(this.model.GetDeclaredSymbol(property)!)}() {{\n");
					this.Statement(getter.Body, 2, members);
					members.Append("\t}\n");

					break;
				case MethodDeclarationSyntax { Body: not null } method when !method.Modifiers.Any(SyntaxKind.StaticKeyword):
					members.Append($"\t{Async(method.Modifiers)}{this.Name(this.model.GetDeclaredSymbol(method)!)}({this.Parameters(method.ParameterList)}) {{\n");
					this.Statement(method.Body, 2, members);
					members.Append("\t}\n");

					break;
				default:
					this.Refuse(member, member.ToString());

					break;
			}
		}

		script.Append($"class {type.Identifier.ValueText} {{\n").Append(fields);

		if (constructor is not null || initializers.Length > 0) {
			script.Append($"\tconstructor({(constructor is null ? String.Empty : this.Parameters(constructor.ParameterList))}) {{\n");
			script.Append(initializers);

			if (constructor?.Body is not null) {
				this.Statement(constructor.Body, 2, script);
			}

			script.Append("\t}\n");
		}

		script.Append(members).Append("}\n");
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
			case LocalDeclarationStatementSyntax { Declaration.Variables: { Count: 1 } variables } local when variables[0] is { Initializer: not null } variable:
				var symbol = (ILocalSymbol)this.model.GetDeclaredSymbol(variable)!;
				var keyword = this.IsReassigned(symbol, local.Parent!) ? "let" : "const";

				script.Append($"{indent}{keyword} {variable.Identifier.ValueText} = {this.Expression(variable.Initializer.Value, depth)};\n");

				break;
			case LocalDeclarationStatementSyntax { Declaration.Variables: { Count: 1 } variables } when variables[0] is { Initializer: null } variable:
				script.Append($"{indent}let {variable.Identifier.ValueText};\n");

				break;
			case IfStatementSyntax @if:
				script.Append($"{indent}if ({this.Expression(@if.Condition, depth)}) {{\n");
				this.Statement(@if.Statement, depth + 1, script);

				for (var @else = @if.Else; @else is not null; ) {
					if (@else.Statement is IfStatementSyntax elseIf) {
						script.Append($"{indent}}} else if ({this.Expression(elseIf.Condition, depth)}) {{\n");
						this.Statement(elseIf.Statement, depth + 1, script);
						@else = elseIf.Else;
					} else {
						script.Append($"{indent}}} else {{\n");
						this.Statement(@else.Statement, depth + 1, script);
						@else = null;
					}
				}

				script.Append($"{indent}}}\n");

				break;
			case ForEachStatementSyntax loop:
				script.Append($"{indent}for (const {loop.Identifier.ValueText} of {this.Expression(loop.Expression, depth)}) {{\n");
				this.Statement(loop.Statement, depth + 1, script);
				script.Append($"{indent}}}\n");

				break;
			case ForEachVariableStatementSyntax { Variable: DeclarationExpressionSyntax { Designation: ParenthesizedVariableDesignationSyntax names } } loop when names.Variables.All(name => {
				return name is SingleVariableDesignationSyntax;
			}):
				var destructured = String.Join(", ", names.Variables.Cast<SingleVariableDesignationSyntax>().Select(name => {
					return name.Identifier.ValueText;
				}));

				script.Append($"{indent}for (const [{destructured}] of {this.Expression(loop.Expression, depth)}) {{\n");
				this.Statement(loop.Statement, depth + 1, script);
				script.Append($"{indent}}}\n");

				break;
			case ForStatementSyntax { Declaration.Variables: { Count: 1 } variables, Condition: not null, Incrementors.Count: 1 } loop when variables[0] is { Initializer: not null } variable:
				script.Append($"{indent}for (let {variable.Identifier.ValueText} = {this.Expression(variable.Initializer.Value, depth)}; {this.Expression(loop.Condition, depth)}; {this.Expression(loop.Incrementors[0], depth)}) {{\n");
				this.Statement(loop.Statement, depth + 1, script);
				script.Append($"{indent}}}\n");

				break;
			case LocalFunctionStatementSyntax { Body: not null } function:
				script.Append($"{indent}{Async(function.Modifiers)}function {function.Identifier.ValueText}({this.Parameters(function.ParameterList)}) {{\n");
				this.Statement(function.Body, depth + 1, script);
				script.Append($"{indent}}}\n");

				break;
			case WhileStatementSyntax loop:
				script.Append($"{indent}while ({this.Expression(loop.Condition, depth)}) {{\n");
				this.Statement(loop.Statement, depth + 1, script);
				script.Append($"{indent}}}\n");

				break;
			case BreakStatementSyntax:
				script.Append($"{indent}break;\n");

				break;
			case ContinueStatementSyntax:
				script.Append($"{indent}continue;\n");

				break;
			case SwitchStatementSyntax @switch when @switch.Sections.SelectMany(section => section.Labels).All(label => {
				return label is CaseSwitchLabelSyntax or DefaultSwitchLabelSyntax;
			}):
				script.Append($"{indent}switch ({this.Expression(@switch.Expression, depth)}) {{\n");

				foreach (var section in @switch.Sections) {
					foreach (var label in section.Labels) {
						script.Append(label is CaseSwitchLabelSyntax @case ? $"{indent}\tcase {this.Expression(@case.Value, depth + 1)}:\n" : $"{indent}\tdefault:\n");
					}

					foreach (var inner in section.Statements) {
						if (inner is BlockSyntax block) {
							script.Append($"{indent}\t\t{{\n");
							this.Statement(block, depth + 3, script);
							script.Append($"{indent}\t\t}}\n");
						} else {
							this.Statement(inner, depth + 2, script);
						}
					}
				}

				script.Append($"{indent}}}\n");

				break;
			case TryStatementSyntax { Catches.Count: <= 1 } @try when @try.Catches.All(@catch => {
				return @catch.Filter is null;
			}) && (@try.Catches.Count == 1 || @try.Finally is not null):
				script.Append($"{indent}try {{\n");
				this.Statement(@try.Block, depth + 1, script);

				foreach (var @catch in @try.Catches) {
					// JavaScript catches whatever is thrown, so the type C# names is not written.
					var caught = @catch.Declaration is { Identifier.ValueText: { Length: > 0 } name } ? $" ({name})" : String.Empty;

					script.Append($"{indent}}} catch{caught} {{\n");
					this.Statement(@catch.Block, depth + 1, script);
				}

				if (@try.Finally is not null) {
					script.Append($"{indent}}} finally {{\n");
					this.Statement(@try.Finally.Block, depth + 1, script);
				}

				script.Append($"{indent}}}\n");

				break;
			default:
				this.Refuse(statement, statement.ToString());

				break;
		}
	}

	private String Expression(ExpressionSyntax expression, Int32 depth) {
		var info = this.model.GetSymbolInfo(expression);
		// A call with a dynamic argument is bound at run time, so Roslyn offers its target only as a candidate. A
		// method named where a delegate is expected is bound as a reference to the function it names.
		var symbol = info.Symbol ?? (info.CandidateReason == CandidateReason.LateBound ? info.CandidateSymbols.FirstOrDefault() : (this.model.GetOperation(expression) as IMethodReferenceOperation)?.Method);

		switch (expression) {
			case LiteralExpressionSyntax { Token.Value: String text }:
				return Quote(text, '\'');
			case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.NumericLiteralExpression):
				return Convert.ToString(literal.Token.Value, System.Globalization.CultureInfo.InvariantCulture);
			case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.TrueLiteralExpression):
				return "true";
			case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.FalseLiteralExpression):
				return "false";
			case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.NullLiteralExpression):
				return "null";
			case InterpolatedStringExpressionSyntax interpolated:
				var template = new StringBuilder("`");

				foreach (var content in interpolated.Contents) {
					if (content is InterpolatedStringTextSyntax text) {
						template.Append(Quote(text.TextToken.ValueText, '`').Trim('`').Replace("${", "\\${"));
					} else if (content is InterpolationSyntax { AlignmentClause: null, FormatClause: null } hole) {
						template.Append($"${{{this.Expression(hole.Expression, depth)}}}");
					} else {
						return this.Refuse(content, content.ToString());
					}
				}

				return template.Append('`').ToString();
			case ParenthesizedExpressionSyntax parenthesized:
				return $"({this.Expression(parenthesized.Expression, depth)})";
			case ThisExpressionSyntax:
				return "this";
			case IdentifierNameSyntax when symbol is IParameterSymbol parameter:
				return parameter.Name;
			case IdentifierNameSyntax when symbol is ILocalSymbol local:
				return this.aliases.TryGetValue(local, out var alias) ? alias : local.Name;
			case IdentifierNameSyntax when symbol is IMethodSymbol { MethodKind: MethodKind.LocalFunction }:
				return symbol.Name;
			case IdentifierNameSyntax when symbol is IFieldSymbol { IsStatic: true } or IMethodSymbol { IsStatic: true } && this.IsOwn(symbol):
				return symbol!.Name;
			case IdentifierNameSyntax or MemberAccessExpressionSyntax when symbol is IPropertySymbol or IMethodSymbol && symbol.IsStatic && IsGlobal(symbol.ContainingType):
				// A member of Globals is a global in JavaScript, written bare whether or not C# qualified it.
				return symbol.Name;
			case IdentifierNameSyntax when symbol is INamedTypeSymbol type && (IsBrowser(type) || this.IsOwn(type)):
				return type.Name;
			case MemberAccessExpressionSyntax access when this.IsDynamic(access) || symbol is not null && (IsBrowser(symbol.ContainingType) || this.IsOwn(symbol)):
				return $"{this.Expression(access.Expression, depth)}.{(symbol is null ? access.Name.Identifier.ValueText : this.Name(symbol))}";
			case ElementAccessExpressionSyntax { ArgumentList.Arguments: { Count: 1 } indexes } access when this.IsDynamic(access) || IsBrowser(this.model.GetTypeInfo(access.Expression).Type as INamedTypeSymbol):
				return $"{this.Expression(access.Expression, depth)}[{this.Expression(indexes[0].Expression, depth)}]";
			case InvocationExpressionSyntax invocation when invocation.Expression is IdentifierNameSyntax or MemberAccessExpressionSyntax or MemberBindingExpressionSyntax && (this.IsDynamic(invocation) || this.IsDynamic(invocation.Expression) || symbol is IMethodSymbol method && (IsBrowser(method.ContainingType) || this.IsOwn(method))):
				return $"{this.Expression(invocation.Expression, depth)}({this.Arguments(invocation.ArgumentList, depth)})";
			case InvocationExpressionSyntax { Expression: IdentifierNameSyntax called } invocation when symbol is IMethodSymbol { MethodKind: MethodKind.DelegateInvoke }:
				// A delegate in C# is a function in JavaScript, called as one.
				return $"{this.Expression(called, depth)}({this.Arguments(invocation.ArgumentList, depth)})";
			case ConditionalAccessExpressionSyntax conditional:
				return $"{this.Expression(conditional.Expression, depth)}?{this.Expression(conditional.WhenNotNull, depth)}";
			case MemberBindingExpressionSyntax binding when symbol is not null && (IsBrowser(symbol.ContainingType) || this.IsOwn(symbol)):
				return $".{this.Name(symbol)}";
			case MemberBindingExpressionSyntax binding when this.IsDynamic(binding):
				return $".{binding.Name.Identifier.ValueText}";
			case BaseObjectCreationExpressionSyntax creation when this.model.GetTypeInfo(creation).Type is INamedTypeSymbol created && (IsBrowser(created) || this.IsOwn(created)):
				if (IsDictionary(created) && creation.ArgumentList is not { Arguments.Count: > 0 } && creation.Initializer is not null) {
					var properties = creation.Initializer.Expressions.Select(property => {
						if (property is not AssignmentExpressionSyntax { Left: IdentifierNameSyntax name } assigned) {
							return this.Refuse(property, property.ToString());
						}

						return $"{name.Identifier.ValueText}: {this.Expression(assigned.Right, depth)}";
					});

					return $"{{ {String.Join(", ", properties)} }}";
				}

				if (creation.Initializer is not null) {
					return this.Refuse(creation, creation.ToString());
				}

				return $"new {created.Name}({(creation.ArgumentList is null ? String.Empty : this.Arguments(creation.ArgumentList, depth))})";
			case AnonymousObjectCreationExpressionSyntax anonymous:
				var members = anonymous.Initializers.Select(member => {
					var value = this.Expression(member.Expression, depth);

					if (member.NameEquals is null) {
						return value;
					}

					var name = member.NameEquals.Name.Identifier.ValueText;

					return name == value ? name : $"{name}: {value}";
				});

				return anonymous.Initializers.Count == 0 ? "{}" : $"{{ {String.Join(", ", members)} }}";
			case TupleExpressionSyntax tuple:
				// A tuple is how C# writes a short array of mixed values, which a deconstructing foreach takes apart.
				return $"[{String.Join(", ", tuple.Arguments.Select(item => {
					return this.Expression(item.Expression, depth);
				}))}]";
			case CollectionExpressionSyntax collection when this.model.GetOperation(collection)?.Type is IArrayTypeSymbol or INamedTypeSymbol { ContainingAssembly.Name: "Blazorify.JavaScript" }:
				return $"[{this.Elements(collection, depth)}]";
			case ImplicitArrayCreationExpressionSyntax array:
				return $"[{String.Join(", ", array.Initializer.Expressions.Select(item => {
					return this.Expression(item, depth);
				}))}]";
			case BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression):
				// A typed null in C# is null or undefined in JavaScript, such as a Map's missing key, so it is compared
				// loosely. Everything else, dynamic values included, is compared strictly.
				var loose = !this.IsDynamic(binary.Left) && !this.IsDynamic(binary.Right) && (binary.Left.IsKind(SyntaxKind.NullLiteralExpression) || binary.Right.IsKind(SyntaxKind.NullLiteralExpression));
				var equality = binary.IsKind(SyntaxKind.EqualsExpression) ? (loose ? "==" : "===") : (loose ? "!=" : "!==");

				return $"{this.Expression(binary.Left, depth)} {equality} {this.Expression(binary.Right, depth)}";
			case BinaryExpressionSyntax binary when binary.OperatorToken.Kind() is SyntaxKind.BarBarToken or SyntaxKind.AmpersandAmpersandToken or SyntaxKind.QuestionQuestionToken or SyntaxKind.PlusToken or SyntaxKind.MinusToken or SyntaxKind.AsteriskToken or SyntaxKind.SlashToken or SyntaxKind.PercentToken or SyntaxKind.AmpersandToken or SyntaxKind.LessThanToken or SyntaxKind.LessThanEqualsToken or SyntaxKind.GreaterThanToken or SyntaxKind.GreaterThanEqualsToken:
				return $"{this.Expression(binary.Left, depth)} {binary.OperatorToken.Text} {this.Expression(binary.Right, depth)}";
			case PrefixUnaryExpressionSyntax unary when unary.OperatorToken.Kind() is SyntaxKind.ExclamationToken or SyntaxKind.MinusToken or SyntaxKind.PlusPlusToken or SyntaxKind.MinusMinusToken:
				return $"{unary.OperatorToken.Text}{this.Expression(unary.Operand, depth)}";
			case PostfixUnaryExpressionSyntax unary when unary.OperatorToken.Kind() is SyntaxKind.PlusPlusToken or SyntaxKind.MinusMinusToken:
				return $"{this.Expression(unary.Operand, depth)}{unary.OperatorToken.Text}";
			case AssignmentExpressionSyntax assignment when assignment.OperatorToken.Kind() is SyntaxKind.EqualsToken or SyntaxKind.PlusEqualsToken or SyntaxKind.MinusEqualsToken or SyntaxKind.AsteriskEqualsToken or SyntaxKind.SlashEqualsToken or SyntaxKind.QuestionQuestionEqualsToken:
				return $"{this.Expression(assignment.Left, depth)} {assignment.OperatorToken.Text} {this.Expression(assignment.Right, depth)}";
			case ConditionalExpressionSyntax conditional:
				return $"{this.Expression(conditional.Condition, depth)} ? {this.Expression(conditional.WhenTrue, depth)} : {this.Expression(conditional.WhenFalse, depth)}";
			case CastExpressionSyntax cast when this.IsDynamic(cast.Expression) || this.model.GetTypeInfo(cast.Type).Type is { TypeKind: TypeKind.Dynamic } or INamedTypeSymbol { ContainingAssembly.Name: "Blazorify.JavaScript" }:
				// JavaScript has no casts: a cast to a browser type or to dynamic only tells C# what the value is.
				return this.Expression(cast.Expression, depth);
			case CastExpressionSyntax { Expression: var group } cast when this.model.GetTypeInfo(cast.Type).Type is { TypeKind: TypeKind.Delegate } or { SpecialType: SpecialType.System_Delegate } && (group is ParenthesizedExpressionSyntax { Expression: LambdaExpressionSyntax } || this.model.GetSymbolInfo(group).Symbol is IMethodSymbol function && this.IsOwn(function)):
				// A C# method needs a delegate type to be a value; in JavaScript a function already is one.
				return this.Expression(group, depth);
			case PostfixUnaryExpressionSyntax suppressed when suppressed.IsKind(SyntaxKind.SuppressNullableWarningExpression):
				return this.Expression(suppressed.Operand, depth);
			case IsPatternExpressionSyntax test:
				return this.Pattern(test.Expression, test.Pattern, depth);
			case BinaryExpressionSyntax { Right: TypeSyntax type } test when test.IsKind(SyntaxKind.IsExpression):
				return this.TypeTest(this.Expression(test.Left, depth), this.model.GetTypeInfo(type).Type, test);
			case AwaitExpressionSyntax awaited:
				return $"await {this.Expression(awaited.Expression, depth)}";
			case LambdaExpressionSyntax lambda:
				var parameters = lambda switch {
					SimpleLambdaExpressionSyntax simple => simple.Parameter.Identifier.ValueText,
					ParenthesizedLambdaExpressionSyntax parenthesized => $"({this.Parameters(parenthesized.ParameterList)})",
					_ => String.Empty,
				};
				var head = $"{Async(lambda.Modifiers)}{parameters} => ";

				if (lambda.Block is not null) {
					var body = new StringBuilder($"{head}{{\n");

					this.Statement(lambda.Block, depth + 1, body);

					return body.Append($"{new String('\t', depth)}}}").ToString();
				}

				return $"{head}{this.Expression(lambda.ExpressionBody!, depth)}";
			default:
				return this.Refuse(expression, symbol is null ? expression.ToString() : $"{symbol.ContainingType?.Name}.{symbol.Name}".TrimStart('.'));
		}
	}

	/// <summary>
	/// <c>x is T</c> becomes <c>x instanceof T</c> for a browser type, and a <c>typeof</c> test for a C# primitive. A
	/// variable the pattern declares is the same object, so it is written as <c>x</c> itself.
	/// </summary>
	private String Pattern(ExpressionSyntax tested, PatternSyntax pattern, Int32 depth) {
		switch (pattern) {
			case UnaryPatternSyntax { Pattern: var inner } negated when negated.OperatorToken.IsKind(SyntaxKind.NotKeyword):
				return $"!({this.Pattern(tested, inner, depth)})";
			case DeclarationPatternSyntax { Designation: SingleVariableDesignationSyntax designation } declaration when tested is IdentifierNameSyntax:
				var name = this.Expression(tested, depth);

				this.aliases[(ILocalSymbol)this.model.GetDeclaredSymbol(designation)!] = name;

				return this.TypeTest(name, this.model.GetTypeInfo(declaration.Type).Type, pattern);
			case TypePatternSyntax typed:
				return this.TypeTest(this.Expression(tested, depth), this.model.GetTypeInfo(typed.Type).Type, pattern);
			default:
				return this.Refuse(pattern, pattern.ToString());
		}
	}

	private String TypeTest(String tested, ITypeSymbol? type, SyntaxNode at) {
		if (type is INamedTypeSymbol named && IsBrowser(named)) {
			return $"{tested} instanceof {named.Name}";
		}

		var primitive = type?.SpecialType switch {
			SpecialType.System_Boolean => "boolean",
			SpecialType.System_String => "string",
			SpecialType.System_Double => "number",
			_ => null,
		};

		return primitive is null ? this.Refuse(at, at.ToString()) : $"typeof {tested} === '{primitive}'";
	}

	private String Arguments(BaseArgumentListSyntax arguments, Int32 depth) {
		var bound = (this.model.GetOperation(arguments.Parent!) as IInvocationOperation)?.Arguments ?? [];

		return String.Join(", ", arguments.Arguments.Select(argument => {
			var spread = bound.Any(operation => {
				return operation.Syntax == argument && operation.ArgumentKind == ArgumentKind.Explicit && operation.Parameter is { IsParams: true };
			});

			// An array passed whole to a params parameter is its items, so JavaScript spreads it.
			if (!spread) {
				return this.Expression(argument.Expression, depth);
			}

			return argument.Expression is CollectionExpressionSyntax collection ? this.Elements(collection, depth) : $"...{this.Expression(argument.Expression, depth)}";
		}));
	}

	private String Elements(CollectionExpressionSyntax collection, Int32 depth) {
		return String.Join(", ", collection.Elements.Select(element => {
			return element switch {
				ExpressionElementSyntax item => this.Expression(item.Expression, depth),
				SpreadElementSyntax spread => $"...{this.Expression(spread.Expression, depth)}",
				_ => this.Refuse(element, element.ToString()),
			};
		}));
	}

	/// <summary>
	/// Whether C# binds <paramref name="expression"/> at run time. Roslyn may type a variable that holds a dynamic
	/// value as <c>object</c>, so the operation it binds to says more than the type does.
	/// </summary>
	private Boolean IsDynamic(ExpressionSyntax expression) {
		if (this.model.GetOperation(expression) is IDynamicIndexerAccessOperation or IDynamicMemberReferenceOperation or IDynamicInvocationOperation) {
			return true;
		}

		if (expression is MemberAccessExpressionSyntax access) {
			expression = access.Expression;
		}

		return this.model.GetTypeInfo(expression).Type is { TypeKind: TypeKind.Dynamic };
	}

	/// <summary>
	/// Whether <paramref name="symbol"/> is declared in the class being translated or in a class nested in it.
	/// </summary>
	private Boolean IsOwn(ISymbol? symbol) {
		for (var type = symbol as INamedTypeSymbol ?? symbol?.ContainingType; type is not null; type = type.ContainingType) {
			if (type.Equals(this.module, SymbolEqualityComparer.Default)) {
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// A private member of a nested class is private in JavaScript too, where the name itself says so: <c>#name</c>.
	/// </summary>
	private String Name(ISymbol symbol) {
		var nested = symbol.ContainingType is not null && !symbol.ContainingType.Equals(this.module, SymbolEqualityComparer.Default) && this.IsOwn(symbol);

		return nested && !symbol.IsStatic && symbol.DeclaredAccessibility == Accessibility.Private ? $"#{symbol.Name}" : symbol.Name;
	}

	/// <summary>
	/// A local is <c>const</c> unless something later assigns to it.
	/// </summary>
	private Boolean IsReassigned(ILocalSymbol local, SyntaxNode scope) {
		return scope.DescendantNodes().Any(node => {
			var target = node switch {
				AssignmentExpressionSyntax assignment => assignment.Left,
				PrefixUnaryExpressionSyntax unary when unary.OperatorToken.Kind() is SyntaxKind.PlusPlusToken or SyntaxKind.MinusMinusToken => unary.Operand,
				PostfixUnaryExpressionSyntax unary when unary.OperatorToken.Kind() is SyntaxKind.PlusPlusToken or SyntaxKind.MinusMinusToken => unary.Operand,
				_ => null,
			};

			return target is not null && local.Equals(this.model.GetSymbolInfo(target).Symbol, SymbolEqualityComparer.Default);
		});
	}

	private String Refuse(SyntaxNode node, String what) {
		this.diagnostics.Add(Diagnostic.Create(untranslatable, node.GetLocation(), what));

		return String.Empty;
	}

	private String Parameters(ParameterListSyntax parameters) {
		return String.Join(", ", parameters.Parameters.Select(parameter => {
			return parameter.Default is null ? parameter.Identifier.ValueText : $"{parameter.Identifier.ValueText} = {this.Expression(parameter.Default.Value, 0)}";
		}));
	}

	private static String Async(SyntaxTokenList modifiers) {
		return modifiers.Any(SyntaxKind.AsyncKeyword) ? "async " : String.Empty;
	}

	private static String Quote(String text, Char quote) {
		var quoted = new StringBuilder().Append(quote);

		foreach (var character in text) {
			quoted.Append(character switch {
				'\\' => "\\\\",
				'\n' => "\\n",
				'\r' => "\\r",
				'\t' => "\\t",
				'\u2028' => "\\u2028",
				'\u2029' => "\\u2029",
				_ when character == quote => $"\\{quote}",
				_ => character.ToString(),
			});
		}

		return quoted.Append(quote).ToString();
	}

	/// <summary>
	/// Only this library's browser types translate, under their JavaScript names; the BCL never does.
	/// </summary>
	private static Boolean IsBrowser(INamedTypeSymbol? type) {
		return type?.ContainingAssembly?.Name == "Blazorify.JavaScript";
	}

	private static Boolean IsGlobal(INamedTypeSymbol? type) {
		return IsBrowser(type) && type!.ToDisplayString() == "Blazorify.JavaScript.Globals";
	}

	private static Boolean IsDictionary(INamedTypeSymbol type) {
		return type.GetAttributes().Any(attribute => {
			return attribute.AttributeClass?.ToDisplayString() == "Blazorify.JavaScript.DictionaryAttribute";
		});
	}
}
