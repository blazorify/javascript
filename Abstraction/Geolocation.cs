using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface Geolocation {
		#region Methods

		void getCurrentPosition(Action<GeolocationPosition> successCallback, Action<GeolocationPositionError>? errorCallback = null, GeolocationPositionOptions? options = null);
		void watchPosition(Action<GeolocationPosition> successCallback, Action<GeolocationPositionError>? errorCallback = null, GeolocationPositionOptions? options = null);
		void clearWatch(int watchId);

		#endregion

		#region Events

		// Geolocation does not have specific events.

		#endregion
	}
}
