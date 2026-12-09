using System;

namespace Blazorify.JavaScript;

/// <summary>
/// The <c>import</c> keyword's meta-property, written <c>import.meta</c> as in a JavaScript module.
/// </summary>
public sealed class Import {

	internal Import() {
	}

	/// <summary>
	/// What the module knows about itself, as <c>import.meta</c>.
	/// </summary>
	public ImportMeta meta {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
