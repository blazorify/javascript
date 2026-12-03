using System;

namespace Blazorify.JavaScript;

/// <summary>
/// One change to the document tree, as the browser's <c>MutationRecord</c>.
/// </summary>
public sealed class MutationRecord {

	internal MutationRecord() {
	}

	/// <summary>
	/// The nodes the change added, as <c>mutationRecord.addedNodes</c>.
	/// </summary>
	public NodeList<Node> addedNodes {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The nodes the change removed, as <c>mutationRecord.removedNodes</c>.
	/// </summary>
	public NodeList<Node> removedNodes {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// <c>childList</c>, <c>attributes</c> or <c>characterData</c>, as <c>mutationRecord.type</c>.
	/// </summary>
	public String type {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The node that changed, as <c>mutationRecord.target</c>.
	/// </summary>
	public Node target {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The attribute that changed, or <c>null</c>, as <c>mutationRecord.attributeName</c>.
	/// </summary>
	public String? attributeName {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
