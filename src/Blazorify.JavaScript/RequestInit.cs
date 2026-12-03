using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How <see cref="Globals.fetch"/> sends a request, as the browser's <c>RequestInit</c> dictionary; an object
/// initializer of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class RequestInit {

	/// <summary>
	/// The HTTP method, such as <c>POST</c>, as <c>method</c>.
	/// </summary>
	public String? method { get; set; }

	/// <summary>
	/// What is sent, such as text or a <see cref="Blob"/>, as <c>body</c>.
	/// </summary>
	public System.Object? body { get; set; }
}
