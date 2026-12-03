using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Marks a WebIDL dictionary: a plain options object in JavaScript, so the generator writes an object initializer
/// of it as an object literal rather than a <c>new</c> call.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
internal sealed class DictionaryAttribute : Attribute {
}
