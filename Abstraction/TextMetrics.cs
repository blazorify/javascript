namespace Blazorify.JavaScript.Abstraction {
	public interface TextMetrics {
		#region Properties

		double width { get; }
		double actualBoundingBoxLeft { get; }
		double actualBoundingBoxRight { get; }
		double actualBoundingBoxAscent { get; }
		double actualBoundingBoxDescent { get; }
		double fontBoundingBoxAscent { get; }
		double fontBoundingBoxDescent { get; }
		double hangingBaseline { get; }
		double emHeightAscent { get; }
		double emHeightDescent { get; }
		double textIndent { get; }
		double maxWidth { get; }

		#endregion

		#region Methods

		// TextMetrics does not have specific methods.

		#endregion

		#region Events

		// TextMetrics does not have specific events.

		#endregion
	}
}
