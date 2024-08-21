namespace Blazorify.JavaScript.Abstraction {
	public interface DataTransferItemList {
		#region Properties

		int length { get; }
		DataTransferItem this[int index] { get; }

		#endregion

		#region Methods

		DataTransferItem add(string data, string type);
		DataTransferItem add(File file);
		void remove(int index);
		void clear();

		#endregion

		#region Events

		// DataTransferItemList does not have specific events.

		#endregion
	}
}
