namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLInputElement : HTMLElement {
		#region Properties

		string accept { get; set; }
		string align { get; set; }
		string alt { get; set; }
		bool autofocus { get; set; }
		string dirname { get; set; }
		string disabled { get; set; }
		bool formNoValidate { get; set; }
		string formTarget { get; set; }
		string formAction { get; set; }
		string formEnctype { get; set; }
		string formMethod { get; set; }
		string form { get; set; }
		string height { get; set; }
		bool indeterminate { get; set; }
		string list { get; set; }
		string max { get; set; }
		string min { get; set; }
		string minLength { get; set; }
		string multiple { get; set; }
		string name { get; set; }
		string pattern { get; set; }
		string placeholder { get; set; }
		string @readonly { get; set; }
		string required { get; set; }
		string size { get; set; }
		string src { get; set; }
		string step { get; set; }
		string type { get; set; }
		string value { get; set; }
		string width { get; set; }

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

		void select();
		void setCustomValidity(string error);

		// Skipped methods inherited from HTMLElement:
		// - click
		// - focus
		// - blur
		// - forceSpellCheck

		#endregion

		#region Events

		// HTMLInputElement does not have specific events beyond those inherited from HTMLElement.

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
