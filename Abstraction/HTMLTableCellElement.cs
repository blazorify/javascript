namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLTableCellElement : HTMLElement {
		#region Properties

		string abbr { get; set; }
		string align { get; set; }
		string axis { get; set; }
		string bgcolor { get; set; }
		string @char { get; set; }
		string charOff { get; set; }
		int colSpan { get; set; }
		string headers { get; set; }
		string height { get; set; }
		int rowSpan { get; set; }
		string scope { get; set; }
		string valign { get; set; }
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

		// HTMLTableCellElement does not have specific methods.

		// Skipped methods inherited from HTMLElement:
		// - click
		// - focus
		// - blur
		// - forceSpellCheck

		#endregion

		#region Events

		// HTMLTableCellElement does not have specific events.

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
