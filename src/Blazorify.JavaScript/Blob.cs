using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Immutable raw data, as the browser's <c>Blob</c>.
/// </summary>
public sealed class Blob {

	/// <summary>
	/// Data made of <paramref name="blobParts"/>, as <c>new Blob()</c>.
	/// </summary>
	public Blob(Array<System.Object> blobParts) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Data made of <paramref name="blobParts"/> and of the type <paramref name="options"/> gives, as <c>new Blob()</c>.
	/// </summary>
	public Blob(Array<System.Object> blobParts, BlobPropertyBag options) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The data as a stream, as <c>blob.stream()</c>.
	/// </summary>
	public ReadableStream stream() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
