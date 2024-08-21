using System;
using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface MediaStreamTrack : EventTarget {
		#region Properties

		string id { get; }
		string kind { get; }
		string label { get; }
		bool enabled { get; set; }
		bool muted { get; }
		bool readyState { get; }
		MediaTrackSettings settings { get; }

		#endregion

		#region Methods

		void stop();
		MediaStreamTrack clone();
		MediaTrackConstraints getConstraints();
		MediaTrackSettings getSettings();
		MediaTrackCapabilities getCapabilities();
		Task applyConstraints(MediaTrackConstraints constraints);

		#endregion

		#region Events

		event EventHandler onended;
		event EventHandler onmute;
		event EventHandler onunmute;
		event EventHandler onoverconstrained;

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
