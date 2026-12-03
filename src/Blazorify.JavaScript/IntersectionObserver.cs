using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Reports when elements enter or leave the viewport, as the browser's <c>IntersectionObserver</c>.
/// </summary>
public sealed class IntersectionObserver {

	/// <summary>
	/// Creates an observer that calls <paramref name="callback"/> with the elements whose visibility changed, as
	/// <c>new IntersectionObserver()</c>.
	/// </summary>
	public IntersectionObserver(Action<IntersectionObserverEntry[]> callback) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Starts watching <paramref name="target"/>, as <c>observer.observe()</c>.
	/// </summary>
	public void observe(Element target) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Stops watching <paramref name="target"/>, as <c>observer.unobserve()</c>.
	/// </summary>
	public void unobserve(Element target) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
