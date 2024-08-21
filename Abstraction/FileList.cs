namespace Blazorify.JavaScript.Abstraction {
	public interface FileList {
		#region Properties

		int length { get; }
		File this[int index] { get; }

		#endregion

		#region Methods

		File item(int index);

		#endregion

		#region Events

		// FileList does not have specific events.

		#endregion
	}
}
