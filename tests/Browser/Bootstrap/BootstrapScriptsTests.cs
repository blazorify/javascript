using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser.Bootstrap;

/// <summary>
/// Runs Bootstrap's own <c>colorMode.js</c> and <c>scripts.js</c> and their ports, <see cref="ColorModeScript"/> and
/// <see cref="ClickScript"/>, through the same scenarios in a real browser, and requires both to leave the same page and
/// make the same calls to .NET, with no error. Bootstrap has no browser tests of its own for either.
/// </summary>
public sealed class BootstrapScriptsTests : IClassFixture<BrowserFixture> {
	private const String Address = "https://blazorify.test/bootstrap";

	private const String ColorModePage = """
		<!DOCTYPE html>
		<html><head><title>Color mode</title>
		<script src="/color-mode.js" data-default-mode="DEFAULT"></script>
		</head><body><p>page</p></body></html>
		""";

	private const String ColorModeScenario = """
		async () => {
			const root = document.documentElement;
			const steps = [];
			const calls = [];
			const look = name => steps.push([name, root.getAttribute('data-bs-theme'), root.getAttribute('data-bui-theme-mode'), BlazorifyColorMode.getMode(), BlazorifyColorMode.getTheme(), localStorage.getItem('theme')]);
			const reference = name => ({ invokeMethodAsync: (method, mode) => calls.push([name, method, mode]) });
			const storage = key => window.dispatchEvent(new StorageEvent('storage', { key }));

			look('loaded');
			steps.push(['style', [...document.querySelectorAll('style')].map(style => style.textContent)]);

			BlazorifyColorMode.setMode('light');
			look('light');
			BlazorifyColorMode.setMode('purple');
			look('not a mode');

			const first = BlazorifyColorMode.subscribe(reference('first'), 'Changed');
			const second = BlazorifyColorMode.subscribe(reference('second'), 'Changed');
			steps.push(['ids', first, second]);

			localStorage.setItem('theme', 'dark');
			storage('theme');
			look('another tab chose dark');
			localStorage.setItem('theme', 'auto');
			storage('unrelated');
			look('an unrelated key');
			storage(null);
			look('storage cleared elsewhere');

			BlazorifyColorMode.unsubscribe(first);
			BlazorifyColorMode.unsubscribe(99);
			storage('theme');

			const again = document.createElement('script');
			again.src = '/color-mode.js';
			localStorage.setItem('theme', 'light');
			await new Promise(resolve => {
				again.onload = resolve;
				document.head.append(again);
			});
			look('loaded again');
			steps.push(['styles', document.querySelectorAll('style').length]);

			return JSON.stringify({ steps, calls });
		}
		""";

	private const String ClickPage = """
		<!DOCTYPE html>
		<html><head><title>Clicks</title><script src="/scripts.js"></script></head><body>
		<div _bl_menu><button id="inside">inside</button></div>
		<div _bl_dropdown><span id="toggle">toggle</span></div>
		<p id="elsewhere">elsewhere</p>
		</body></html>
		""";

	private const String ClickScenario = """
		async () => {
			const calls = [];
			const reference = name => ({ invokeMethodAsync: async (method, event, id) => calls.push([name, method, event.type, event.target.id, id]) });
			const click = async id => {
				document.getElementById(id).click();
				await new Promise(resolve => setTimeout(resolve, 0));
			};

			Blazorify.onClickInside(reference('menu'), 'Inside', 'menu');
			Blazorify.onClickOutside(reference('dropdown'), 'Outside', 'dropdown');
			Blazorify.onClickInside(reference('nobody'), 'Inside', '');
			Blazorify.onClickOutside(reference('nobody'), 'Outside', 'missing');

			await click('inside');
			await click('toggle');
			await click('elsewhere');

			Blazorify.offClickInside('menu');
			Blazorify.offClickInside('missing');
			await click('inside');

			Blazorify.offClickOutside('dropdown');
			await click('elsewhere');

			// What the class keeps private cannot be reached from outside it.
			const reachable = ['clickListeners', 'initialize', 'handleClick'].filter(name => name in Blazorify);

			return JSON.stringify({ calls, reachable });
		}
		""";

	private readonly BrowserFixture fixture;

	public BootstrapScriptsTests(BrowserFixture fixture) {
		this.fixture = fixture;
	}

	/// <summary>
	/// The page is painted in the stored mode, or the script tag's default, resolved against the system's scheme. The
	/// icon rules are added once, setMode refuses what is not a mode, another tab's change reaches every subscriber
	/// until it unsubscribes, and loading the script again only re-applies the stored mode.
	/// </summary>
	[Theory]
	[InlineData("chromium", ColorScheme.Dark, "auto", null)]
	[InlineData("chromium", ColorScheme.Light, "dark", "light")]
	[InlineData("chromium", ColorScheme.Light, "purple", "auto")]
	[InlineData("firefox", ColorScheme.Dark, "auto", null)]
	[InlineData("firefox", ColorScheme.Light, "dark", "light")]
	[InlineData("webkit", ColorScheme.Dark, "auto", null)]
	[InlineData("webkit", ColorScheme.Light, "dark", "light")]
	public async Task ColorMode_DoesWhatTheOriginalDoes(String engine, ColorScheme scheme, String defaultMode, String? stored) {
		var page = ColorModePage.Replace("DEFAULT", defaultMode);
		var original = await this.Run(engine, scheme, stored, page, "/color-mode.js", File.ReadAllText(Original("colorMode.js")), ColorModeScenario);
		var port = await this.Run(engine, scheme, stored, page, "/color-mode.js", ColorModeScript.Script, ColorModeScenario);

		Assert.Contains("another tab chose dark", original);
		Assert.Equal(original, port);
	}

	/// <summary>
	/// A click inside a registered element reaches its listener, a click anywhere but a registered element reaches
	/// that one's outside listener, an empty or missing id registers nothing, once removed a listener hears nothing, and
	/// the class's private members stay private.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Clicks_ReachWhatTheOriginalReaches(String engine) {
		var original = await this.Run(engine, ColorScheme.Light, null, ClickPage, "/scripts.js", File.ReadAllText(Original("scripts.js")), ClickScenario);
		var port = await this.Run(engine, ColorScheme.Light, null, ClickPage, "/scripts.js", ClickScript.Script, ClickScenario);

		Assert.Contains("Outside", original);
		Assert.Equal(original, port);
	}

	private async Task<String> Run(String engine, ColorScheme scheme, String? stored, String html, String path, String script, String scenario) {
		var browser = await this.fixture.Browser(engine);
		var context = await browser.NewContextAsync(new() { ColorScheme = scheme });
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

		if (stored is not null) {
			await page.AddInitScriptAsync($"if (!sessionStorage.getItem('seeded')) {{ localStorage.setItem('theme', '{stored}'); sessionStorage.setItem('seeded', '1'); }}");
		}

		await page.RouteAsync("https://blazorify.test/**", async route => {
			if (route.Request.Url.EndsWith(path)) {
				await route.FulfillAsync(new() { ContentType = "text/javascript", Body = script });
			} else {
				await route.FulfillAsync(new() { ContentType = "text/html", Body = html });
			}
		});
		await page.GotoAsync(Address);

		var result = await page.EvaluateAsync<String>(scenario);

		await context.CloseAsync();
		Assert.Empty(errors);

		return result;
	}

	private static String Original(String name) {
		return Path.Combine(BootstrapRepository.Path, "src", "Resources", "Scripts", name);
	}
}
