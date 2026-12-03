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
	public NodeList addedNodes {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
