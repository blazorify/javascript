using System;
using System.Runtime.CompilerServices;

namespace Blazorify.JavaScript;

/// <summary>
/// A value that arrives later, as JavaScript's <c>Promise</c>; <c>await</c> on it is JavaScript's <c>await</c>.
/// </summary>
public sealed class Promise {

	internal Promise() {
	}

	/// <summary>
	/// A promise that <paramref name="executor"/> settles by calling the function it is given, as <c>new Promise()</c>.
	/// </summary>
	public Promise(Action<Action> executor) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Lets C# <c>await</c> a promise; translated, the <c>await</c> is JavaScript's own.
	/// </summary>
	public TaskAwaiter GetAwaiter() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// A promise that settles when every one of <paramref name="values"/> has, and fails when one fails, as <c>Promise.all()</c>.
	/// </summary>
	public static Promise all(Array<Promise> values) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
