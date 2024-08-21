namespace Blazorify.JavaScript.Abstraction {
	public interface CSSRule {
		#region Properties

		string cssText { get; set; }
		CSSRule parentRule { get; }
		CSSStyleSheet parentStyleSheet { get; }
		ushort type { get; }

		#endregion

		#region Methods

		// CSSRule does not have specific methods.

		#endregion

		#region Events

		// CSSRule does not have specific events.

		#endregion
	}
}
