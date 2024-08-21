using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface Permissions {
		#region Methods

		Task<PermissionStatus> query(PermissionDescriptor descriptor);

		#endregion

		#region Events

		// Permissions does not have specific events.

		#endregion
	}
}
