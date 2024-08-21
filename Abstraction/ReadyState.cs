namespace Blazorify.JavaScript.Abstraction {
	public enum ReadyState {
		// Represents the state when the resource is still loading and not yet fully loaded.
		HAVE_NOTHING = 0,

		// Represents the state when metadata such as dimensions or duration is loaded, but not the full resource.
		HAVE_METADATA = 1,

		// Represents the state when the resource is loaded enough to play, but not fully loaded.
		HAVE_CURRENT_DATA = 2,

		// Represents the state when enough of the resource is loaded to be played, but not the entire resource.
		HAVE_FUTURE_DATA = 3,

		// Represents the state when the entire resource is fully loaded and available.
		HAVE_ENOUGH_DATA = 4
	}
}
