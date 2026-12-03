using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Something that happened, as the browser's <c>Event</c>.
/// </summary>
public class Event {

	internal Event() {
	}

	/// <summary>
	/// What the event was sent to, as <c>event.target</c>.
	/// </summary>
	public EventTarget? target {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
