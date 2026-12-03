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
}
