namespace Blazorify.JavaScript.Abstraction {
	public interface ShadowRoot : DocumentFragment {
		#region Properties

		Element host { get; }
		ShadowRootMode mode { get; }
		bool delegatesFocus { get; }
		string innerHTML { get; set; }

		// Skipped properties inherited from DocumentFragment:
		// - firstElementChild
		// - lastElementChild
		// - childElementCount

		#endregion

		#region Methods

		Element querySelector(string selectors);
		NodeList querySelectorAll(string selectors);
		Selection getSelection();

		// Skipped methods inherited from DocumentFragment:
		// - getElementById
		// - getElementsByTagName
		// - getElementsByClassName
		// - appendChild
		// - removeChild
		// - replaceChild
		// - cloneNode
		// - normalize

		#endregion

		#region Events

		// ShadowRoot does not have specific events.

		// Skipped events inherited from DocumentFragment:
		// - onmouseenter
		// - onmouseleave

		#endregion
	}
}
