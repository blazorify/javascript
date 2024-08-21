namespace Blazorify.JavaScript.Abstraction {
	public interface Uint8Array {
		#region Properties

		int byteLength { get; }
		int length { get; }
		int byteOffset { get; }

		#endregion

		#region Methods

		Uint8Array subarray(int begin, int end = -1);
		Uint8Array slice(int begin, int end = -1);

		// Additional methods for Uint8Array may include set, fill, etc., but not included here.

		#endregion

		#region Events

		// Uint8Array does not have specific events.

		#endregion
	}
}
