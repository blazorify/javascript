using Microsoft.Playwright;

namespace Blazorify.JavaScript.Tests.Browser.Suite;

/// <summary>
/// A browser whose every page gets a port where it asks for a library's own initializer, so the library's suite runs
/// unchanged against the port.
/// </summary>
internal sealed class PortBrowser : IBrowser {
	private readonly IBrowser browser;
	private readonly String initializer;
	private readonly String script;
	private readonly Action served;

	public PortBrowser(IBrowser browser, String initializer, String script, Action served) {
		this.browser = browser;
		this.initializer = initializer;
		this.script = script;
		this.served = served;
	}

	public event EventHandler<IBrowser> Disconnected {
		add {
			this.browser.Disconnected += value;
		}
		remove {
			this.browser.Disconnected -= value;
		}
	}

	public event EventHandler<IBrowserContext> Context {
		add {
			this.browser.Context += value;
		}
		remove {
			this.browser.Context -= value;
		}
	}

	public IBrowserType BrowserType {
		get {
			return this.browser.BrowserType;
		}
	}

	public IReadOnlyList<IBrowserContext> Contexts {
		get {
			return this.browser.Contexts;
		}
	}

	public Boolean IsConnected {
		get {
			return this.browser.IsConnected;
		}
	}

	public String Version {
		get {
			return this.browser.Version;
		}
	}

	public async Task<IBrowserContext> NewContextAsync(BrowserNewContextOptions? options = null) {
		var context = await this.browser.NewContextAsync(options);

		await context.RouteAsync(this.initializer, async route => {
			this.served();
			await route.FulfillAsync(new() { ContentType = "text/javascript", Body = this.script });
		});

		return context;
	}

	public Task<IPage> NewPageAsync(BrowserNewPageOptions? options = null) {
		throw new NotSupportedException("The suites open pages through NewContextAsync, which serves the port.");
	}

	public Task CloseAsync(BrowserCloseOptions? options = null) {
		return this.browser.CloseAsync(options);
	}

	public Task<ICDPSession> NewBrowserCDPSessionAsync() {
		return this.browser.NewBrowserCDPSessionAsync();
	}

	public Task<BrowserBindResult> BindAsync(String title, BrowserBindOptions? options = null) {
		return this.browser.BindAsync(title, options);
	}

	public Task UnbindAsync() {
		return this.browser.UnbindAsync();
	}

	public ValueTask DisposeAsync() {
		return this.browser.DisposeAsync();
	}
}
