using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How an event listener is called, as the browser's <c>AddEventListenerOptions</c> dictionary; an object initializer
/// of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class AddEventListenerOptions : EventListenerOptions {

	/// <summary>
	/// Remove the listener after its first call, as <c>once</c>.
	/// </summary>
	public Boolean once { get; set; }

	/// <summary>
	/// Whether the listener promises never to call <c>preventDefault</c>, so scrolling need not wait for it, as <c>passive</c>.
	/// </summary>
	public Boolean passive { get; set; }

	/// <summary>
	/// Removes the listener when the signal aborts, as <c>signal</c>.
	/// </summary>
	public AbortSignal? signal { get; set; }
}
