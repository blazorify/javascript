using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An <c>&lt;iframe&gt;</c>, as the browser's <c>HTMLIFrameElement</c>.
/// </summary>
public sealed class HTMLIFrameElement : HTMLElement {

	internal HTMLIFrameElement() {
	}

	/// <summary>
	/// The framed page's document, as <c>iframe.contentDocument</c>.
	/// </summary>
	public Document? contentDocument {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The framed page's window, as <c>iframe.contentWindow</c>.
	/// </summary>
	public Window? contentWindow {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}

	/// <summary>
	/// The HTML the frame shows, as <c>iframe.srcdoc</c>.
	/// </summary>
	public String srcdoc {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
		set {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
