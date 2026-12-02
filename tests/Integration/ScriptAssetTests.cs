using System.Text.RegularExpressions;
using Xunit;

namespace Blazorify.JavaScript.Tests.Integration;

/// <summary>
/// The build writes each <c>[JavaScript]</c> class's module as a static web asset of the consuming app. AppWrap's
/// build-generated CSS once went missing from <c>@Assets</c> because it was written into <c>wwwroot</c> too late;
/// these tests prove a published app resolves and serves the module.
/// </summary>
public sealed class ScriptAssetTests : IClassFixture<AppFixture> {
	private readonly AppFixture app;

	public ScriptAssetTests(AppFixture app) {
		this.app = app;
	}

	/// <summary>
	/// <c>@Assets[Greeter.Path]</c> gives a fingerprinted URL, so a changed script never comes from a stale cache.
	/// </summary>
	[Fact]
	public async Task Assets_ResolvesFingerprintedUrl() {
		Assert.Matches(@"^blazorify/Greeter\.[a-z0-9]+\.js$", await this.ScriptUrl());
	}

	/// <summary>
	/// The fingerprinted URL serves exactly the generated module, cached for good as every fingerprinted asset is.
	/// </summary>
	[Fact]
	public async Task ScriptUrl_ServesModuleImmutable() {
		var response = await this.app.Client.GetAsync(await this.ScriptUrl());

		response.EnsureSuccessStatusCode();
		Assert.Equal("text/javascript", response.Content.Headers.ContentType?.MediaType);
		Assert.Contains("immutable", response.Headers.CacheControl?.ToString());
		Assert.Equal("export function address() {\n\treturn window.location.href;\n}\n", await response.Content.ReadAsStringAsync());
	}

	private async Task<String> ScriptUrl() {
		var page = await this.app.Client.GetStringAsync("/");

		return Regex.Match(page, "<p id=\"script\">([^<]*)</p>").Groups[1].Value;
	}
}
