namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLTextAreaElement : HTMLElement {
		#region Properties

		string autocomplete { get; set; }
		bool autofocus { get; set; }
		string cols { get; set; }
		string dirname { get; set; }
		bool disabled { get; set; }
		string form { get; set; }
		string maxLength { get; set; }
		string minLength { get; set; }
		string name { get; set; }
		bool @readonly { get; set; }
		string placeholder { get; set; }
		bool required { get; set; }
		bool wrap { get; set; }
		string value { get; set; }
		string textLength { get; }
		string rows { get; set; }
		string selectionDirection { get; }
		int selectionEnd { get; }
		int selectionStart { get; }
		string defaultValue { get; set; }

		// Skipped properties inherited from HTMLElement:
		// - title
		// - lang
		// - dir
		// - hidden
		// - draggable
		// - translate
		// - accessKey
		// - accessKeyLabel
		// - innerHTML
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

		// HTMLTextAreaElement does not have specific events beyond those inherited from HTMLElement.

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
