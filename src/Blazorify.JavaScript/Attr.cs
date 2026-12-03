using System;

namespace Blazorify.JavaScript;

/// <summary>
/// One attribute of an element, as the browser's <c>Attr</c>.
/// </summary>
public sealed class Attr {

	internal Attr() {
	}

	/// <summary>
	/// The attribute's name, as <c>attr.name</c>.
	/// </summary>
	public String name {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The attribute's value, as <c>attr.value</c>.
	/// </summary>
	public String value {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
