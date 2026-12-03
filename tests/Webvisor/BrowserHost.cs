using Blazorify.JavaScript.Tests.Browser.Webvisor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Xunit;

namespace Blazorify.Webvisor.Tests.Browser;

/// <summary>
/// Stands in for Webvisor's own host of this name: plain test pages, and <see cref="PlayerScript"/> served where
/// Webvisor serves <c>player.js</c>, so Webvisor's player tests drive the port. This one runs Chromium; its subclasses
/// run the other engines.
/// </summary>
public class BrowserHost : IAsyncLifetime {
	private readonly String engine;
	private readonly Dictionary<String, String> pages = [];
	private WebApplication app = null!;
	private IPlaywright playwright = null!;

	public BrowserHost() : this("chromium") {
	}

	protected BrowserHost(String engine) {
		this.engine = engine;
	}

	public IBrowser Browser { get; private set; } = null!;

	public String Address { get; private set; } = String.Empty;

	public String Page(String body, String head = "") {
		var name = Guid.NewGuid().ToString("N");

		this.pages[name] = $"<!DOCTYPE html><html><head>{head}</head><body>{body}</body></html>";

		return $"{this.Address}/pages/{name}";
	}

	public async Task InitializeAsync() {
		var exit = Microsoft.Playwright.Program.Main(["install", this.engine]);

		if (exit != 0) {
			throw new InvalidOperationException($"Installing the Playwright browser failed with exit code {exit}.");
		}

		var builder = WebApplication.CreateBuilder();

		builder.WebHost.UseUrls("http://127.0.0.1:0");
		this.app = builder.Build();
		this.app.MapGet("/_blazorify/webvisor/player.js", () => {
			return Results.Text(PlayerScript.Script, "text/javascript");
		});
		this.app.MapGet("/pages/{name}", (String name) => {
			return this.pages.TryGetValue(name, out var html) ? Results.Content(html, "text/html") : Results.NotFound();
		});

		await this.app.StartAsync();

		this.Address = this.app.Services.GetRequiredService<IServer>().Features.GetRequiredFeature<IServerAddressesFeature>().Addresses.First();
		this.playwright = await Playwright.CreateAsync();
		this.Browser = await this.playwright[this.engine].LaunchAsync();
	}

	public async Task DisposeAsync() {
		await this.Browser.DisposeAsync();
		this.playwright.Dispose();
		await this.app.DisposeAsync();
	}
}
