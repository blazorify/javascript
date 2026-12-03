using System;

namespace Blazorify.JavaScript;

/// <summary>
/// What a <see cref="Blob"/> holds, as the browser's <c>BlobPropertyBag</c> dictionary; an object initializer of it
/// is written as a JavaScript object literal.
/// </summary>
[Dictionary]
public sealed class BlobPropertyBag {

	/// <summary>
	/// The media type, such as <c>application/json</c>, as <c>type</c>.
	/// </summary>
	public String? type { get; set; }
}
