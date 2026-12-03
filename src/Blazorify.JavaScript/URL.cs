using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A parsed address, as the browser's <c>URL</c>.
/// </summary>
public sealed class URL {

	/// <summary>
	/// <paramref name="url"/> resolved against <paramref name="base"/>; throws when it is not an address. As <c>new URL()</c>.
	/// </summary>
	public URL(String url, String? @base) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// The whole address, as <c>url.href</c>.
	/// </summary>
	public String href {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
