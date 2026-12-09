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

	/// <summary>
	/// A regular expression from <paramref name="pattern"/>, as <c>new RegExp()</c>.
	/// </summary>
	public RegExp(String pattern) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether it matches <paramref name="string"/>, as <c>regexp.test()</c>.
	/// </summary>
	public Boolean test(String @string) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The match and its groups, an unmatched group <c>undefined</c>, or <c>null</c>, as <c>regexp.exec()</c>.
	/// </summary>
	public Array<String?>? exec(String @string) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
