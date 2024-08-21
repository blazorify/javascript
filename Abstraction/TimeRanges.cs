namespace Blazorify.JavaScript.Abstraction {
	public interface TimeRanges {
		#region Properties

		double start(int index); // Returns the start time of the range at the specified index.
		double end(int index);   // Returns the end time of the range at the specified index.
		int length { get; }      // Returns the number of ranges.

		#endregion

		#region Methods

		// TimeRanges does not have additional methods.

		#endregion

		#region Events

		// TimeRanges does not have specific events.

		#endregion
	}
}
