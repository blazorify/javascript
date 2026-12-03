using System;
using System.Collections;
using System.Collections.Generic;

namespace Blazorify.JavaScript;

/// <summary>
/// A live list of elements, as the browser's <c>HTMLCollection</c>; <c>foreach</c> over it is JavaScript's <c>for...of</c>.
/// </summary>
public sealed class HTMLCollection : IEnumerable<Element> {

	internal HTMLCollection() {
	}

	public IEnumerator<Element> GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	IEnumerator IEnumerable.GetEnumerator() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
