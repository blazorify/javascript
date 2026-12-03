using System;

namespace Blazorify.JavaScript.BuiltIns;

/// <summary>
/// JavaScript's <c>Object</c>. It shares its name with <see cref="System.Object"/>, so a file that uses it adds <c>using Object = Blazorify.JavaScript.BuiltIns.Object;</c>.
/// </summary>
public static class Object {

	/// <summary>
	/// The own enumerable properties as <c>[key, value]</c> pairs, as <c>Object.entries()</c>.
	/// </summary>
	public static Array<dynamic> entries(System.Object? o) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
