using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface Node {
		#region Properties

		string nodeName { get; }
		int nodeType { get; }
		string nodeValue { get; set; }
		Node parentNode { get; }
		Element parentElement { get; }
		NodeList childNodes { get; }
		Node firstChild { get; }
		Node lastChild { get; }
		Node previousSibling { get; }
		Node nextSibling { get; }
		string textContent { get; set; }
		Document ownerDocument { get; }

		#endregion

		#region Methods

		Node appendChild(Node node);
		Node removeChild(Node node);
		Node replaceChild(Node newChild, Node oldChild);
		Node cloneNode(bool deep);
		bool contains(Node node);
		Node insertBefore(Node newChild, Node refChild);
		void normalize();

		#endregion

		#region Events

		event Action onmouseenter;
		event Action onmouseleave;

		#endregion
	}
}
