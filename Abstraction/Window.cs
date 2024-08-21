using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface Window : EventTarget {
		#region Properties

		Document document { get; }
		string name { get; set; }
		Location location { get; }
		History history { get; }
		Navigator navigator { get; }
		Console console { get; }
		int innerWidth { get; }
		int innerHeight { get; }
		int outerWidth { get; }
		int outerHeight { get; }
		int screenX { get; }
		int screenY { get; }
		int pageXOffset { get; }
		int pageYOffset { get; }
		int scrollX { get; }
		int scrollY { get; }
		int length { get; }
		Window parent { get; }
		Window top { get; }
		Window opener { get; }
		Screen screen { get; }
		bool closed { get; }
		bool fullscreen { get; }
		string status { get; set; }
		bool isSecureContext { get; }
		bool offscreenBuffering { get; }
		string origin { get; }

		// Skipped properties inherited from EventTarget:
		// - onload
		// - onerror
		// - onscroll
		// - onresize

		#endregion

		#region Methods

		void alert(string message);
		bool confirm(string message);
		string prompt(string message, string? defaultText = null);
		void close();
		void focus();
		void blur();
		void scroll(int x, int y);
		void scrollTo(int x, int y);
		void scrollBy(int x, int y);
		void moveTo(int x, int y);
		void moveBy(int x, int y);
		void resizeTo(int width, int height);
		void resizeBy(int width, int height);
		Window open(string url, string target = "_blank", string? features = null, bool replace = false);
		void print();
		MediaQueryList matchMedia(string query);
		void stop();
		void postMessage(object message, string targetOrigin, object[]? transfer = null);
		void requestAnimationFrame(Action<double> callback);
		void cancelAnimationFrame(int handle);
		void requestIdleCallback(Action<IdleDeadline> callback, IdleOptions? options = null);
		void cancelIdleCallback(int handle);
		void addEventListener(string type, Action<Event> listener, bool useCapture = false);
		void removeEventListener(string type, Action<Event> listener, bool useCapture = false);

		// Skipped methods inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion

		#region Events

		// Skipped events inherited from EventTarget:
		// - onload
		// - onerror
		// - onscroll
		// - onresize

		#endregion
	}
}
