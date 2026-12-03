using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The state of a media query, as the browser's <c>MediaQueryList</c>.
/// </summary>
public sealed class MediaQueryList : EventTarget {

	internal MediaQueryList() {
	}

	/// <summary>
	/// Whether the document currently matches the query, as <c>mediaQueryList.matches</c>.
	/// </summary>
	public Boolean matches {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
