using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An animation's timing as played, as the browser's <c>ComputedEffectTiming</c> dictionary.
/// </summary>
[Dictionary]
public sealed class ComputedEffectTiming : EffectTiming {

	/// <summary>
	/// When it ends, delays included, in milliseconds, as <c>endTime</c>.
	/// </summary>
	public Double endTime { get; set; }
}
