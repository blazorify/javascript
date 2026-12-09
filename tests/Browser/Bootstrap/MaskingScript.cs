using System;
using System.Threading.Tasks;
using Blazorify.JavaScript;
using static Blazorify.JavaScript.Globals;
using Math = Blazorify.JavaScript.BuiltIns.Math;
using Object = Blazorify.JavaScript.BuiltIns.Object;

namespace Blazorify.JavaScript.Tests.Browser.Bootstrap;

/// <summary>
/// Blazorify.Bootstrap's <c>masking.js</c>, written in C#: it formats an input while the visitor types, as a
/// pattern, a number or a phone number. Each mask reads an entry (what was typed, without what the mask supplies)
/// and writes the text for it.
/// </summary>
[JavaScript]
public static partial class MaskingScript {

	private static Boolean isDigit(String character) {
		return new RegExp("^[0-9]$").test(character);
	}

	private static Boolean isLetter(String character) {
		return new RegExp("^\\p{L}$", "u").test(character);
	}

	// Code units, not code points: that is how C# and selectionStart count.
	private static Array<String> characters(String text) {
		return text.split("");
	}

	private static String readSlots(String text, Array<dynamic> slots) {
		var entry = "";
		var position = 0;

		foreach (var character in characters(text)) {
			var next = position;

			while (next < slots.length && slots[next].literal != null && slots[next].literal != character) {
				next++;
			}

			if (next >= slots.length) {
				continue;
			}

			if (slots[next].literal != null) {
				position = next + 1;
			} else if (fits(character, slots[next])) {
				entry += character;
				position = next + 1;
			}
		}

		return entry;
	}

	private static Boolean fits(String character, dynamic slot) {
		switch (slot.accepts) {
			case "digit":
				return isDigit(character);
			case "letter":
				return isLetter(character);
			default:
				return isDigit(character) || isLetter(character);
		}
	}

	public sealed class PatternMask {
		public Array<dynamic> slots;
		public Array<dynamic> open;

		public PatternMask(dynamic options) {
			this.slots = options.slots;
			this.open = ((Array<dynamic>)options.slots).filter(slot => slot.literal == null);
		}

		public String read(String text) {
			return readSlots(text, this.slots);
		}

		public String write(String entry) {
			var text = "";
			var index = 0;

			foreach (var slot in this.slots) {
				if (index >= entry.length) {
					break;
				}

				text += slot.literal ?? entry.charAt(index++);
			}

			return text;
		}

		// Which characters of a written text were entered, rather than supplied.
		public Array<Boolean> entered(String text) {
			return characters(text).map((_, index) => (Boolean)(this.slots[index].literal == null));
		}

		public dynamic insert(String before, String inserted, String after) {
			// A paste may carry the mask's own characters, digits included; a single key is always an entry.
			var pasted = inserted.length > 1 ? readSlots(inserted, this.slotsAfter(before.length)) : inserted;
			var added = "";

			foreach (var character in characters(pasted)) {
				var slot = this.open[before.length + added.length];

				if (slot && fits(character, slot)) {
					added += character;
				}
			}

			// Never push out what is already there to make room for what is coming in.
			dynamic best = null!;

			for (var length = added.length; length >= 0; length--) {
				var kept = this.keep(after, before.length + length);

				if (best == null || kept.length > best.kept.length) {
					best = new { length = length, kept = kept };
				}
			}

			return new { entry = before + added.slice(0, (Int32)best.length) + best.kept, caret = before.length + best.length };
		}

		public dynamic remove(String before, String after) {
			return new { entry = before + this.keep(after, before.length), caret = before.length };
		}

		private String keep(String text, Int32 offset) {
			var kept = "";

			foreach (var character in characters(text)) {
				var slot = this.open[offset + kept.length];

				if (slot && fits(character, slot)) {
					kept += character;
				}
			}

			return kept;
		}

		private Array<dynamic> slotsAfter(Int32 count) {
			if (count == 0) {
				return this.slots;
			}

			return this.slots.slice(this.slots.indexOf(this.open[count - 1]) + 1);
		}

		public (String, String) rejoin(String entry, String left, String right) {
			return (left, right);
		}

		public Boolean isZero() {
			return false;
		}
	}

	public sealed class NumberMask {
		public Double decimals;
		public String prefix;
		public String suffix;
		public String group;
		public String point;
		public Array<Int32?> groupSizes;

		public NumberMask(dynamic options) {
			Object.assign(this, options);
		}

		// What a previous text already held is kept, even where the mask would not let it be typed.
		public String read(String text, String previous = "") {
			var held = previous == "" ? "" : this.read(previous, Infinity);
			var dot = held.indexOf(".");

			return this.read(text, Math.max(this.decimals, dot < 0 ? 0 : held.length - dot - 1));
		}

		private String read(String text, Double decimals) {
			var body = text;

			foreach (var sign in (Array<String>)[this.prefix.trim(), this.suffix.trim()]) {
				if (sign != "") {
					body = body.replace(sign, () => "");
				}
			}

			var first = body.search(new RegExp("[0-9]"));
			var minus = body.search(new RegExp("[-−]"));
			var point = this.findPoint(body);
			var entry = minus >= 0 && (first < 0 || minus < first) ? "-" : "";

			for (var index = 0; index < body.length; index++) {
				if (index == point && decimals == 0) {
					break;
				}

				if (index == point) {
					entry += ".";
				} else if (isDigit(body.charAt(index))) {
					entry += body.charAt(index);
				}
			}

			var dot = entry.indexOf(".");

			return dot >= 0 ? entry.slice(0, dot + 1 + decimals) : entry;
		}

		public String write(String entry) {
			if (entry == "") {
				return "";
			}

			var negative = entry.charAt(0) == "-";
			var parts = (negative ? entry.slice(1) : entry).split(".");
			var digits = parts[0];
			var fraction = parts[1];
			var whole = "";
			var size = 0;
			var run = 0;

			for (var index = digits.length - 1; index >= 0; index--) {
				var limit = this.groupSizes.length == 0 ? 0 : this.groupSizes[Math.min(size, this.groupSizes.length - 1)];

				if (limit > 0 && run == limit) {
					whole = this.group + whole;
					size++;
					run = 0;
				}

				whole = digits.charAt(index) + whole;
				run++;
			}

			return (negative ? "-" : "") + this.prefix + whole + (fraction == undefined ? "" : this.point + fraction) + this.suffix;
		}

		public Array<Boolean> entered(String text) {
			var start = (text.charAt(0) == "-" ? 1 : 0) + this.prefix.length;
			var end = text.length - this.suffix.length;

			return characters(text).map((character, index) => {
				if (index == 0 && character == "-") {
					return true;
				}

				return index >= start && index < end && (isDigit(character) || character == this.point);
			});
		}

		public dynamic insert(String before, String inserted, String after) {
			Array<String?> keys = inserted.length > 1 ? characters(this.read(inserted)) : [this.key(inserted)];
			var left = before;
			var right = after;

			foreach (var key in keys) {
				if (key == "-") {
					if (left == "" && !right.startsWith("-")) {
						left = "-";
					}
				} else if (key == ".") {
					if (right.startsWith(".")) {
						left += ".";
						right = right.slice(1);
					} else if (this.decimals > 0 && !(left + right).includes(".") && right.length <= this.decimals) {
						left += left == "" || left == "-" ? "0." : ".";
					}
				} else if (key != null) {
					if (left == "" && right.startsWith("-")) {
						left = "-";
						right = right.slice(1);
					}

					var point = left.indexOf(".");

					if (point < 0 || left.length - point - 1 + right.length < this.decimals) {
						left = left.replace(new RegExp("^(-?)0+$"), "$1") + key;
					}
				}
			}

			return new { entry = left + right, caret = left.length };
		}

		public dynamic remove(String before, String after) {
			return new { entry = before + after, caret = before.length };
		}

		// Without its point 1.50 would become 150.
		public (String, String) rejoin(String entry, String left, String right, Boolean? forward) {
			if (!entry.includes(".") || (left + right).includes(".") || right == "") {
				return (left, right);
			}

			return forward == true ? ($"{left}.", right) : (left, $".{right}");
		}

		public Boolean isZero(String text) {
			return new RegExp("^-?[0.]+$").test(this.read(text));
		}

		// A keypad has one decimal key, whatever the culture writes.
		private String? key(String character) {
			if (isDigit(character)) {
				return character;
			}

			if (character == "-" || character == "−") {
				return "-";
			}

			if (character == this.point || ((character == "." || character == ",") && character != this.group)) {
				return ".";
			}

			return null;
		}

		private Int32 findPoint(String body) {
			var separators = characters(body).flatMap((character, index) => ((Array<String>)[".", ",", this.point]).includes(character) ? (Array<Int32>)[index] : []);

			if (separators.length == 0) {
				return -1;
			}

			var last = separators.at(-1);
			var count = separators.filter(index => body.charAt(index) == body.charAt(last)).length;

			if (count > 1) {
				return -1;
			}

			if (separators.length > 1 || body.charAt(last) == this.point) {
				return last;
			}

			var following = characters(body.slice(last)).filter(isDigit).length;

			return following == (this.groupSizes[0] ?? 3) ? -1 : last;
		}
	}

	// Every country's phone formats, from Google's libphonenumber; fetched once, by the first phone field.
	private static Promise<dynamic>? phones = null;

	private static Promise<dynamic> loadPhones() {
		phones ??= fetch(new URL("./phone-metadata.json", import.meta.url)).then(response => response.json()).then(data => data.territories);

		return phones;
	}

	private static Array<String?>? startsWith(String text, String pattern) {
		return new RegExp($"^(?:{pattern})").exec(text);
	}

	private static Boolean matchesAll(String text, String pattern) {
		return new RegExp($"^(?:{pattern})$").test(text);
	}

	// No calling code begins another, so the first one found is the only one.
	private static dynamic findByCode(Array<dynamic> territories, String digits) {
		for (var length = 1; length <= Math.min(3, digits.length); length++) {
			var code = digits.slice(0, length);
			var sharing = territories.filter(territory => territory.code == code);

			if (sharing.length > 0) {
				var number = digits.slice(length);
				var territory = sharing.find(territory => territory.leading && startsWith(number, territory.leading))
					?? sharing.find(territory => territory.detect && matchesAll(number, territory.detect))
					?? sharing.find(territory => territory.main)
					?? sharing[0];

				return new { territory = territory, number = number };
			}
		}

		return null!;
	}

	private static dynamic writePhone(Array<dynamic> territories, dynamic territory, String number, Boolean international, Boolean codeEntered) {
		var text = "";
		Array<Boolean> entered = [];

		if (international) {
			text = $"+{territory.code} ";
			entered.push([codeEntered, .. characters((String)territory.code).map(_ => codeEntered), false]);
		}

		var formats = ((Array<dynamic>)(territory.formats ?? territories.find(other => other.code == territory.code && other.main)?.formats ?? (Array<dynamic>)[]))
			.filter(format => !international || format.intl != "NA")
			.filter(format => !format.leading || startsWith(number, format.leading));

		var chosen = formats.find(format => matchesAll(number, format.pattern));
		var slots = chosen ? new RegExp($"^(?:{chosen.pattern})$").exec(number) : null;

		// A number still being typed takes the first format long enough to hold it, filled as far as it goes.
		if (!chosen) {
			foreach (var format in formats) {
				var template = startsWith("999999999999999", format.pattern.replace(new RegExp("\\[[^\\]]*\\]", "g"), "\\d"));

				if (template != null && template[0]!.length >= number.length) {
					chosen = format;
					slots = template;
					break;
				}
			}
		}

		if (!chosen || number == "") {
			return new { text = text + number, entered = (Array<Boolean>)[.. entered, .. characters(number).map(_ => true)] };
		}

		String pattern = international ? chosen.intl ?? chosen.format : chosen.format;

		if (!international && chosen.rule) {
			pattern = pattern.replace("$1", (String)chosen.rule.replace("$FG", "$1"));
		}

		var used = 0;
		var last = text.length;

		for (var index = 0; index < pattern.length && used < number.length; index++) {
			if (pattern.charAt(index) == "$" && isDigit(pattern.charAt(index + 1))) {
				var take = Math.min((slots![Number(pattern.charAt(index + 1))] ?? "").length, number.length - used);

				text += number.slice(used, used + take);
				entered.push([.. new Array<Boolean>(take).fill(true)]);
				used += take;
				last = text.length;
				index++;
			} else {
				text += pattern.charAt(index);
				entered.push(false);
			}
		}

		// The format's characters after the last digit typed wait for the next one.
		return new { text = text.slice(0, last), entered = entered.slice(0, last) };
	}

	// With a country, the entry is the national number, and the national prefix or "+" and calling code are the
	// mask's. A number typed with "+" is the visitor's own, written the way its calling code's country writes it.
	public sealed class PhoneMask {
		public static Int32 maxDigits = 17;

		public Array<dynamic> territories;
		public dynamic territory;
		public Boolean international;

		public PhoneMask(dynamic options, Array<dynamic> territories) {
			this.territories = territories;
			this.territory = territories.find(territory => territory.id == options.country) ?? null;
			this.international = options.international;
		}

		public String read(String text) {
			var digits = characters(text).filter(isDigit).slice(0, PhoneMask.maxDigits).join("");

			if (text.trimStart().startsWith("+")) {
				// Only the field's own "+373 " is the mask's; any other code was typed.
				return this.territory && this.international && digits.startsWith((String)this.territory.code)
					? digits.slice((Int32)this.territory.code.length)
					: $"+{digits}";
			}

			var prefix = this.territory?.prefixForParsing ?? this.territory?.prefix;
			Array<String?>? found = prefix ? startsWith(digits, prefix) : null;

			return found != null && found[0]!.length > 0 ? digits.slice(found[0]!.length) : digits;
		}

		public dynamic render(String entry) {
			if (entry == "") {
				return new { text = "", entered = (Array<Boolean>)[] };
			}

			if (entry.charAt(0) == "+") {
				var found = findByCode(this.territories, entry.slice(1));

				return found && found.number != ""
					? writePhone(this.territories, found.territory, found.number, true, true)
					: new { text = entry, entered = characters(entry).map(_ => true) };
			}

			return this.territory
				? writePhone(this.territories, this.territory, entry, this.international, false)
				: new { text = entry, entered = characters(entry).map(_ => true) };
		}

		public String write(String entry) {
			return this.render(entry).text;
		}

		public Array<Boolean> entered(String text) {
			return this.render(this.read(text)).entered;
		}

		public dynamic insert(String before, String inserted, String after) {
			Array<String> keys = inserted.length > 1 ? characters(this.read(inserted)) : [inserted];
			var left = before;

			foreach (var key in keys) {
				var count = characters(left + after).filter(isDigit).length;

				if (key == "+") {
					if (left == "" && !after.startsWith("+")) {
						left = "+";
					}
				} else if (isDigit(key) && count < PhoneMask.maxDigits) {
					left += key;
				}
			}

			// The national prefix typed into an empty field is the mask's, as the server reads it. Kept as an entered
			// digit, the field showed "0" while the server sent back "", and fast typing landed on the wrong text.
			if (before == "" && after == "" && !left.startsWith("+")) {
				left = this.read(left);
			}

			return new { entry = left + after, caret = left.length };
		}

		public dynamic remove(String before, String after) {
			return new { entry = before + after, caret = before.length };
		}

		public (String, String) rejoin(String entry, String left, String right) {
			return (left, right);
		}

		public Boolean isZero() {
			return false;
		}
	}

	public static async Task<dynamic> createMask(dynamic options) {
		if (options.kind == "phone") {
			return new PhoneMask(options, await loadPhones());
		}

		return options.kind == "number" ? (dynamic)new NumberMask(options) : new PatternMask(options);
	}

	// Works out what an edit did from the text before it, the text after it and the caret it left.
	public static dynamic edit(dynamic mask, String previous, String current, Int32 caret, String? inputType) {
		String known = mask.write(mask.read(previous, previous)) == previous ? previous : "";
		var end = Math.max(0, known.length - (current.length - caret));
		var start = 0;

		while (start < Math.min(end, caret) && known.charAt(start) == current.charAt(start)) {
			start++;
		}

		String entry = mask.read(known, known);
		Array<Boolean> entered = mask.entered(known);

		Int32 countTo(Double index) {
			return entered.slice(0, index).filter(x => x).length;
		}

		var inserted = known == "" ? current : current.slice(start, caret);
		var left = entry.slice(0, countTo(start));
		var right = known == "" ? "" : entry.slice(countTo(end));
		dynamic result = null!;

		if (inserted != "") {
			(left, right) = ((String, String))mask.rejoin(entry, left, right, false);
			result = mask.insert(left, inserted, right);
		} else {
			// Only the mask's own characters went, so take the entered one the visitor was aiming at.
			if (left.length + right.length == entry.length && inputType?.startsWith("delete") == true) {
				if (inputType.endsWith("Forward")) {
					right = right.slice(1);
				} else if (inputType.endsWith("Backward")) {
					left = left.slice(0, -1);
				}
			}

			(left, right) = ((String, String))mask.rejoin(entry, left, right, inputType?.endsWith("Forward"));
			result = mask.remove(left, right);
		}

		String text = mask.write(result.entry);
		var positions = ((Array<Boolean>)mask.entered(text)).flatMap((isEntered, index) => isEntered ? (Array<Int32?>)[index] : []);
		var position = result.caret > 0 ? positions[result.caret - 1] + 1 : positions[0] ?? text.length;

		return new { text = text, caret = position };
	}

	public static async Task<dynamic> attach(HTMLInputElement element, String options) {
		dynamic mask = await createMask(JSON.parse(options));
		var previous = element.value;
		var focused = false;
		var composing = false;
		var valueAtFocus = element.value;
		var changeFired = false;
		var controller = new AbortController();

		void listen(String name, Delegate listener) {
			element.addEventListener(name, listener, new AddEventListenerOptions { signal = controller.signal });
		}

		void apply(String? inputType) {
			var result = edit(mask, previous, element.value, element.selectionStart ?? element.value.length, inputType);

			if (element.value != result.text) {
				element.value = result.text;
			}

			if (document.activeElement == element) {
				element.setSelectionRange(result.caret, result.caret);
			}

			previous = result.text;
		}

		listen("beforeinput", (InputEvent @event) => {
			if (!composing) {
				previous = element.value;
			}
		});

		// Runs on the element, so before Blazor's listener on the document reads the value.
		listen("input", (InputEvent @event) => {
			// Letters still being composed, such as an accent waiting for its vowel, are not input yet.
			if (@event.isComposing && new RegExp("[^\\x00-\\x7f]").test(@event.data ?? "")) {
				composing = true;
				@event.stopPropagation();
				return;
			}

			composing = false;
			apply(@event.inputType);
		});

		listen("compositionend", () => {
			if (composing) {
				composing = false;
				element.dispatchEvent(new InputEvent("input", new InputEventInit { bubbles = true }));
			}
		});

		listen("focus", () => {
			focused = true;
			valueAtFocus = element.value;
			changeFired = false;
		});

		listen("change", () => {
			changeFired = true;
		});

		// WebKit takes the value a script last wrote as the one the visitor left, so a field whose last key was
		// rewritten ("5" shown as "$5") never fires change. The server completes the number on change.
		listen("blur", () => {
			if (!changeFired && element.value != valueAtFocus) {
				element.dispatchEvent(new Event("change", new EventInit { bubbles = true }));
			}
		});

		// A zero has no room left to type into, so the first click offers to replace it.
		listen("click", () => {
			if (focused && mask.isZero(element.value)) {
				element.select();
			}

			focused = false;
		});

		return new {
			update = (Func<String, Task>)(async (String newOptions) => {
				mask = await createMask(JSON.parse(newOptions));
				previous = element.value;
			}),
			dispose = (Action)(() => controller.abort()),
		};
	}
}
