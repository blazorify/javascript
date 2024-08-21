using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface Selection {
		#region Properties

		string type { get; }
		Range rangeCount { get; }
		Node anchorNode { get; }
		int anchorOffset { get; }
		Node focusNode { get; }
		int focusOffset { get; }
		bool isCollapsed { get; }

		#endregion

		#region Methods

		Range getRangeAt(int index);
		void addRange(Range range);
		void removeRange(Range range);
		void removeAllRanges();
		void collapse(Node node, int offset);
		void collapseToStart();
		void collapseToEnd();
		void selectAllChildren(Node node);
		void deleteFromDocument();
		void setBaseAndExtent(Node anchorNode, int anchorOffset, Node focusNode, int focusOffset);
		void modify(string alter, string direction, string granularity);
		bool containsNode(Node node, bool partlyContained);

		#endregion

		#region Events

		// Selection does not have specific events.

		#endregion
	}
}
