namespace Blazorify.JavaScript.Abstraction {
	public interface Event {
		#region Properties

		string type { get; }
		EventTarget target { get; }
		EventTarget currentTarget { get; }
		EventPhase eventPhase { get; }
		bool bubbles { get; }
		bool cancelable { get; }
		bool composed { get; }
		bool defaultPrevented { get; }
		bool isTrusted { get; }
		double timeStamp { get; }
		//EventInit initEvent { get; }

		#endregion

		#region Methods

		void stopPropagation();
		void stopImmediatePropagation();
		void preventDefault();
		void initEvent(string type, bool bubbles, bool cancelable);

		#endregion

		#region Events

		// Event does not have specific events.

		#endregion
	}
}
