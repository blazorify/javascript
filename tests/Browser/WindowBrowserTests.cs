using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser;

/// <summary>
/// Runs the generated <see cref="WindowScript.Script"/> as an ES module in Chromium, Firefox and WebKit, and checks
/// each function reads or drives the real <c>window</c>. Only a browser shows the text is JavaScript it accepts.
/// </summary>
public sealed class WindowBrowserTests : IClassFixture<BrowserFixture> {
	private const String Address = "https://blazorify.test/window";
	private readonly BrowserFixture fixture;

	public WindowBrowserTests(BrowserFixture fixture) {
		this.fixture = fixture;
	}

	/// <summary>
	/// <c>window.location.href</c> returns the address of the page the script runs in.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Address_ReturnsPageAddress(String engine) {
		var page = await this.Open(engine);

		Assert.Equal(Address, await Call<String>(page, "address"));
	}

	/// <summary>
	/// <c>window.innerWidth</c> returns the viewport's width.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Width_ReturnsViewportWidth(String engine) {
		var page = await this.Open(engine);

		Assert.Equal(1024, await Call<Int32>(page, "width"));
	}

	/// <summary>
	/// <c>window.alert(name)</c> opens the browser's alert with the argument passed from the caller.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Greet_OpensAlertWithName(String engine) {
		var page = await this.Open(engine);
		var message = default(String);

		page.Dialog += async (sender, dialog) => {
			message = dialog.Message;
			await dialog.AcceptAsync();
		};
		await Call<Object>(page, "greet", "Ada");

		Assert.Equal("Ada", message);
	}

	private async Task<IPage> Open(String engine) {
		var browser = await this.fixture.Browser(engine);
		var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1024, Height = 700 } });
		var page = await context.NewPageAsync();

		await page.RouteAsync(Address, async route => {
			await route.FulfillAsync(new() { ContentType = "text/html", Body = "<!DOCTYPE html><title>Window</title>" });
		});
		await page.GotoAsync(Address);

		return page;
	}

	private static async Task<T> Call<T>(IPage page, String function, params Object[] arguments) {
		return await page.EvaluateAsync<T>(
			"""
			async ({ script, function: name, arguments: values }) => {
				const url = URL.createObjectURL(new Blob([script], { type: 'text/javascript' }));
				const module = await import(url);
				return module[name](...values);
			}
			""",
			new { script = WindowScript.Script, function, arguments }
		);
	}
}
