using System.Reflection;

namespace Blazorify.JavaScript.Tests.Browser.Bootstrap;

/// <summary>
/// Where Bootstrap' working tree is, read only: the script the port replaces, and the suite and host it runs under.
/// </summary>
internal static class BootstrapRepository {

	public static String Path {
		get {
			return typeof(BootstrapRepository).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => {
				return attribute.Key == "BootstrapRepository";
			}).Value!;
		}
	}
}
