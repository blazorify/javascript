namespace Blazorify.JavaScript.Abstraction {
	public interface Screen {
		#region Properties

		int availHeight { get; }
		int availWidth { get; }
		int height { get; }
		int width { get; }
		int colorDepth { get; }
		int pixelDepth { get; }
		int orientation { get; }

		#endregion

		#region Methods

		// Screen does not have specific methods.

		#endregion

		#region Events

		// Screen does not have specific events.

		#endregion
	}
}
