using System;
using Blazorify.JavaScript;

namespace Blazorify.JavaScript.Tests.Browser;

/// <summary>
/// The trial's sample: C# that uses <c>window</c>, translated at build time into <see cref="Script"/>.
/// </summary>
[JavaScript]
public static partial class WindowScript {

	public static String Address() {
		return Window.Location.Href;
	}

	public static Int32 Width() {
		return Window.InnerWidth;
	}

	public static void Greet(String name) {
		Window.Alert(name);
	}
}
