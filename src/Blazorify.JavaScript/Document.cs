using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A page's document, as the browser's <c>Document</c>; the page's own is <see cref="Globals.document"/>.
/// </summary>
public sealed class Document : Node {

	internal Document() {
	}

	/// <summary>
	/// The root element, <c>&lt;html&gt;</c>, as <c>document.documentElement</c>.
	/// </summary>
	public Element documentElement {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
