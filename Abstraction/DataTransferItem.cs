namespace Blazorify.JavaScript.Abstraction {
	public interface DataTransferItem {
		#region Properties

		string kind { get; }
		string type { get; }

		#endregion

		#region Methods

		File getAsFile();
		string getAsString();

		#endregion

		#region Events

		// DataTransferItem does not have specific events.

		#endregion
	}
}
