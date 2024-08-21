namespace Blazorify.JavaScript.Abstraction {
	public interface FocusEvent : UIEvent {
		#region Properties

		EventTarget relatedTarget { get; }

		// Skipped properties inherited from UIEvent:
		// - detail
		// - view

		#endregion

		#region Methods

		// FocusEvent does not have specific methods.

		// Skipped methods inherited from UIEvent:
		// - initUIEvent

		#endregion

		#region Events

		// FocusEvent does not have specific events.

		#endregion
	}
}
