using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A rectangle in CSS pixels, as the browser's <c>DOMRect</c>.
/// </summary>
public sealed class DOMRect {

	internal DOMRect() {
	}

	/// <summary>
	/// As <c>rect.left</c>.
	/// </summary>
	public Double left {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// As <c>rect.width</c>.
	/// </summary>
	public Double width {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
