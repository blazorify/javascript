using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Watches the document tree for changes, as the browser's <c>MutationObserver</c>.
/// </summary>
public sealed class MutationObserver {

	/// <summary>
	/// Creates an observer that calls <paramref name="callback"/> with each batch of changes, as
	/// <c>new MutationObserver()</c>.
	/// </summary>
	/// <param name="callback">
	/// Called with the changes since the last call.
	/// </param>
	public MutationObserver(Action<MutationRecord[]> callback) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Starts reporting the changes <paramref name="options"/> asks for under <paramref name="target"/>, as
	/// <c>observer.observe()</c>.
	/// </summary>
	public void observe(Node target, MutationObserverInit options) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Stops reporting changes, as <c>observer.disconnect()</c>.
	/// </summary>
	public void disconnect() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
