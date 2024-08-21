namespace Blazorify.JavaScript.Abstraction {
	public interface CSSMediaRule : CSSConditionRule {
		#region Properties

		MediaList media { get; }

		// Skipped properties inherited from CSSConditionRule:
		// - conditionText
		// - cssRules

		// Skipped properties inherited from CSSRule:
		// - cssText
		// - parentRule
		// - parentStyleSheet
		// - type

		#endregion

		#region Methods

		// Methods inherited from CSSConditionRule:
		// - insertRule(string rule, int index)
		// - deleteRule(int index)

		#endregion

		#region Events

		// CSSMediaRule does not have specific events.

		#endregion
	}
}
