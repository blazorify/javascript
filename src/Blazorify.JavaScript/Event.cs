using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Something that happened, as the browser's <c>Event</c>.
/// </summary>
public class Event {

	internal Event() {
	}

	/// <summary>
	/// An event of <paramref name="type"/>, to send with <see cref="EventTarget.dispatchEvent"/>, as <c>new Event()</c>.
	/// </summary>
	public Event(String type, EventInit eventInitDict) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// What the event was sent to, as <c>event.target</c>.
	/// </summary>
	public EventTarget? target {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// Stops the event going on to the target's ancestors, as <c>event.stopPropagation()</c>.
	/// </summary>
	public void stopPropagation() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
