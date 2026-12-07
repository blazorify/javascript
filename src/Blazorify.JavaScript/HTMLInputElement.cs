using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An <c>&lt;input&gt;</c>, as the browser's <c>HTMLInputElement</c>.
/// </summary>
public sealed class HTMLInputElement : HTMLElement {

	internal HTMLInputElement() {
	}

	/// <summary>
	/// The text in the field, as <c>input.value</c>.
	/// </summary>
	public String value {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Where the selection starts, or <c>null</c> where the type has none, as <c>input.selectionStart</c>.
	/// </summary>
	public Int32? selectionStart {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Selects from <paramref name="start"/> to <paramref name="end"/>, which places the caret when they are equal, as <c>input.setSelectionRange()</c>.
	/// </summary>
	public void setSelectionRange(Int32 start, Int32 end) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Selects all the text, as <c>input.select()</c>.
	/// </summary>
	public void select() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
