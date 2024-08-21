namespace Blazorify.JavaScript.Abstraction {
	public enum NetworkState {
		// Represents the state when the resource is not loading and not yet started.
		EMPTY = 0,

		// Represents the state when the resource is currently loading.
		LOADING = 1,

		// Represents the state when the resource is fully loaded and available.
		LOADED = 2,

		// Represents the state when the resource is in an error state.
		NO_SOURCE = 3
	}
}
