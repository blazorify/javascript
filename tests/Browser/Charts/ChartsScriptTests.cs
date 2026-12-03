using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser.Charts;

/// <summary>
/// Runs Charts' own <c>Blazorify.Charts.lib.module.js</c> and <see cref="ChartsScript"/> through the same scenario in a
/// real browser, and requires both to start exactly the same animations with no error.
/// </summary>
public sealed class ChartsScriptTests : IClassFixture<BrowserFixture> {
	private const String Address = "https://blazorify.test/charts";

	private const String Page = """
		<!DOCTYPE html>
		<title>Charts</title>
		<div id="html" data-bc-play></div>
		<svg id="chart">
			<rect width="1" height="1">
				<animate id="pre" data-bc-play begin="indefinite" attributeName="x" to="10" dur="1s"></animate>
			</rect>
			<animate id="unmarked" begin="indefinite" attributeName="x" to="10" dur="1s"></animate>
		</svg>
		""";

	private const String Scenario = """
		async script => {
			const module = await import(URL.createObjectURL(new Blob([script], { type: 'text/javascript' })));
			const svg = document.getElementById('chart');
			const animate = (id, marked) => {
				const element = document.createElementNS('http://www.w3.org/2000/svg', 'animate');
				element.id = id;
				element.setAttribute('begin', 'indefinite');
				element.setAttribute('attributeName', 'x');
				element.setAttribute('to', '10');
				element.setAttribute('dur', '1s');
				if (marked) {
					element.setAttribute('data-bc-play', '');
				}
				return element;
			};
			const group = document.createElementNS('http://www.w3.org/2000/svg', 'g');

			module.afterWebStarted();
			module.afterStarted();
			group.append(animate('nested', true), animate('quiet', false));
			svg.append(group, animate('direct', true), document.createTextNode('text'));
			await new Promise(resolve => setTimeout(resolve, 50));

			return window.begun;
		}
		""";

	private readonly BrowserFixture fixture;

	public ChartsScriptTests(BrowserFixture fixture) {
		this.fixture = fixture;
	}

	/// <summary>
	/// Animations on the page when the script starts play at once, as a prerendered chart's first draw does;
	/// marked animations Blazor inserts later play, whether inserted themselves or inside a group; unmarked ones,
	/// text nodes and a second start do nothing. Under reduced motion nothing plays.
	/// </summary>
	[Theory]
	[InlineData("chromium", false)]
	[InlineData("chromium", true)]
	[InlineData("firefox", false)]
	[InlineData("firefox", true)]
	[InlineData("webkit", false)]
	[InlineData("webkit", true)]
	public async Task Play_StartsWhatTheOriginalStarts(String engine, Boolean reduced) {
		var original = await this.Run(engine, reduced, File.ReadAllText(Original()));
		var port = await this.Run(engine, reduced, ChartsScript.Script);

		Assert.Equal(reduced ? [] : ["pre", "nested", "direct"], original);
		Assert.Equal(original, port);
	}

	private async Task<String[]> Run(String engine, Boolean reduced, String script) {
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
		await page.AddInitScriptAsync("window.begun = []; SVGAnimationElement.prototype.beginElement = function () { window.begun.push(this.id); };");
		await page.RouteAsync(Address, async route => {
			await route.FulfillAsync(new() { ContentType = "text/html", Body = Page });
		});
		await page.GotoAsync(Address);

		var begun = await page.EvaluateAsync<String[]>(Scenario, script);

		await context.CloseAsync();
		Assert.Empty(errors);

		return begun;
	}

	private static String Original() {
		return Path.Combine(ChartsRepository.Path, "src", "wwwroot", "Blazorify.Charts.lib.module.js");
	}
}
