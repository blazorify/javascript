namespace Blazorify.JavaScript.Abstraction {
	public interface TreeWalker : EventTarget {
		#region Properties

		Node root { get; }
		int whatToShow { get; }
		bool expandEntityReferences { get; }
		Node currentNode { get; set; }

		#endregion

		#region Methods

		Node nextNode();
		Node previousNode();
		Node parentNode();
		Node firstChild();
		Node lastChild();
		Node previousSibling();
		Node nextSibling();

		#endregion

		#region Events

		// TreeWalker does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
