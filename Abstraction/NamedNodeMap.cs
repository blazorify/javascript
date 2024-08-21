namespace Blazorify.JavaScript.Abstraction {
	public interface NamedNodeMap {
		#region Properties

		int Length { get; }
		Attr? this[string name] { get; }

		#endregion

		#region Methods

		Attr? getNamedItem(string name);
		Attr? setNamedItem(Attr attr);
		Attr? removeNamedItem(string name);
		Attr? item(int index);

		#endregion

		#region Events

		// NamedNodeMap does not have specific events.

		#endregion
	}
}
