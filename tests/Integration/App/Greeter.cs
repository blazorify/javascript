using System;
using Blazorify.JavaScript;

namespace Blazorify.JavaScript.Tests.Integration.App;

[JavaScript]
public static partial class Greeter {

	public static String Address() {
		return Window.Location.Href;
	}
}
