namespace Blazorify.JavaScript.Abstraction {
	public interface TouchEvent : UIEvent {
		#region Properties

		TouchList touches { get; }
		TouchList targetTouches { get; }
		TouchList changedTouches { get; }
		bool altKey { get; }
		bool metaKey { get; }
		bool ctrlKey { get; }
		bool shiftKey { get; }

		// Skipped properties inherited from UIEvent:
		// - detail
		// - view

		#endregion

		#region Methods

		bool getModifierState(string key);

		// Skipped methods inherited from UIEvent:
		// - initUIEvent

		#endregion

		#region Events

		// TouchEvent does not have specific events.

		#endregion
	}
}
