using System;
using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface MediaDevices : EventTarget {
		#region Properties

		// MediaDevices does not have specific properties beyond those inherited from EventTarget.

		#endregion

		#region Methods

		Task<MediaStream> getUserMedia(MediaStreamConstraints constraints);
		Task<MediaDeviceInfo[]> enumerateDevices();
		Task<MediaStream> getDisplayMedia(DisplayMediaStreamConstraints constraints);

		#endregion

		#region Events

		event EventHandler ondevicechange;

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
