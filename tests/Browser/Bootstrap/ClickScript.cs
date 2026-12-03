using System;
using System.Threading.Tasks;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;
using Object = Blazorify.JavaScript.BuiltIns.Object;

namespace Blazorify.JavaScript.Tests.Browser.Bootstrap;

/// <summary>
/// Blazorify.Bootstrap's <c>scripts.js</c>, written in C#: it tells .NET about clicks inside or outside the elements
/// components register, as <c>window.Blazorify</c>. Components pass the id Blazor renders as a <c>_bl_</c> attribute.
/// </summary>
[JavaScript(Classic = true)]
public static partial class ClickScript {

	public sealed class Blazorify {
		private dynamic clickListeners = new { };

		public Blazorify() {
			this.initialize();
		}

		private void initialize() {
			document.addEventListener("click", async (MouseEvent @event) => {
				await this.handleClick(@event);
			});
		}

		private async Task handleClick(MouseEvent @event) {
			foreach (var listener in Object.values(this.clickListeners)) {
				var element = ((Element)@event.target!).closest($"[_bl_{listener.elementID}]");

				if (listener.mode == "inside" || (listener.mode == "outside" && element == null)) {
					await listener.dotnetReference.invokeMethodAsync(listener.callbackName, @event, listener.elementID);
				}
			}
		}

		public void onClickInside(DotNetObject dotnetReference, String callbackName, dynamic elementID) {
			if (!elementID) {
				return;
			}

			var element = document.querySelector($"[_bl_{elementID}]");

			if (element == null) {
				return;
			}

			this.clickListeners[elementID] = new {
				dotnetReference = dotnetReference,
				callbackName = callbackName,
				elementID = elementID,
				element = element,
				mode = "inside",
			};
		}

		public void offClickInside(dynamic elementID) {
			if (!elementID) {
				return;
			}

			var element = document.querySelector($"[_bl_{elementID}]");

			if (element == null) {
				return;
			}

			Reflect.deleteProperty(this.clickListeners, elementID);
		}

		public void onClickOutside(DotNetObject dotnetReference, String callbackName, dynamic elementID) {
			if (!elementID) {
				return;
			}

			var element = document.querySelector($"[_bl_{elementID}]");

			if (element == null) {
				return;
			}

			this.clickListeners[elementID] = new {
				dotnetReference = dotnetReference,
				callbackName = callbackName,
				elementID = elementID,
				element = element,
				mode = "outside",
			};
		}

		public void offClickOutside(dynamic elementID) {
			if (!elementID) {
				return;
			}

			var element = document.querySelector($"[_bl_{elementID}]");

			if (element == null) {
				return;
			}

			Reflect.deleteProperty(this.clickListeners, elementID);
		}
	}

	static ClickScript() {
		((dynamic)window).Blazorify = new Blazorify();
	}
}
