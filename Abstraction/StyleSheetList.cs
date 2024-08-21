namespace Blazorify.JavaScript.Abstraction {
	public interface StyleSheetList {
		#region Properties

		int length { get; }

		StyleSheet this[int index] { get; }

		#endregion

		#region Methods

		StyleSheet item(int index);

		#endregion

		#region Events

		// StyleSheetList does not have specific events.

		#endregion
	}

}
