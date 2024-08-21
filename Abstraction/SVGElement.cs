namespace Blazorify.JavaScript.Abstraction {
	public interface SVGElement : Element {
		#region Properties

		string? title { get; set; }

		#endregion

		#region Methods

		// SVGElement does not have specific methods beyond those inherited from Element.

		#endregion

		#region Events

		// SVGElement does not have specific events beyond those inherited from Element.

		// Skipped events inherited from Element:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion
	}
}
