using System.Threading.Tasks;

namespace Blazorify.JavaScript.Abstraction {
	public interface Clipboard : EventTarget {
		#region Properties

		// Clipboard does not have specific properties beyond those inherited from EventTarget.

		#endregion

		#region Methods

		Task<string> readText();
		Task writeText(string text);
		Task<DataTransfer> read();
		Task write(DataTransfer data);

		#endregion

		#region Events

		// Clipboard does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
