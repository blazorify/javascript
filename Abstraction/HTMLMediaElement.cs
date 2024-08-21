using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLMediaElement : HTMLElement {
		#region Properties

		bool autoplay { get; set; }
		bool controls { get; set; }
		bool loop { get; set; }
		double volume { get; set; }
		bool muted { get; set; }
		double currentTime { get; set; }
		double duration { get; }
		string src { get; set; }
		bool paused { get; }
		TimeRanges buffered { get; }
		bool seekable { get; }
		bool ended { get; }
		string preload { get; set; }
		NetworkState networkState { get; }
		ReadyState readyState { get; }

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

		void play();
		void pause();
		void load();
		void canPlayType(string type);

		// Skipped methods inherited from HTMLElement:
		// - click
		// - focus
		// - blur
		// - forceSpellCheck

		#endregion

		#region Events

		// HTMLMediaElement does not have specific events.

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
