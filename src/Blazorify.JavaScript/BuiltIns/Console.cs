using System;

namespace Blazorify.JavaScript.BuiltIns;

/// <summary>
/// The browser's <c>console</c>, reached as <see cref="Globals.console"/>. It is here, not beside the other
/// browser types, because it shares its name with <see cref="System.Console"/>.
/// </summary>
public sealed class Console {

	internal Console() {
	}

	/// <summary>
	/// Logs an error, as <c>console.error()</c>.
	/// </summary>
	public void error(params System.Object?[] data) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
