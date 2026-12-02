using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Xunit;

namespace Blazorify.JavaScript.Tests.Integration;

/// <summary>
/// Publishes the sample app against the packed package and runs it from the publish folder on a free port,
/// as a deployed app would run.
/// </summary>
public sealed class AppFixture : IAsyncLifetime {
	private Process? app;

	public HttpClient Client { get; } = new();

	public async Task InitializeAsync() {
		var metadata = typeof(AppFixture).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().ToDictionary(attribute => {
			return attribute.Key;
		}, attribute => {
			return attribute.Value;
		});
		var output = Path.Combine(AppContext.BaseDirectory, "app");

		if (Directory.Exists(output)) {
			Directory.Delete(output, true);
		}

		using (var publish = Process.Start(new ProcessStartInfo("dotnet", ["publish", metadata["AppProject"]!, "--configuration", "Release", "--output", output, $"-p:BlazorifyJavaScriptVersion={metadata["BlazorifyJavaScriptVersion"]}"]) {
			RedirectStandardOutput = true,
			RedirectStandardError = true,
		})!) {
			var log = await publish.StandardOutput.ReadToEndAsync();

			await publish.WaitForExitAsync();

			if (publish.ExitCode != 0) {
				throw new InvalidOperationException($"Publishing the sample app failed:\n{log}");
			}
		}

		var port = FreePort();

		this.Client.BaseAddress = new Uri($"http://127.0.0.1:{port}/");
		this.app = Process.Start(new ProcessStartInfo("dotnet", [Path.Combine(output, "App.dll"), "--urls", this.Client.BaseAddress.ToString()]) {
			WorkingDirectory = output,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
		})!;
		this.app.BeginOutputReadLine();
		this.app.BeginErrorReadLine();

		for (var attempt = 0; ; attempt++) {
			try {
				(await this.Client.GetAsync("/")).EnsureSuccessStatusCode();
				break;
			} catch (HttpRequestException) when (attempt < 100) {
				await Task.Delay(200);
			}
		}
	}

	public async Task DisposeAsync() {
		this.Client.Dispose();

		if (this.app is not null && !this.app.HasExited) {
			this.app.Kill(entireProcessTree: true);
			await this.app.WaitForExitAsync();
		}
	}

	private static Int32 FreePort() {
		using (var listener = new TcpListener(IPAddress.Loopback, 0)) {
			listener.Start();

			return ((IPEndPoint)listener.LocalEndpoint).Port;
		}
	}
}
