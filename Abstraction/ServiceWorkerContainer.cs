using System;
using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface ServiceWorkerContainer : EventTarget {
		#region Properties

		ServiceWorker? controller { get; }
		Task<ServiceWorkerRegistration> ready { get; }

		#endregion

		#region Methods

		Task<ServiceWorkerRegistration> register(string scriptURL, ServiceWorkerRegistrationOptions? options = null);
		Task<ServiceWorkerRegistration[]> getRegistrations();
		Task<ServiceWorkerRegistration?> getRegistration(string? clientURL = null);

		#endregion

		#region Events

		event EventHandler oncontrollerchange;
		event EventHandler onmessage;
		event EventHandler onmessageerror;

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
