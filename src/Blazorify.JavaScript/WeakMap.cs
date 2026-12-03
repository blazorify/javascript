using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A map whose keys are held weakly, so an entry goes when its key object does, as JavaScript's <c>WeakMap</c>.
/// </summary>
public sealed class WeakMap<K, V> where K : class {

	/// <summary>
	/// An empty map, as <c>new WeakMap()</c>.
	/// </summary>
	public WeakMap() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The value for <paramref name="key"/>, or <c>undefined</c>, which C# sees as <c>null</c>. As <c>weakMap.get()</c>.
	/// </summary>
	public V get(K key) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Sets the value for <paramref name="key"/>, as <c>weakMap.set()</c>.
	/// </summary>
	public WeakMap<K, V> set(K key, V value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="key"/> has a value, as <c>weakMap.has()</c>.
	/// </summary>
	public Boolean has(K key) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes <paramref name="key"/>, as <c>weakMap.delete()</c>.
	/// </summary>
	public Boolean delete(K key) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
