namespace Blazorify.JavaScript.Abstraction {
	public interface MediaTrackCapabilities {
		#region Properties

		double[] width { get; }
		double[] height { get; }
		double[] aspectRatio { get; }
		double[] frameRate { get; }
		string[] facingMode { get; }
		string[] resizeMode { get; }
		double[] sampleRate { get; }
		long[] sampleSize { get; }
		bool[] echoCancellation { get; }
		bool[] autoGainControl { get; }
		bool[] noiseSuppression { get; }
		double[] latency { get; }
		long[] channelCount { get; }
		string[] deviceId { get; }
		string[] groupId { get; }

		#endregion

		#region Methods

		// MediaTrackCapabilities does not have specific methods.

		#endregion

		#region Events

		// MediaTrackCapabilities does not have specific events.

		#endregion
	}
}
