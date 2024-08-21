namespace Blazorify.JavaScript.Abstraction {
	public interface CSSConditionRule : CSSRule {
		#region Properties

		string conditionText { get; set; }
		CSSRuleList cssRules { get; }

		// Skipped properties inherited from CSSRule:
		// - cssText
		// - parentRule
		// - parentStyleSheet
		// - type

		#endregion

		#region Methods

		int insertRule(string rule, int index);
		void deleteRule(int index);

		// Skipped methods inherited from CSSRule:
		// - None (CSSRule does not define specific methods)

		#endregion

		#region Events

		// CSSConditionRule does not have specific events.

		#endregion
	}
}
