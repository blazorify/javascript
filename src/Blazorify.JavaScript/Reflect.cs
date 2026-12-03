using System;

namespace Blazorify.JavaScript;

/// <summary>
/// JavaScript's <c>Reflect</c>.
/// </summary>
public static class Reflect {

	/// <summary>
	/// Whether <paramref name="target"/> has the property, its prototypes included, as <c>Reflect.has()</c>: what JavaScript writes as <c>key in target</c>.
	/// </summary>
	public static Boolean has(System.Object target, String propertyKey) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Removes the property <paramref name="propertyKey"/>, as <c>Reflect.deleteProperty()</c> and JavaScript's <c>delete</c>.
	/// </summary>
	public static Boolean deleteProperty(System.Object target, String propertyKey) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
