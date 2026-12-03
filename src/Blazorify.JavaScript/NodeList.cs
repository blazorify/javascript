using System;
using System.Collections;
using System.Collections.Generic;

namespace Blazorify.JavaScript;

/// <summary>
/// A list of nodes, as the browser's <c>NodeList</c>, typed by what it holds as TypeScript's <c>NodeListOf</c> is; <c>foreach</c> over it is JavaScript's <c>for...of</c>.
/// </summary>
public sealed class NodeList<T> : IEnumerable<T> where T : Node {

	internal NodeList() {
	}

	public IEnumerator<T> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
