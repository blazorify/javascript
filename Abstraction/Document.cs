using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface Document : Node {
		#region Properties

		string URL { get; }
		string documentURI { get; }
		string origin { get; }
		string compatMode { get; }
		string characterSet { get; }
		string contentType { get; }
		DocumentType doctype { get; }
		Element documentElement { get; }
		HTMLCollection all { get; }
		string title { get; set; }
		string referrer { get; }
		string domain { get; }
		string cookie { get; set; }
		bool hidden { get; }
		string visibilityState { get; }
		Location location { get; set; }
		DocumentReadyState readyState { get; }
		bool fullscreenEnabled { get; }
		Element fullscreenElement { get; }
		Element activeElement { get; }
		StyleSheetList styleSheets { get; }
		HTMLHeadElement head { get; }
		HTMLBodyElement body { get; set; }

		// Skipped properties inherited from Node:
		// - nodeName
		// - nodeType
		// - nodeValue
		// - textContent

		#endregion

		#region Methods

		Element getElementById(string id);
		NodeList getElementsByTagName(string tagName);
		NodeList getElementsByClassName(string className);
		Element createElement(string tagName);
		Text createTextNode(string data);
		DocumentFragment createDocumentFragment();
		void write(string text);
		void writeln(string text);
		Node importNode(Node node, bool deep);
		Node adoptNode(Node node);
		Element querySelector(string selectors);
		NodeList querySelectorAll(string selectors);
		Range createRange();
		Event createEvent(string eventType);
		void execCommand(string commandId, bool showUI, string value);
		void exitFullscreen();
		void focus();
		void close();

		// Skipped methods inherited from Node:
		// - appendChild
		// - removeChild
		// - replaceChild
		// - cloneNode
		// - normalize

		#endregion

		#region Events

		event Action onreadystatechange;
		event Action onvisibilitychange;
		event Action onfullscreenchange;
		event Action onfullscreenerror;

		// Skipped events inherited from Node:
		// - onmouseenter
		// - onmouseleave

		#endregion
	}
}
