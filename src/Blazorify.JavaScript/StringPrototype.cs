using System;

namespace Blazorify.JavaScript;

/// <summary>
/// JavaScript's string methods, on <see cref="String"/>.
/// </summary>
public static class StringPrototype {

	/// <summary>
	/// Pads the start to <paramref name="targetLength"/>, as <c>string.padStart()</c>.
	/// </summary>
	public static String padStart(this String text, Int32 targetLength, String padString) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether the string starts with <paramref name="searchString"/>, as <c>string.startsWith()</c>.
	/// </summary>
	public static Boolean startsWith(this String text, String searchString) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
