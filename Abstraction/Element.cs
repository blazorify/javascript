using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface Element : Node {
		#region Properties

		string id { get; set; }
		string className { get; set; }
		DOMTokenList classList { get; }
		string tagName { get; }
		HTMLCollection children { get; }
		string innerHTML { get; set; }
		string outerHTML { get; set; }
		string slot { get; set; }
		string scrollTop { get; set; }
		string scrollLeft { get; set; }
		double scrollHeight { get; }
		double scrollWidth { get; }
		CSSStyleDeclaration style { get; }

		// Skipped properties inherited from Node:
		// - nodeName
		// - nodeType
		// - nodeValue
		// - textContent

		#endregion

		#region Methods

		string getAttribute(string name);
		void setAttribute(string name, string value);
		void removeAttribute(string name);
		bool hasAttribute(string name);
		ShadowRoot attachShadow(ShadowRootInit init);
		Element closest(string selectors);
		bool matches(string selectors);
		void scrollIntoView(bool alignToTop);
		void scrollIntoView(ScrollIntoViewOptions options);
		void scroll(double x, double y);
		void scrollTo(double x, double y);

		// Skipped methods inherited from Node:
		// - appendChild
		// - removeChild
		// - replaceChild
		// - cloneNode
		// - normalize

		#endregion

		#region Events

		event Action onload;
		event Action onerror;

		// Skipped events inherited from Node:
		// - onmouseenter
		// - onmouseleave

		#endregion
	}
}
