using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The browser's <c>Window</c>: the global object of a page, reached as <see cref="Globals.window"/>.
/// </summary>
public sealed class Window {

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
}
