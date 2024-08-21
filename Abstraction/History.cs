namespace Blazorify.JavaScript.Abstraction {
	public interface History {
		#region Properties

		string? state { get; }
		int length { get; }

		#endregion

		#region Methods

		void back();
		void forward();
		void go(int distance);
		void pushState(object state, string? title = null, string? url = null);
		void replaceState(object state, string? title = null, string? url = null);

		#endregion

		#region Events

		// History does not have specific events.

		#endregion
	}
}
