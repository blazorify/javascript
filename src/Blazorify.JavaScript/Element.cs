using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An element of the document, as the browser's <c>Element</c>.
/// </summary>
public class Element : Node {

	internal Element() {
	}

	/// <summary>
	/// Whether the element matches a CSS selector, as <c>element.matches()</c>.
	/// </summary>
	public Boolean matches(String selectors) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Every descendant matching a CSS selector, in document order, as <c>element.querySelectorAll()</c>.
	/// </summary>
	public NodeList querySelectorAll(String selectors) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
