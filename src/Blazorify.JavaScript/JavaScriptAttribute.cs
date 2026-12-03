using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Marks a static partial class whose static methods are translated at build time into an ES module, one exported
/// function per method. The module's text is generated into the class as its <c>Script</c> constant.
/// </summary>
/// <remarks>
/// Only the browser's own API from this library, the method's parameters, literals and calls to the class's other
/// methods are translated. Anything else is refused with error BJS001 where it is written.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JavaScriptAttribute : Attribute {

	/// <summary>
	/// Translates the class into a classic script instead of a module: its code runs inside
	/// <c>(() => { ... })();</c>, as a page's <c>&lt;script src&gt;</c> without <c>type="module"</c> runs it, and nothing is
	/// exported. A script that reads <c>document.currentScript</c> needs this; a module has none.
	/// </summary>
	public Boolean Classic { get; set; }
}
