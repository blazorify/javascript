using System;

namespace Blazorify.JavaScript;

/// <summary>
/// What a module knows about itself, as JavaScript's <c>import.meta</c>.
/// </summary>
public sealed class ImportMeta {

	internal ImportMeta() {
	}

	/// <summary>
	/// The address the module was loaded from, as <c>import.meta.url</c>.
	/// </summary>
	public String url {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
