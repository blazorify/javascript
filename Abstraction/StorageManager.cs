using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface StorageManager {
		#region Properties

		// StorageManager does not have specific properties.

		#endregion

		#region Methods

		Task<bool> persist();
		Task<bool> persisted();
		Task<StorageEstimate> estimate();

		#endregion

		#region Events

		// StorageManager does not have specific events.

		#endregion
	}
}
