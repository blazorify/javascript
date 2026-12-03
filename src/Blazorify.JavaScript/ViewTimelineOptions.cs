using System;

namespace Blazorify.JavaScript;

/// <summary>
/// What a <see cref="ViewTimeline"/> follows, as the browser's <c>ViewTimelineOptions</c> dictionary; an object
/// initializer of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class ViewTimelineOptions {

	/// <summary>
	/// The element whose passage drives the timeline, as <c>subject</c>.
	/// </summary>
	public Element? subject { get; set; }
}
