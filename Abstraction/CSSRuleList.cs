namespace Blazorify.JavaScript.Abstraction {
	public interface CSSRuleList {
		#region Properties

		int length { get; }
		CSSRule this[int index] { get; }

		#endregion

		#region Methods

		CSSRule item(int index);

		#endregion

		#region Events

		// CSSRuleList does not have specific events.

		#endregion
	}
}
