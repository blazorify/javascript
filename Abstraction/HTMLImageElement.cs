namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLImageElement : HTMLElement {
		#region Properties

		string src { get; set; }
		string srcset { get; set; }
		string sizes { get; set; }
		string alt { get; set; }
		string crossorigin { get; set; }
		string decoding { get; set; }
		bool isMap { get; set; }
		string longDesc { get; set; }
		string referrerPolicy { get; set; }
		string useMap { get; set; }
		int width { get; set; }
		int height { get; set; }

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

		// HTMLImageElement does not have specific methods beyond those inherited from HTMLElement.

		// Skipped methods inherited from HTMLElement:
		// - click
		// - focus
		// - blur
		// - forceSpellCheck

		#endregion

		#region Events

		// HTMLImageElement does not have specific events beyond those inherited from HTMLElement.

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
