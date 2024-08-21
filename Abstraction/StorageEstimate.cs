namespace Blazorify.JavaScript.Abstraction {
	public interface StorageEstimate {
		#region Properties

		ulong? quota { get; }
		ulong? usage { get; }

		#endregion

		#region Methods

		// StorageEstimate does not have specific methods.

		#endregion

		#region Events

		// StorageEstimate does not have specific events.

		#endregion
	}
}
