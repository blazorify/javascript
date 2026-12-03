using System;
using System.Collections;
using System.Collections.Generic;

namespace Blazorify.JavaScript;

/// <summary>
/// A set of distinct values, as JavaScript's <c>Set</c>; <c>foreach</c> over it is <c>for...of</c>.
/// </summary>
public sealed class Set<T> : IEnumerable<T> {

	/// <summary>
	/// An empty set, as <c>new Set()</c>.
	/// </summary>
	public Set() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// A set of the distinct items of <paramref name="values"/>, as <c>new Set()</c>.
	/// </summary>
	public Set(Array<T> values) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Adds <paramref name="value"/>, as <c>set.add()</c>.
	/// </summary>
	public Set<T> add(T value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="value"/> is in the set, as <c>set.has()</c>.
	/// </summary>
	public Boolean has(T value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	public IEnumerator<T> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
