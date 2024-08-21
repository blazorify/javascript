namespace Blazorify.JavaScript.Abstraction {
	public interface Attr : Node {
		#region Properties

		string name { get; }
		string value { get; set; }
		bool specified { get; }

		#endregion

		#region Methods

		// Attr does not have specific methods beyond those inherited from Node.

		#endregion

		#region Events

		// Attr does not have specific events beyond those inherited from Node.

		// Skipped events inherited from Node:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
