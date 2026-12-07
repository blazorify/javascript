using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The page's global objects, under their JavaScript names. Bring them into scope with
/// <c>using static Blazorify.JavaScript.Globals;</c> and write <c>window.location.href</c> as in JavaScript.
/// </summary>
/// <remarks>
/// Its members exist to be translated; called from .NET they throw <see cref="NotSupportedException"/>.
/// </remarks>
public static class Globals {
	internal const String BrowserOnly = "Runs only in the browser, translated by a [JavaScript] class.";

	/// <summary>
	/// The global object of the page a translated script runs in, as <c>window</c>.
	/// </summary>
	public static Window window {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The page's document, as <c>document</c>.
	/// </summary>
	public static Document document {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The page's clock, as <c>performance</c>.
	/// </summary>
	public static Performance performance {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Calls <paramref name="handler"/> once after <paramref name="timeout"/> milliseconds, as <c>setTimeout()</c>.
	/// </summary>
	public static Int32 setTimeout(Action handler, Int32 timeout) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Cancels a call set with <see cref="setTimeout"/>, as <c>clearTimeout()</c>.
	/// </summary>
	public static void clearTimeout(Int32 id) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Calls <paramref name="callback"/> before the next repaint, with its time, as <c>requestAnimationFrame()</c>.
	/// </summary>
	public static Int32 requestAnimationFrame(Action<Double> callback) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Cancels a call set with <see cref="requestAnimationFrame"/>, as <c>cancelAnimationFrame()</c>.
	/// </summary>
	public static void cancelAnimationFrame(Int32 handle) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The global object, the same as <see cref="window"/> in a page, as <c>globalThis</c>.
	/// </summary>
	public static Window globalThis {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// JavaScript's <c>undefined</c>, as a missing property reads.
	/// </summary>
	public static System.Object? undefined {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The browser's console, as <c>console</c>.
	/// </summary>
	public static BuiltIns.Console console {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// <paramref name="value"/> converted to a number, as <c>Number()</c>.
	/// </summary>
	public static Double Number(System.Object? value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The page's address, as <c>location</c>.
	/// </summary>
	public static Location location {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The viewport's width in CSS pixels, as <c>innerWidth</c>.
	/// </summary>
	public static Int32 innerWidth {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The viewport's height in CSS pixels, as <c>innerHeight</c>.
	/// </summary>
	public static Int32 innerHeight {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// How far the page is scrolled from the left, as <c>scrollX</c>.
	/// </summary>
	public static Double scrollX {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// How far the page is scrolled from the top, as <c>scrollY</c>.
	/// </summary>
	public static Double scrollY {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The tab's session history, as <c>history</c>.
	/// </summary>
	public static History history {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The browser, as <c>navigator</c>.
	/// </summary>
	public static Navigator navigator {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Text kept for the tab until it closes, as <c>sessionStorage</c>.
	/// </summary>
	public static Storage sessionStorage {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Sends a request, as <c>fetch()</c>.
	/// </summary>
	public static Promise<Response> fetch(String input, RequestInit init) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// <paramref name="component"/> escaped for a URL, as <c>encodeURIComponent()</c>.
	/// </summary>
	public static String encodeURIComponent(String component) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Calls <paramref name="handler"/> every <paramref name="timeout"/> milliseconds, as <c>setInterval()</c>.
	/// </summary>
	public static Int32 setInterval(Delegate handler, Int32 timeout) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Stops calls set with <see cref="setInterval"/>, as <c>clearInterval()</c>.
	/// </summary>
	public static void clearInterval(Int32? id) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Text kept for the site across visits, as <c>localStorage</c>.
	/// </summary>
	public static Storage localStorage {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The running module's meta-property, written <c>import.meta</c> as in JavaScript; only a module has one.
	/// </summary>
	public static Import import {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The number larger than every other, as <c>Infinity</c>.
	/// </summary>
	public static Double Infinity {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Requests <paramref name="input"/>, as <c>fetch()</c>.
	/// </summary>
	public static Promise<Response> fetch(URL input) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
