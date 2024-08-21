namespace Blazorify.JavaScript.Abstraction {
	public interface SVGRectElement : SVGElement {
		#region Properties

		// Properties inherited from SVGElement are not explicitly listed here.

		string x { get; set; }
		string y { get; set; }
		string width { get; set; }
		string height { get; set; }
		string rx { get; set; }
		string ry { get; set; }

		#endregion

		#region Methods

		// SVGRectElement does not have specific methods beyond those inherited from SVGElement.

		#endregion

		#region Events

		// SVGRectElement does not have specific events beyond those inherited from SVGElement.

		// Skipped events inherited from SVGElement:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
