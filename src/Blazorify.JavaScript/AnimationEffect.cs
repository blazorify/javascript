using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The timing of an animation, as the browser's <c>AnimationEffect</c>.
/// </summary>
public class AnimationEffect {

	internal AnimationEffect() {
	}

	/// <summary>
	/// The timing it was given, as <c>effect.getTiming()</c>.
	/// </summary>
	public EffectTiming getTiming() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The timing as played, as <c>effect.getComputedTiming()</c>.
	/// </summary>
	public ComputedEffectTiming getComputedTiming() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
