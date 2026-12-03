using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A key pressed or released, as the browser's <c>KeyboardEvent</c>.
/// </summary>
public sealed class KeyboardEvent : Event {

	internal KeyboardEvent() {
	}

	/// <summary>
	/// The key's value, such as <c>Enter</c> or <c> </c>, as <c>event.key</c>.
	/// </summary>
	public String key {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Whether the key is held and repeating, as <c>event.repeat</c>.
	/// </summary>
	public Boolean repeat {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
