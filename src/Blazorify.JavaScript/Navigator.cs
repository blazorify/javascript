using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The browser itself, as the browser's <c>Navigator</c>, reached as <see cref="Globals.navigator"/>.
/// </summary>
public sealed class Navigator {

	internal Navigator() {
	}

	/// <summary>
	/// Queues <paramref name="data"/> to be posted to <paramref name="url"/>, even as the page closes, as <c>navigator.sendBeacon()</c>.
	/// </summary>
	public Boolean sendBeacon(String url, System.Object? data) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
