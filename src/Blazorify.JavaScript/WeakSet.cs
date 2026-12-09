using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A set whose values are held weakly, so a value leaves the set when its object does, as JavaScript's <c>WeakSet</c>.
/// </summary>
public sealed class WeakSet<T> where T : class {

	/// <summary>
	/// An empty set, as <c>new WeakSet()</c>.
	/// </summary>
	public WeakSet() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Adds <paramref name="value"/>, as <c>weakSet.add()</c>.
	/// </summary>
	public WeakSet<T> add(T value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="value"/> is in the set, as <c>weakSet.has()</c>.
	/// </summary>
	public Boolean has(T value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes <paramref name="value"/>, as <c>weakSet.delete()</c>.
	/// </summary>
	public Boolean delete(T value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
