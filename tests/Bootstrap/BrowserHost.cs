using Blazorify.JavaScript.Tests.Browser.Bootstrap;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Xunit;

namespace Blazorify.Bootstrap.Tests.Browser;

/// <summary>
/// Stands in for Bootstrap's own host of this name: the same Blazor Server app, with <see cref="MaskingScript"/>
/// served where Bootstrap serves <c>masking.js</c>, so Bootstrap's masking tests drive the port. Bootstrap's test
/// class is sealed, so the engine comes from <c>BLAZORIFY_ENGINE</c>, Chromium when it is not set.
/// </summary>
public sealed class BrowserHost : IAsyncLifetime {
	private readonly String engine = Environment.GetEnvironmentVariable("BLAZORIFY_ENGINE") ?? "chromium";
	private WebApplication app = null!;
	private IPlaywright playwright = null!;

	public IBrowser Browser { get; private set; } = null!;

	public String Address { get; private set; } = String.Empty;

	public async Task InitializeAsync() {
		var exit = Microsoft.Playwright.Program.Main(["install", this.engine]);

		if (exit != 0) {
			throw new InvalidOperationException($"Installing the Playwright browser failed with exit code {exit}.");
		}

		var builder = WebApplication.CreateBuilder(new WebApplicationOptions {
			ApplicationName = typeof(BrowserHost).Assembly.GetName().Name,
			ContentRootPath = AppContext.BaseDirectory,
			EnvironmentName = "Development",
		});

		builder.WebHost.UseUrls("http://127.0.0.1:0");
		builder.Services.AddRazorComponents().AddInteractiveServerComponents();
		builder.Services.AddBlazorify();

		this.app = builder.Build();

		// Ahead of Bootstrap's own endpoints, which would serve its script at the same address.
		this.app.Use(async (context, next) => {
			if (context.Request.Path.Value != "/_blazorify/bootstrap/masking.js") {
				await next(context);
				return;
			}

			context.Response.ContentType = "text/javascript";
			await context.Response.WriteAsync(MaskingScript.Script);
		});
		this.app.UseBlazorify();
		this.app.UseAntiforgery();
		this.app.MapStaticAssets();
		this.app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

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
