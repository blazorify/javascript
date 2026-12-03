using System;
using System.Collections;
using System.Collections.Generic;

namespace Blazorify.JavaScript;

/// <summary>
/// An element's attributes, as the browser's <c>NamedNodeMap</c>; <c>foreach</c> over it is JavaScript's <c>for...of</c>.
/// </summary>
public sealed class NamedNodeMap : IEnumerable<Attr> {

	internal NamedNodeMap() {
	}

	public IEnumerator<Attr> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
