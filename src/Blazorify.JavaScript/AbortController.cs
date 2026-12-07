using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Cancels what was given its signal, such as event listeners, as the browser's <c>AbortController</c>.
/// </summary>
public sealed class AbortController {

	/// <summary>
	/// A controller not yet aborted, as <c>new AbortController()</c>.
	/// </summary>
	public AbortController() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The signal to hand to what it cancels, as <c>controller.signal</c>.
	/// </summary>
	public AbortSignal signal {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Cancels everything given its signal, as <c>controller.abort()</c>.
	/// </summary>
	public void abort() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
