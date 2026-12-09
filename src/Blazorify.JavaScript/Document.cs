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

	/// <summary>
	/// The <c>&lt;script&gt;</c> element running now, or <c>null</c> in a module or a callback, as <c>document.currentScript</c>.
	/// </summary>
	public HTMLScriptElement? currentScript {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// <c>visible</c> or <c>hidden</c>, as <c>document.visibilityState</c>.
	/// </summary>
	public String visibilityState {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The <c>&lt;head&gt;</c> element, as <c>document.head</c>.
	/// </summary>
	public HTMLElement head {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The first element matching a CSS selector, or <c>null</c>, as <c>document.querySelector()</c>.
	/// </summary>
	public Element? querySelector(String selectors) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Every element matching a CSS selector, in document order, as <c>document.querySelectorAll()</c>.
	/// </summary>
	public NodeList<Element> querySelectorAll(String selectors) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The element that has the focus, or <c>null</c>, as <c>document.activeElement</c>.
	/// </summary>
	public Element? activeElement {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
