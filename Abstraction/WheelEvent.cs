namespace Blazorify.JavaScript.Abstraction {
	public interface WheelEvent : MouseEvent {
		#region Properties

		double deltaX { get; }
		double deltaY { get; }
		double deltaZ { get; }
		int deltaMode { get; }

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

		// WheelEvent does not have specific methods.

		// Skipped methods inherited from MouseEvent:
		// - getModifierState

		#endregion

		#region Events

		// WheelEvent does not have specific events.

		#endregion
	}
}
