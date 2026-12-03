using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How a listener is matched when it is removed, as the browser's <c>EventListenerOptions</c> dictionary; an object
/// initializer of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public class EventListenerOptions {

	/// <summary>
	/// Whether the listener runs on the way down, before the target's own listeners, as <c>capture</c>.
	/// </summary>
	public Boolean capture { get; set; }
}
