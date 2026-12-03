using System;

namespace Blazorify.JavaScript;

/// <summary>
/// How an event listener is called, as the browser's <c>AddEventListenerOptions</c> dictionary; an object initializer
/// of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class AddEventListenerOptions {

	/// <summary>
	/// Remove the listener after its first call, as <c>once</c>.
	/// </summary>
	public Boolean once { get; set; }
}
