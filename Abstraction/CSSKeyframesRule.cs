namespace Blazorify.JavaScript.Abstraction {
	public interface CSSKeyframesRule : CSSRule {
		#region Properties

		string name { get; set; }
		CSSRuleList cssRules { get; }

		// Skipped properties inherited from CSSRule:
		// - cssText
		// - parentRule
		// - parentStyleSheet
		// - type

		#endregion

		#region Methods

		void appendRule(string rule);
		void deleteRule(string key);
		CSSKeyframeRule findRule(string key);

		// Skipped methods inherited from CSSRule:
		// - None (CSSRule does not define specific methods)

		#endregion

		#region Events

		// CSSKeyframesRule does not have specific events.

		#endregion
	}
}
