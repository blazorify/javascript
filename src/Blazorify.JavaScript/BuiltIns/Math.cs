using System;

namespace Blazorify.JavaScript.BuiltIns;

/// <summary>
/// JavaScript's <c>Math</c>. It shares its name with <see cref="System.Math"/>, so a file that uses it adds <c>using Math = Blazorify.JavaScript.BuiltIns.Math;</c>.
/// </summary>
public static class Math {

	/// <summary>
	/// Rounds to the nearest integer, as <c>Math.round()</c>.
	/// </summary>
	public static Double round(Double x) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Rounds down, as <c>Math.floor()</c>.
	/// </summary>
	public static Double floor(Double x) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The smallest value, as <c>Math.min()</c>.
	/// </summary>
	public static Double min(params Double[] values) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The largest value, as <c>Math.max()</c>.
	/// </summary>
	public static Double max(params Double[] values) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The smallest of whole numbers, which is whole, as <c>Math.min()</c>.
	/// </summary>
	public static Int32 min(params Int32[] values) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The largest of whole numbers, which is whole, as <c>Math.max()</c>.
	/// </summary>
	public static Int32 max(params Int32[] values) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
