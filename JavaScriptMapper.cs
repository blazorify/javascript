using System;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace Blazorify.JavaScript {
	public static class JavaScriptMapper {
		public static String Translate<TElement>(Expression<Action<TElement>> expression) {
			var visitor = new JavaScriptExpressionVisitor();
			return Translate(expression);
		}

		public static String Translate<TElement>(Expression<Func<TElement, Object?>> expression) {
			var visitor = new JavaScriptExpressionVisitor();
			return Translate<TElement, Object?>(expression);
		}

		public static String Translate<TElement, TResult>(Expression<Func<TElement, TResult>> expression) {
			var visitor = new JavaScriptExpressionVisitor();
			return visitor.VisitExpression(expression.Body);
		}

		public static String Translate<TElement, TResult>(ElementReference elementRef, Expression<Func<TElement, TResult>> expression) {
			var visitor = new JavaScriptExpressionVisitor();
			var jsCode = visitor.VisitExpression(expression.Body);

			// Use the element reference in the JavaScript code
			var elementSelector = $"document.querySelector('[_bl_{elementRef.Id}]')";
			jsCode = jsCode.Replace("element", elementSelector);

			return jsCode;
		}

		public static String Translate<TElement>(ElementReference elementRef, Expression<Func<TElement, Object?>> expression) {
			var visitor = new JavaScriptExpressionVisitor();
			var jsCode = visitor.VisitExpression(expression.Body);

			// Use the element reference in the JavaScript code
			var elementSelector = $"document.querySelector('[_bl_{elementRef.Id}]')";
			jsCode = jsCode.Replace("element", elementSelector);

			return jsCode;
		}

		public static String Translate<TElement>(ElementReference elementRef, Expression<Action<TElement>> expression) {
			var visitor = new JavaScriptExpressionVisitor();
			var jsCode = visitor.VisitExpression(expression.Body);

			// Use the element reference in the JavaScript code
			var elementSelector = $"document.querySelector('[_bl_{elementRef.Id}]')";
			jsCode = jsCode.Replace("element", elementSelector);

			return jsCode;
		}
	}
}
