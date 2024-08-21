namespace Blazorify.JavaScript.Abstraction {
	public interface NodeList {
		#region Properties

		int length { get; }

		#endregion

		#region Methods

		Node item(int index);
		Node this[int index] { get; }

		#endregion

		#region Events

		// NodeList does not have any events.

		#endregion
	}

}
