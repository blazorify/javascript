using System;

namespace Blazorify.JavaScript;

/// <summary>
/// What a <see cref="MutationObserver"/> reports, as the browser's <c>MutationObserverInit</c> dictionary; an object
/// initializer of it is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class MutationObserverInit {

	/// <summary>
	/// Report children added or removed, as <c>childList</c>.
	/// </summary>
	public Boolean childList { get; set; }

	/// <summary>
	/// Report changes anywhere under the target, not only on it, as <c>subtree</c>.
	/// </summary>
	public Boolean subtree { get; set; }

	/// <summary>
	/// Report attribute changes, as <c>attributes</c>.
	/// </summary>
	public Boolean attributes { get; set; }

	/// <summary>
	/// Report changes to text, as <c>characterData</c>.
	/// </summary>
	public Boolean characterData { get; set; }
}
