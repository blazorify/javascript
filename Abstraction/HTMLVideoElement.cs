namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLVideoElement : HTMLMediaElement {
		#region Properties

		string poster { get; set; }
		double videoWidth { get; }
		double videoHeight { get; }

		// Skipped properties inherited from HTMLMediaElement:
		// - autoplay
		// - controls
		// - loop
		// - volume
		// - muted
		// - currentTime
		// - duration
		// - src
		// - paused
		// - buffered
		// - seekable
		// - ended
		// - preload
		// - networkState
		// - readyState

		#endregion

		#region Methods

		// Skipped methods inherited from HTMLMediaElement:
		// - play
		// - pause
		// - load
		// - canPlayType

		#endregion

		#region Events

		// HTMLVideoElement does not have specific events beyond those inherited from HTMLMediaElement.

		// Skipped events inherited from HTMLMediaElement:
		// - onabort
		// - oncanplay
		// - oncanplaythrough
		// - oncuechange
		// - ondurationchange
		// - onemptied
		// - onended
		// - onerror
		// - onloadeddata
		// - onloadedmetadata
		// - onloadstart
		// - onpause
		// - onplay
		// - onplaying
		// - onprogress
		// - onratechange
		// - onreset
		// - onseeked
		// - onseeking
		// - onstalled
		// - onsuspend
		// - ontimeupdate
		// - onvolumechange
		// - onwaiting

		#endregion
	}
}
