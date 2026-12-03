using Xunit;

namespace Blazorify.Webvisor.Tests.Browser;

/// <summary>
/// Webvisor's <see cref="PlayerTests"/> take no engine and run in Chromium. These subclasses run the same tests,
/// inherited unchanged, in Firefox and WebKit.
/// </summary>
public sealed class FirefoxPlayerTests : PlayerTests, IClassFixture<FirefoxPlayerTests.Host> {

	public FirefoxPlayerTests(Host host) : base(host) {
	}

	public sealed class Host : BrowserHost {

		public Host() : base("firefox") {
		}
	}
}

/// <inheritdoc cref="FirefoxPlayerTests"/>
public sealed class WebKitPlayerTests : PlayerTests, IClassFixture<WebKitPlayerTests.Host> {

	public WebKitPlayerTests(Host host) : base(host) {
	}

	public sealed class Host : BrowserHost {

		public Host() : base("webkit") {
		}
	}
}

/// <summary>
/// Webvisor's <see cref="RecorderTests"/> take no engine and run in Chromium. These subclasses run the same tests,
/// inherited unchanged, in Firefox and WebKit.
/// </summary>
public sealed class FirefoxRecorderTests : RecorderTests, IClassFixture<FirefoxPlayerTests.Host> {

	public FirefoxRecorderTests(FirefoxPlayerTests.Host host) : base(host) {
	}
}

/// <inheritdoc cref="FirefoxRecorderTests"/>
public sealed class WebKitRecorderTests : RecorderTests, IClassFixture<WebKitPlayerTests.Host> {

	public WebKitRecorderTests(WebKitPlayerTests.Host host) : base(host) {
	}
}
