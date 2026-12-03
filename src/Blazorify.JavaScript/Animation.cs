using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An animation the browser plays, as the browser's <c>Animation</c>; <see cref="Element.animate"/> makes one.
/// </summary>
public sealed class Animation {

	internal Animation() {
	}

	/// <summary>
	/// Starts or resumes the animation, as <c>animation.play()</c>.
	/// </summary>
	public void play() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Holds the animation where it is, as <c>animation.pause()</c>.
	/// </summary>
	public void pause() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Stops the animation and drops its effect, as <c>animation.cancel()</c>.
	/// </summary>
	public void cancel() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Settles when the animation ends, and fails when it is cancelled, as <c>animation.finished</c>.
	/// </summary>
	public Promise finished {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Where the animation is, in milliseconds, or <c>null</c> when it is idle, as <c>animation.currentTime</c>.
	/// </summary>
	public Double? currentTime {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The speed and direction it plays at, as <c>animation.playbackRate</c>.
	/// </summary>
	public Double playbackRate {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// <c>idle</c>, <c>running</c>, <c>paused</c> or <c>finished</c>, as <c>animation.playState</c>.
	/// </summary>
	public String playState {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// What the animation changes and over how long, as <c>animation.effect</c>.
	/// </summary>
	public AnimationEffect effect {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
