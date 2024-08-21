namespace Blazorify.JavaScript.Abstraction {
	public interface MutationObserverInit {
		#region Properties

		bool? attributes { get; set; }
		bool? attributeOldValue { get; set; }
		bool? characterData { get; set; }
		bool? characterDataOldValue { get; set; }
		bool? subtree { get; set; }
		bool? childList { get; set; }

		#endregion

		#region Methods

		// MutationObserverInit does not have specific methods.

		#endregion

		#region Events

		// MutationObserverInit does not have specific events.

		#endregion
	}
}
