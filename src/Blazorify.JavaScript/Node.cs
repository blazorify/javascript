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
}
