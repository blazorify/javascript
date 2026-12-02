using System;
using Blazorify.JavaScript;

namespace Blazorify.JavaScript.Tests.Integration.App.Other;

/// <summary>
/// Shares its name with <see cref="App.Greeter"/>, so the two modules must still get paths of their own.
/// </summary>
[JavaScript]
public static partial class Greeter {

	public static Int32 Width() {
		return Window.InnerWidth;
	}
}
