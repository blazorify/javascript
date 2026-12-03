using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A regular expression, as JavaScript's <c>RegExp</c>.
/// </summary>
public sealed class RegExp {

	/// <summary>
	/// A regular expression from <paramref name="pattern"/> and <paramref name="flags"/>, such as <c>g</c>, as <c>new RegExp()</c>.
	/// </summary>
	public RegExp(String pattern, String flags) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
