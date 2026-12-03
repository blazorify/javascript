using Blazorify.JavaScript.Tests.Browser.Webvisor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Blazorify.Webvisor.Replay;
using Blazorify.Webvisor.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Xunit;

namespace Blazorify.Webvisor.Tests.Browser;

/// <summary>
/// Stands in for Webvisor's own host of this name: Webvisor mapped as a site maps it, plain test pages, and
/// <see cref="PlayerScript"/> and <see cref="RecorderScript"/> served where Webvisor serves <c>player.js</c> and
/// <c>recorder.js</c>, so Webvisor's player and recorder tests drive the ports. This one runs Chromium; its
/// subclasses run the other engines.
/// </summary>
public class BrowserHost : IAsyncLifetime {
	private readonly String engine;
	private readonly String root = Path.Combine(Path.GetTempPath(), "webvisor-tests", Guid.NewGuid().ToString("N"));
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

	public IWebvisorStore Store {
		get {
			return this.app.Services.GetRequiredService<IWebvisorStore>();
		}
	}

	internal ReplayService Replay {
		get {
			return this.app.Services.GetRequiredService<ReplayService>();
		}
	}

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
		builder.Services.AddBlazorifyWebvisor(options => {
			options.StoragePath = this.root;
		});
		this.app = builder.Build();

		// Ahead of Webvisor's own endpoints, which would serve its scripts at the same addresses.
		this.app.Use(async (context, next) => {
			var port = context.Request.Path.Value switch {
				"/_blazorify/webvisor/player.js" => PlayerScript.Script,
				"/_blazorify/webvisor/recorder.js" => RecorderScript.Script,
				_ => null,
			};

			if (port is null) {
				await next(context);
				return;
			}

			context.Response.ContentType = "text/javascript";
			await context.Response.WriteAsync(port);
		});
		this.app.MapBlazorifyWebvisor();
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

		if (Directory.Exists(this.root)) {
			Directory.Delete(this.root, true);
		}
	}
}
