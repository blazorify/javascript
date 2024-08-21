using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface SyncManager : EventTarget {
		#region Properties

		// SyncManager does not have specific properties beyond those inherited from EventTarget.

		#endregion

		#region Methods

		Task sync();

		#endregion

		#region Events

		// SyncManager does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
