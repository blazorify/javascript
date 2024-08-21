namespace Blazorify.JavaScript.Abstraction {
	public interface EventInit {
		#region Properties

		bool bubbles { get; set; }
		bool cancelable { get; set; }
		bool composed { get; set; }

		#endregion
	}
}
