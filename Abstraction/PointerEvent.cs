namespace Blazorify.JavaScript.Abstraction {
	public interface PointerEvent : MouseEvent {
		#region Properties

		int pointerId { get; }
		int width { get; }
		int height { get; }
		float pressure { get; }
		float tangentialPressure { get; }
		int tiltX { get; }
		int tiltY { get; }
		int twist { get; }
		string pointerType { get; }
		bool isPrimary { get; }

		// Skipped properties inherited from MouseEvent:
		// - screenX
		// - screenY
		// - clientX
		// - clientY
		// - offsetX
		// - offsetY
		// - pageX
		// - pageY
		// - movementX
		// - movementY
		// - ctrlKey
		// - shiftKey
		// - altKey
		// - metaKey
		// - button
		// - buttons
		// - relatedTarget

		#endregion

		#region Methods

		// PointerEvent does not have specific methods.

		// Skipped methods inherited from MouseEvent:
		// - getModifierState

		#endregion

		#region Events

		// PointerEvent does not have specific events.

		#endregion
	}
}
