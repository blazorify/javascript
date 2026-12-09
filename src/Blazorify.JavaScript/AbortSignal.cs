using System;

namespace Blazorify.JavaScript;

/// <summary>
/// What an <see cref="AbortController"/> signals with, as the browser's <c>AbortSignal</c>.
/// </summary>
public sealed class AbortSignal : EventTarget {

	internal AbortSignal() {
	}

	/// <summary>
	/// Whether it has been aborted, as <c>signal.aborted</c>.
	/// </summary>
	public Boolean aborted {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
