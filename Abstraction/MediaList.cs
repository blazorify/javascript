namespace Blazorify.JavaScript.Abstraction {
	public interface MediaList {
		#region Properties

		int length { get; }
		string mediaText { get; set; }

		#endregion

		#region Methods

		string item(int index);
		void appendMedium(string medium);
		void deleteMedium(string medium);

		#endregion

		#region Events

		// MediaList does not have specific events.

		#endregion
	}
}
