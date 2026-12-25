using Microsoft.JSInterop;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Messages between the RealmForge tabs open in the same browser (BroadcastChannel, see index.html).
	///	A link from an e-mail always opens a new tab; that tab tells the others what happened so they update
	///	themselves, and then it can close itself.
	///	</summary>
	public class CrossTabService : IAsyncDisposable
	{
		//	The message of a tab that confirmed the e-mail address
		public const string EmailConfirmed = "email-confirmed";

		//	The message of a tab that came back to the front
		public const string TabVisible = "tab-visible";

		private readonly IJSRuntime _js;
		private DotNetObjectReference<CrossTabService>? _reference;

		public CrossTabService(IJSRuntime js)
		{
			_js = js;
		}

		///	<summary>
		///	Raised when another tab reports that the e-mail address was confirmed.
		///	</summary>
		public event Action? OnEmailConfirmed;

		///	<summary>
		///	Raised when the user comes back to this tab. Other tabs cannot always notify it (different browser
		///	profiles or private windows do not share messages), so pages waiting for a confirmation re-check.
		///	</summary>
		public event Action? OnTabVisible;

		///	<summary>Starts listening to the other tabs of the site.</summary>
		public async Task StartAsync()
		{
			if (_reference != null)
			{
				return;
			}

			_reference = DotNetObjectReference.Create(this);
			await _js.InvokeVoidAsync("realmForge.tabs.listen", _reference);
		}

		///	<summary>Tells the other tabs something.</summary>
		public ValueTask AnnounceAsync(string message) => _js.InvokeVoidAsync("realmForge.tabs.announce", message);

		///	<summary>Whether other tabs of the site are open.</summary>
		public ValueTask<bool> HasOtherTabsAsync() => _js.InvokeAsync<bool>("realmForge.tabs.hasOtherTabs");

		///	<summary>Tries to close this tab (it works for a tab the site opened).</summary>
		public ValueTask TryCloseAsync() => _js.InvokeVoidAsync("realmForge.tabs.tryClose");

		///	<summary>Called by the browser for a message of another tab.</summary>
		[JSInvokable]
		public void OnTabMessage(string message)
		{
			if (message == EmailConfirmed)
			{
				OnEmailConfirmed?.Invoke();
			}
			else if (message == TabVisible)
			{
				OnTabVisible?.Invoke();
			}
		}

		///	<summary>Stops listening.</summary>
		public ValueTask DisposeAsync()
		{
			_reference?.Dispose();
			return ValueTask.CompletedTask;
		}
	}
}
