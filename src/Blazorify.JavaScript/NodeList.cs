using System;
using System.Collections;
using System.Collections.Generic;

namespace Blazorify.JavaScript;

/// <summary>
/// A list of nodes, as the browser's <c>NodeList</c>; <c>foreach</c> over it is JavaScript's <c>for...of</c>.
/// </summary>
public sealed class NodeList : IEnumerable<Node> {

	internal NodeList() {
	}

	public IEnumerator<Node> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
