namespace Blazorify.JavaScript.Abstraction {
	public interface KeyboardEvent : UIEvent {
		#region Properties

		string key { get; }
		string code { get; }
		bool ctrlKey { get; }
		bool shiftKey { get; }
		bool altKey { get; }
		bool metaKey { get; }
		bool repeat { get; }
		bool isComposing { get; }
		int keyCode { get; }
		int charCode { get; }
		int which { get; }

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

		// KeyboardEvent does not have specific events.

		#endregion
	}
}
