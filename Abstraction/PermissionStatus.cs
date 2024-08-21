namespace Blazorify.JavaScript.Abstraction {
	public interface PermissionStatus : EventTarget {
		#region Properties

		string state { get; }
		bool onchange { get; set; }

		#endregion

		#region Methods

		// PermissionStatus does not have specific methods beyond those inherited from EventTarget.

		#endregion

		#region Events

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
