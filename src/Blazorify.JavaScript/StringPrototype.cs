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

	/// <summary>
	/// The text split at each <paramref name="separator"/>, as <c>string.split()</c>.
	/// </summary>
	public static Array<String> split(this String text, String separator) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text from <paramref name="start"/>, as <c>string.slice()</c>.
	/// </summary>
	public static String slice(this String text, Double start) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text from <paramref name="start"/> up to <paramref name="end"/>, as <c>string.slice()</c>.
	/// </summary>
	public static String slice(this String text, Double start, Double end) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Where <paramref name="searchString"/> first occurs, or -1, as <c>string.indexOf()</c>.
	/// </summary>
	public static Int32 indexOf(this String text, String searchString) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Where <paramref name="regexp"/> first matches, or -1, as <c>string.search()</c>.
	/// </summary>
	public static Int32 search(this String text, RegExp regexp) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="searchString"/> occurs, as <c>string.includes()</c>.
	/// </summary>
	public static Boolean includes(this String text, String searchString) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether the string ends with <paramref name="searchString"/>, as <c>string.endsWith()</c>.
	/// </summary>
	public static Boolean endsWith(this String text, String searchString) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text without white space at its start, as <c>string.trimStart()</c>.
	/// </summary>
	public static String trimStart(this String text) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text without white space at either end, as <c>string.trim()</c>.
	/// </summary>
	public static String trim(this String text) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The code unit at <paramref name="pos"/> as a string, or an empty one past the end, as <c>string.charAt()</c>.
	/// </summary>
	public static String charAt(this String text, Double pos) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text with the first <paramref name="pattern"/> replaced, as <c>string.replace()</c>.
	/// </summary>
	public static String replace(this String text, String pattern, String replacement) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text with the first <paramref name="pattern"/> replaced by what <paramref name="replacer"/> returns, as <c>string.replace()</c>.
	/// </summary>
	public static String replace(this String text, String pattern, Func<String> replacer) {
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
