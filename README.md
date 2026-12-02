# Blazorify.JavaScript

Browser JavaScript written in C#. A Roslyn source generator translates a marked class into an ES module at build
time, so a misspelt browser member is a compile error rather than a runtime one.

> **Status:** early preview, starting from `window`. The public API is being designed and will change.

## Installation

```bash
dotnet add package Blazorify.JavaScript --prerelease
```

## Usage

```csharp
using Blazorify.JavaScript;

[JavaScript]
public static partial class Page {

	public static String Address() {
		return Window.Location.Href;
	}

	public static void Greet(String name) {
		Window.Alert(name);
	}
}
```

The build adds the module to the class as `Page.Script`, and serves it in your app at `Page.Path`
(`_blazorify/javascript/{namespace}.Page.js`) as a static web asset:

```js
export function address() {
	return window.location.href;
}
export function greet(name) {
	window.alert(name);
}
```

Import it through `@Assets`, which gives the fingerprinted URL:

```csharp
var module = await this.js.InvokeAsync<IJSObjectReference>("import", $"./{this.Assets[Page.Path]}");
await module.InvokeVoidAsync("greet", "Ada");
```

Anything that cannot be translated, such as `Console.WriteLine(name)`, is error `BJS001` where it is written.

Translated today: `Window.Location.Href`, `Window.InnerWidth`, `Window.Alert`, method parameters, string and
number literals, and calls to the class's other methods.

## Prerequisites

- .NET 10 SDK

## License

This project is licensed under the [MIT License](LICENSE).
