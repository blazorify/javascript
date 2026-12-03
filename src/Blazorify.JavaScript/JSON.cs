using System;

namespace Blazorify.JavaScript;

/// <summary>
/// JavaScript's <c>JSON</c>.
/// </summary>
public static class JSON {

	/// <summary>
	/// Parses JSON text; the result is untyped, as it is in JavaScript. As <c>JSON.parse()</c>.
	/// </summary>
	public static dynamic parse(String text) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
