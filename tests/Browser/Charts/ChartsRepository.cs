using System.Reflection;

namespace Blazorify.JavaScript.Tests.Browser.Charts;

/// <summary>
/// Where Charts' working tree is, read only: the script the port replaces, and the suite and host it runs under.
/// </summary>
internal static class ChartsRepository {

	public static String Path {
		get {
			return typeof(ChartsRepository).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => {
				return attribute.Key == "ChartsRepository";
			}).Value!;
		}
	}
}
