using System;
using System.ComponentModel;

namespace Blazorify.JavaScript;

/// <summary>
/// Lets a C# collection expression build an <see cref="Array{T}"/>. Translated, the expression is an array literal and
/// this is never called.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ArrayBuilder {

	public static Array<T> Create<T>(ReadOnlySpan<T> items) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
