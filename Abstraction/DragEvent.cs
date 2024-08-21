namespace Blazorify.JavaScript.Abstraction {
	public interface DragEvent : MouseEvent {
		#region Properties

		DataTransfer dataTransfer { get; }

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

		// DragEvent does not have specific methods.

		// Skipped methods inherited from MouseEvent:
		// - getModifierState

		#endregion

		#region Events

		// DragEvent does not have specific events.

		#endregion
	}
}
