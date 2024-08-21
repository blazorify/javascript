using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface GeolocationPosition {
		#region Properties

		GeolocationCoordinates coords { get; }
		DateTime timestamp { get; }

		#endregion

		#region Methods

		// GeolocationPosition does not have specific methods.

		#endregion

		#region Events

		// GeolocationPosition does not have specific events.

		#endregion
	}
}
