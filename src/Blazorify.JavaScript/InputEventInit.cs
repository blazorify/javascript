using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How a new <see cref="InputEvent"/> is sent, as the browser's <c>InputEventInit</c> dictionary; an object initializer of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class InputEventInit {

	/// <summary>
	/// Whether the event goes up through the element's ancestors, as <c>bubbles</c>.
	/// </summary>
	public Boolean bubbles { get; set; }
}
