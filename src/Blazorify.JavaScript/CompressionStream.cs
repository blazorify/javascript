using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Compresses a stream, as the browser's <c>CompressionStream</c>.
/// </summary>
public sealed class CompressionStream {

	/// <summary>
	/// A compressor in <paramref name="format"/>, such as <c>gzip</c>, as <c>new CompressionStream()</c>.
	/// </summary>
	public CompressionStream(String format) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
