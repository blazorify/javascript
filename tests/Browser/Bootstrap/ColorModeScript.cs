using System;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;

namespace Blazorify.JavaScript.Tests.Browser.Bootstrap;

/// <summary>
/// Blazorify.Bootstrap's <c>colorMode.js</c>, written in C#: Bootstrap 5.3 color modes (light, dark, auto), loaded as
/// a blocking classic script in <c>&lt;head&gt;</c> so the page is painted in the right mode. Safe to run more than
/// once: later runs only re-apply the stored mode.
/// </summary>
[JavaScript(Classic = true)]
public static partial class ColorModeScript {
	private const String storageKey = "theme";
	private static readonly Array<String> modes = ["light", "dark", "auto"];
	private static readonly Element root = document.documentElement;
	private static readonly MediaQueryList media = window.matchMedia("(prefers-color-scheme: dark)");
	private static readonly HTMLScriptElement? script = document.currentScript;
	private static readonly String defaultMode = modes.includes(script?.dataset.defaultMode) ? script!.dataset.defaultMode : "auto";
	private static readonly Array<dynamic> subscribers = [];
	private static Int32 lastSubscriberID = 0;

	private static String? read() {
		try {
			return localStorage.getItem(storageKey);
		} catch {
			return null;
		}
	}

	private static void write(String mode) {
		try {
			localStorage.setItem(storageKey, mode);
		} catch {
			// Storage can be unavailable (private mode, blocked cookies): the mode still applies to this page.
		}
	}

	private static String getMode() {
		var stored = read();

		return modes.includes(stored!) ? stored! : defaultMode;
	}

	private static String resolve(String mode) {
		return mode == "auto" ? (media.matches ? "dark" : "light") : mode;
	}

	private static void apply() {
		var mode = getMode();

		root.setAttribute("data-bs-theme", resolve(mode));
		root.setAttribute("data-bui-theme-mode", mode);
	}

	private static String getTheme() {
		return resolve(getMode());
	}

	private static void setMode(String mode) {
		if (!modes.includes(mode)) {
			return;
		}

		write(mode);
		apply();
	}

	// Returns an id to pass to unsubscribe.
	private static Int32 subscribe(DotNetObject reference, String callbackName) {
		var id = ++lastSubscriberID;

		subscribers.push(new { id, reference, callbackName });

		return id;
	}

	private static void unsubscribe(Int32 id) {
		var index = subscribers.findIndex(subscriber => {
			return subscriber.id == id;
		});

		if (index >= 0) {
			subscribers.splice(index, 1);
		}
	}

	static ColorModeScript() {
		if (((dynamic)window).BlazorifyColorMode) {
			((dynamic)window).BlazorifyColorMode.apply();
			return;
		}

		// The toggle renders every icon on the server; these rules show the one that matches before Blazor is interactive.
		var style = document.createElement("style");

		style.textContent =
			".bui-theme-toggle [data-bui-theme-mode-icon],.bui-theme-toggle [data-bui-theme-icon]{display:none}" +
			modes.map(mode => $":root[data-bui-theme-mode=\"{mode}\"] .bui-theme-toggle [data-bui-theme-mode-icon=\"{mode}\"]").join(",") + "," +
			((Array<String>)["light", "dark"]).map(theme => $":root[data-bs-theme=\"{theme}\"] .bui-theme-toggle [data-bui-theme-icon=\"{theme}\"]").join(",") +
			"{display:inline-block}";
		document.head.appendChild(style);

		media.addEventListener("change", () => {
			if (getMode() == "auto") {
				apply();
			}
		});

		// Another tab changed the mode.
		window.addEventListener("storage", (StorageEvent @event) => {
			if (@event.key != storageKey && @event.key != null) {
				return;
			}

			apply();

			var mode = getMode();

			foreach (var subscriber in subscribers) {
				subscriber.reference.invokeMethodAsync(subscriber.callbackName, mode);
			}
		});

		((dynamic)window).BlazorifyColorMode = new {
			getMode = (Delegate)getMode,
			getTheme = (Delegate)getTheme,
			setMode = (Delegate)setMode,
			apply = (Delegate)apply,
			subscribe = (Delegate)subscribe,
			unsubscribe = (Delegate)unsubscribe,
		};

		apply();
	}
}
