using System;
using System.Threading.Tasks;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;
using Math = Blazorify.JavaScript.BuiltIns.Math;
using Object = Blazorify.JavaScript.BuiltIns.Object;

namespace Blazorify.JavaScript.Tests.Browser.Webvisor;

/// <summary>
/// Blazorify.Webvisor's <c>player.js</c>, written in C#: it draws a recorded page in a sandboxed iframe and plays its
/// events on a clock. The recording arrives as JSON of mixed arrays, so it is <c>dynamic</c> here as it is in JavaScript.
/// </summary>
[JavaScript]
public static partial class PlayerScript {
	private const String svgNamespace = "http://www.w3.org/2000/svg";
	private const Int32 tickInterval = 250;
	private const Int32 bubbleDuration = 2500;

	private static String formatTime(Double milliseconds) {
		var seconds = Math.round(milliseconds / 1000);
		var minutes = Math.floor(seconds / 60);

		return $"{minutes}:{$"{seconds % 60}".padStart(2, "0")}";
	}

	public sealed class Player {
		public HTMLElement stage;
		public HTMLElement timeline;
		public DotNetObject dotnet;
		public Array<dynamic> events;
		public Array<dynamic> gaps;
		public Double start;
		public Double end;
		public Double time;
		public Int32 index;
		public Double speed;
		public Boolean skipIdle;
		public Boolean playing;
		public Map<dynamic, Node> nodes;
		public Double width;
		public Double height;
		public Int32 frameRequest;
		public Double lastFrame;
		public Double lastTick;
		public Int32 bubbleTimer;
		public HTMLElement screen;
		public HTMLIFrameElement iframe;
		public HTMLElement overlay;
		public HTMLElement cursor;
		public HTMLElement bubble;
		public Action<MouseEvent> onTimelineClick;
		public Action onResize;

		public Player(HTMLElement stage, HTMLElement timeline, DotNetObject dotnet, Array<dynamic> events, Array<dynamic> gaps, Double start, Double end) {
			this.stage = stage;
			this.timeline = timeline;
			this.dotnet = dotnet;
			this.events = events;
			this.gaps = gaps;
			this.start = start;
			this.end = end;
			this.time = start;
			this.index = 0;
			this.speed = 1;
			this.skipIdle = true;
			this.playing = false;
			this.nodes = new Map<dynamic, Node>();
			this.width = 0;
			this.height = 0;
			this.frameRequest = 0;
			this.lastFrame = 0;
			this.lastTick = 0;

			this.screen = Globals.document.createElement("div");
			this.screen.className = "webvisor-screen";

			this.iframe = (HTMLIFrameElement)Globals.document.createElement("iframe");
			// No allow-scripts: recorded pages are drawn, never run. allow-same-origin lets this script reach in.
			this.iframe.setAttribute("sandbox", "allow-same-origin");
			this.iframe.className = "webvisor-frame";

			// The overlay keeps admin clicks from following links inside the replay.
			this.overlay = Globals.document.createElement("div");
			this.overlay.className = "webvisor-overlay";

			this.cursor = Globals.document.createElement("div");
			this.cursor.className = "webvisor-cursor";
			this.overlay.appendChild(this.cursor);

			this.bubble = Globals.document.createElement("div");
			this.bubble.className = "webvisor-bubble";

			this.screen.append(this.iframe, this.overlay);
			this.stage.append(this.screen, this.bubble);

			this.onTimelineClick = @event => {
				var box = this.timeline.getBoundingClientRect();
				var fraction = Math.min(1, Math.max(0, (@event.clientX - box.left) / box.width));

				this.dotnet.invokeMethodAsync("SeekAsync", this.start + fraction * (this.end - this.start));
			};

			this.onResize = () => this.fit();

			this.timeline.addEventListener("click", this.onTimelineClick);
			window.addEventListener("resize", this.onResize);
		}

		public Document document {
			get {
				return this.iframe.contentDocument!;
			}
		}

		public Node build(dynamic data, Boolean svg) {
			var document = this.document;

			if (data[1] == 3) {
				var text = document.createTextNode(data[2]);

				this.nodes.set(data[0], text);

				return text;
			}

			var tag = data[2];
			var isSvg = svg || tag == "svg";
			var element = isSvg ? document.createElementNS(svgNamespace, tag) : document.createElement(tag);

			foreach (var attribute in Object.entries(data[3])) {
				this.setAttribute(element, attribute[0], attribute[1]);
			}

			foreach (var child in data[4]) {
				element.appendChild(this.build(child, isSvg && tag != "foreignObject"));
			}

			this.forget(this.nodes.get(data[0]));
			this.nodes.set(data[0], element);

			return element;
		}

		public void setAttribute(Element element, String name, dynamic value) {
			if (name.startsWith("on")) {
				return;
			}

			try {
				if (value == null) {
					element.removeAttribute(name);
				} else {
					element.setAttribute(name, value);
				}
			} catch {
				// Attribute names a browser accepted while recording may still be invalid for setAttribute.
			}

			if (name == "value" && Reflect.has(element, "value")) {
				((dynamic)element).value = value ?? "";
			} else if (name == "checked" && Reflect.has(element, "checked")) {
				((dynamic)element).@checked = value != null;
			}
		}

		public void forget(Node node) {
			if (node == null) {
				return;
			}

			node.remove();
		}

		public void removeIds(Node node) {
			foreach (var (id, known) in this.nodes) {
				if (known == node || node.contains(known)) {
					this.nodes.delete(id);
				}
			}
		}

		public void loadRoot(dynamic root) {
			var document = this.document;

			this.nodes.clear();

			var element = this.build(root, false);

			document.replaceChild(element, document.documentElement);
		}

		public void resize(dynamic width, dynamic height) {
			// A page loaded in a hidden tab can report a zero viewport.
			width = width || 1280;
			height = height || 720;

			this.width = width;
			this.height = height;
			this.iframe.style.width = $"{width}px";
			this.iframe.style.height = $"{height}px";
			this.overlay.style.width = $"{width}px";
			this.overlay.style.height = $"{height}px";
			this.fit();
		}

		public void fit() {
			if (this.width == 0) {
				return;
			}

			var scale = Math.min(1, this.stage.clientWidth / this.width);

			this.screen.style.transform = $"scale({scale})";
			this.screen.style.width = $"{this.width}px";
			this.stage.style.height = $"{this.height * scale}px";
		}

		public void scroll(dynamic id, dynamic x, dynamic y) {
			if (id == 0) {
				this.iframe.contentWindow!.scrollTo(x, y);

				return;
			}

			var element = this.nodes.get(id);

			if (element) {
				element.scrollLeft = x;
				element.scrollTop = y;
			}
		}

		public void moveCursor(dynamic x, dynamic y) {
			this.cursor.style.transform = $"translate({x}px, {y}px)";
		}

		public void ripple(dynamic x, dynamic y) {
			var ripple = Globals.document.createElement("div");

			ripple.className = "webvisor-ripple";
			ripple.style.left = $"{x}px";
			ripple.style.top = $"{y}px";
			this.overlay.appendChild(ripple);
			setTimeout(() => ripple.remove(), 600);
		}

		public void apply(dynamic @event) {
			switch (@event[0]) {
				case 0:
					this.resize(@event[3], @event[4]);
					this.loadRoot(@event[5]);

					break;
				case 1:
					this.mutate(@event);

					break;
				case 2:
					this.moveCursor(@event[2], @event[3]);

					break;
				case 3:
					this.moveCursor(@event[2], @event[3]);
					this.ripple(@event[2], @event[3]);

					break;
				case 4:
					this.scroll(@event[2], @event[3], @event[4]);

					break;
				case 5:
					this.resize(@event[2], @event[3]);

					break;
				case 6: {
					var element = this.nodes.get(@event[2]);

					if (element && @event[3] is Boolean) {
						this.setAttribute(element, "checked", @event[3] ? "" : null);
					} else if (element) {
						this.setAttribute(element, "value", @event[3]);
					}

					break;
				}
			}
		}

		public void mutate(dynamic @event) {
			foreach (var id in @event[2]) {
				var node = this.nodes.get(id);

				if (node) {
					node.remove();
					this.removeIds(node);
				}
			}

			foreach (var insertion in @event[3]) {
				var parent = this.nodes.get(insertion[0]);

				if (!parent) {
					continue;
				}

				var node = this.build(insertion[2], parent.namespaceURI == svgNamespace && parent.localName != "foreignObject");
				var next = insertion[1] == null ? null : this.nodes.get(insertion[1]);

				parent.insertBefore(node, next && next.parentNode == parent ? next : null);
			}

			foreach (var change in @event[4]) {
				var element = this.nodes.get(change[0]);

				if (element) {
					this.setAttribute(element, change[1], change[2]);
				}
			}

			foreach (var change in @event[5]) {
				var node = this.nodes.get(change[0]);

				if (node) {
					node.textContent = change[1];
				}
			}
		}

		public void load(String frameJson, Double time) {
			var frame = JSON.parse(frameJson);

			this.time = time;
			this.index = this.events.findIndex(@event => @event[1] > time);

			if (this.index < 0) {
				this.index = this.events.length;
			}

			if (frame.root) {
				this.resize(frame.width, frame.height);
				this.loadRoot(frame.root);
			}

			// Scroll offsets only apply once the page has been laid out.
			requestAnimationFrame(now => {
				foreach (var offset in frame.scrolls) {
					this.scroll(offset[0], offset[1], offset[2]);
				}
			});

			if (frame.mouse) {
				this.moveCursor(frame.mouse[0], frame.mouse[1]);
			}

			this.report(true);
		}

		public dynamic gapAt(Double time) {
			return this.gaps.find(gap => time > gap[0] && time < gap[1]);
		}

		public void showBubble(String text) {
			this.bubble.textContent = text;
			this.bubble.classList.add("webvisor-bubble-visible");
			clearTimeout(this.bubbleTimer);
			this.bubbleTimer = setTimeout(() => this.bubble.classList.remove("webvisor-bubble-visible"), bubbleDuration);
		}

		public void step(Double now) {
			if (!this.playing) {
				return;
			}

			this.time += (now - this.lastFrame) * this.speed;
			this.lastFrame = now;

			var gap = this.skipIdle ? this.gapAt(this.time) : null;

			if (gap) {
				this.showBubble($"Skipped {formatTime(gap[1] - this.time)}, visitor inactive");
				this.time = gap[1];
			}

			while (this.index < this.events.length && this.events[this.index][1] <= this.time) {
				this.apply(this.events[this.index++]);
			}

			if (this.time >= this.end) {
				this.time = this.end;
				this.playing = false;
			}

			this.report(false);

			if (this.playing) {
				this.frameRequest = requestAnimationFrame(next => this.step(next));
			}
		}

		public void report(Boolean force) {
			var now = performance.now();

			if (force || !this.playing || now - this.lastTick >= tickInterval) {
				this.lastTick = now;
				this.dotnet.invokeMethodAsync("OnTickAsync", this.time, this.playing);
			}
		}

		public async Task play() {
			if (this.playing) {
				return;
			}

			if (this.time >= this.end) {
				await this.dotnet.invokeMethodAsync("SeekAsync", this.start);
			}

			this.playing = true;
			this.lastFrame = performance.now();
			this.frameRequest = requestAnimationFrame(next => this.step(next));
		}

		public void pause() {
			this.playing = false;
			cancelAnimationFrame(this.frameRequest);
			this.report(true);
		}

		public void setSpeed(Double speed) {
			this.speed = speed;
		}

		public void setSkipIdle(Boolean skipIdle) {
			this.skipIdle = skipIdle;
		}

		public void dispose() {
			this.pause();
			this.timeline.removeEventListener("click", this.onTimelineClick);
			window.removeEventListener("resize", this.onResize);
			this.stage.replaceChildren();
		}
	}

	public static async Task<Player> create(HTMLElement stage, HTMLElement timeline, DotNetObject dotnet, String eventsJson, Array<dynamic> gaps, Double start, Double end) {
		var player = new Player(stage, timeline, dotnet, JSON.parse(eventsJson), gaps, start, end);

		// The iframe needs a document of its own, in standards mode, before anything can be drawn into it.
		await new Promise(resolve => {
			player.iframe.addEventListener("load", resolve, new AddEventListenerOptions { once = true });
			player.iframe.srcdoc = "<!DOCTYPE html><html><head></head><body></body></html>";
		});

		return player;
	}
}
