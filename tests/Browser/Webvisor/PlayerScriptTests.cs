using System.Text.Json;
using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser.Webvisor;

/// <summary>
/// Plays one recording with Webvisor's own <c>player.js</c> and with <see cref="PlayerScript"/>, in a real browser,
/// and requires both to leave the same page, the same player state and the same calls to .NET, with no error.
/// </summary>
public sealed class PlayerScriptTests : IClassFixture<BrowserFixture> {
	private const String Address = "https://blazorify.test/player";

	private const String Page = """
		<!DOCTYPE html>
		<title>Player</title>
		<div id="stage" style="position: relative; overflow: hidden; width: 800px"></div>
		<div id="timeline" style="width: 800px; height: 10px"></div>
		""";

	// A page with a scrollable list, a checkbox and an SVG, then every kind of event, and an idle gap to skip.
	private const String Root = """
		[1, 1, "html", {}, [
			[2, 1, "head", {}, []],
			[3, 1, "body", {}, [
				[4, 1, "h1", {"id": "title", "data-x": "1"}, [[5, 3, "Shop"]]],
				[6, 1, "input", {"id": "email", "value": "***"}, []],
				[7, 1, "input", {"id": "agree", "type": "checkbox"}, []],
				[8, 1, "div", {"id": "list", "style": "height: 20px; overflow: auto"}, [[9, 1, "p", {"style": "height: 200px"}, [[10, 3, "a"]]]]],
				[11, 1, "svg", {"id": "chart"}, [[12, 1, "g", {}, []]]]
			]]
		]]
		""";

	private static readonly String[] Events = [
		"""[1, 100, [], [[3, null, [20, 1, "p", {"id": "added", "onclick": "alert(1)"}, [[21, 3, "Added"]]]], [12, null, [22, 1, "circle", {"r": "5"}, []]]], [[3, "class", "big"], [4, "data-x", null]], [[5, "Cart"]]]""",
		"""[6, 150, 6, "*****"]""",
		"""[6, 160, 7, true]""",
		"""[1, 200, [4], [], [], []]""",
		"""[2, 250, 10, 10]""",
		"""[3, 260, 20, 20]""",
		"""[4, 270, 8, 0, 50]""",
		"""[5, 280, 640, 480]""",
		"""[2, 400200, 30, 30]""",
	];

	private const String Scenario = """
		async ({ script, eventsJson, frameJson, gaps, start, end }) => {
			const module = await import(URL.createObjectURL(new Blob([script], { type: 'text/javascript' })));
			const calls = [];
			const dotnet = {
				invokeMethodAsync: (name, ...args) => {
					calls.push([name, ...args]);
					return Promise.resolve();
				}
			};
			const stage = document.getElementById('stage');
			const timeline = document.getElementById('timeline');
			const player = await module.create(stage, timeline, dotnet, eventsJson, gaps, start, end);

			player.load(frameJson, start);
			await new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
			player.play();

			while (player.playing) {
				await new Promise(resolve => setTimeout(resolve, 20));
			}

			const box = timeline.getBoundingClientRect();

			timeline.dispatchEvent(new MouseEvent('click', { clientX: box.left + 200, clientY: box.top + 5, bubbles: true }));

			const frame = player.iframe.contentDocument;
			const ticks = calls.filter(call => call[0] === 'OnTickAsync');
			const result = {
				page: frame.documentElement.outerHTML,
				email: frame.getElementById('email').value,
				agree: frame.getElementById('agree').checked,
				listScroll: frame.getElementById('list').scrollTop,
				circle: frame.querySelector('circle').namespaceURI,
				bubble: stage.querySelector('.webvisor-bubble').textContent,
				cursor: stage.querySelector('.webvisor-cursor').style.transform,
				frameSize: player.iframe.style.width + ' ' + player.iframe.style.height,
				screen: stage.querySelector('.webvisor-screen').style.transform,
				lastTick: ticks[ticks.length - 1],
				seeks: calls.filter(call => call[0] === 'SeekAsync'),
			};

			player.dispose();
			result.afterDispose = stage.children.length;

			return JSON.stringify(result);
		}
		""";

	private readonly BrowserFixture fixture;

	public PlayerScriptTests(BrowserFixture fixture) {
		this.fixture = fixture;
	}

	/// <summary>
	/// The recording adds, removes and changes nodes (an SVG child among them, and an inline handler that must not be
	/// drawn), types into a field, ticks a checkbox, moves, clicks, scrolls a list, resizes, and jumps an idle gap;
	/// then the timeline is clicked and the player disposed. Both scripts must end in the same state.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Play_EndsWhereTheOriginalEnds(String engine) {
		var original = await this.Run(engine, File.ReadAllText(Path.Combine(WebvisorRepository.Path, "src", "Resources", "Scripts", "player.js")));
		var port = await this.Run(engine, PlayerScript.Script);

		Assert.Contains("<p id=\"added\">Added</p>", original.GetProperty("page").GetString());
		Assert.DoesNotContain("onclick", original.GetProperty("page").GetString());
		Assert.DoesNotContain("Shop", original.GetProperty("page").GetString());
		Assert.True(original.GetProperty("agree").GetBoolean());
		Assert.Equal("Skipped 6:40, visitor inactive", original.GetProperty("bubble").GetString());
		Assert.Equal(0, original.GetProperty("afterDispose").GetInt32());
		Assert.Equal(original.ToString(), port.ToString());
	}

	private async Task<JsonElement> Run(String engine, String script) {
		var browser = await this.fixture.Browser(engine);
		var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1024, Height = 700 } });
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

		var events = new[] { $"[0, 0, \"https://shop.test/\", 800, 600, {Root}]" }.Concat(Events).ToArray();
		var frame = $$"""{"root": {{Root}}, "width": 800, "height": 600, "scrolls": [[0, 0, 0]], "mouse": [5, 5]}""";
		var json = await page.EvaluateAsync<String>(Scenario, new {
			script,
			eventsJson = $"[{String.Join(",", events)}]",
			frameJson = frame,
			gaps = new[] { new[] { 290, 400190 } },
			start = 0,
			end = 400200,
		});

		await context.CloseAsync();
		Assert.Empty(errors);

		return JsonDocument.Parse(json).RootElement.Clone();
	}
}
