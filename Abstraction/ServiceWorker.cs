using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface ServiceWorker : EventTarget {
		#region Properties

		string scriptURL { get; }
		ServiceWorkerState state { get; }
		ServiceWorkerRegistration registration { get; }

		#endregion

		#region Methods

		Task postMessage(object message, MessagePort[]? ports = null);

		#endregion

		#region Events

		// ServiceWorker does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
