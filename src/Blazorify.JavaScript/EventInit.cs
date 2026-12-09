using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How a new <see cref="Event"/> is sent, as the browser's <c>EventInit</c> dictionary; an object initializer of it is
/// written as a JavaScript object literal.
/// </summary>
[Dictionary]
public class EventInit {

	/// <summary>
	/// Whether the event goes up through the target's ancestors, as <c>bubbles</c>.
	/// </summary>
	public Boolean bubbles { get; set; }
}
