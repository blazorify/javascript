using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A .NET object passed to JavaScript as a <c>DotNetObjectReference</c>, as Blazor's <c>DotNet.DotNetObject</c>.
/// </summary>
public sealed class DotNetObject {

	internal DotNetObject() {
	}

	/// <summary>
	/// Calls the object's <c>[JSInvokable]</c> method, as <c>dotNetObject.invokeMethodAsync()</c>.
	/// </summary>
	public Promise invokeMethodAsync(String methodIdentifier, params System.Object?[] args) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
