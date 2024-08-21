namespace Blazorify.JavaScript.Abstraction {
	public interface UIEvent : Event {
		#region Properties

		double detail { get; }
		AbstractView view { get; }

		// Skipped properties inherited from Event:
		// - type
		// - target
		// - currentTarget
		// - eventPhase
		// - bubbles
		// - cancelable
		// - composed
		// - defaultPrevented
		// - isTrusted
		// - timeStamp
		// - initEvent

		#endregion

		#region Methods

		void initUIEvent(string type, bool bubbles, bool cancelable, AbstractView view, double detail);

		// Skipped methods inherited from Event:
		// - stopPropagation
		// - stopImmediatePropagation
		// - preventDefault

		#endregion

		#region Events

		// UIEvent does not have specific events.

		#endregion
	}
}
