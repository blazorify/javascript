using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How long an animation runs and how, as the browser's <c>EffectTiming</c> dictionary; an object initializer of
/// it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public class EffectTiming {

	/// <summary>
	/// Milliseconds before it starts, as <c>delay</c>.
	/// </summary>
	public Double delay { get; set; }

	/// <summary>
	/// Milliseconds it runs for, as <c>duration</c>.
	/// </summary>
	public Double duration { get; set; }

	/// <summary>
	/// The timing function, such as <c>ease-out</c>, as <c>easing</c>.
	/// </summary>
	public String? easing { get; set; }

	/// <summary>
	/// Whether its frames hold before and after it runs: <c>none</c>, <c>forwards</c>, <c>backwards</c> or <c>both</c>, as <c>fill</c>.
	/// </summary>
	public String? fill { get; set; }
}
