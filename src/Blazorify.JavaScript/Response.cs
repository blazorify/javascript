using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The answer to a request, as the browser's <c>Response</c>.
/// </summary>
public sealed class Response {

	/// <summary>
	/// A response whose body is <paramref name="body"/>, as <c>new Response()</c>.
	/// </summary>
	public Response(System.Object? body) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The HTTP status code, as <c>response.status</c>.
	/// </summary>
	public Int32 status {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The body parsed as JSON; the result is untyped, as it is in JavaScript. As <c>response.json()</c>.
	/// </summary>
	public Promise<dynamic> json() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The body as a <see cref="Blob"/>, as <c>response.blob()</c>.
	/// </summary>
	public Promise<Blob> blob() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
