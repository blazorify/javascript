using System;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;

namespace Blazorify.JavaScript.Tests.Integration.App;

[JavaScript]
public static partial class Greeter {

	public static String address() {
		return window.location.href;
	}
}
