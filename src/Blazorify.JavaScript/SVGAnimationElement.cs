using System;

namespace Blazorify.JavaScript;

/// <summary>
/// An SVG animation element (<c>&lt;animate&gt;</c>, <c>&lt;set&gt;</c> and the like), as the browser's <c>SVGAnimationElement</c>.
/// </summary>
public sealed class SVGAnimationElement : SVGElement {

	internal SVGAnimationElement() {
	}

	/// <summary>
	/// Starts the animation now, as <c>animation.beginElement()</c>.
	/// </summary>
	public void beginElement() {
		throw new NotSupportedException(Globals.BrowserOnly);
	}
}
