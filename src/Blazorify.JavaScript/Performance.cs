using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The page's clock, as the browser's <c>Performance</c>; the page's own is <see cref="Globals.performance"/>.
/// </summary>
public sealed class Performance {

	internal Performance() {
	}

	/// <summary>
	/// Milliseconds since the page started, as <c>performance.now()</c>.
	/// </summary>
	public Double now() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
