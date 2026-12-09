using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An edit to an editable element, as the browser's <c>InputEvent</c>.
/// </summary>
public sealed class InputEvent : Event {

	/// <summary>
	/// An input event of <paramref name="type"/>, as <c>new InputEvent()</c>.
	/// </summary>
	public InputEvent(String type, InputEventInit eventInitDict) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The text inserted, or <c>null</c>, as <c>event.data</c>.
	/// </summary>
	public String? data {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Whether it is part of a composition, such as an accent waiting for its letter, as <c>event.isComposing</c>.
	/// </summary>
	public Boolean isComposing {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// What kind of edit it was, such as <c>insertText</c> or <c>deleteContentBackward</c>, as <c>event.inputType</c>.
	/// </summary>
	public String inputType {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
