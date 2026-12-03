using System;

namespace Blazorify.JavaScript;

/// <summary>
/// JavaScript's <c>Date</c>.
/// </summary>
public static class Date {

	/// <summary>
	/// Milliseconds since 1970, as <c>Date.now()</c>.
	/// </summary>
	public static Double now() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
