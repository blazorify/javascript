using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An animation's keyframes and the element they change, as the browser's <c>KeyframeEffect</c>.
/// </summary>
public sealed class KeyframeEffect : AnimationEffect {

	internal KeyframeEffect() {
	}

	/// <summary>
	/// The element animated, as <c>effect.target</c>.
	/// </summary>
	public Element? target {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The keyframes, as <c>effect.getKeyframes()</c>.
	/// </summary>
	public Array<dynamic> getKeyframes() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
