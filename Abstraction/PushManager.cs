using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface PushManager : EventTarget {
		#region Properties

		// PushManager does not have specific properties beyond those inherited from EventTarget.

		#endregion

		#region Methods

		Task<PushSubscription> subscribe(PushSubscriptionOptions? options = null);
		Task<PushSubscription[]> getSubscriptions();

		#endregion

		#region Events

		// PushManager does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
