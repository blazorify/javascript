using System;
using System.Threading.Tasks;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;

namespace Blazorify.JavaScript.Tests.Browser.Webvisor;

/// <summary>
/// Blazorify.Webvisor's <c>recorder.js</c>, written in C#: it captures the page and what the visitor does on it, and
/// sends it to the site's own server in small batches. It is a classic script, because it reads its settings from
/// its own <c>&lt;script&gt;</c> tag, and its events are arrays of mixed values, so they are <c>dynamic</c> here as they
/// are in JavaScript.
/// </summary>
/// <remarks>
/// Privacy: what a visitor types, in a field or in an editable element, is sent as asterisks of the same length
/// unless that element (or an ancestor) has wv-record. Passwords, hidden fields and card fields are never sent.
/// wv-mask masks text, wv-block replaces an element with an empty box, wv-ignore drops its input events. Raw
/// keystrokes are never recorded.
/// </remarks>
[JavaScript(Classic = true)]
public static partial class RecorderScript {
	private static readonly HTMLScriptElement script = document.currentScript!;
	private static readonly String endpoint = script.dataset.endpoint;
	private static readonly Double idleTimeout = Number(script.dataset.idleTimeout);
	private const String storageKey = "blazorify-webvisor";

	private const Int32 flushInterval = 5000;
	private const Int32 flushSize = 500;
	private const Int32 moveInterval = 50;
	private const Int32 scrollInterval = 100;

	private static readonly WeakMap<EventTarget, Int32?> ids = new();
	private static Int32 nextId = 1;
	private static Array<dynamic> queue = [];
	private static dynamic token = null!;
	private static Boolean started = false;
	private static Int32 run = 0;
	private static Task? restarting = null;
	private static MutationObserver? observer = null;
	private static Double lastActivity = 0;
	private static Double lastMove = 0;
	private static String lastUrl = location.href;
	private static readonly Map<EventTarget, Int32> scrollTimers = new();
	private static readonly WeakMap<EventTarget, dynamic> lastValues = new();

	// Serialization

	private static readonly Set<String> skippedTags = new(["SCRIPT", "NOSCRIPT", "TEMPLATE"]);

	private static Int32? idOf(Node node) {
		var id = ids.get(node);

		if (id == null) {
			id = nextId++;
			ids.set(node, id);
		}

		return id;
	}

	private static Boolean isRecorded(Node node) {
		return node.nodeType == Node.TEXT_NODE || (node.nodeType == Node.ELEMENT_NODE && !skippedTags.has(((Element)node).tagName));
	}

	private static Boolean isNeverRecorded(Element element) {
		var type = (element.getAttribute("type") ?? "").toLowerCase();
		var autocomplete = (element.getAttribute("autocomplete") ?? "").toLowerCase();

		return type == "password" || type == "hidden" || autocomplete.startsWith("cc-");
	}

	private static String maskValue(Element element, String value) {
		if (isNeverRecorded(element)) {
			return "";
		}

		return element.closest(".wv-record") != null ? value : "*".repeat(value.length);
	}

	private static String maskText(Node node, String text) {
		var parent = node.parentElement;

		if (parent?.tagName == "TEXTAREA" && parent.closest(".wv-mask") == null) {
			return maskValue(parent, text);
		}

		var isTyped = ((HTMLElement?)parent)?.isContentEditable == true && parent!.closest(".wv-record") == null;

		return isTyped || parent?.closest(".wv-mask") != null ? text.replace(new RegExp("\\S", "g"), "*") : text;
	}

	private static String? attributeValue(Element element, String name, String? value) {
		if (name == "value" && (element.tagName == "INPUT" || element.tagName == "TEXTAREA")) {
			return maskValue(element, value!);
		}

		// Addresses are made absolute so the replay loads the same files from the admin page.
		if ((name == "src" || name == "href") && value != null && value != "" && !value.startsWith("#") && !value.startsWith("javascript:")) {
			try {
				return new URL(value, document.baseURI).href;
			} catch {
				return value;
			}
		}

		return value;
	}

	// A field's checked and value attributes only hold its starting state. What the visitor sees is in the
	// properties, which frameworks set without touching (or while rewriting) the attributes.
	private static String? currentAttribute(Element element, String name) {
		dynamic field = element;

		if (name == "checked" && element.tagName == "INPUT" && (field.type == "checkbox" || field.type == "radio")) {
			return field.@checked ? "" : null;
		}

		if (name == "value" && (element.tagName == "INPUT" || element.tagName == "TEXTAREA")) {
			return maskValue(element, field.value);
		}

		var value = element.getAttribute(name);

		return value == null ? null : attributeValue(element, name, value);
	}

	private static dynamic serializeAttributes(Element element) {
		dynamic attributes = new { };
		dynamic field = element;

		foreach (var attribute in element.attributes) {
			if (!attribute.name.startsWith("on")) {
				attributes[attribute.name] = attributeValue(element, attribute.name, attribute.value);
			}
		}

		if (element.tagName == "INPUT" && (field.type == "checkbox" || field.type == "radio")) {
			if (field.@checked) {
				attributes.@checked = "";
			} else {
				Reflect.deleteProperty(attributes, "checked");
			}
		} else if (element.tagName == "INPUT" || element.tagName == "TEXTAREA") {
			attributes.value = maskValue(element, field.value);
		}

		return attributes;
	}

	private static Array<dynamic> serialize(Node node) {
		var id = idOf(node);

		if (node.nodeType == Node.TEXT_NODE) {
			return [id, 3, maskText(node, node.textContent!)];
		}

		var element = (Element)node;
		var tag = element.tagName.toLowerCase();

		if (element.classList.contains("wv-block")) {
			var box = element.getBoundingClientRect();
			dynamic blocked = new { };

			blocked["data-wv-block"] = "";
			blocked.style = $"width:{box.width}px;height:{box.height}px";

			return [id, 1, tag, blocked, (Array<dynamic>)[]];
		}

		Array<dynamic> children = [];

		foreach (var child in node.childNodes) {
			if (isRecorded(child)) {
				children.push(serialize(child));
			}
		}

		return [id, 1, tag, serializeAttributes(element), children];
	}

	// Sending

	// Timers, tags and requests that outlive a stop still end up here, so this is where nothing gets past it.
	private static void push(Array<dynamic> @event) {
		if (!started) {
			return;
		}

		queue.push(@event);

		if (queue.length >= flushSize) {
			flush();
		}
	}

	private static void remember() {
		try {
			sessionStorage.setItem(storageKey, JSON.stringify(new { token = token, last = lastActivity }));
		} catch {
		}
	}

	private static dynamic resume() {
		try {
			var saved = JSON.parse(sessionStorage.getItem(storageKey)!);

			if (saved && Date.now() - saved.last < idleTimeout) {
				return saved;
			}
		} catch {
		}

		return null!;
	}

	private static async Task<dynamic> createSession() {
		var response = await fetch($"{endpoint}/sessions", new RequestInit { method = "POST" });

		if (response.status != 200) {
			return null!;
		}

		return (await response.json()).token;
	}

	private static async Task<Object> compress(String json) {
		if (!Reflect.has(window, "CompressionStream")) {
			return json;
		}

		var stream = new Blob([json]).stream().pipeThrough(new CompressionStream("gzip"));

		return await new Response(stream).blob();
	}

	private static async Task flush() {
		if (!token || queue.length == 0 || restarting != null) {
			return;
		}

		var batch = queue;
		var url = $"{endpoint}/sessions/{encodeURIComponent(token)}/events";

		queue = [];
		remember();

		try {
			var response = await fetch(url, new RequestInit { method = "POST", body = await compress(JSON.stringify(batch)) });

			if (response.status == 410) {
				restart();
			}
		} catch {
		}
	}

	// The page may be gone before compression finishes, so the last batch goes out as plain JSON.
	private static void flushOnLeave() {
		if (!token || queue.length == 0) {
			return;
		}

		var url = $"{endpoint}/sessions/{encodeURIComponent(token)}/events";

		navigator.sendBeacon(url, new Blob([JSON.stringify(queue)], new BlobPropertyBag { type = "application/json" }));
		queue = [];
		remember();
	}

	// Sessions

	private static void snapshot() {
		push([0, Date.now(), location.href, innerWidth, innerHeight, serialize(document.documentElement)]);

		if (scrollX != 0 || scrollY != 0) {
			push([4, Date.now(), 0, scrollX, scrollY]);
		}
	}

	private static async Task restart() {
		if (restarting != null) {
			await restarting;
			return;
		}

		async Task reset() {
			queue = [];
			token = await createSession();
			lastActivity = Date.now();
			remember();
		}

		restarting = reset();

		await restarting;
		restarting = null;

		if (token) {
			snapshot();
		} else {
			stop();
		}
	}

	// Called before every visitor action: after a long pause the next action belongs to a new session.
	private static void activity() {
		var now = Date.now();

		if (now - lastActivity > idleTimeout) {
			lastActivity = now;
			restart();
			return;
		}

		lastActivity = now;
	}

	// Mutations

	private static Boolean hasAddedAncestor(Node node, Set<Node> added) {
		for (var parent = node.parentNode; parent != null; parent = parent.parentNode) {
			if (added.has(parent)) {
				return true;
			}
		}

		return false;
	}

	private static Int32? nextKnownSibling(Node node) {
		for (var sibling = node.nextSibling; sibling != null; sibling = sibling.nextSibling) {
			if (ids.has(sibling)) {
				return ids.get(sibling);
			}
		}

		return null;
	}

	private static Boolean isInside(Node node, Array<Node> roots) {
		return roots.some(root => {
			return root == node || root.contains(node);
		});
	}

	private static void onMutations(MutationRecord[] records) {
		var added = new Set<Node>();
		var removed = new Set<Node>();
		var attributes = new Map<Element, Set<String>>();
		var texts = new Map<Node, Boolean>();

		foreach (var record in records) {
			if (record.type == "childList") {
				foreach (var node in record.removedNodes) {
					removed.add(node);
				}

				foreach (var node in record.addedNodes) {
					added.add(node);
				}
			} else if (record.type == "attributes") {
				var target = (Element)record.target;

				attributes.set(target, (attributes.get(target) ?? new Set<String>()).add(record.attributeName!));
			} else if (record.type == "characterData") {
				texts.set(record.target, true);
			}
		}

		// A node removed and added again in the same batch was moved; it is sent as an add with its old id.
		Array<dynamic> removes = [];

		foreach (var node in removed) {
			if (ids.has(node) && !document.contains(node)) {
				removes.push(ids.get(node));
			}
		}

		// Only the topmost new nodes are sent, each with its whole subtree. They are sent last to first so
		// that every node's next sibling already has an id by the time the node itself is sent.
		var roots = ((Array<Node>)[.. added])
			.filter(node => {
				return isRecorded(node) && document.contains(node) && ids.has(node.parentNode!) && !(node.parentNode is Element && ((Element)node.parentNode).closest(".wv-block") != null) && !hasAddedAncestor(node, added);
			})
			.sort((a, b) => {
				return (a.compareDocumentPosition(b) & Node.DOCUMENT_POSITION_FOLLOWING) != 0 ? 1 : -1;
			});

		var adds = roots.map<Array<dynamic>>(node => {
			return [ids.get(node.parentNode!), nextKnownSibling(node), serialize(node)];
		});

		Array<dynamic> attributeChanges = [];

		foreach (var (element, names) in attributes) {
			if (!ids.has(element) || !document.contains(element) || isInside(element, roots)) {
				continue;
			}

			foreach (var name in names) {
				if (!name.startsWith("on")) {
					attributeChanges.push((Array<dynamic>)[ids.get(element), name, currentAttribute(element, name)]);
				}
			}
		}

		Array<dynamic> textChanges = [];

		foreach (var node in texts.keys()) {
			if (ids.has(node) && document.contains(node) && !isInside(node, roots)) {
				textChanges.push((Array<dynamic>)[ids.get(node), maskText(node, node.textContent!)]);
			}
		}

		if (removes.length > 0 || adds.length > 0 || attributeChanges.length > 0 || textChanges.length > 0) {
			push([1, Date.now(), removes, adds, attributeChanges, textChanges]);
		}
	}

	// Visitor actions

	private static void onMouseMove(dynamic @event) {
		var now = Date.now();

		if (now - lastMove < moveInterval) {
			return;
		}

		lastMove = now;
		activity();

		var point = @event.touches ? @event.touches[0] : @event;

		if (point) {
			push([2, now, point.clientX, point.clientY]);
		}
	}

	private static void onClick(MouseEvent @event) {
		activity();
		push([3, Date.now(), @event.clientX, @event.clientY, ids.get(@event.target!) ?? null]);
	}

	private static void sendScroll(EventTarget target) {
		scrollTimers.delete(target);

		if (target == document) {
			push([4, Date.now(), 0, scrollX, scrollY]);
		} else if (ids.has(target)) {
			push([4, Date.now(), ids.get(target), ((Element)target).scrollLeft, ((Element)target).scrollTop]);
		}
	}

	private static void onScroll(Event @event) {
		activity();

		if (!scrollTimers.has(@event.target!)) {
			scrollTimers.set(@event.target!, setTimeout(() => {
				sendScroll(@event.target!);
			}, scrollInterval));
		}
	}

	private static void onResize() {
		activity();
		push([5, Date.now(), innerWidth, innerHeight]);
	}

	private static void onInput(Event @event) {
		dynamic element = @event.target!;

		if (!ids.has(element) || element.closest(".wv-ignore")) {
			return;
		}

		var isToggle = element.type == "checkbox" || element.type == "radio";
		var value = isToggle ? element.@checked : maskValue(element, element.value ?? "");

		// Most fields fire both input and change for the same edit.
		if (lastValues.get(element) == value) {
			return;
		}

		lastValues.set(element, value);
		activity();
		push([6, Date.now(), ids.get(element), value]);
	}

	private static void onNavigation() {
		if (!started || location.href == lastUrl) {
			return;
		}

		lastUrl = location.href;
		activity();
		push([7, Date.now(), location.href]);
	}

	private static void onError(dynamic @event) {
		push([9, Date.now(), $"{@event.message || @event.reason || "Error"}"]);
	}

	private static void onHidden() {
		if (document.visibilityState == "hidden") {
			flushOnLeave();
		}
	}

	// C# has no this or arguments inside a function, so the original is called on history with the three
	// arguments pushState and replaceState take.
	private static void patchHistory(String name) {
		var original = ((dynamic)history)[name];

		((dynamic)history)[name] = (Func<dynamic, String, String?, dynamic>)((data, unused, url) => {
			var result = original.call(history, data, unused, url);

			onNavigation();

			return result;
		});
	}

	// Lifecycle

	private static readonly Array<(EventTarget, String, Delegate)> listeners = [
		(document, "mousemove", onMouseMove),
		(document, "touchmove", onMouseMove),
		(document, "click", onClick),
		(document, "scroll", onScroll),
		(document, "input", onInput),
		(document, "change", onInput),
		(document, "visibilitychange", onHidden),
		(window, "resize", onResize),
		(window, "popstate", onNavigation),
		(window, "error", onError),
		(window, "unhandledrejection", onError),
		(window, "pagehide", flushOnLeave),
	];

	private static Int32? flushTimer = null;

	private static async Task start() {
		if (started) {
			return;
		}

		started = true;

		var current = ++run;
		var saved = resume();
		var created = saved ? saved.token : await createSession();

		// Stopped while the server was creating the session.
		if (current != run) {
			return;
		}

		token = created;
		lastActivity = Date.now();

		if (!token) {
			started = false;
			queue = [];
			return;
		}

		remember();
		snapshot();

		observer = new MutationObserver(onMutations);
		observer.observe(document, new MutationObserverInit { childList = true, attributes = true, characterData = true, subtree = true });

		foreach (var (target, type, listener) in listeners) {
			target.addEventListener(type, listener, new AddEventListenerOptions { capture = true, passive = true });
		}

		flushTimer = setInterval(flush, flushInterval);
	}

	private static void stop() {
		if (!started) {
			return;
		}

		flushOnLeave();
		observer?.disconnect();

		foreach (var (target, type, listener) in listeners) {
			target.removeEventListener(type, listener, new EventListenerOptions { capture = true });
		}

		clearInterval(flushTimer);
		started = false;
		run++;
		queue = [];
		token = null!;
	}

	private static void tag(dynamic name) {
		push([8, Date.now(), $"{name}"]);
		flush();
	}

	static RecorderScript() {
		patchHistory("pushState");
		patchHistory("replaceState");

		((dynamic)window).BlazorifyWebvisor = new { start = (Delegate)start, stop = (Delegate)stop, tag = (Delegate)tag };

		if (script.dataset.autostart != "false") {
			start();
		}
	}
}
