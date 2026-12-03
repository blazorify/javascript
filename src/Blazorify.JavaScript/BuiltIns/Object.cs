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

	/// <summary>
	/// The own enumerable property values, as <c>Object.values()</c>.
	/// </summary>
	public static Array<dynamic> values(System.Object? o) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Copies the own enumerable properties of <paramref name="source"/> onto <paramref name="target"/>, as <c>Object.assign()</c>.
	/// </summary>
	public static System.Object assign(System.Object target, System.Object? source) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
