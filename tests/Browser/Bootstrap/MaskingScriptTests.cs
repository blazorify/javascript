using System.Text.Json;
using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser.Bootstrap;

/// <summary>
/// Runs Bootstrap's own <c>masking.js</c> and <see cref="MaskingScript"/> in a real browser: every mask reads and
/// writes the same texts, and fields they are attached to end up with the same text and caret after every key, paste,
/// composition and click, with no error.
/// </summary>
public sealed class MaskingScriptTests : IClassFixture<BrowserFixture> {
	private const String Address = "https://blazorify.test/masking";

	private const String Page = """
		<!DOCTYPE html>
		<html><head><title>Masking</title></head><body></body></html>
		""";

	// The masks the server sends: patterns, amounts in four cultures and phones with and without a country.
	private static readonly Dictionary<String, String> masks = new() {
		["phone"] = Pattern("(000) 000-0000"),
		["intl"] = Pattern("+1 (000) 000-0000"),
		["code"] = Pattern("LLL-000"),
		["any"] = Pattern("AAA-A"),
		["us"] = Number("$", "", ",", ".", [3], 2),
		["de"] = Number("", " €", ".", ",", [3], 2),
		["in"] = Number("₹", "", ",", ".", [3, 2], 2),
		["yen"] = Number("￥", "", ",", ".", [3], 0),
		["md"] = Phone("MD", false),
		["mdIntl"] = Phone("MD", true),
		["usPhone"] = Phone("US", false),
		["usIntl"] = Phone("US", true),
		["gb"] = Phone("GB", false),
		["anywhere"] = Phone(null, false),
	};

	private static readonly String[] texts = [
		"", "5", "555", "5551234567", "555-123-4567", "(555) 123-4567", "55512345678", "abc", "abc123", "a1b2c3", "ășț",
		"+1 555 123 4567", "0.5", "-5", "-", "1234.56", "$1,234.", "1,234", "1234,56", "1.234,56", "1.234.567", "1.239",
		"$000", "-1.234,5 €", "1234567.5", "069123456", "0691 23 456", "+373 691 23 456", "+40 712 345 678",
		"02079460958", "+", "+14165550123", "+1555123", "5551234", "+3736912345678901234567", "١٢٣٤",
	];

	// Typed key by key into the field. A word in braces is a key, [text] is pasted, anything else is typed.
	private static readonly (String Mask, String Keys)[] typing = [
		("us", "1234.56"),
		("us", ".5"),
		("us", "05"),
		("us", "-5"),
		("us", "1.2.3"),
		("us", "1234{Backspace}"),
		("us", "1234{ArrowLeft}{ArrowLeft}{ArrowLeft}{Backspace}"),
		("us", "1234{ArrowLeft}{ArrowLeft}{ArrowLeft}9"),
		("us", "1000{Home}{ArrowRight}{Delete}2"),
		("us", "1.50{ArrowLeft}{ArrowLeft}{Backspace}"),
		("us", "1.50{ArrowLeft}{ArrowLeft}{ArrowLeft}{Delete}"),
		("us", "12345{Control+a}7"),
		("us", "[1.234,56]"),
		("de", "1234,56{End}{Backspace}"),
		("in", "1234567.5"),
		("yen", "1234.5{Home}9"),
		("phone", "5551234567{Home}{ArrowRight}{ArrowRight}{Delete}"),
		("phone", "555123{Home}{ArrowRight}{ArrowRight}{ArrowRight}9"),
		("phone", "[555-123-4567]"),
		("intl", "[+1 555 123 4567]"),
		("code", "1a2b3c4"),
		("any", "a1b2{Backspace}{Backspace}"),
		("md", "069123456{Backspace}"),
		("mdIntl", "69123456{Home}{Delete}"),
		("usPhone", "5551234567"),
		("gb", "02079460958"),
		("anywhere", "+37369123456{Backspace}"),
		("anywhere", "[+1 416 555 0123]"),
	];

	private const String Load = """
		async () => {
			window.masking = await import('/masking.js');
		}
		""";

	private const String Reads = """
		async ([masks, texts]) => {
			const results = {};
			for (const [name, options] of Object.entries(masks)) {
				const mask = await masking.createMask(JSON.parse(options));
				results[name] = texts.map(text => {
					const entry = mask.read(text);
					const written = mask.write(entry);
					return [entry, written, mask.entered(written), mask.read(text, written), mask.isZero(text)];
				});
			}
			return JSON.stringify(results);
		}
		""";

	private const String Attach = """
		async ([id, options]) => {
			const input = document.createElement('input');
			input.id = id;
			document.body.append(input);
			window.handles ??= {};
			window.handles[id] = await masking.attach(input, options);
		}
		""";

	private const String Shown = """
		id => {
			const e = document.getElementById(id);
			return e.value.slice(0, e.selectionStart) + '|' + e.value.slice(e.selectionStart, e.selectionEnd) + '|' + e.value.slice(e.selectionEnd);
		}
		""";

	// An accent waiting for its letter is held back from the page; the letter it ends in arrives as one input.
	private const String Composing = """
		async ([id]) => {
			const input = document.getElementById(id);
			let reached = 0;
			document.addEventListener('input', () => reached++);
			input.focus();
			input.value = 'ab´';
			input.dispatchEvent(new InputEvent('input', { bubbles: true, isComposing: true, data: '´', inputType: 'insertCompositionText' }));
			const held = [input.value, reached];
			input.value = 'abé';
			input.dispatchEvent(new CompositionEvent('compositionend', { data: 'é' }));
			return JSON.stringify([held, input.value, reached]);
		}
		""";

	private readonly BrowserFixture fixture;

	public MaskingScriptTests(BrowserFixture fixture) {
		this.fixture = fixture;
	}

	/// <summary>
	/// Every mask reads every text, from Bootstrap's own mask cases, to the same entry, writes it the same way, marks the
	/// same characters as entered and finds the same zeros as Bootstrap's script.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Masks_ReadAndWriteWhatTheOriginalDoes(String engine) {
		var original = await this.Run(engine, Original(), page => {
			return page.EvaluateAsync<String>(Reads, new Object[] { masks, texts });
		});
		var port = await this.Run(engine, MaskingScript.Script, page => {
			return page.EvaluateAsync<String>(Reads, new Object[] { masks, texts });
		});

		Assert.Contains("\"0691 23 456\"", original);
		Assert.Equal(original, port);
	}

	/// <summary>
	/// Typing, deleting either way, moving the caret, selecting all and pasting into amounts, patterns and phones
	/// leaves the field with the same text and caret after every key; so does an update to another culture, and once
	/// disposed the field is left alone. A composed letter is held back until it is finished, a click into a zero
	/// selects it, and leaving a field reports a change once when its value changed, which WebKit does not on its own.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Fields_TypeAsTheOriginalTypes(String engine) {
		var original = await this.Run(engine, Original(), Type);
		var port = await this.Run(engine, MaskingScript.Script, Type);

		Assert.Contains("$1,234.56|", original);
		Assert.Equal(original, port);
	}

	private static async Task<String> Type(IPage page) {
		var steps = new List<String>();

		foreach (var (index, (mask, keys)) in typing.Index()) {
			var id = $"field{index}";

			await page.EvaluateAsync(Attach, new Object[] { id, masks[mask] });
			await page.Locator($"#{id}").ClickAsync();

			foreach (var part in keys.Split('{', '}', '[', ']')) {
				if (part.Length > 1 && keys.Contains($"{{{part}}}", StringComparison.Ordinal)) {
					await page.Keyboard.PressAsync(part);
				} else if (part.Length > 0 && keys.Contains($"[{part}]", StringComparison.Ordinal)) {
					await page.Keyboard.InsertTextAsync(part);
				} else {
					foreach (var character in part) {
						await page.Keyboard.TypeAsync(character.ToString());
						steps.Add($"{mask} {keys} {character}: {await page.EvaluateAsync<String>(Shown, id)}");
					}

					continue;
				}

				steps.Add($"{mask} {keys} {part}: {await page.EvaluateAsync<String>(Shown, id)}");
			}
		}

		await page.EvaluateAsync(Attach, new Object[] { "swap", masks["us"] });
		await page.Locator("#swap").ClickAsync();
		await page.Keyboard.TypeAsync("1234.5");
		await page.EvaluateAsync("options => handles.swap.update(options)", masks["de"]);
		await page.Keyboard.PressAsync("Control+a");
		await page.Keyboard.TypeAsync("9876,5");
		steps.Add($"updated: {await page.EvaluateAsync<String>(Shown, "swap")}");
		await page.EvaluateAsync("() => handles.swap.dispose()");
		await page.Keyboard.TypeAsync("x1");
		steps.Add($"disposed: {await page.EvaluateAsync<String>(Shown, "swap")}");

		await page.EvaluateAsync(Attach, new Object[] { "accent", masks["any"] });
		steps.Add($"composed: {await page.EvaluateAsync<String>(Composing, new Object[] { "accent" })}");

		await page.EvaluateAsync(Attach, new Object[] { "zero", masks["us"] });
		await page.Locator("#zero").ClickAsync();
		await page.Keyboard.TypeAsync("0");
		await page.Locator("body").ClickAsync(new LocatorClickOptions { Position = new Position { X = 1, Y = 1 } });
		await page.Locator("#zero").ClickAsync();
		steps.Add($"zero clicked: {await page.EvaluateAsync<String>(Shown, "zero")}");

		// Leaving a field reports one change when its value changed, whether the browser fires it or not.
		await page.EvaluateAsync(Attach, new Object[] { "left", masks["us"] });
		await page.EvaluateAsync("() => { window.changes = 0; document.addEventListener('change', () => changes++); }");
		await page.Locator("#left").ClickAsync();
		await page.Keyboard.TypeAsync("5");
		await page.Keyboard.PressAsync("Tab");
		steps.Add($"left after typing: {await page.EvaluateAsync<Int32>("() => changes")}");
		await page.Locator("#left").FocusAsync();
		await page.EvaluateAsync("() => { document.getElementById('left').value = '$7'; document.getElementById('left').blur(); }");
		steps.Add($"left after a script wrote it: {await page.EvaluateAsync<Int32>("() => changes")}");
		await page.Locator("#left").FocusAsync();
		await page.EvaluateAsync("() => document.getElementById('left').blur()");
		steps.Add($"left unchanged: {await page.EvaluateAsync<Int32>("() => changes")}");

		return String.Join('\n', steps);
	}

	private async Task<String> Run(String engine, String script, Func<IPage, Task<String>> scenario) {
		var browser = await this.fixture.Browser(engine);
		var context = await browser.NewContextAsync();
		var page = await context.NewPageAsync();
		var errors = new List<String>();

		page.PageError += (sender, error) => {
			errors.Add(error);
		};
		page.Console += (sender, message) => {
			if (message.Type == "error") {
				errors.Add(message.Text);
			}
		};
		await page.RouteAsync("https://blazorify.test/**", async route => {
			if (route.Request.Url.EndsWith("/masking.js")) {
				await route.FulfillAsync(new() { ContentType = "text/javascript", Body = script });
			} else if (route.Request.Url.EndsWith("/phone-metadata.json")) {
				await route.FulfillAsync(new() { ContentType = "application/json", Path = System.IO.Path.Combine(BootstrapRepository.Path, "src", "Resources", "Phone", "phone-metadata.json") });
			} else {
				await route.FulfillAsync(new() { ContentType = "text/html", Body = Page });
			}
		});
		await page.GotoAsync(Address);
		await page.EvaluateAsync(Load);

		var result = await scenario(page);

		await context.CloseAsync();
		Assert.Empty(errors);

		return result;
	}

	private static String Original() {
		return File.ReadAllText(System.IO.Path.Combine(BootstrapRepository.Path, "src", "Resources", "Scripts", "masking.js"));
	}

	private static String Pattern(String mask) {
		return JsonSerializer.Serialize(new {
			kind = "pattern",
			slots = mask.Select(character => {
				return character switch {
					'0' => new { accepts = "digit", literal = (String?)null },
					'L' => new { accepts = "letter", literal = (String?)null },
					'A' => new { accepts = "any", literal = (String?)null },
					_ => new { accepts = "any", literal = (String?)character.ToString() },
				};
			}),
		});
	}

	private static String Number(String prefix, String suffix, String group, String point, Int32[] groupSizes, Int32 decimals) {
		return JsonSerializer.Serialize(new { kind = "number", prefix, suffix, group, point, groupSizes, decimals });
	}

	private static String Phone(String? country, Boolean international) {
		return JsonSerializer.Serialize(new { kind = "phone", country, international });
	}
}
