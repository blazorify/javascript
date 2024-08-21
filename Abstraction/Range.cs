namespace Blazorify.JavaScript.Abstraction {
	public interface Range {
		#region Properties

		Node startContainer { get; }
		int startOffset { get; }
		Node endContainer { get; }
		int endOffset { get; }
		string? collapsed { get; }
		string? commonAncestorContainer { get; }

		#endregion

		#region Methods

		void setStart(Node node, int offset);
		void setEnd(Node node, int offset);
		void setStartBefore(Node node);
		void setStartAfter(Node node);
		void setEndBefore(Node node);
		void setEndAfter(Node node);
		void collapse(bool toStart);
		void selectNode(Node node);
		void selectNodeContents(Node node);
		bool isPointInRange(Node node, int offset);
		void deleteContents();
		DocumentFragment createContextualFragment(string fragment);
		Range cloneRange();

		#endregion

		#region Events

		// Range does not have specific events.

		#endregion
	}
}
