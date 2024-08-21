using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface Navigator {
		#region Properties

		string userAgent { get; }
		bool onLine { get; }
		string platform { get; }
		string language { get; }
		string[] languages { get; }
		string appName { get; }
		string appVersion { get; }
		string appCodeName { get; }
		string product { get; }
		string productSub { get; }
		string vendor { get; }
		string vendorSub { get; }
		string hardwareConcurrency { get; }
		string deviceMemory { get; }
		string maxTouchPoints { get; }
		string cookieEnabled { get; }
		Geolocation geolocation { get; }
		Permissions permissions { get; }
		MediaDevices mediaDevices { get; }
		StorageManager storage { get; }
		ServiceWorkerContainer serviceWorker { get; }
		Clipboard clipboard { get; }

		// Skipped properties inherited from other interfaces.

		#endregion

		#region Methods

		void javaEnabled();
		void vibrate(int pattern);
		void sendBeacon(string url, Blob? data = null);
		bool registerProtocolHandler(string scheme, string url);
		bool unregisterProtocolHandler(string scheme, string url);
		void requestMediaKeySystemAccess(string keySystem, MediaKeySystemConfiguration[] supportedConfigurations);
		string getBattery();
		string getGamepads();
		string getUserMedia(object constraints, Action<MediaStream> successCallback, Action<MediaStreamError> errorCallback);

		// Skipped methods inherited from other interfaces.

		#endregion

		#region Events

		// Navigator does not have specific events.

		#endregion
	}
}
