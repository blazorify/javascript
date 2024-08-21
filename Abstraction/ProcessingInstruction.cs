namespace Blazorify.JavaScript.Abstraction {
	public interface ProcessingInstruction : Node {
		#region Properties

		string target { get; }
		string data { get; set; }

		#endregion

		#region Methods

		// ProcessingInstruction does not have specific methods beyond those inherited from Node.

		#endregion

		#region Events

		// ProcessingInstruction does not have specific events beyond those inherited from Node.

		// Skipped events inherited from Node:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
