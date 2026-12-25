using Microsoft.JSInterop;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Bearer and refresh tokens returned by /api/auth/login, with the access token expiry.
	///	</summary>
	public record AuthTokens(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);

	///	<summary>
	///	Keeps the bearer tokens in memory and in localStorage, so the session survives a page reload.
	///	</summary>
	public class TokenStore
	{
		private const string StorageKey = "realmforge.auth";

		//	The account last read from the server: shown while the server cannot be asked, so that a page opened while
		//	the server wakes up does not look signed out
		private const string UserKey = "realmforge.user";

		private readonly IJSRuntime _js;
		private AuthTokens? _tokens;

		//	Single shared read of localStorage: concurrent callers (API calls and the auth state provider
		//	both ask at startup) must all wait for the same load instead of seeing "no token" too early
		private Task? _loadTask;

		public TokenStore(IJSRuntime js)
		{
			_js = js;
		}

		//	Raised when the user logs in, logs out or the session expires
		public event Action? OnChange;

		///	<summary>The tokens kept in the browser.</summary>
		public async Task<AuthTokens?> GetAsync()
		{
			await (_loadTask ??= LoadAsync());
			return _tokens;
		}

		private async Task LoadAsync()
		{
			try
			{
				var json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
				_tokens = string.IsNullOrEmpty(json) ? null : System.Text.Json.JsonSerializer.Deserialize<AuthTokens>(json);
			}
			catch
			{
				_tokens = null;
			}
		}

		///	<summary>Keeps new tokens in the browser.</summary>
		public async Task SetAsync(AuthTokens tokens)
		{
			_tokens = tokens;
			_loadTask = Task.CompletedTask;
			await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, System.Text.Json.JsonSerializer.Serialize(tokens));
			OnChange?.Invoke();
		}

		//	Signing out: the characters kept for offline on this device are forgotten too
		public async Task ForgetOfflineAsync()
		{
			try
			{
				await _js.InvokeVoidAsync("rfForgetOffline");
			}
			catch (Exception)
			{
			}
		}

		///	<summary>The account kept for offline use.</summary>
		public async Task<CurrentUser?> GetKnownUserAsync()
		{
			try
			{
				var json = await _js.InvokeAsync<string?>("localStorage.getItem", UserKey);
				return string.IsNullOrEmpty(json) ? null : System.Text.Json.JsonSerializer.Deserialize<CurrentUser>(json);
			}
			catch
			{
				return null;
			}
		}

		///	<summary>Keeps the account for offline use; null forgets it.</summary>
		public async Task SetKnownUserAsync(CurrentUser? user)
		{
			try
			{
				if (user is null)
				{
					await _js.InvokeVoidAsync("localStorage.removeItem", UserKey);
				}
				else
				{
					await _js.InvokeVoidAsync("localStorage.setItem", UserKey, System.Text.Json.JsonSerializer.Serialize(user));
				}
			}
			catch
			{
			}
		}

		///	<summary>Forgets the tokens.</summary>
		public async Task ClearAsync()
		{
			var hadTokens = _tokens != null;
			_tokens = null;
			_loadTask = Task.CompletedTask;
			await _js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
			await SetKnownUserAsync(null);

			if (hadTokens)
			{
				OnChange?.Invoke();
			}
		}
	}
}
