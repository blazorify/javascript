using System;

namespace Blazorify.JavaScript;

/// <summary>
/// Text kept by key for the site, as the browser's <c>Storage</c>.
/// </summary>
public sealed class Storage {

	internal Storage() {
	}

	/// <summary>
	/// The text kept under <paramref name="key"/>, or <c>null</c>, as <c>storage.getItem()</c>.
	/// </summary>
	public String? getItem(String key) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}

	/// <summary>
	/// Keeps <paramref name="value"/> under <paramref name="key"/>, as <c>storage.setItem()</c>.
	/// </summary>
	public void setItem(String key, String value) {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
