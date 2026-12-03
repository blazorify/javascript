using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An element's inline style, as the browser's <c>CSSStyleDeclaration</c>.
/// </summary>
public sealed class CSSStyleDeclaration {

	internal CSSStyleDeclaration() {
	}

	/// <summary>
	/// As <c>style.width</c>.
	/// </summary>
	public String width {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// As <c>style.height</c>.
	/// </summary>
	public String height {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// As <c>style.transform</c>.
	/// </summary>
	public String transform {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// As <c>style.left</c>.
	/// </summary>
	public String left {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// As <c>style.top</c>.
	/// </summary>
	public String top {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
