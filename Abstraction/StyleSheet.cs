namespace Blazorify.JavaScript.Abstraction {
	public interface StyleSheet {
		#region Properties

		string type { get; }
		string href { get; }
		string title { get; }
		MediaList media { get; }
		Node ownerNode { get; }
		StyleSheet parentStyleSheet { get; }
		bool disabled { get; set; }

		#endregion

		#region Methods

		// StyleSheet does not have specific methods.

		#endregion

		#region Events

		// StyleSheet does not have specific events.

		#endregion
	}
}
