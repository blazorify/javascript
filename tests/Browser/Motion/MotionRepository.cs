using System.Reflection;

namespace Blazorify.JavaScript.Tests.Browser.Motion;

/// <summary>
/// Where Motion' working tree is, read only: the script the port replaces, and the suite and host it runs under.
/// </summary>
internal static class MotionRepository {

	public static String Path {
		get {
			return typeof(MotionRepository).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => {
				return attribute.Key == "MotionRepository";
			}).Value!;
		}
	}
}
