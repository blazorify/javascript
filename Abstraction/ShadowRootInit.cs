namespace Blazorify.JavaScript.Abstraction {
	public interface ShadowRootInit {
		#region Properties

		ShadowRootMode mode { get; set; }
		bool delegatesFocus { get; set; }

		#endregion
	}
}
