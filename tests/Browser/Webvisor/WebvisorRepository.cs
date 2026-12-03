using System.Reflection;

namespace Blazorify.JavaScript.Tests.Browser.Webvisor;

/// <summary>
/// Where Webvisor's working tree is, read only: the script the port replaces.
/// </summary>
internal static class WebvisorRepository {

	public static String Path {
		get {
			return typeof(WebvisorRepository).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => {
				return attribute.Key == "WebvisorRepository";
			}).Value!;
		}
	}
}
