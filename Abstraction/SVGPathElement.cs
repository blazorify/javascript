namespace Blazorify.JavaScript.Abstraction {
	public interface SVGPathElement : SVGElement {
		#region Properties

		// Properties inherited from SVGElement are not explicitly listed here.

		string d { get; set; }
		string fill { get; set; }
		string stroke { get; set; }
		string strokeWidth { get; set; }

		#endregion

		#region Methods

		// SVGPathElement does not have specific methods beyond those inherited from SVGElement.

		#endregion

		#region Events

		// SVGPathElement does not have specific events beyond those inherited from SVGElement.

		// Skipped events inherited from SVGElement:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
