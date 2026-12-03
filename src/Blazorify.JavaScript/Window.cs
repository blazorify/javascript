using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The browser's <c>Window</c>: the global object of a page, reached as <see cref="Globals.window"/>.
/// </summary>
public sealed class Window : EventTarget {

	private Window() {
	}

	/// <summary>
	/// The page's address, as <c>window.location</c>.
	/// </summary>
	public Location location {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The width of the viewport in CSS pixels, as <c>window.innerWidth</c>.
	/// </summary>
	public Int32 innerWidth {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Shows the browser's alert with a message and waits for it to be dismissed, as <c>window.alert()</c>.
	/// </summary>
	/// <param name="message">
	/// The text the alert shows.
	/// </param>
	public void alert(String message) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The state of a media query, kept up to date, as <c>window.matchMedia()</c>.
	/// </summary>
	/// <param name="query">
	/// The media query, such as <c>(prefers-reduced-motion: reduce)</c>.
	/// </param>
	public MediaQueryList matchMedia(String query) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Scrolls the page to a position, as <c>window.scrollTo()</c>.
	/// </summary>
	public void scrollTo(Double x, Double y) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The height of the viewport in CSS pixels, as <c>window.innerHeight</c>.
	/// </summary>
	public Int32 innerHeight {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
