using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface PushSubscription : EventTarget {
		#region Properties

		string endpoint { get; }
		PushSubscriptionOptions options { get; }

		#endregion

		#region Methods

		Task unsubscribe();

		#endregion

		#region Events

		// PushSubscription does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
