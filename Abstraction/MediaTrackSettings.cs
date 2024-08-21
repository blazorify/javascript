namespace Blazorify.JavaScript.Abstraction {
	public interface MediaTrackSettings {
		#region Properties

		double width { get; }
		double height { get; }
		double aspectRatio { get; }
		double frameRate { get; }
		string facingMode { get; }
		double volume { get; }
		double sampleRate { get; }
		double sampleSize { get; }
		bool echoCancellation { get; }
		bool autoGainControl { get; }
		bool noiseSuppression { get; }
		string deviceId { get; }
		string groupId { get; }

		#endregion

		#region Methods

		// MediaTrackSettings does not have specific methods.

		#endregion

		#region Events

		// MediaTrackSettings does not have specific events.

		#endregion
	}
}
