using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A pointer event from a mouse, as the browser's <c>MouseEvent</c>.
/// </summary>
public sealed class MouseEvent : Event {

	internal MouseEvent() {
	}

	/// <summary>
	/// The horizontal position in the viewport, as <c>event.clientX</c>.
	/// </summary>
	public Double clientX {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The vertical position in the viewport, as <c>event.clientY</c>.
	/// </summary>
	public Double clientY {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
