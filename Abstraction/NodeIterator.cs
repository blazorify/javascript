namespace Blazorify.JavaScript.Abstraction {
	public interface NodeIterator : EventTarget {
		#region Properties

		Node root { get; }
		int whatToShow { get; }
		bool expandEntityReferences { get; }
		Node? referenceNode { get; set; }

		#endregion

		#region Methods

		Node nextNode();
		Node previousNode();
		void detach();

		#endregion

		#region Events

		// NodeIterator does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
