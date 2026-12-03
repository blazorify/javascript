using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How <see cref="Element.animate"/> plays, as the browser's <c>KeyframeAnimationOptions</c> dictionary; an object
/// initializer of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class KeyframeAnimationOptions : EffectTiming {

	/// <summary>
	/// What drives it instead of the clock, such as a scroll, as <c>timeline</c>.
	/// </summary>
	public ViewTimeline? timeline { get; set; }

	/// <summary>
	/// Where on the timeline it starts, such as <c>cover 20%</c>, as <c>rangeStart</c>.
	/// </summary>
	public String? rangeStart { get; set; }

	/// <summary>
	/// Where on the timeline it ends, as <c>rangeEnd</c>.
	/// </summary>
	public String? rangeEnd { get; set; }
}
