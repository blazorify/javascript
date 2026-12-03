using System;

namespace Blazorify.JavaScript;

/// <summary>
/// A change to storage made by another tab, as the browser's <c>StorageEvent</c>.
/// </summary>
public sealed class StorageEvent : Event {

	internal StorageEvent() {
	}

	/// <summary>
	/// The key that changed, or <c>null</c> when storage was cleared, as <c>event.key</c>.
	/// </summary>
	public String? key {
		get {
			throw new NotSupportedException(Globals.BrowserOnly);
		}
	}
}
