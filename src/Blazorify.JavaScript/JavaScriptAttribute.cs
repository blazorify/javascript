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
}
