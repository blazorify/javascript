namespace Blazorify.JavaScript.Abstraction {
	public interface DataTransfer {
		#region Properties

		string dropEffect { get; set; }
		string effectAllowed { get; set; }
		DataTransferItemList items { get; }
		FileList files { get; }
		string[] types { get; }

		#endregion

		#region Methods

		void clearData(string format);
		void clearData();
		string getData(string format);
		void setData(string format, string data);
		void setDragImage(Element image, int x, int y);

		#endregion

		#region Events

		// DataTransfer does not have specific events.

		#endregion
	}
}
