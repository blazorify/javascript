using Blazorify.JavaScript.Tests.Browser.Charts;
using Blazorify.JavaScript.Tests.Browser.Suite;

namespace Blazorify.Charts.Tests.Browser;

/// <summary>
/// Stands in for Charts's own fixture of this name: it runs Charts's test host with <see cref="ChartsScript"/> in place of
/// Charts's initializer.
/// </summary>
public sealed class HostFixture : PortHost {

	public HostFixture() : base("Charts", ChartsRepository.Path, ChartsScript.Script) {
	}
}
