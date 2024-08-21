namespace Blazorify.JavaScript.Abstraction {
	public interface MutationObserver : EventTarget {
		#region Properties

		// MutationObserver does not have specific properties beyond those inherited from EventTarget.

		#endregion

		#region Methods

		void observe(Node target, MutationObserverInit options);
		void disconnect();
		MutationRecord[] takeRecords();

		#endregion

		#region Events

		// MutationObserver does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
