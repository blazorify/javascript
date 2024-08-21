using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface ReadableStreamDefaultReader : EventTarget {
		#region Properties

		ReadableStream stream { get; }
		Task<ReadableStreamDefaultReadResult> read();
		Task cancel(string? reason = null);
		Task releaseLock();

		#endregion

		#region Methods

		// ReadableStreamDefaultReader does not have specific methods beyond those listed above.

		#endregion

		#region Events

		// ReadableStreamDefaultReader does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
