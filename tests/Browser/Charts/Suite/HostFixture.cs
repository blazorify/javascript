using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Blazorify.JavaScript.Tests.Browser.Charts;
using Microsoft.Playwright;
using Xunit;

namespace Blazorify.Charts.Tests.Browser;

/// <summary>
/// Stands in for Charts' own fixture of this name: it builds and runs Charts' test host, outside Charts' tree, and
/// hands out browsers that serve <see cref="ChartsScript"/> in place of Charts' initializer.
/// </summary>
public sealed class HostFixture : IAsyncLifetime {
	// Every test class gets its own fixture, and xUnit runs them at once; two builds into one folder collide.
	private static readonly Lazy<Task<String>> built = new(Build);
	private readonly Dictionary<String, IBrowser> browsers = [];
	private Process? host;
	private IPlaywright? playwright;
	private Int32 served;

	public String BaseUrl { get; private set; } = String.Empty;

	/// <summary>
	/// How many times a page asked for Charts' initializer and got the port.
	/// </summary>
	public Int32 Served {
		get {
			return this.served;
		}
	}

	public async Task InitializeAsync() {
		var exit = Microsoft.Playwright.Program.Main(["install", "chromium", "firefox", "webkit"]);

		if (exit != 0) {
			throw new InvalidOperationException($"Installing the Playwright browsers failed with exit code {exit}.");
		}

		var path = await built.Value;
		var port = FreePort();

		this.BaseUrl = $"http://127.0.0.1:{port}";
		this.host = Process.Start(new ProcessStartInfo("dotnet", [path, "--urls", this.BaseUrl]) {
			WorkingDirectory = Path.GetDirectoryName(path)!,
			Environment = { ["ASPNETCORE_ENVIRONMENT"] = "Development" },
			RedirectStandardOutput = true,
			RedirectStandardError = true,
		})!;
		this.host.BeginOutputReadLine();
		this.host.BeginErrorReadLine();

		using var client = new HttpClient();

		for (var attempt = 0; ; attempt++) {
			try {
				(await client.GetAsync($"{this.BaseUrl}/static")).EnsureSuccessStatusCode();
				break;
			} catch (HttpRequestException) when (attempt < 100) {
				await Task.Delay(200);
			}
		}

		this.playwright = await Playwright.CreateAsync();
	}

	public async Task<IBrowser> Browser(String engine) {
		if (!this.browsers.TryGetValue(engine, out var browser)) {
			browser = new PortBrowser(await this.playwright![engine].LaunchAsync(), () => {
				Interlocked.Increment(ref this.served);
			});
			this.browsers[engine] = browser;
		}

		return browser;
	}

	public async Task DisposeAsync() {
		foreach (var browser in this.browsers.Values) {
			await browser.CloseAsync();
		}

		this.playwright?.Dispose();

		if (this.host is not null && !this.host.HasExited) {
			this.host.Kill(entireProcessTree: true);
			await this.host.WaitForExitAsync();
		}
	}

	/// <summary>
	/// Builds Charts' test host once, with <c>--artifacts-path</c> so bin and obj stay out of Charts' tree. Release, as
	/// Charts' own CI builds it: a Debug build from a newer SDK makes its pages ask for a hot reload script nothing
	/// serves outside <c>dotnet watch</c>.
	/// </summary>
	private static async Task<String> Build() {
		var artifacts = Path.Combine(AppContext.BaseDirectory, "charts-host");
		var build = Process.Start(new ProcessStartInfo("dotnet", ["build", Path.Combine(ChartsRepository.Path, "tests", "Host"), "--configuration", "Release", "--artifacts-path", artifacts]) {
			RedirectStandardOutput = true,
			RedirectStandardError = true,
		})!;
		var output = build.StandardOutput.ReadToEndAsync();
		var error = build.StandardError.ReadToEndAsync();

		await build.WaitForExitAsync();

		if (build.ExitCode != 0) {
			throw new InvalidOperationException($"Building Charts' test host failed with exit code {build.ExitCode}:\n{await output}{await error}");
		}

		return Path.Combine(artifacts, "bin", "Blazorify.Charts.Tests.Host", "release", "Blazorify.Charts.Tests.Host.dll");
	}

	private static Int32 FreePort() {
		using var listener = new TcpListener(IPAddress.Loopback, 0);

		listener.Start();

		return ((IPEndPoint)listener.LocalEndpoint).Port;
	}
}
