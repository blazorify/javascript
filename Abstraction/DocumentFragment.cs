namespace Blazorify.JavaScript.Abstraction {
	public interface DocumentFragment : Node {
		#region Properties

		Element firstElementChild { get; }
		Element lastElementChild { get; }
		int childElementCount { get; }

		// Skipped properties inherited from Node:
		// - nodeName
		// - nodeType
		// - nodeValue
		// - textContent

		#endregion

		#region Methods

		Element getElementById(string id);
		NodeList getElementsByTagName(string tagName);
		NodeList getElementsByClassName(string className);

		// Skipped methods inherited from Node:
		// - appendChild
		// - removeChild
		// - replaceChild
		// - cloneNode
		// - normalize

		#endregion

		#region Events

		// DocumentFragment does not have specific events.

		// Skipped events inherited from Node:
		// - onmouseenter
		// - onmouseleave

		#endregion
	}
}
