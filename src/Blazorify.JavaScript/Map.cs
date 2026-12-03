using System;
using System.Collections;
using System.Collections.Generic;

namespace Blazorify.JavaScript;

/// <summary>
/// A map from keys to values, as JavaScript's <c>Map</c>; <c>foreach (var (key, value) in map)</c> is
/// <c>for (const [key, value] of map)</c>.
/// </summary>
public sealed class Map<K, V> : IEnumerable<(K, V)> {

	/// <summary>
	/// An empty map, as <c>new Map()</c>.
	/// </summary>
	public Map() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The value for <paramref name="key"/>, or <c>undefined</c>, which C# sees as <c>null</c>. As <c>map.get()</c>.
	/// </summary>
	public V get(K key) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Sets the value for <paramref name="key"/>, as <c>map.set()</c>.
	/// </summary>
	public Map<K, V> set(K key, V value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="key"/> has a value, as <c>map.has()</c>.
	/// </summary>
	public Boolean has(K key) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes <paramref name="key"/>, as <c>map.delete()</c>.
	/// </summary>
	public Boolean delete(K key) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes every entry, as <c>map.clear()</c>.
	/// </summary>
	public void clear() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	public IEnumerator<(K, V)> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The keys, in insertion order, as <c>map.keys()</c>.
	/// </summary>
	public IEnumerable<K> keys() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
