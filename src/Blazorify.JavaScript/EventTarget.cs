using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Something events are sent to, as the browser's <c>EventTarget</c>.
/// </summary>
public class EventTarget {

	internal EventTarget() {
	}

	/// <summary>
	/// Calls <paramref name="listener"/> for each event of <paramref name="type"/>, as <c>target.addEventListener()</c>.
	/// </summary>
	public void addEventListener(String type, Delegate listener) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Calls <paramref name="listener"/> for events of <paramref name="type"/> as <paramref name="options"/> say, as <c>target.addEventListener()</c>.
	/// </summary>
	public void addEventListener(String type, Delegate listener, AddEventListenerOptions options) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Stops calling a listener added with <see cref="addEventListener(String, Delegate)"/>, as <c>target.removeEventListener()</c>.
	/// </summary>
	public void removeEventListener(String type, Delegate listener) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Stops calling a listener added with the same <c>capture</c>, as <c>target.removeEventListener()</c>.
	/// </summary>
	public void removeEventListener(String type, Delegate listener, EventListenerOptions options) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Sends <paramref name="event"/> to the target's listeners, as <c>target.dispatchEvent()</c>.
	/// </summary>
	public Boolean dispatchEvent(Event @event) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
