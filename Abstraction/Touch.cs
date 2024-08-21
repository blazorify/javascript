namespace Blazorify.JavaScript.Abstraction {
	public interface Touch {
		#region Properties

		int identifier { get; }
		EventTarget target { get; }
		int screenX { get; }
		int screenY { get; }
		int clientX { get; }
		int clientY { get; }
		int pageX { get; }
		int pageY { get; }
		int radiusX { get; }
		int radiusY { get; }
		float rotationAngle { get; }
		float force { get; }

		#endregion

		#region Methods

		// Touch does not have specific methods.

		#endregion

		#region Events

		// Touch does not have specific events.

		#endregion
	}
}
