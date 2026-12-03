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

	/// <summary>
	/// The text repeated <paramref name="count"/> times, as <c>string.repeat()</c>.
	/// </summary>
	public static String repeat(this String text, Int32 count) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text in lower case, as <c>string.toLowerCase()</c>.
	/// </summary>
	public static String toLowerCase(this String text) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text with what <paramref name="pattern"/> matches replaced, as <c>string.replace()</c>.
	/// </summary>
	public static String replace(this String text, RegExp pattern, String replacement) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	extension(String text) {

		/// <summary>
		/// The number of UTF-16 code units, as <c>string.length</c>.
		/// </summary>
		public Int32 length {
			get {
				throw new NotSupportedException(Globals.BrowserOnly);
			}
		}
	}
}
