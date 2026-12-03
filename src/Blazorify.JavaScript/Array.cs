using System;
using System.Collections;
using System.Collections.Generic;

namespace Blazorify.JavaScript;

/// <summary>
/// A JavaScript array, as <c>Array</c>; <c>foreach</c> over it is <c>for...of</c>.
/// </summary>
public sealed class Array<T> : IEnumerable<T> {

	internal Array() {
	}

	/// <summary>
	/// The item at <paramref name="index"/>, as <c>array[index]</c>.
	/// </summary>
	public T this[Int32 index] {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The number of items, as <c>array.length</c>.
	/// </summary>
	public Int32 length {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The index of the first item <paramref name="predicate"/> accepts, or -1, as <c>array.findIndex()</c>.
	/// </summary>
	public Int32 findIndex(Func<T, Boolean> predicate) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The first item <paramref name="predicate"/> accepts, or <c>undefined</c>, as <c>array.find()</c>.
	/// </summary>
	public T find(Func<T, Boolean> predicate) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	public IEnumerator<T> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
