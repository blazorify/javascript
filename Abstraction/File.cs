namespace Blazorify.JavaScript.Abstraction {
	public interface File : Blob {
		#region Properties

		string name { get; }
		string lastModifiedDate { get; }
		long lastModified { get; }
		string webkitRelativePath { get; }

		// Skipped properties inherited from Blob:
		// - size
		// - type

		#endregion

		#region Methods

		// File does not have specific methods.

		// Skipped methods inherited from Blob:
		// - slice

		#endregion

		#region Events

		// File does not have specific events.

		#endregion
	}
}
