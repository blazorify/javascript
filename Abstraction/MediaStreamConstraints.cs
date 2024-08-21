namespace Blazorify.JavaScript.Abstraction {
	public interface MediaStreamConstraints {
		#region Properties

		bool? video { get; set; }
		bool? audio { get; set; }
		MediaTrackConstraints videoConstraints { get; set; }
		MediaTrackConstraints audioConstraints { get; set; }

		#endregion

		#region Methods

		// MediaStreamConstraints does not have specific methods.

		#endregion

		#region Events

		// MediaStreamConstraints does not have specific events.

		#endregion
	}
}
