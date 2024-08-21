using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLElement : Element {
		#region Properties

		string title { get; set; }
		string lang { get; set; }
		string dir { get; set; }
		bool hidden { get; set; }
		bool draggable { get; set; }
		bool translate { get; set; }
		string accessKey { get; set; }
		string accessKeyLabel { get; }
		string innerText { get; set; }
		string outerText { get; set; }
		HTMLElement offsetParent { get; }
		double offsetTop { get; }
		double offsetLeft { get; }
		double offsetWidth { get; }
		double offsetHeight { get; }

		// Skipped properties inherited from Element:
		// - id
		// - className
		// - attributes
		// - style

		#endregion

		#region Methods

		void click();
		void focus();
		void blur();
		void forceSpellCheck();

		// Skipped methods inherited from Element:
		// - getAttribute
		// - setAttribute
		// - removeAttribute
		// - attachShadow
		// - closest
		// - matches

		#endregion

		#region Events

		event Action onclick;
		event Action ondblclick;
		event Action onmousedown;
		event Action onmouseup;
		event Action onmouseover;
		event Action onmouseout;
		event Action onmousemove;
		event Action oncontextmenu;
		event Action onwheel;
		event Action onkeydown;
		event Action onkeyup;
		event Action onkeypress;
		event Action onfocus;
		event Action onblur;
		event Action oninput;
		event Action onchange;
		event Action onsubmit;
		event Action onreset;
		event Action ondrag;
		event Action ondragstart;
		event Action ondragend;
		event Action ondragenter;
		event Action ondragleave;
		event Action ondragover;
		event Action ondrop;
		event Action oncopy;
		event Action oncut;
		event Action onpaste;

		// Skipped events inherited from Element:
		// - onload
		// - onerror

		#endregion
	}
}
