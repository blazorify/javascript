namespace Blazorify.JavaScript.Abstraction {
	public interface DOMTokenList {
		#region Properties

		int length { get; }
		string value { get; set; }

		string this[int index] { get; }

		#endregion

		#region Methods

		void add(params string[] tokens);
		void remove(params string[] tokens);
		bool contains(string token);
		void toggle(string token, bool force);
		bool toggle(string token);
		bool replace(string oldToken, string newToken);
		bool supports(string token);

		#endregion

		#region Events

		// DOMTokenList does not have specific events.

		#endregion
	}
}
