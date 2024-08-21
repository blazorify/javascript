namespace Blazorify.JavaScript.Abstraction {
	public interface DocumentType : Node {
		#region Properties

		string name { get; }
		string publicId { get; }
		string systemId { get; }

		// Skipped properties inherited from Node:
		// - nodeName
		// - nodeType
		// - nodeValue
		// - textContent

		#endregion

		#region Methods

		// DocumentType does not have specific methods.

		// Skipped methods inherited from Node:
		// - appendChild
		// - removeChild
		// - replaceChild
		// - cloneNode
		// - normalize

		#endregion

		#region Events

		// DocumentType does not have specific events.

		// Skipped events inherited from Node:
		// - onmouseenter
		// - onmouseleave

		#endregion
	}
}
