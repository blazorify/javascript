namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLCollection {
		#region Properties

		int length { get; }

		Element this[int index] { get; }

		#endregion

		#region Methods

		Element item(int index);
		Element namedItem(string name);

		#endregion

		#region Events

		// HTMLCollection does not have any events.

		#endregion
	}
}
