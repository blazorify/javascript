using System;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;

namespace Blazorify.JavaScript.Tests.Integration.App.Other;

/// <summary>
/// Shares its name with <see cref="App.Greeter"/>, so the two modules must still get paths of their own.
/// </summary>
[JavaScript]
public static partial class Greeter {

	public static Int32 width() {
		return window.innerWidth;
	}
}
