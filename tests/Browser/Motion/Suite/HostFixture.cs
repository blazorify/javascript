using Blazorify.JavaScript.Tests.Browser.Motion;
using Blazorify.JavaScript.Tests.Browser.Suite;

namespace Blazorify.Motion.Tests.Browser;

/// <summary>
/// Stands in for Motion's own fixture of this name: it runs Motion's test host with <see cref="MotionScript"/> in place of
/// Motion's initializer.
/// </summary>
public sealed class HostFixture : PortHost {

	public HostFixture() : base("Motion", MotionRepository.Path, MotionScript.Script) {
	}
}
