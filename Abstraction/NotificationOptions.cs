namespace Blazorify.JavaScript.Abstraction {
	public interface NotificationOptions {
		#region Properties

		string? body { get; set; }
		string? dir { get; set; }
		string? lang { get; set; }
		string? icon { get; set; }
		string? image { get; set; }
		string? badge { get; set; }
		NotificationTag? tag { get; set; }
		string? renotify { get; set; }
		string? silent { get; set; }
		string? vibrate { get; set; }
		string? sound { get; set; }
		string? timestamp { get; set; }

		#endregion

		#region Methods

		// NotificationOptions does not have specific methods.

		#endregion

		#region Events

		// NotificationOptions does not have specific events.

		#endregion
	}
}
