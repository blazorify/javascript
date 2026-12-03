using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A set of class names, as the browser's <c>DOMTokenList</c>.
/// </summary>
public sealed class DOMTokenList {

	internal DOMTokenList() {
	}

	/// <summary>
	/// Adds the tokens, as <c>list.add()</c>.
	/// </summary>
	public void add(params String[] tokens) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes the tokens, as <c>list.remove()</c>.
	/// </summary>
	public void remove(params String[] tokens) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Whether <paramref name="token"/> is in the list, as <c>tokenList.contains()</c>.
	/// </summary>
	public Boolean contains(String token) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
