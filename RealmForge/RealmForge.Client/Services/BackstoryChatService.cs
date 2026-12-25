using Microsoft.JSInterop;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	The language model of the backstory assistant, running in this browser (wwwroot/js/backstory.js, WebLLM on WebGPU):
	///	no tokens to run out of and nothing to pay. The model is downloaded only when the player asks for it, once.
	///	</summary>
	public sealed class BackstoryChatService
	{
		private readonly IJSRuntime _js;

		public BackstoryChatService(IJSRuntime js)
		{
			_js = js;
		}

		///	<summary>
		///	What this device can do: WebGPU, the model that fits it, its size, whether it is already downloaded; why there is
		///	no model (Reason: nowebgpu, noadapter, test, error); the space the browser still grants (FreeMb, -1 unknown),
		///	a metered or slow connection, the memory (MemoryGb, 0 unknown).
		///	</summary>
		public sealed record Support(bool WebGpu, bool F16, string? Model, int SizeMb, bool Cached,
			string? Reason = null, int FreeMb = -1, bool Metered = false, double MemoryGb = 0);

		///	<summary>What the browser supports for the local model (WebGPU, memory, space).</summary>
		public async Task<Support> SupportAsync()
		{
			try
			{
				return await _js.InvokeAsync<Support>("rfStory.support");
			}
			catch (JSException)
			{
				return new Support(false, false, null, 0, false, "error");
			}
		}

		///	<summary>Downloads and starts the local model, reporting the progress to the listener.</summary>
		public async Task<bool> LoadAsync(string model, object listener)
		{
			try
			{
				return await _js.InvokeAsync<bool>("rfStory.load", TimeSpan.FromMinutes(30), model, listener);
			}
			catch (Exception ex) when (ex is JSException or TaskCanceledException)
			{
				return false;
			}
		}

		//	The answer arrives in pieces through the listener's Chunk method
		public async Task<bool> ChatAsync(IEnumerable<BackstoryPrompt.Message> messages, object listener, int maxTokens = 400)
		{
			try
			{
				var payload = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray();
				return await _js.InvokeAsync<bool>("rfStory.chat", TimeSpan.FromMinutes(5), payload, listener, maxTokens);
			}
			catch (Exception ex) when (ex is JSException or TaskCanceledException)
			{
				return false;
			}
		}

		///	<summary>Stops the answer being written.</summary>
		public async Task StopAsync()
		{
			try
			{
				await _js.InvokeVoidAsync("rfStory.stop");
			}
			catch (JSException)
			{
			}
		}

		//	Reads a text aloud with the browser's voices (false when it has none)
		public async Task<bool> SpeakAsync(string text, LanguageCode language)
		{
			try
			{
				return await _js.InvokeAsync<bool>("rfStory.speak", text, language == LanguageCode.It ? "it" : "en");
			}
			catch (JSException)
			{
				return false;
			}
		}

		///	<summary>Silences the reading aloud.</summary>
		public async Task HushAsync()
		{
			try
			{
				await _js.InvokeVoidAsync("rfStory.hush");
			}
			catch (JSException)
			{
			}
		}

		///	<summary>Removes the downloaded model from the browser.</summary>
		public async Task<bool> RemoveAsync(string model)
		{
			try
			{
				return await _js.InvokeAsync<bool>("rfStory.remove", model);
			}
			catch (JSException)
			{
				return false;
			}
		}
	}
}
