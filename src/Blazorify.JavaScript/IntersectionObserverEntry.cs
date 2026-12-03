using System;

namespace Blazorify.JavaScript;

/// <summary>
/// One element's change of visibility, as the browser's <c>IntersectionObserverEntry</c>.
/// </summary>
public sealed class IntersectionObserverEntry {

	internal IntersectionObserverEntry() {
	}

	/// <summary>
	/// Whether the element is now in view, as <c>entry.isIntersecting</c>.
	/// </summary>
	public Boolean isIntersecting {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The element watched, as <c>entry.target</c>.
	/// </summary>
	public Element target {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
