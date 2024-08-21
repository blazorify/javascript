namespace Blazorify.JavaScript.Abstraction {
	#region Supporting Types

	public class ConstrainBoolean {
		public bool? Exact { get; set; }
		public bool? Ideal { get; set; }
	}

	public class ConstrainDouble {
		public double? Exact { get; set; }
		public double? Ideal { get; set; }
		public double? Min { get; set; }
		public double? Max { get; set; }
	}

	public class ConstrainLong {
		public long? Exact { get; set; }
		public long? Ideal { get; set; }
		public long? Min { get; set; }
		public long? Max { get; set; }
	}

	public class ConstrainString {
		public string? Exact { get; set; }
		public string? Ideal { get; set; }
	}

	#endregion

	public interface MediaTrackConstraints : MediaTrackConstraintSet {
		#region Properties

		ConstrainDOMString DeviceId { get; set; }
		ConstrainDOMString GroupId { get; set; }

		#endregion
	}

	public interface MediaTrackConstraintSet {
		#region Video Properties

		ConstrainDouble Width { get; set; }
		ConstrainDouble Height { get; set; }
		ConstrainDouble AspectRatio { get; set; }
		ConstrainDouble FrameRate { get; set; }
		ConstrainString FacingMode { get; set; }
		ConstrainString ResizeMode { get; set; }

		#endregion

		#region Audio Properties

		ConstrainDouble SampleRate { get; set; }
		ConstrainLong SampleSize { get; set; }
		ConstrainBoolean EchoCancellation { get; set; }
		ConstrainBoolean AutoGainControl { get; set; }
		ConstrainBoolean NoiseSuppression { get; set; }
		ConstrainDouble Latency { get; set; }
		ConstrainLong ChannelCount { get; set; }

		#endregion

		#region Shared Properties

		ConstrainString MediaSource { get; set; }

		#endregion
	}

	#region Additional Supporting Types

	public class ConstrainDOMString {
		public string? Exact { get; set; }
		public string? Ideal { get; set; }
		public string[]? ExactArray { get; set; }
		public string[]? IdealArray { get; set; }
	}

	#endregion
}
