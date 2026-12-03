using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A stream of data, as the browser's <c>ReadableStream</c>.
/// </summary>
public sealed class ReadableStream {

	internal ReadableStream() {
	}

	/// <summary>
	/// The stream passed through <paramref name="transform"/>, as <c>stream.pipeThrough()</c>.
	/// </summary>
	public ReadableStream pipeThrough(CompressionStream transform) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
