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
	public NodeList<Element> querySelectorAll(String selectors) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The class attribute, as <c>element.className</c>.
	/// </summary>
	public String className {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The class names as a set, as <c>element.classList</c>.
	/// </summary>
	public DOMTokenList classList {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The tag name without a prefix, as <c>element.localName</c>.
	/// </summary>
	public String localName {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The element's namespace, as <c>element.namespaceURI</c>.
	/// </summary>
	public String? namespaceURI {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// How far the content is scrolled from the left, as <c>element.scrollLeft</c>.
	/// </summary>
	public Double scrollLeft {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// How far the content is scrolled from the top, as <c>element.scrollTop</c>.
	/// </summary>
	public Double scrollTop {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The inner width in CSS pixels, as <c>element.clientWidth</c>.
	/// </summary>
	public Int32 clientWidth {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Sets an attribute, as <c>element.setAttribute()</c>.
	/// </summary>
	public void setAttribute(String qualifiedName, String value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes an attribute, as <c>element.removeAttribute()</c>.
	/// </summary>
	public void removeAttribute(String qualifiedName) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The element's box in the viewport, as <c>element.getBoundingClientRect()</c>.
	/// </summary>
	public DOMRect getBoundingClientRect() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Adds nodes after the last child, as <c>element.append()</c>.
	/// </summary>
	public void append(params Node[] nodes) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Replaces every child with <paramref name="nodes"/>, as <c>element.replaceChildren()</c>.
	/// </summary>
	public void replaceChildren(params Node[] nodes) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The tag name, upper case for HTML, as <c>element.tagName</c>.
	/// </summary>
	public String tagName {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The child elements, as <c>element.children</c>.
	/// </summary>
	public HTMLCollection children {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The <c>data-*</c> attributes by camel-cased name, read and written as <c>element.dataset.fooBar</c>; a missing one is <c>undefined</c>. The browser defines it on HTML, SVG and MathML elements; it sits here so any element can be read.
	/// </summary>
	public dynamic dataset {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The element itself or its nearest ancestor matching a CSS selector, or <c>null</c>, as <c>element.closest()</c>.
	/// </summary>
	public Element? closest(String selectors) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Plays <paramref name="keyframes"/> on the element, as <c>element.animate()</c>.
	/// </summary>
	public Animation animate(System.Object? keyframes, KeyframeAnimationOptions options) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The element's attributes, as <c>element.attributes</c>.
	/// </summary>
	public NamedNodeMap attributes {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// An attribute's value, or <c>null</c>, as <c>element.getAttribute()</c>.
	/// </summary>
	public String? getAttribute(String qualifiedName) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
