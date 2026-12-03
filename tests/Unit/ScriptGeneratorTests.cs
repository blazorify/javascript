using System.Collections.Immutable;
using Blazorify.JavaScript.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Blazorify.JavaScript.Tests.Unit;

/// <summary>
/// What the generator turns a <c>[JavaScript]</c> class into, read back from the generated <c>Script</c> constant
/// of a real compilation. The text has to be exactly what a browser runs, so it is compared whole.
/// </summary>
public sealed class ScriptGeneratorTests {

	/// <summary>
	/// Each method becomes an exported function, and every name is written as JavaScript spells it, so JavaScript
	/// pasted into a marked class keeps its meaning: <c>window.location.href</c> comes out as itself.
	/// </summary>
	[Theory]
	[InlineData(
		"public static String address() { return window.location.href; }",
		"export function address() {\n\treturn window.location.href;\n}\n"
	)]
	[InlineData(
		"public static Int32 width() { return window.innerWidth; }",
		"export function width() {\n\treturn window.innerWidth;\n}\n"
	)]
	[InlineData(
		"public static void greet(String name) { window.alert(name); }",
		"export function greet(name) {\n\twindow.alert(name);\n}\n"
	)]
	[InlineData(
		"public static void warn() { window.alert(\"it's a \\\\ and a\\nline\"); }",
		"export function warn() {\n\twindow.alert('it\\'s a \\\\ and a\\nline');\n}\n"
	)]
	[InlineData(
		"public static String address() { return window.location.href; } public static void show() { window.alert(address()); }",
		"export function address() {\n\treturn window.location.href;\n}\nexport function show() {\n\twindow.alert(address());\n}\n"
	)]
	[InlineData(
		"public static String Address() { return window.location.href; }",
		"export function Address() {\n\treturn window.location.href;\n}\n"
	)]
	[InlineData(
		"public static void greet(String name) { Globals.window.alert(name); }",
		"export function greet(name) {\n\twindow.alert(name);\n}\n"
	)]
	public void Generate_EmitsExactJavaScript(String members, String expected) {
		var (compilation, diagnostics) = Generate(members);

		Assert.Empty(diagnostics);
		Assert.Empty(compilation.GetDiagnostics().Where(diagnostic => {
			return diagnostic.Severity == DiagnosticSeverity.Error;
		}));
		Assert.Equal(expected, Script(compilation));
	}

	/// <summary>
	/// The class also gets the path its module is served at, which a page passes to <c>@Assets</c> to get the
	/// fingerprinted URL. The build writes the module to exactly this path.
	/// </summary>
	[Fact]
	public void Generate_Class_EmitsAssetPath() {
		var (compilation, _) = Generate("public static String address() { return window.location.href; }");

		var path = compilation.GetTypeByMetadataName("Page")!.GetMembers("Path").OfType<IFieldSymbol>().SingleOrDefault();

		Assert.Equal("_blazorify/javascript/Page.js", path?.ConstantValue);
	}

	/// <summary>
	/// A call into the BCL has no JavaScript equivalent, so it is refused with BJS001 on the call itself, and no
	/// script is emitted: a half-translated module would fail in the browser instead of at build time.
	/// </summary>
	[Fact]
	public void Generate_BclCall_ReportsBJS001AtCall() {
		var (compilation, diagnostics) = Generate("public static void Log(String name) { Console.WriteLine(name); }");

		var diagnostic = Assert.Single(diagnostics);
		Assert.Equal("BJS001", diagnostic.Id);
		Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
		Assert.Equal("Console.WriteLine(name)", diagnostic.Location.SourceTree!.GetText().ToString(diagnostic.Location.SourceSpan));
		Assert.Contains("Console.WriteLine", diagnostic.GetMessage());
		Assert.Null(compilation.GetTypeByMetadataName("Page")!.GetMembers("Script").SingleOrDefault());
	}

	/// <summary>
	/// An instance method would need a JavaScript class, which the trial does not translate, so it is refused
	/// rather than emitted as a function that has lost its <c>this</c>.
	/// </summary>
	[Fact]
	public void Generate_InstanceMethod_ReportsBJS001() {
		var (_, diagnostics) = Generate("public String address() { return window.location.href; }");

		Assert.Equal("BJS001", Assert.Single(diagnostics).Id);
	}

	private static (Compilation Compilation, ImmutableArray<Diagnostic> Diagnostics) Generate(String members) {
		var source = $$"""
			using System;
			using Blazorify.JavaScript;
			using static Blazorify.JavaScript.Globals;

			[JavaScript]
			public static partial class Page {
				{{members}}
			}
			""";
		var references = ((String)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
			.Split(Path.PathSeparator)
			.Select(path => {
				return MetadataReference.CreateFromFile(path);
			})
			.Append(MetadataReference.CreateFromFile(typeof(Window).Assembly.Location));
		var compilation = CSharpCompilation.Create(
			"Sample",
			[CSharpSyntaxTree.ParseText(source)],
			references,
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
		);

		CSharpGeneratorDriver.Create(new ScriptGenerator()).RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics);

		return (output, diagnostics);
	}

	private static String? Script(Compilation compilation) {
		var script = compilation.GetTypeByMetadataName("Page")!.GetMembers("Script").OfType<IFieldSymbol>().SingleOrDefault();

		return script?.ConstantValue as String;
	}
}
