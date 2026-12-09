using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Blazorify.JavaScript;

/// <summary>
/// A JavaScript array, as <c>Array</c>; <c>foreach</c> over it is <c>for...of</c>, and a collection expression such as
/// <c>[first, ..rest]</c> is the array literal <c>[first, ...rest]</c>.
/// </summary>
[CollectionBuilder(typeof(ArrayBuilder), nameof(ArrayBuilder.Create))]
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
	/// The item at a numeric <paramref name="index"/>, as <c>array[index]</c>.
	/// </summary>
	public T this[Double index] {
		get {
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

	/// <summary>
	/// The items <paramref name="predicate"/> accepts, as <c>array.filter()</c>.
	/// </summary>
	public Array<T> filter(Func<T, Boolean> predicate) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Each item passed through <paramref name="callback"/>, as <c>array.map()</c>.
	/// </summary>
	public Array<U> map<U>(Func<T, U> callback) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Each item and its index passed through <paramref name="callback"/>, as <c>array.map()</c>.
	/// </summary>
	public Array<U> map<U>(Func<T, Int32, U> callback) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Calls <paramref name="callback"/> with each item and its index, as <c>array.forEach()</c>.
	/// </summary>
	public void forEach(Action<T, Int32> callback) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="predicate"/> accepts any item, as <c>array.some()</c>.
	/// </summary>
	public Boolean some(Func<T, Boolean> predicate) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Folds the items into one value, starting from <paramref name="initialValue"/>, as <c>array.reduce()</c>.
	/// </summary>
	public U reduce<U>(Func<U, T, U> callback, U initialValue) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Adds items at the end and returns the new length, as <c>array.push()</c>; <c>push([..other])</c> is <c>push(...other)</c>.
	/// </summary>
	public Int32 push(params T[] items) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The items as text, between <paramref name="separator"/>, as <c>array.join()</c>.
	/// </summary>
	public String join(String separator) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes <paramref name="deleteCount"/> items from <paramref name="start"/> and returns them, as <c>array.splice()</c>.
	/// </summary>
	public Array<T> splice(Int32 start, Int32 deleteCount) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Sorts the items in place by <paramref name="compareFn"/> and returns the array, as <c>array.sort()</c>.
	/// </summary>
	public Array<T> sort(Func<T, T, Int32> compareFn) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="searchElement"/> is one of the items, as <c>array.includes()</c>.
	/// </summary>
	public Boolean includes(T searchElement) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// An array of <paramref name="arrayLength"/> empty slots, as <c>new Array()</c>.
	/// </summary>
	public Array(Int32 arrayLength) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Sets every item to <paramref name="value"/> and returns the array, as <c>array.fill()</c>.
	/// </summary>
	public Array<T> fill(T value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The items from <paramref name="start"/>, as <c>array.slice()</c>.
	/// </summary>
	public Array<T> slice(Double start) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The items from <paramref name="start"/> up to <paramref name="end"/>, as <c>array.slice()</c>.
	/// </summary>
	public Array<T> slice(Double start, Double end) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The index of <paramref name="searchElement"/>, or -1, as <c>array.indexOf()</c>.
	/// </summary>
	public Int32 indexOf(T searchElement) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The item at <paramref name="index"/>, counting back from the end when negative, as <c>array.at()</c>.
	/// </summary>
	public T at(Int32 index) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Each item and its index passed through <paramref name="callback"/>, the arrays it returns joined, as <c>array.flatMap()</c>.
	/// </summary>
	public Array<U> flatMap<U>(Func<T, Int32, Array<U>> callback) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	public IEnumerator<T> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
