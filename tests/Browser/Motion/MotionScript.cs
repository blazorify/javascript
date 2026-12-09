using System;
using System.Threading.Tasks;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;
using Math = Blazorify.JavaScript.BuiltIns.Math;

namespace Blazorify.JavaScript.Tests.Browser.Motion;

/// <summary>
/// Blazorify.Motion's JavaScript initializer, written in C#: it plays the animations Animate components describe in
/// <c>data-bm-enter</c>, <c>data-bm-hover</c> and <c>data-bm-press</c> with <c>element.animate</c>. A description
/// arrives as JSON, so it is <c>dynamic</c> here as it is in JavaScript, and so is <c>dataset</c>.
/// </summary>
[JavaScript]
public static partial class MotionScript {
	private const String selector = "[data-bm-enter], [data-bm-hover], [data-bm-press], [data-bm-timeline]";
	private static readonly MediaQueryList reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
	private static readonly WeakMap<Element, Array<Animation>> waiting = new();
	private static readonly WeakMap<Element, Array<Animation>> entrances = new();
	// Elements that arrived as server markup, the only ones a page swaps for an interactive copy. Without it an element
	// the page re-creates, as a new @key does, looks the same as a swap and would never play again.
	private static readonly WeakMap<Element, Boolean> prerendered = new();

	private static readonly IntersectionObserver viewObserver = new(entries => {
		foreach (var entry in entries) {
			if (entry.isIntersecting) {
				viewObserver.unobserve(entry.target);

				foreach (var animation in waiting.get(entry.target) ?? []) {
					animation.play();
				}

				waiting.delete(entry.target);
			}
		}
	});

	private static Boolean inView(Element element) {
		var box = element.getBoundingClientRect();

		return box.bottom > 0 && box.top < window.innerHeight && box.right > 0 && box.left < window.innerWidth;
	}

	// Reads a description from the markup. Reduced motion is applied here, every time, so a visitor who changes the
	// setting mid-visit gets it on the next animation: movement is dropped and what is left is a short fade, or nothing.
	private static dynamic describe(String json) {
		dynamic motion;

		try {
			motion = JSON.parse(json);
		} catch (Exception ex) {
			console.error("[Blazorify.Motion]", ex);
			return null!;
		}

		if (reducedMotion.matches) {
			motion.keyframes = ((Array<dynamic>)motion.keyframes).filter(k => {
				return k.opacity != undefined;
			}).map(k => {
				return new { offset = k.offset, opacity = k.opacity };
			});
			motion.duration = Math.min(motion.duration, 200);

			if (motion.keyframes.length == 0) {
				return null!;
			}
		}

		return motion;
	}

	// Creates the element's entrance paused at its first frame, starting offset milliseconds after it is played.
	private static Array<Animation> prepare(Element element, Double offset = 0) {
		var motion = describe(element.dataset.bmEnter);

		if (motion == null) {
			return [];
		}

		Array<dynamic> keyframes = motion.keyframes;
		Double duration = motion.duration;

		Array<Element> targets = motion.stagger > 0 ? [.. element.children] : [element];

		var animations = targets.map((target, index) => {
			// fill: backwards holds the first frame through the delay and while paused; once finished, the element
			// returns to its own style, which is where every preset ends.
			var animation = target.animate(keyframes, new KeyframeAnimationOptions {
				duration = duration,
				delay = offset + motion.delay + (index * motion.stagger),
				easing = motion.easing,
				fill = "backwards",
			});

			animation.pause();

			return animation;
		});

		entrances.set(element, animations);

		return animations;
	}

	// A hover or press state is one animation the element keeps, played forward and back as the state comes and goes.
	// It is created on first use; making one per event would pile them up. A state gives only where it moves to, so
	// it starts from the element as it is and, played back to the start, leaves it untouched.
	private static Action<Boolean> toggle(Element element, String json) {
		Animation? animation = null;

		return forward => {
			if (animation == null) {
				var motion = describe(json);

				if (motion == null) {
					return;
				}

				animation = element.animate((Array<dynamic>)motion.keyframes, new KeyframeAnimationOptions {
					duration = motion.duration,
					easing = motion.easing,
					fill = "both",
				});
				animation.pause();
			}

			var time = animation.currentTime;
			var end = animation.effect.getTiming().duration;

			// play() at either end in the direction already reached would rewind and replay the whole way.
			if ((forward && time >= end) || (!forward && time <= 0)) {
				animation.playbackRate = forward ? 1 : -1;
				return;
			}

			animation.playbackRate = forward ? 1 : -1;
			animation.play();
		};
	}

	private static void bind(Element element) {
		if (element.dataset.bmHover) {
			var hover = toggle(element, (String)element.dataset.bmHover);

			element.addEventListener("pointerenter", () => {
				hover(true);
			});
			element.addEventListener("pointerleave", () => {
				hover(false);
			});
			element.addEventListener("focusin", () => {
				hover(true);
			});
			element.addEventListener("focusout", () => {
				hover(false);
			});
		}

		if (element.dataset.bmPress) {
			var press = toggle(element, (String)element.dataset.bmPress);

			element.addEventListener("pointerdown", () => {
				press(true);
			});

			foreach (var name in new[] { "pointerup", "pointerleave", "pointercancel" }) {
				element.addEventListener(name, () => {
					press(false);
				});
			}

			element.addEventListener("keydown", (KeyboardEvent e) => {
				if ((e.key == "Enter" || e.key == " ") && !e.repeat) {
					press(true);
				}
			});
			element.addEventListener("keyup", (KeyboardEvent e) => {
				if (e.key == "Enter" || e.key == " ") {
					press(false);
				}
			});
		}
	}

	// Ties the entrance to the element's passage across the viewport, through a scroll timeline the browser runs
	// itself. Where scroll timelines are missing nothing is created and the element simply shows.
	private static void follow(Element element) {
		if (!Reflect.has(window, "ViewTimeline")) {
			return;
		}

		var motion = describe(element.dataset.bmEnter);

		if (motion == null) {
			return;
		}

		element.animate((Array<dynamic>)motion.keyframes, new KeyframeAnimationOptions {
			timeline = new ViewTimeline(new ViewTimelineOptions { subject = element }),
			easing = "linear",
			fill = "both",
		});
	}

	// The timeline's entrances as one sequence, each starting as the one before ends, moved by its At. The ends are
	// read from the animations themselves, so reduced motion, delays and staggers close the sequence up or stretch it.
	private static Array<Animation> sequence(Element timeline) {
		Array<Animation> animations = [];
		Double end = 0;

		foreach (var member in members(timeline)) {
			Double start = Math.max(0, end + Number(member.dataset.bmAt ?? 0));
			var prepared = prepare(member, start);

			end = prepared.reduce((latest, a) => {
				return Math.max(latest, a.effect.getComputedTiming().endTime);
			}, start);
			animations.push([.. prepared]);
		}

		entrances.set(timeline, animations);

		return animations;
	}

	// The scroll plays the sequence instead of the clock: each entrance takes the share of the scroll its time took.
	// Pinned, that scroll is the stretch the timeline stays pinned for; otherwise its passage across the screen.
	private static void scrub(Element timeline) {
		if (!Reflect.has(window, "ViewTimeline")) {
			return;
		}

		var planned = sequence(timeline);
		var total = planned.reduce((latest, a) => {
			return Math.max(latest, a.effect.getComputedTiming().endTime);
		}, 0.0);
		var pinned = timeline.parentElement!.dataset.bmPin != undefined;
		var scroll = new ViewTimeline(new ViewTimelineOptions { subject = pinned ? timeline.parentElement : timeline });
		var range = pinned ? "contain" : "cover";

		foreach (var animation in planned) {
			var timing = animation.effect.getTiming();

			animation.cancel();

			if (total > 0) {
				var effect = (KeyframeEffect)animation.effect;

				effect.target!.animate(effect.getKeyframes(), new KeyframeAnimationOptions {
					timeline = scroll,
					rangeStart = $"{range} {(timing.delay / total) * 100}%",
					rangeEnd = $"{range} {((timing.delay + timing.duration) / total) * 100}%",
					easing = timing.easing,
					fill = "both",
				});
			}
		}

		entrances.delete(timeline);
	}

	private static Array<Element> members(Element timeline) {
		return ((Array<Element>)[.. timeline.querySelectorAll("[data-bm-enter]")]).filter(e => {
			return e.parentElement!.closest("[data-bm-timeline]") == timeline;
		});
	}

	// Inside a timeline an entrance waits for the timeline; its own trigger is not used.
	private static Boolean inTimeline(Element element) {
		return element.parentElement?.closest("[data-bm-timeline]") != null;
	}

	private static void arrive(Element element, Boolean initial) {
		if (element.dataset.bmState) {
			return;
		}

		element.dataset.bmState = "seen";
		bind(element);

		Boolean timeline = element.dataset.bmTimeline != undefined;

		if ((!element.dataset.bmEnter && !timeline) || inTimeline(element)) {
			return;
		}

		var entrance = () => {
			return timeline ? sequence(element) : prepare(element);
		};

		if (element.dataset.bmOn == "scroll") {
			if (timeline) {
				scrub(element);
			} else {
				follow(element);
			}

			return;
		}

		if (element.dataset.bmOn == "load") {
			foreach (var animation in entrance()) {
				animation.play();
			}

			return;
		}

		// Already on screen as the page loads: hiding it now would blink it out and back.
		if (initial && inView(element)) {
			return;
		}

		waiting.set(element, entrance());
		viewObserver.observe(element);
	}

	// Where an element's entrance stood when it left the page: waiting to be seen, part way through, or done.
	private static dynamic standing(Element element) {
		if (waiting.has(element)) {
			return new { waiting = true };
		}

		var times = (entrances.get(element) ?? []).map(a => {
			return a.playState == "running" ? a.currentTime : null;
		});

		return new { times = times.some(t => t != null) ? times : null };
	}

	// An interactive page swaps its prerendered markup for its own copy, which would play every entrance a second
	// time. The copy picks up where the prerendered element stood instead.
	private static void resume(Element element, dynamic previous) {
		element.dataset.bmState = "seen";
		bind(element);

		Boolean timeline = element.dataset.bmTimeline != undefined;

		if ((!element.dataset.bmEnter && !timeline) || inTimeline(element)) {
			return;
		}

		var entrance = () => {
			return timeline ? sequence(element) : prepare(element);
		};

		if (element.dataset.bmOn == "scroll") {
			if (timeline) {
				scrub(element);
			} else {
				follow(element);
			}

			return;
		}

		if (previous.waiting) {
			waiting.set(element, entrance());
			viewObserver.observe(element);
			return;
		}

		if (previous.times != null) {
			entrance().forEach((animation, index) => {
				animation.currentTime = previous.times[index] ?? 0;
				animation.play();
			});
		}
	}

	private static String signature(Element element) {
		return ((Array<dynamic>)[element.tagName, element.dataset.bmTimeline, element.dataset.bmEnter, element.dataset.bmOn, element.dataset.bmHover, element.dataset.bmPress, element.dataset.bmAt]).join("|");
	}

	private static Array<Element> within(Node node) {
		if (node.nodeType != Node.ELEMENT_NODE) {
			return [];
		}

		var element = (Element)node;

		return element.matches(selector) ? [element, .. element.querySelectorAll(selector)] : [.. element.querySelectorAll(selector)];
	}

	private static void scan(Node node, Boolean initial) {
		if (node.nodeType != Node.ELEMENT_NODE) {
			return;
		}

		var root = (Element)node;

		if (root.matches(selector)) {
			arrive(root, initial);
		}

		foreach (var element in root.querySelectorAll(selector)) {
			arrive(element, initial);
		}
	}

	private static void forget(Node node) {
		if (node.nodeType != Node.ELEMENT_NODE) {
			return;
		}

		var root = (Element)node;

		foreach (var element in (Array<Element>)[root, .. root.querySelectorAll(selector)]) {
			if (waiting.has(element)) {
				viewObserver.unobserve(element);
				waiting.delete(element);
			}
		}
	}

	private static Boolean started = false;

	private static void start() {
		if (started) {
			return;
		}

		started = true;
		mark();
		scan(document.documentElement, true);

		new MutationObserver(mutations => {
			Array<dynamic> gone = [];

			foreach (var mutation in mutations) {
				foreach (var node in mutation.removedNodes) {
					foreach (var element in within(node)) {
						if (element.dataset.bmState && prerendered.has(element)) {
							gone.push(new { signature = signature(element), standing = standing(element) });
						}
					}

					forget(node);
				}
			}

			foreach (var mutation in mutations) {
				foreach (var node in mutation.addedNodes) {
					foreach (var element in within(node)) {
						Int32 index = element.dataset.bmState ? -1 : gone.findIndex(g => {
							return g.signature == signature(element);
						});

						if (index >= 0) {
							resume(element, gone.splice(index, 1)[0].standing);
						}
					}

					scan(node, false);
				}
			}
		}).observe(document, new MutationObserverInit { childList = true, subtree = true });
	}

	// Called from C#: Animate.Play and IMotion.Play. Resolves when the animation ends.
	public static async Task play(Element element, String json) {
		var motion = describe(json);

		if (motion == null) {
			return;
		}

		try {
			await element.animate((Array<dynamic>)motion.keyframes, new KeyframeAnimationOptions { duration = motion.duration, easing = motion.easing }).finished;
		} catch {
			// Cancelled, as when the element leaves the page; there is nothing left to wait for.
		}
	}

	// Called from C#: Timeline.Play. Plays the sequence again from the start, on the clock whatever its trigger, and
	// resolves when it ends.
	public static async Task replay(Element timeline) {
		foreach (var animation in entrances.get(timeline) ?? []) {
			animation.cancel();
		}

		var animations = sequence(timeline);

		foreach (var animation in animations) {
			animation.play();
		}

		try {
			await Promise.all(animations.map(a => {
				return a.finished;
			}));
		} catch {
			// Cancelled, as when it is played again or leaves the page.
		}
	}

	private static readonly WeakMap<Element, Animation> exits = new();

	// Called from C# when Animate is hidden. The last frame is held until Blazor removes the element. Resolves to
	// false when settle stopped the exit first, so the element is kept.
	public static async Task<Boolean> exit(Element element, String json) {
		var motion = describe(json);

		if (motion == null) {
			return true;
		}

		var animation = element.animate((Array<dynamic>)motion.keyframes, new KeyframeAnimationOptions {
			duration = motion.duration,
			easing = motion.easing,
			fill = "forwards",
		});

		exits.set(element, animation);

		try {
			await animation.finished;
			return true;
		} catch {
			return false;
		} finally {
			exits.delete(element);
		}
	}

	// Called from C# when Animate is shown again while its exit plays.
	public static void settle(Element element) {
		exits.get(element)?.cancel();
	}

	// C# calls through this rather than importing the script itself, which would fetch and run a second copy.
	static MotionScript() {
		((dynamic)globalThis).blazorifyMotion = new { play = (Delegate)play, replay = (Delegate)replay, exit = (Delegate)exit, settle = (Delegate)settle };
	}

	// Marks the server markup now on the page. Enhanced navigation calls it as soon as it has put a page's markup in,
	// before the script has seen any of it, so nothing already marked as seen is taken for server markup.
	private static void mark() {
		foreach (var element in within(document.documentElement)) {
			if (!element.dataset.bmState) {
				prerendered.set(element, true);
			}
		}
	}

	// Blazor Web App (blazor.web.js)
	public static void afterWebStarted(dynamic blazor) {
		blazor.addEventListener("enhancedload", (Action)mark);
		start();
	}

	// Standalone WebAssembly, Server (blazor.server.js) and Hybrid
	public static void afterStarted() {
		start();
	}
}
