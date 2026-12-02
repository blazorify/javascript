using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The browser's <c>window</c>: the global object of the page a translated script runs in.
/// </summary>
/// <remarks>
/// Its members exist to be translated; called from .NET they throw <see cref="NotSupportedException"/>.
/// </remarks>
public static class Window {
	internal const String BrowserOnly = "Runs only in the browser, translated by a [JavaScript] class.";

	/// <summary>
	/// The page's address, as <c>window.location</c>.
	/// </summary>
	public static Location Location {
		get {
			throw new NotSupportedException(Window.BrowserOnly);
		}
	}

	/// <summary>
	/// The width of the viewport in CSS pixels, as <c>window.innerWidth</c>.
	/// </summary>
	public static Int32 InnerWidth {
		get {
			throw new NotSupportedException(Window.BrowserOnly);
		}
	}

	/// <summary>
	/// Shows the browser's alert with a message and waits for it to be dismissed, as <c>window.alert()</c>.
	/// </summary>
	/// <param name="message">
	/// The text the alert shows.
	/// </param>
	public static void Alert(String message) {
		throw new NotSupportedException(Window.BrowserOnly);
	}
}
