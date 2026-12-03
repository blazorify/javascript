using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A node of the document tree, as the browser's <c>Node</c>.
/// </summary>
public class Node : EventTarget {

	internal Node() {
	}

	/// <summary>
	/// The text of the node and everything under it, as <c>node.textContent</c>.
	/// </summary>
	public String? textContent {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The node this one is a child of, as <c>node.parentNode</c>.
	/// </summary>
	public Node? parentNode {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Adds <paramref name="node"/> as the last child, as <c>node.appendChild()</c>.
	/// </summary>
	public Node appendChild(Node node) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Adds <paramref name="node"/> before <paramref name="child"/>, or last when it is <c>null</c>, as <c>node.insertBefore()</c>.
	/// </summary>
	public Node insertBefore(Node node, Node? child) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Puts <paramref name="node"/> in place of <paramref name="child"/>, as <c>node.replaceChild()</c>.
	/// </summary>
	public Node replaceChild(Node node, Node child) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="other"/> is this node or under it, as <c>node.contains()</c>.
	/// </summary>
	public Boolean contains(Node? other) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Takes the node out of the tree, as <c>node.remove()</c>. The browser defines it on elements, text and other child nodes; it sits here so a node of unknown kind can be removed.
	/// </summary>
	public void remove() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The <see cref="nodeType"/> of an element, as <c>Node.ELEMENT_NODE</c>.
	/// </summary>
	public const UInt16 ELEMENT_NODE = 1;

	/// <summary>
	/// What kind of node it is, such as <see cref="ELEMENT_NODE"/>, as <c>node.nodeType</c>.
	/// </summary>
	public UInt16 nodeType {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The element this node is a child of, or <c>null</c>, as <c>node.parentElement</c>.
	/// </summary>
	public Element? parentElement {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The <see cref="nodeType"/> of text, as <c>Node.TEXT_NODE</c>.
	/// </summary>
	public const UInt16 TEXT_NODE = 3;

	/// <summary>
	/// Set by <see cref="compareDocumentPosition"/> when the other node comes after this one, as <c>Node.DOCUMENT_POSITION_FOLLOWING</c>.
	/// </summary>
	public const UInt16 DOCUMENT_POSITION_FOLLOWING = 4;

	/// <summary>
	/// The node after this one under the same parent, or <c>null</c>, as <c>node.nextSibling</c>.
	/// </summary>
	public Node? nextSibling {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The children, text included, as <c>node.childNodes</c>.
	/// </summary>
	public NodeList<Node> childNodes {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The address relative addresses resolve against, as <c>node.baseURI</c>.
	/// </summary>
	public String baseURI {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Where <paramref name="other"/> stands against this node, as bits such as <see cref="DOCUMENT_POSITION_FOLLOWING"/>, as <c>node.compareDocumentPosition()</c>.
	/// </summary>
	public UInt16 compareDocumentPosition(Node other) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
