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
}
