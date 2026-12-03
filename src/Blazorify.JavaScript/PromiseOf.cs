using System;
using System.Runtime.CompilerServices;

namespace Blazorify.JavaScript;

/// <summary>
/// A value that arrives later, as JavaScript's <c>Promise</c>; <c>await</c> on it gives the value.
/// </summary>
public sealed class Promise<T> {

	internal Promise() {
	}

	/// <summary>
	/// Lets C# <c>await</c> a promise; translated, the <c>await</c> is JavaScript's own.
	/// </summary>
	public TaskAwaiter<T> GetAwaiter() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
