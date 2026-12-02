using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser;

/// <summary>
/// One Playwright browser of each engine, launched on first use and shared by a test class.
/// </summary>
public sealed class BrowserFixture : IAsyncLifetime {
	private readonly Dictionary<String, IBrowser> browsers = [];
	private IPlaywright? playwright;

	public async Task InitializeAsync() {
		var exit = Microsoft.Playwright.Program.Main(["install", "chromium", "firefox", "webkit"]);

		if (exit != 0) {
			throw new InvalidOperationException($"Installing the Playwright browsers failed with exit code {exit}.");
		}

		this.playwright = await Playwright.CreateAsync();
	}

	public async Task<IBrowser> Browser(String engine) {
		if (!this.browsers.TryGetValue(engine, out var browser)) {
			browser = await this.playwright![engine].LaunchAsync();
			this.browsers[engine] = browser;
		}

		return browser;
	}

	public async Task DisposeAsync() {
		foreach (var browser in this.browsers.Values) {
			await browser.CloseAsync();
		}

		this.playwright?.Dispose();
	}
}
