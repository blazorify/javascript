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
		Assert.Matches(@"^_blazorify/javascript/Blazorify\.JavaScript\.Tests\.Integration\.App\.Greeter\.[a-z0-9]+\.js$", await this.ScriptUrl("script"));
	}

	/// <summary>
	/// The fingerprinted URL serves exactly the generated module, cached for good as every fingerprinted asset is.
	/// </summary>
	[Fact]
	public async Task ScriptUrl_ServesModuleImmutable() {
		var response = await this.app.Client.GetAsync(await this.ScriptUrl("script"));

		response.EnsureSuccessStatusCode();
		Assert.Equal("text/javascript", response.Content.Headers.ContentType?.MediaType);
		Assert.Contains("immutable", response.Headers.CacheControl?.ToString());
		Assert.Equal("export function address() {\n\treturn window.location.href;\n}\n", await response.Content.ReadAsStringAsync());
	}

	/// <summary>
	/// Two classes named <c>Greeter</c> in different namespaces each serve their own module: a path built from the
	/// class name alone would give both one file, and one page would run the other's script.
	/// </summary>
	[Fact]
	public async Task SameName_ServesEachModule() {
		var other = await this.app.Client.GetStringAsync(await this.ScriptUrl("other"));

		Assert.NotEqual(await this.ScriptUrl("script"), await this.ScriptUrl("other"));
		Assert.Equal("export function width() {\n\treturn window.innerWidth;\n}\n", other);
	}

	private async Task<String> ScriptUrl(String id) {
		var page = await this.app.Client.GetStringAsync("/");

		return Regex.Match(page, $"<p id=\"{id}\">([^<]*)</p>").Groups[1].Value;
	}
}
