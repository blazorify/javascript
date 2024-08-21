namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLLinkElement : HTMLElement {
		#region Properties

		string href { get; set; }
		string hreflang { get; set; }
		string media { get; set; }
		string rel { get; set; }
		string rev { get; set; }
		string target { get; set; }
		string type { get; set; }
		string referrerPolicy { get; set; }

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

		// HTMLLinkElement does not have specific methods beyond those inherited from HTMLElement.

		// Skipped methods inherited from HTMLElement:
		// - click
		// - focus
		// - blur
		// - forceSpellCheck

		#endregion

		#region Events

		// HTMLLinkElement does not have specific events beyond those inherited from HTMLElement.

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
