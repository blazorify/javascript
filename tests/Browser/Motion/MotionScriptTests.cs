using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser.Motion;

/// <summary>
/// Runs Motion's own <c>Blazorify.Motion.lib.module.js</c> and <see cref="MotionScript"/> through the same scenario in
/// a real browser, and requires both to leave every element with exactly the same animations, and to answer C#'s calls
/// the same way, with no error.
/// </summary>
public sealed class MotionScriptTests : IClassFixture<BrowserFixture> {
	private const String Address = "https://blazorify.test/motion";

	private const String Rise = """{"keyframes":[{"offset":0,"opacity":0,"transform":"translateY(20px)"},{"offset":1,"opacity":1,"transform":"none"}],"duration":10000,"delay":50,"easing":"ease-out","stagger":0}""";
	private const String Stagger = """{"keyframes":[{"offset":0,"opacity":0},{"offset":1,"opacity":1}],"duration":10000,"delay":0,"easing":"linear","stagger":100}""";
	private const String Slide = """{"keyframes":[{"offset":0,"transform":"translateX(-20px)"},{"offset":1,"transform":"none"}],"duration":10000,"delay":0,"easing":"linear","stagger":0}""";
	private const String Broken = "{not json";
	private const String Grow = """{"keyframes":[{"transform":"scale(1.1)"}],"duration":10000,"easing":"ease"}""";

	private static readonly String Page = $"""
		<!DOCTYPE html>
		<title>Motion</title>
		<div id="visible" data-bm-enter='{Rise}'>on screen at load</div>
		<div id="load" data-bm-on="load" data-bm-enter='{Rise}'>load</div>
		<div id="stagger" data-bm-on="load" data-bm-enter='{Stagger}'><span id="first">a</span><span id="second">b</span></div>
		<div id="slide" data-bm-on="load" data-bm-enter='{Slide}'>moves only</div>
		<div id="state" data-bm-hover='{Grow}' data-bm-press='{Grow}'>hover and press</div>
		<div id="timeline" data-bm-timeline data-bm-on="load">
			<div id="headline" data-bm-enter='{Rise}'>headline</div>
			<div id="subtitle" data-bm-enter='{Rise}' data-bm-at="-200">subtitle</div>
		</div>
		<div id="broken" data-bm-on="load" data-bm-enter='{Broken}'>broken description</div>
		<div id="scroll" data-bm-on="scroll" data-bm-enter='{Rise}'>scroll</div>
		<div style="height: 3000px"></div>
		<div id="below" data-bm-enter='{Rise}'>below the fold</div>
		<div id="later" data-bm-enter='{Rise}'>scrolled to</div>
		<div id="target">called from C#</div>
		""";

	private const String Scenario = """
		async script => {
			const frames = () => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
			// Every animation either script makes is kept, so one that is over still shows how it was made.
			const born = new WeakMap();
			const animations = [];
			const animate = Element.prototype.animate;
			Element.prototype.animate = function (...args) {
				const animation = animate.apply(this, args);
				born.set(this, [...(born.get(this) ?? []), animation]);
				animations.push(animation);
				return animation;
			};
			// Under reduced motion an entrance lasts 200 milliseconds, so whether it is still playing at a snapshot
			// depends on the machine: a snapshot waits until every short animation is over.
			const settled = async () => {
				for (let tries = 0; tries < 300 && animations.some(a => a.playState === 'running' && a.effect.getComputedTiming().endTime < 1000); tries++) {
					await frames();
				}
			};
			const describe = element => (born.get(element) ?? []).map(a => {
				const timing = a.effect.getTiming();
				return {
					state: a.playState,
					rate: a.playbackRate,
					delay: timing.delay,
					duration: timing.duration,
					easing: timing.easing,
					fill: timing.fill,
					timeline: a.timeline?.constructor.name ?? null,
					keyframes: a.effect.getKeyframes().map(k => ({ offset: k.offset, opacity: k.opacity ?? null, transform: k.transform ?? null })),
				};
			});
			// Part way, so going back has somewhere to go; how far a frame gets differs from run to run.
			const midway = element => element.getAnimations().forEach(a => a.currentTime = 500);
			const snapshot = () => Object.fromEntries([...document.querySelectorAll('[id]')].map(e => [e.id, { state: e.dataset.bmState ?? null, animations: describe(e) }]));
			const steps = {};
			const logged = [];
			console.error = (...data) => logged.push(String(data[0]));
			const module = await import(URL.createObjectURL(new Blob([script], { type: 'text/javascript' })));

			// Blazor as far as the script uses it: enhanced navigation reports that it has put a page's markup in.
			let enhancedLoad = () => {};
			module.afterWebStarted({ addEventListener: (type, listener) => type === 'enhancedload' && (enhancedLoad = listener) });
			module.afterStarted();
			await frames();
			await settled();
			steps.started = snapshot();

			const state = document.getElementById('state');
			state.dispatchEvent(new Event('pointerenter'));
			steps.hovered = describe(state);
			midway(state);
			state.dispatchEvent(new Event('pointerleave'));
			steps.left = describe(state);
			state.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter' }));
			state.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter', repeat: true }));
			steps.pressed = describe(state);
			midway(state);
			state.dispatchEvent(new KeyboardEvent('keyup', { key: ' ' }));
			steps.released = describe(state);

			const added = document.createElement('div');
			added.id = 'added';
			added.dataset.bmOn = 'load';
			added.dataset.bmEnter = document.getElementById('load').dataset.bmEnter;
			document.body.append(added);
			await frames();
			await settled();
			steps.added = describe(added);

			// Swapped while its entrance is surely playing: started just now, not 250 milliseconds after the page loaded,
			// which under reduced motion is the whole entrance and on a slow machine already over.
			const prerendered = document.createElement('div');
			prerendered.id = 'prerendered';
			prerendered.dataset.bmOn = 'load';
			prerendered.dataset.bmEnter = document.getElementById('load').dataset.bmEnter;
			document.body.append(prerendered);
			enhancedLoad();
			await null;
			const copy = prerendered.cloneNode(true);
			delete copy.dataset.bmState;
			copy.id = 'resumed';
			prerendered.replaceWith(copy);
			await frames();
			await settled();
			steps.resumed = { state: copy.dataset.bmState ?? null, animations: describe(copy) };

			// Re-created by the page, as a new @key does, once its entrance is over: it was never server markup, so it
			// plays again rather than being taken for a swapped copy of a finished one.
			const original = document.createElement('div');
			original.dataset.bmOn = 'load';
			original.dataset.bmEnter = document.getElementById('load').dataset.bmEnter;
			document.body.append(original);
			await frames();
			original.getAnimations().forEach(a => a.finish());
			const recreated = original.cloneNode(true);
			delete recreated.dataset.bmState;
			recreated.id = 'recreated';
			original.replaceWith(recreated);
			await frames();
			await settled();
			steps.recreated = { state: recreated.dataset.bmState ?? null, animations: describe(recreated) };

			const below = document.getElementById('below');
			const waitingCopy = below.cloneNode(true);
			delete waitingCopy.dataset.bmState;
			waitingCopy.id = 'stillWaiting';
			below.replaceWith(waitingCopy);
			await frames();
			steps.stillWaiting = describe(waitingCopy);

			document.getElementById('later').scrollIntoView();

			// The observer reports in its own time, so the snapshot waits for both to start, or gives up and shows they did not.
			for (let tries = 0; tries < 60 && !['later', 'stillWaiting'].every(id => born.has(document.getElementById(id))); tries++) {
				await frames();
			}
			await settled();
			steps.scrolled = ['later', 'stillWaiting'].map(id => describe(document.getElementById(id)));

			const target = document.getElementById('target');
			const motion = globalThis.blazorifyMotion;
			steps.played = await motion.play(target, '{"keyframes":[{"opacity":0},{"opacity":1}],"duration":50,"easing":"linear"}');
			steps.exited = await motion.exit(target, '{"keyframes":[{"opacity":1},{"opacity":0}],"duration":50,"easing":"linear"}');
			const settling = motion.exit(target, '{"keyframes":[{"opacity":1},{"opacity":0}],"duration":10000,"easing":"linear"}');
			motion.settle(target);
			steps.settled = await settling;
			steps.nothing = await motion.exit(target, '{"keyframes":[{"transform":"scale(2)"}],"duration":50,"easing":"linear"}');

			const timeline = document.getElementById('timeline');
			motion.replay(timeline);
			await frames();
			await settled();
			steps.replayed = [...timeline.children].map(describe);
			steps.logged = logged;

			return JSON.stringify(steps);
		}
		""";

	private readonly BrowserFixture fixture;

	public MotionScriptTests(BrowserFixture fixture) {
		this.fixture = fixture;
	}

	/// <summary>
	/// Entrances on load, staggered and in a timeline, the one on screen at load left alone, the ones below waiting
	/// until scrolled to, a scroll entrance, hover and press played forward and back, an element added later, a
	/// prerendered element swapped for its interactive copy, one the page re-creates, a description that is not JSON, and C#'s play, exit, settle and replay: the port does all
	/// of it as Motion's own script does. Under reduced motion movement is dropped from both.
	/// </summary>
	[Theory]
	[InlineData("chromium", false)]
	[InlineData("chromium", true)]
	[InlineData("firefox", false)]
	[InlineData("firefox", true)]
	[InlineData("webkit", false)]
	[InlineData("webkit", true)]
	public async Task Animations_AreWhatTheOriginalMakes(String engine, Boolean reduced) {
		var original = await this.Run(engine, reduced, File.ReadAllText(Original()));
		var port = await this.Run(engine, reduced, MotionScript.Script);

		Assert.Contains("\"state\":\"running\"", original);
		Assert.Equal(original, port);
	}

	private async Task<String> Run(String engine, Boolean reduced, String script) {
		var browser = await this.fixture.Browser(engine);
		var context = await browser.NewContextAsync(new() { ReducedMotion = reduced ? ReducedMotion.Reduce : ReducedMotion.NoPreference });
		var page = await context.NewPageAsync();
		var errors = new List<String>();

		page.PageError += (sender, error) => {
			errors.Add(error);
		};
		page.Console += (sender, message) => {
			if (message.Type == "error") {
				errors.Add(message.Text);
			}
		};
		await page.RouteAsync(Address, async route => {
			await route.FulfillAsync(new() { ContentType = "text/html", Body = Page });
		});
		await page.GotoAsync(Address);

		var steps = await page.EvaluateAsync<String>(Scenario, script);

		await context.CloseAsync();
		Assert.Empty(errors);

		return steps;
	}

	private static String Original() {
		return Path.Combine(MotionRepository.Path, "src", "wwwroot", "Blazorify.Motion.lib.module.js");
	}
}
