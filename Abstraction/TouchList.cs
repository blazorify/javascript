namespace Blazorify.JavaScript.Abstraction {
	public interface TouchList {
		#region Properties

		int length { get; }
		Touch this[int index] { get; }

		#endregion

		#region Methods

		Touch item(int index);

		#endregion

		#region Events

		// TouchList does not have specific events.

		#endregion
	}
}
