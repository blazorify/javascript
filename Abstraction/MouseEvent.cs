namespace Blazorify.JavaScript.Abstraction {
	public interface MouseEvent : UIEvent {
		#region Properties

		int screenX { get; }
		int screenY { get; }
		int clientX { get; }
		int clientY { get; }
		int offsetX { get; }
		int offsetY { get; }
		int pageX { get; }
		int pageY { get; }
		int movementX { get; }
		int movementY { get; }
		bool ctrlKey { get; }
		bool shiftKey { get; }
		bool altKey { get; }
		bool metaKey { get; }
		short button { get; }
		short buttons { get; }
		EventTarget relatedTarget { get; }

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

		// MouseEvent does not have specific events.

		#endregion
	}
}
