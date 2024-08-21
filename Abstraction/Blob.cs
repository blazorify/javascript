namespace Blazorify.JavaScript.Abstraction {
	public interface Blob {
		#region Properties

		long size { get; }
		string type { get; }

		#endregion

		#region Methods

		Blob slice(long start, long end, string contentType);

		#endregion

		#region Events

		// Blob does not have specific events.

		#endregion
	}
}
