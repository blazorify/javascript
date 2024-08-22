using System;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Blazorify.JavaScript.Abstraction;

namespace Blazorify.JavaScript {
	public class JavaScriptExpressionVisitor : ExpressionVisitor {
		private StringBuilder code = new StringBuilder();

		public String VisitExpression(Expression expression) {
			this.Visit(expression);
			return this.code.ToString();
		}

		protected override Expression VisitLambda<T>(Expression<T> node) {
			this.Visit(node.Body);
			return node;
		}

		protected override Expression VisitMember(MemberExpression node) {
			// Visit the root object (e.g., window) first, if it's not null
			if (node.Expression != null) {
				this.Visit(node.Expression);
				this.code.Append(".");
			}

			// Append the current member name (e.g., location or href)
			this.code.Append(node.Member.Name);
			return node;
		}

		protected override Expression VisitConstant(ConstantExpression node) {
			// Handle constant expressions, especially for root objects like 'window'
			if (node.Value != null) {
				this.code.Append(node.Value.ToString().ToLower());
			}
			return node;
		}

		protected override Expression VisitParameter(ParameterExpression node) {
			// Handle parameter expressions, especially for root objects like 'window'
			if (node.Type == typeof(Window)) {
				this.code.Append("window");
			} else if (node.Type == typeof(Document)) {
				this.code.Append("document");
			} else {
				this.code.Append(node.Name);
			}
			return node;
		}

		protected override Expression VisitMethodCall(MethodCallExpression node) {
			this.Visit(node.Object);
			this.code.Append($".{node.Method.Name}(");

			for (var i = 0; i < node.Arguments.Count; i++) {
				if (i > 0) {
					this.code.Append(", ");
				}

				// Process each argument based on its type
				var argument = node.Arguments[i];
				var argumentType = argument.Type;

				if (argument is NewArrayExpression newArrayExpression) {
					// Handle array arguments
					var elements = newArrayExpression.Expressions.Select(expr => this.GetJavascriptLiteral(expr));

					this.code.Append(String.Join(", ", elements));
				} else if (argumentType == typeof(String)) {
					// Ensure that strings are enclosed in double quotes
					if (argument is ConstantExpression constantArgument) {
						this.code.Append($"\"{constantArgument.Value}\"");
					} else {
						// Handle other expressions that may result in a string
						this.code.Append("\"");
						this.Visit(argument);
						this.code.Append("\"");
					}
				} else if (argumentType.IsPrimitive) {
					// Handle primitive types like numbers and booleans
					this.Visit(argument);
				} else {
					// For other types, fall back to default Visit behavior
					this.Visit(argument);
				}
			}

			this.code.Append(")");

			return node;
		}

		private String GetOperator(ExpressionType nodeType) {
			return nodeType switch {
				ExpressionType.Add => "+",
				ExpressionType.Subtract => "-",
				ExpressionType.Multiply => "*",
				ExpressionType.Divide => "/",
				ExpressionType.AndAlso => "&&",
				ExpressionType.OrElse => "||",
				ExpressionType.Equal => "==",
				ExpressionType.NotEqual => "!=",
				_ => throw new NotSupportedException($"Operator {nodeType} is not supported")
			};
		}

		private String GetJavascriptLiteral(Object value) {
			if (value is String strValue) {
				return $"\"{strValue}\"";
			}

			if (value is Boolean boolValue) {
				return boolValue ? "true" : "false";
			}

			if (value is IConvertible) {
				return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "null";
			}

			// Handle other cases as necessary
			return value.ToString() ?? "null";
		}
	}
}
