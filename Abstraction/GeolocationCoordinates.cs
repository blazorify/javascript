namespace Blazorify.JavaScript.Abstraction {
	public interface GeolocationCoordinates {
		#region Properties

		double latitude { get; }
		double longitude { get; }
		double altitude { get; }
		double accuracy { get; }
		double altitudeAccuracy { get; }
		double heading { get; }
		double speed { get; }

		#endregion

		#region Methods

		// GeolocationCoordinates does not have specific methods.

		#endregion

		#region Events

		// GeolocationCoordinates does not have specific events.

		#endregion
	}
}
