namespace Blazorify.JavaScript.Abstraction {
	public interface MutationRecord {
		#region Properties

		string type { get; }
		Node? target { get; }
		Node? addedNodes { get; }
		Node? removedNodes { get; }
		Node? previousSibling { get; }
		Node? nextSibling { get; }
		string? attributeName { get; }
		string? attributeNamespace { get; }
		string? oldValue { get; }

		#endregion

		#region Methods

		// MutationRecord does not have specific methods.

		#endregion

		#region Events

		// MutationRecord does not have specific events.

		#endregion
	}
}
