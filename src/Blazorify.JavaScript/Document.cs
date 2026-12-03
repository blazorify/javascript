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

	/// <summary>
	/// A new HTML element, as <c>document.createElement()</c>.
	/// </summary>
	public HTMLElement createElement(String localName) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// A new element in a namespace, such as SVG's, as <c>document.createElementNS()</c>.
	/// </summary>
	public Element createElementNS(String? namespaceURI, String qualifiedName) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// A new text node, as <c>document.createTextNode()</c>.
	/// </summary>
	public Text createTextNode(String data) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
