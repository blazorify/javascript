namespace Blazorify.JavaScript.Abstraction {
	public interface MediaKeySystemConfiguration {
		#region Properties

		string label { get; set; }
		string[] initDataTypes { get; set; }
		string[] audioCapabilities { get; set; }
		string[] videoCapabilities { get; set; }
		string distinctiveIdentifier { get; set; }
		string persistentState { get; set; }
		string[] sessionTypes { get; set; }

		#endregion

		#region Methods

		// MediaKeySystemConfiguration does not have specific methods.

		#endregion

		#region Events

		// MediaKeySystemConfiguration does not have specific events.

		#endregion
	}
}
