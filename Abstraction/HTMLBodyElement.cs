using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLBodyElement : HTMLElement {
		#region Properties

		string aLink { get; set; }
		string background { get; set; }
		string bgColor { get; set; }
		string link { get; set; }
		string text { get; set; }
		string vLink { get; set; }

		// Skipped properties inherited from HTMLElement:
		// - title
		// - lang
		// - dir
		// - hidden
		// - draggable
		// - translate
		// - accessKey
		// - accessKeyLabel
		// - innerText
		// - outerText
		// - offsetParent
		// - offsetTop
		// - offsetLeft
		// - offsetWidth
		// - offsetHeight

		#endregion

		#region Methods

		// HTMLBodyElement does not have specific methods.

		// Skipped methods inherited from HTMLElement:
		// - click
		// - focus
		// - blur
		// - forceSpellCheck

		#endregion

		#region Events

		event Action onafterprint;
		event Action onbeforeprint;
		event Action onbeforeunload;
		event Action onhashchange;
		event Action onlanguagechange;
		event Action onmessage;
		event Action onmessageerror;
		event Action onoffline;
		event Action ononline;
		event Action onpagehide;
		event Action onpageshow;
		event Action onpopstate;
		event Action onrejectionhandled;
		event Action onstorage;
		event Action onunhandledrejection;
		event Action onunload;

		// Skipped events inherited from HTMLElement:
		// - onclick
		// - ondblclick
		// - onmousedown
		// - onmouseup
		// - onmouseover
		// - onmouseout
		// - onmousemove
		// - oncontextmenu
		// - onwheel
		// - onkeydown
		// - onkeyup
		// - onkeypress
		// - onfocus
		// - onblur
		// - oninput
		// - onchange
		// - onsubmit
		// - onreset
		// - ondrag
		// - ondragstart
		// - ondragend
		// - ondragenter
		// - ondragleave
		// - ondragover
		// - ondrop
		// - oncopy
		// - oncut
		// - onpaste

		#endregion
	}
}
