namespace Blazorify.JavaScript.Abstraction {
	public interface CSSStyleSheet : StyleSheet {
		#region Properties

		CSSRuleList cssRules { get; }
		CSSRule ownerRule { get; }

		// Skipped properties inherited from StyleSheet:
		// - type
		// - href
		// - title
		// - media
		// - ownerNode
		// - parentStyleSheet
		// - disabled

		#endregion

		#region Methods

		int insertRule(string rule, int index);
		void deleteRule(int index);

		// Skipped methods inherited from StyleSheet:
		// - None (StyleSheet does not define specific methods)

		#endregion

		#region Events

		// CSSStyleSheet does not have specific events.

		#endregion
	}
}
