using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A timeline driven by an element's passage across its scroll container, as the browser's <c>ViewTimeline</c>.
/// </summary>
public sealed class ViewTimeline {

	/// <summary>
	/// A timeline for the element <paramref name="options"/> names, as <c>new ViewTimeline()</c>.
	/// </summary>
	public ViewTimeline(ViewTimelineOptions options) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
