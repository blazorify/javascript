namespace Blazorify.JavaScript.Abstraction {
	public interface InputEvent : UIEvent {
		#region Properties

		string data { get; }
		bool isComposing { get; }
		InputType inputType { get; }
		DataTransfer dataTransfer { get; }

		// Skipped properties inherited from UIEvent:
		// - detail
		// - view

		#endregion

		#region Methods

		// InputEvent does not have specific methods.

		// Skipped methods inherited from UIEvent:
		// - initUIEvent

		#endregion

		#region Events

		// InputEvent does not have specific events.

		#endregion
	}
}
