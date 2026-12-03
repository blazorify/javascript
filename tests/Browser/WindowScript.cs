using System;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;

namespace Blazorify.JavaScript.Tests.Browser;

/// <summary>
/// The trial's sample: C# that uses <c>window</c>, translated at build time into <see cref="Script"/>.
/// </summary>
[JavaScript]
public static partial class WindowScript {

	public static String address() {
		return window.location.href;
	}

	public static Int32 width() {
		return window.innerWidth;
	}

	public static void greet(String name) {
		window.alert(name);
	}
}
