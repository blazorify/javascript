using System;
using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface ServiceWorkerRegistration : EventTarget {
		#region Properties

		ServiceWorker? installing { get; }
		ServiceWorker? waiting { get; }
		ServiceWorker? active { get; }
		Task<PushManager> pushManager { get; }
		Task<SyncManager> syncManager { get; }
		Task<ReadableStream<Uint8Array>> getNotifications();

		#endregion

		#region Methods

		Task update();
		Task unregister();
		Task<ServiceWorkerRegistration> showNotification(string title, NotificationOptions? options = null);

		#endregion

		#region Events

		event EventHandler onupdatefound;
		event EventHandler onupdate;

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
