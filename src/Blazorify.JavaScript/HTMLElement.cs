using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An HTML element, as the browser's <c>HTMLElement</c>.
/// </summary>
public class HTMLElement : Element {

	internal HTMLElement() {
	}

	/// <summary>
	/// The element's inline style, as <c>element.style</c>.
	/// </summary>
	public CSSStyleDeclaration style {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
