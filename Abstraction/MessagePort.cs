using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface MessagePort : EventTarget {
		#region Properties

		// MessagePort does not have specific properties beyond those inherited from EventTarget.

		#endregion

		#region Methods

		void postMessage(object message, Transferable[]? transfers = null);
		void start();
		void close();

		#endregion

		#region Events

		event EventHandler onmessage;
		event EventHandler onmessageerror;

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
