namespace Blazorify.JavaScript.Abstraction {
	public interface Console {
		#region Methods

		void log(object? data);
		void info(object? data);
		void warn(object? data);
		void error(object? data);
		void debug(object? data);
		void clear();
		void dir(object? data);
		void dirxml(object? data);
		void table(object? data);
		void trace();
		void assert(bool condition, object? data);
		void group(string? label);
		void groupEnd();
		void time(string? label);
		void timeEnd(string? label);
		void timeLog(string? label, object? data);
		void count(string? label);
		void countReset(string? label);
		void profile(string? label);
		void profileEnd(string? label);
		void markTimeline(string? label);
		void timeline(string? label);
		void timelineEnd(string? label);
		void memory();

		#endregion

		#region Properties

		// Console does not have specific properties.

		#endregion

		#region Events

		// Console does not have specific events.

		#endregion
	}
}
