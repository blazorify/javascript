namespace Blazorify.JavaScript.Abstraction {
	public interface CanvasRenderingContext2D {
		#region Properties

		string fillStyle { get; set; }
		string strokeStyle { get; set; }
		string globalCompositeOperation { get; set; }
		double globalAlpha { get; set; }
		double lineWidth { get; set; }
		string lineCap { get; set; }
		string lineJoin { get; set; }
		double miterLimit { get; set; }
		string textAlign { get; set; }
		string textBaseline { get; set; }
		CanvasGradient createLinearGradient(double x0, double y0, double x1, double y1);
		CanvasGradient createRadialGradient(double x0, double y0, double r0, double x1, double y1, double r1);
		CanvasPattern createPattern(HTMLImageElement image, string repetition);
		ImageSmoothingQuality imageSmoothingQuality { get; set; }

		// Skipped properties inherited from EventTarget:
		// - onerror
		// - onload
		// - onabort

		#endregion

		#region Methods

		void fillRect(double x, double y, double width, double height);
		void strokeRect(double x, double y, double width, double height);
		void clearRect(double x, double y, double width, double height);
		void beginPath();
		void closePath();
		void moveTo(double x, double y);
		void lineTo(double x, double y);
		void arc(double x, double y, double radius, double startAngle, double endAngle, bool anticlockwise);
		void fill();
		void stroke();
		void clip();
		void save();
		void restore();
		void rotate(double angle);
		void scale(double x, double y);
		void translate(double x, double y);
		void transform(double a, double b, double c, double d, double e, double f);
		void setTransform(double a, double b, double c, double d, double e, double f);
		void drawImage(HTMLImageElement image, double dx, double dy);
		void drawImage(HTMLImageElement image, double dx, double dy, double dWidth, double dHeight);
		void drawImage(HTMLImageElement image, double sx, double sy, double sWidth, double sHeight, double dx, double dy, double dWidth, double dHeight);
		void fillText(string text, double x, double y);
		void strokeText(string text, double x, double y);
		TextMetrics measureText(string text);
		void putImageData(ImageData imagedata, double dx, double dy);
		void putImageData(ImageData imagedata, double dx, double dy, double dirtyX, double dirtyY, double dirtyWidth, double dirtyHeight);
		ImageData getImageData(double sx, double sy, double sw, double sh);

		// Skipped methods inherited from EventTarget:
		// - addEventListener
		// - removeEventListener
		// - dispatchEvent

		#endregion

		#region Events

		// CanvasRenderingContext2D does not have specific events beyond those inherited from EventTarget.

		// Skipped events inherited from EventTarget:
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
