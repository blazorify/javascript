using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface ReadableStream<T> : EventTarget {
		#region Properties

		// ReadableStream does not have specific properties beyond those inherited from EventTarget.

		#endregion

		#region Methods

		Task<ReadableStreamDefaultReader> getReader();
		Task<ReadableStreamDefaultReader> getReader(bool mode);

		#endregion

		#region Events

		// ReadableStream does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}

	public interface ReadableStream : ReadableStream<object> {
	}
}
