using Microsoft.Playwright;
using Xunit;

namespace Blazorify.JavaScript.Tests.Browser.Webvisor;

/// <summary>
/// Records one visit with Webvisor's own <c>recorder.js</c> and with <see cref="RecorderScript"/>, in a real browser,
/// and requires both to send the server exactly the same batches, and to leave the same session in storage, with
/// no error.
/// </summary>
public sealed class RecorderScriptTests : IClassFixture<BrowserFixture> {
	private const String Address = "https://blazorify.test/recorder";

	// The clock is held still so both scripts stamp the same times, and the server is answered in the page: the
	// session is created, every batch is unzipped and kept, and the beacon sent on stop is kept as it is. A busy
	// browser sometimes moves the mouse on its own; with the clock held still that move would throttle away the
	// scenario's, in one run only, so only the scenario's moves reach the recorders.
	private const String Server = """
		Date.now = () => 1000;
		window.addEventListener('mousemove', event => {
			if (event.isTrusted) {
				event.stopImmediatePropagation();
			}
		}, true);
		window.sent = [];
		window.fetch = async (url, init) => {
			if (url.endsWith('/sessions')) {
				return new Response('{"token":"t 1"}', { status: 200 });
			}
			const body = typeof init.body === 'string' ? init.body : await new Response(init.body.stream().pipeThrough(new DecompressionStream('gzip'))).text();
			window.sent.push(['fetch', url, JSON.parse(body)]);
			return new Response('', { status: 200 });
		};
		navigator.sendBeacon = (url, blob) => {
			window.sent.push(['beacon', url, blob.type, blob.text()]);
			return true;
		};
		""";

	private const String Page = """
		<!DOCTYPE html>
		<html><head><title>Recorder</title></head><body>
		<h1 id="title" onclick="void 0">Shop</h1>
		<a id="home" href="/home">Home</a>
		<a id="anchor" href="#top">Top</a>
		<input id="email" value="ana@example.test">
		<input id="city" class="wv-record">
		<input id="password" type="password" value="secret">
		<input id="card" autocomplete="cc-number">
		<input id="gift" type="checkbox" checked>
		<textarea id="note">typed note</textarea>
		<textarea id="open" class="wv-record">kept note</textarea>
		<div id="editable" contenteditable>my words</div>
		<p class="wv-mask">Masked text</p>
		<div id="blocked" class="wv-block" style="width: 30px; height: 20px">hidden</div>
		<div id="ignored" class="wv-ignore"><input id="quiet"></div>
		<div id="list" style="height: 20px; overflow: auto"><p style="height: 200px">long</p></div>
		<script>void 'not recorded';</script>
		<template><p>not recorded</p></template>
		<script src="/recorder.js" data-endpoint="/wv" data-idle-timeout="1800000"></script>
		</body></html>
		""";

	private const String Scenario = """
		async () => {
			const frames = () => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
			const type = (id, value) => {
				const field = document.getElementById(id);
				field.value = value;
				field.dispatchEvent(new Event('input', { bubbles: true }));
				field.dispatchEvent(new Event('change', { bubbles: true }));
			};

			while (!window.BlazorifyWebvisor || !sessionStorage.getItem('blazorify-webvisor')) {
				await frames();
			}

			type('email', 'bob@example.test');
			type('city', 'Chisinau');
			type('password', 'hunter2');
			type('card', '4242');
			type('quiet', 'shh');
			document.getElementById('gift').click();
			document.getElementById('editable').firstChild.textContent = 'new words';
			document.dispatchEvent(new MouseEvent('mousemove', { clientX: 5, clientY: 6 }));

			const added = document.createElement('section');
			added.innerHTML = '<b id="bold">new</b><img src="pic.png"><a href="javascript:void 0">x</a>';
			// Both recorders capture the image's failed load as an error; awaiting it keeps that entry from landing
			// before or after the scroll depending on how busy the machine is.
			const failed = new Promise(resolve => added.querySelector('img').addEventListener('error', resolve));
			document.body.insertBefore(added, document.getElementById('list'));
			document.getElementById('title').setAttribute('class', 'big');
			document.getElementById('title').setAttribute('onmouseover', 'void 0');
			document.getElementById('home').setAttribute('href', '/away');
			document.getElementById('blocked').append('more');
			document.getElementById('anchor').remove();
			document.body.append(document.getElementById('title'));
			document.getElementById('note').firstChild.textContent = 'changed note';
			await failed;
			await frames();

			document.getElementById('list').scrollTop = 50;
			await new Promise(resolve => setTimeout(resolve, 300));
			history.pushState({}, '', '/recorder/next');
			history.replaceState({}, '', '/recorder/next');
			window.dispatchEvent(new ErrorEvent('error', { message: 'boom' }));
			BlazorifyWebvisor.tag('checkout');
			await new Promise(resolve => setTimeout(resolve, 100));

			document.getElementById('city').remove();
			await frames();
			BlazorifyWebvisor.stop();
			BlazorifyWebvisor.tag('after stop');
			await new Promise(resolve => setTimeout(resolve, 100));

			const sent = await Promise.all(window.sent.map(async entry => entry[0] === 'beacon' ? [entry[0], entry[1], entry[2], JSON.parse(await entry[3])] : entry));
			// The script's own names stay inside it: a page's scripts share one global scope.
			const leaked = ['queue', 'token', 'ids', 'start', 'flush', 'serialize'].filter(name => (0, eval)(`typeof ${name}`) !== 'undefined');

			return JSON.stringify({ sent, stored: sessionStorage.getItem('blazorify-webvisor'), leaked });
		}
		""";

	private readonly BrowserFixture fixture;

	public RecorderScriptTests(BrowserFixture fixture) {
		this.fixture = fixture;
	}

	/// <summary>
	/// A visit that types into every kind of field, masked, opted in and never recorded, clicks, moves, changes the
	/// page in every way a mutation can, scrolls, navigates, throws and tags, then stops: the port sends what Webvisor's
	/// own recorder sends, byte for byte, nothing after the stop, and no name of its own leaks into the page's scope.
	/// </summary>
	[Theory]
	[InlineData("chromium")]
	[InlineData("firefox")]
	[InlineData("webkit")]
	public async Task Recording_IsWhatTheOriginalSends(String engine) {
		var original = await this.Run(engine, File.ReadAllText(Original()));
		var port = await this.Run(engine, RecorderScript.Script);

		Assert.Contains("checkout", original);
		Assert.Contains("\"leaked\":[]", original);
		Assert.Equal(original, port);
	}

	private async Task<String> Run(String engine, String script) {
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
		await page.AddInitScriptAsync(Server);
		await page.RouteAsync("https://blazorify.test/**", async route => {
			if (route.Request.Url.EndsWith("/recorder.js")) {
				await route.FulfillAsync(new() { ContentType = "text/javascript", Body = script });
			} else {
				await route.FulfillAsync(new() { ContentType = "text/html", Body = Page });
			}
		});
		await page.GotoAsync(Address);

		var sent = await page.EvaluateAsync<String>(Scenario);

		await context.CloseAsync();
		Assert.Empty(errors.Where(error => {
			return error != "boom";
		}));

		return sent;
	}

	private static String Original() {
		return Path.Combine(WebvisorRepository.Path, "src", "Resources", "Scripts", "recorder.js");
	}
}
