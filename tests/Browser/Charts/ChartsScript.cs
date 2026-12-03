using System;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;

namespace Blazorify.JavaScript.Tests.Browser.Charts;

/// <summary>
/// Blazorify.Charts' initializer, <c>Blazorify.Charts.lib.module.js</c>, written in C#: it starts the SVG
/// animations marked <c>data-bc-play</c> when Blazor inserts them, unless the visitor prefers reduced motion.
/// </summary>
[JavaScript]
public static partial class ChartsScript {
	private const String playSelector = "[data-bc-play]";
	private static readonly MediaQueryList reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
	private static Boolean started = false;

	private static void play(Node node) {
		if (node is not Element element || reducedMotion.matches) {
			return;
		}

		if (element is SVGAnimationElement self && self.matches(playSelector)) {
			self.beginElement();
		}

		foreach (var found in element.querySelectorAll(playSelector)) {
			if (found is SVGAnimationElement animation) {
				animation.beginElement();
			}
		}
	}

	private static void start() {
		if (started) {
			return;
		}

		started = true;
		play(document.documentElement);

		new MutationObserver(mutations => {
			foreach (var mutation in mutations) {
				foreach (var node in mutation.addedNodes) {
					play(node);
				}
			}
		}).observe(document, new MutationObserverInit { childList = true, subtree = true });
	}

	public static void afterWebStarted() {
		start();
	}

	public static void afterStarted() {
		start();
	}
}
