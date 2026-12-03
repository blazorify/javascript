using Xunit;

namespace Blazorify.Charts.Tests.Browser;

/// <summary>
/// Charts' suite proves the port only if its pages really run the port: were the swap to miss, they would pass on
/// Charts' own script and prove nothing.
/// </summary>
public sealed class PortSwapTests : IClassFixture<HostFixture> {
	private readonly HostFixture host;

	public PortSwapTests(HostFixture host) {
		this.host = host;
	}

	/// <summary>
	/// A chart page asks Blazor for Charts' initializer and gets the port, which then starts the first draw.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task ChartPage_RunsThePort(String engine) {
		var browser = await this.host.Browser(engine);
		var context = await browser.NewContextAsync();
		var page = await context.NewPageAsync();
		var before = this.host.Served;

		await page.GotoAsync($"{this.host.BaseUrl}/static");
		await page.WaitForTimeoutAsync(1000);
		await context.CloseAsync();

		Assert.True(this.host.Served > before, "The page never asked for Charts' initializer, so the port did not run.");
	}
}
