using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface MediaStream : EventTarget {
		#region Properties

		string id { get; }
		MediaStreamTrack[] tracks { get; }

		#endregion

		#region Methods

		MediaStreamTrack[] getTracks();
		MediaStreamTrack getTrackById(string trackId);
		MediaStreamTrack[] getAudioTracks();
		MediaStreamTrack[] getVideoTracks();
		void addTrack(MediaStreamTrack track);
		void removeTrack(MediaStreamTrack track);
		MediaStream clone();

		#endregion

		#region Events

		event EventHandler onaddtrack;
		event EventHandler onremovetrack;

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
