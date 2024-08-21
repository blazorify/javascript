namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLAnchorElement : HTMLElement {
		#region Properties

		string href { get; set; }
		string target { get; set; }
		string download { get; set; }
		string ping { get; set; }
		string rel { get; set; }
		DOMTokenList relList { get; }
		string hreflang { get; set; }
		string type { get; set; }
		string text { get; set; }
		string referrerPolicy { get; set; }
		string origin { get; }
		string protocol { get; set; }
		string username { get; set; }
		string password { get; set; }
		string host { get; set; }
		string hostname { get; set; }
		string port { get; set; }
		string pathname { get; set; }
		string search { get; set; }
		string hash { get; set; }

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

		// HTMLAnchorElement does not have specific methods.

		// Skipped methods inherited from HTMLElement:
		// - click
		// - focus
		// - blur
		// - forceSpellCheck

		#endregion

		#region Events

		// HTMLAnchorElement does not have specific events.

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
