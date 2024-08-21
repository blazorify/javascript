using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface MediaQueryList : EventTarget {
		#region Properties

		bool matches { get; }

		#endregion

		#region Methods

		// MediaQueryList does not have specific methods beyond those inherited from EventTarget.

		#endregion

		#region Events

		event EventHandler onchange;

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
