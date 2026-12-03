using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Collections.Concurrent;
using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser.Suite;

/// <summary>
/// Builds and runs a library's test host, outside the library's tree, and hands out browsers that serve a port in
/// place of the library's initializer. Each library's suite gets it through a <c>HostFixture</c> in its own namespace.
/// </summary>
public abstract class PortHost : IAsyncLifetime {
	// Every test class gets its own fixture, and xUnit runs them at once; two builds into one folder collide.
	private static readonly ConcurrentDictionary<String, Lazy<Task<String>>> built = [];
	private readonly String library;
	private readonly String repository;
	private readonly String script;
	private readonly Dictionary<String, IBrowser> browsers = [];
	private Process? host;
	private IPlaywright? playwright;
	private Int32 served;

	/// <param name="library">
	/// The library's name after <c>Blazorify.</c>, such as <c>Charts</c>.
	/// </param>
	/// <param name="repository">
	/// The library's working tree.
	/// </param>
	/// <param name="script">
	/// The port served in place of the library's initializer.
	/// </param>
	protected PortHost(String library, String repository, String script) {
		this.library = library;
		this.repository = repository;
		this.script = script;
	}

	public String BaseUrl { get; private set; } = String.Empty;

	/// <summary>
	/// How many times a page asked for the library's initializer and got the port.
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

		var path = await built.GetOrAdd(this.repository, repository => {
			return new Lazy<Task<String>>(this.Build);
		}).Value;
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
			browser = new PortBrowser(await this.playwright![engine].LaunchAsync(), $"**/_content/Blazorify.{this.library}/Blazorify.{this.library}.*lib.module.js", this.script, () => {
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
	/// Builds the library's test host once, with <c>--artifacts-path</c> so bin and obj stay out of its tree. Release, as
	/// the libraries' own CI builds it: a Debug build from a newer SDK makes its pages ask for a hot reload script
	/// nothing serves outside <c>dotnet watch</c>.
	/// </summary>
	private async Task<String> Build() {
		var artifacts = Path.Combine(AppContext.BaseDirectory, $"{this.library.ToLowerInvariant()}-host");
		var build = Process.Start(new ProcessStartInfo("dotnet", ["build", Path.Combine(this.repository, "tests", "Host"), "--configuration", "Release", "--artifacts-path", artifacts]) {
			RedirectStandardOutput = true,
			RedirectStandardError = true,
		})!;
		var output = build.StandardOutput.ReadToEndAsync();
		var error = build.StandardError.ReadToEndAsync();

		await build.WaitForExitAsync();

		if (build.ExitCode != 0) {
			throw new InvalidOperationException($"Building {this.library}'s test host failed with exit code {build.ExitCode}:\n{await output}{await error}");
		}

		return Path.Combine(artifacts, "bin", $"Blazorify.{this.library}.Tests.Host", "release", $"Blazorify.{this.library}.Tests.Host.dll");
	}

	private static Int32 FreePort() {
		using var listener = new TcpListener(IPAddress.Loopback, 0);

		listener.Start();

		return ((IPEndPoint)listener.LocalEndpoint).Port;
	}
}
