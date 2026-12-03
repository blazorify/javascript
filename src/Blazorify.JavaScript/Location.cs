using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The address of the page, as the browser's <c>Location</c>.
/// </summary>
public sealed class Location {

	private Location() {
	}

	/// <summary>
	/// The whole address, as <c>location.href</c>.
	/// </summary>
	public String href {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
