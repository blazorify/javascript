namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLOptionsCollection {
		#region Properties

		int length { get; }
		HTMLOptionElement this[int index] { get; }
		HTMLOptionElement namedItem(string name);

		#endregion

		#region Methods

		void add(HTMLOptionElement element, HTMLOptGroupElement? before = null);
		void remove(int index);

		#endregion

		#region Events

		// HTMLOptionsCollection does not have specific events.

		#endregion
	}
}
