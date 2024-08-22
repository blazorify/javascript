using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Blazorify.JavaScript;
using Microsoft.AspNetCore.Components;

namespace Microsoft.JSInterop {
	public static class JSRuntimeExtensions {
		public static async Task InvokeAsync<TElement>(
			this IJSRuntime jsRuntime,
			Expression<Action<TElement>> expression
		) {
			await jsRuntime.InvokeVoidAsync("eval", JavaScriptMapper.Translate(expression));
		}

		public static async Task<TResult> InvokeAsync<TElement, TResult>(
			this IJSRuntime jsRuntime,
			Expression<Func<TElement, TResult>> expression
		) {
			return await jsRuntime.InvokeAsync<TResult>("eval", JavaScriptMapper.Translate(expression));
		}

		public static async Task<TResult> InvokeAsync<TElement, TResult>(
			this IJSRuntime jsRuntime,
			ElementReference elementRef,
			Expression<Func<TElement, TResult>> expression
		) {
			var visitor = new JavaScriptExpressionVisitor();
			var jsCode = visitor.VisitExpression(expression.Body);

			// Use the element reference in the JavaScript code
			var elementSelector = $"document.querySelector('[_bl_{elementRef.Id}]')";
			jsCode = jsCode.Replace("element", elementSelector);

			return await jsRuntime.InvokeAsync<TResult>("eval", jsCode);
		}

		public static async Task<Object?> InvokeAsync<TElement>(
			this IJSRuntime jsRuntime,
			ElementReference elementRef,
			Expression<Func<TElement, Object?>> expression
		) {
			var visitor = new JavaScriptExpressionVisitor();
			var jsCode = visitor.VisitExpression(expression.Body);

			// Use the element reference in the JavaScript code
			var elementSelector = $"document.querySelector('[_bl_{elementRef.Id}]')";
			jsCode = jsCode.Replace("element", elementSelector);

			return await jsRuntime.InvokeAsync<Object?>("eval", jsCode);
		}

		public static async Task<Object?> InvokeAsync<TElement>(
			this IJSRuntime jsRuntime,
			ElementReference elementRef,
			Expression<Action<TElement>> expression
		) {
			var visitor = new JavaScriptExpressionVisitor();
			var jsCode = visitor.VisitExpression(expression.Body);

			// Use the element reference in the JavaScript code
			var elementSelector = $"document.querySelector('[_bl_{elementRef.Id}]')";
			jsCode = jsCode.Replace("element", elementSelector);

			return await jsRuntime.InvokeAsync<Object?>("eval", jsCode);
		}
	}
}
