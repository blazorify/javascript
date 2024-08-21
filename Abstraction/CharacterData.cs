namespace Blazorify.JavaScript.Abstraction {
	public interface CharacterData : Node {
		#region Properties

		string data { get; set; }
		int length { get; }

		// Skipped properties inherited from Node:
		// - nodeName
		// - nodeType
		// - nodeValue
		// - textContent

		#endregion

		#region Methods

		string substringData(int offset, int count);
		void appendData(string data);
		void insertData(int offset, string data);
		void deleteData(int offset, int count);
		void replaceData(int offset, int count, string data);

		// Skipped methods inherited from Node:
		// - appendChild
		// - removeChild
		// - replaceChild
		// - cloneNode
		// - normalize

		#endregion

		#region Events

		// CharacterData does not have specific events.

		// Skipped events inherited from Node:
		// - onmouseenter
		// - onmouseleave

		#endregion
	}
}
