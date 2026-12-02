using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Blazorify.JavaScript.Tasks;

/// <summary>
/// Writes the module of every <c>[JavaScript]</c> class in a compiled assembly to a file at the class's
/// <c>Path</c>, read from the constants the generator added. The files are returned for registration as static
/// web assets.
/// </summary>
/// <remarks>
/// A file whose text has not changed is left alone, so its timestamp does not force a new build of what follows.
/// </remarks>
public sealed class WriteScripts : Task {

	/// <summary>
	/// The compiled assembly to read.
	/// </summary>
	[Required]
	public String Assembly { get; set; } = String.Empty;

	/// <summary>
	/// The folder the modules are written under, each at its <c>Path</c>.
	/// </summary>
	[Required]
	public String OutputDirectory { get; set; } = String.Empty;

	/// <summary>
	/// The modules written, each with its <c>Path</c> as <c>RelativePath</c> metadata.
	/// </summary>
	[Output]
	public ITaskItem[] Scripts { get; set; } = [];

	public override Boolean Execute() {
		var scripts = new List<ITaskItem>();

		using (var stream = File.OpenRead(this.Assembly)) {
			using (var assembly = new PEReader(stream)) {
				var metadata = assembly.GetMetadataReader();

				foreach (var handle in metadata.TypeDefinitions) {
					var type = metadata.GetTypeDefinition(handle);
					var isJavaScript = false;

					foreach (var attributeHandle in type.GetCustomAttributes()) {
						var constructor = metadata.GetCustomAttribute(attributeHandle).Constructor;

						if (constructor.Kind == HandleKind.MemberReference && metadata.GetMemberReference((MemberReferenceHandle)constructor).Parent is { Kind: HandleKind.TypeReference } parent) {
							var attributeType = metadata.GetTypeReference((TypeReferenceHandle)parent);

							isJavaScript |= metadata.StringComparer.Equals(attributeType.Namespace, "Blazorify.JavaScript") && metadata.StringComparer.Equals(attributeType.Name, "JavaScriptAttribute");
						}
					}

					if (!isJavaScript) {
						continue;
					}

					var constants = new Dictionary<String, String>();

					foreach (var fieldHandle in type.GetFields()) {
						var field = metadata.GetFieldDefinition(fieldHandle);
						var value = field.GetDefaultValue();

						if (!value.IsNil) {
							var blob = metadata.GetBlobReader(metadata.GetConstant(value).Value);

							constants[metadata.GetString(field.Name)] = blob.ReadUTF16(blob.Length);
						}
					}

					// A class the generator refused has no constants, and its build has already failed with BJS001.
					if (!constants.TryGetValue("Script", out var script) || !constants.TryGetValue("Path", out var path)) {
						continue;
					}

					var file = System.IO.Path.Combine(this.OutputDirectory, path);

					Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file));

					if (!File.Exists(file) || File.ReadAllText(file) != script) {
						File.WriteAllText(file, script);
					}

					var item = new TaskItem(file);

					item.SetMetadata("RelativePath", path);
					scripts.Add(item);
				}
			}
		}

		this.Scripts = scripts.ToArray();

		return !this.Log.HasLoggedErrors;
	}
}
