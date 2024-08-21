namespace Blazorify.JavaScript.Abstraction {
	public interface CSSKeyframeRule : CSSRule {
		#region Properties

		string keyText { get; set; }
		CSSStyleDeclaration style { get; }

		// Skipped properties inherited from CSSRule:
		// - cssText
		// - parentRule
		// - parentStyleSheet
		// - type

		#endregion

		#region Methods

		// CSSKeyframeRule does not have specific methods.

		// Skipped methods inherited from CSSRule:
		// - None (CSSRule does not define specific methods)

		#endregion

		#region Events

		// CSSKeyframeRule does not have specific events.

		#endregion
	}
}
