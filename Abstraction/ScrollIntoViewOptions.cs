namespace Blazorify.JavaScript.Abstraction {
	public interface ScrollIntoViewOptions {
		#region Properties

		string behavior { get; set; } // "auto", "instant", or "smooth"
		string block { get; set; } // "start", "center", "end", or "nearest"
		string inline { get; set; } // "start", "center", "end", or "nearest"

		#endregion
	}
}
