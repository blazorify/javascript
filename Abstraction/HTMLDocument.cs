using System;

namespace Blazorify.JavaScript.Abstraction {
	public interface HTMLDocument : Document {
		#region Properties

		HTMLCollection images { get; }
		HTMLCollection embeds { get; }
		HTMLCollection links { get; }
		HTMLCollection forms { get; }
		HTMLCollection scripts { get; }
		string charset { get; set; }
		string inputEncoding { get; }
		HTMLCollection anchors { get; }
		HTMLCollection applets { get; }
		Element scrollingElement { get; }
		string designMode { get; set; }
		string dir { get; set; }
		string lastModified { get; }

		// Skipped properties inherited from Document:
		// - activeElement
		// - alinkColor
		// - all
		// - bgColor
		// - characterSet
		// - compatMode
		// - designMode
		// - dir
		// - doctype
		// - documentElement
		// - documentURI
		// - domain
		// - embeds
		// - forms
		// - fullscreenElement
		// - fullscreenEnabled
		// - head
		// - images
		// - implementation
		// - lastModified
		// - links
		// - location
		// - plugins
		// - readyState
		// - referrer
		// - scripts
		// - scrollingElement
		// - title
		// - visibilityState

		#endregion

		#region Methods

		void open();
		Window open(string url, string name, string specs, bool replace);
		HTMLCollection getElementsByName(string name);
		Element createElementNS(string namespaceURI, string qualifiedName);
		Comment createComment(string data);
		CDATASection createCDATASection(string data);
		ProcessingInstruction createProcessingInstruction(string target, string data);
		Node renameNode(Node node, string namespaceURI, string qualifiedName);
		NodeIterator createNodeIterator(Node root, int whatToShow, NodeFilter filter, bool entityReferenceExpansion);
		TreeWalker createTreeWalker(Node root, int whatToShow, NodeFilter filter, bool entityReferenceExpansion);

		// Skipped methods inherited from Document:
		// - addEventListener
		// - adoptNode
		// - createAttribute
		// - createAttributeNS
		// - createCDATASection
		// - createComment
		// - createDocumentFragment
		// - createElement
		// - createElementNS
		// - createEvent
		// - createNodeIterator
		// - createProcessingInstruction
		// - createRange
		// - createTextNode
		// - createTreeWalker
		// - elementFromPoint
		// - getElementById
		// - getElementsByClassName
		// - getElementsByName
		// - getElementsByTagName
		// - importNode
		// - querySelector
		// - querySelectorAll
		// - removeEventListener

		#endregion

		#region Events

		// Skipped events inherited from Document:
		// - onreadystatechange
		// - onvisibilitychange

		#endregion
	}
}
