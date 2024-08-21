namespace Blazorify.JavaScript.Abstraction {
	public interface EventTarget {
		#region Properties

		// EventTarget does not have specific properties.

		#endregion

		#region Methods

		void addEventListener(string type, EventListener listener, bool useCapture);
		void removeEventListener(string type, EventListener listener, bool useCapture);
		bool dispatchEvent(Event evt);

		#endregion

		#region Events

		// EventTarget does not have specific events.

		#endregion
	}

}
