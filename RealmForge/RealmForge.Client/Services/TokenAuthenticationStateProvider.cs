using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Exposes the logged-in user to Blazor (AuthorizeView, CascadingAuthenticationState).
	///	Identity bearer tokens are opaque, so the user's e-mail and its confirmation status are read once from
	///	/api/auth/manage/info and kept as claims until the tokens change or <see cref="Refresh"/> is called.
	///	</summary>
	public class TokenAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
	{
		///	<summary>
		///	Claim with "true" or "false": whether the signed-in user's e-mail address is confirmed.
		///	</summary>
		public const string EmailConfirmedClaim = "realmforge:email_confirmed";

		private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

		private readonly AuthService _auth;
		private readonly TokenStore _tokens;
		private Task<AuthenticationState>? _cached;

		public TokenAuthenticationStateProvider(AuthService auth, TokenStore tokens)
		{
			_auth = auth;
			_tokens = tokens;
			_tokens.OnChange += HandleTokensChanged;
		}

		///	<summary>The signed-in user, read once from the stored tokens.</summary>
		public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
			_cached ??= LoadAsync();

		private async Task<AuthenticationState> LoadAsync()
		{
			var (user, transient) = await _auth.ReadCurrentUserAsync();

			//	The server is waking up (or the network is down): a few more tries, then the account last seen while a
			//	check keeps going in the background; the session is never dropped for a server that does not answer
			for (var attempt = 0; transient && attempt < 3; attempt++)
			{
				await Task.Delay(TimeSpan.FromSeconds(1 << attempt));
				(user, transient) = await _auth.ReadCurrentUserAsync();
			}
			if (transient)
			{
				user = await _tokens.GetKnownUserAsync();
				_ = RecheckLaterAsync();
			}
			else
			{
				await _tokens.SetKnownUserAsync(user);
			}

			if (user is null)
			{
				return Anonymous;
			}

			var identity = new ClaimsIdentity(new[]
			{
				new Claim(ClaimTypes.Name, user.Email),
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(EmailConfirmedClaim, user.EmailConfirmed ? "true" : "false")
			}, authenticationType: "Bearer");

			return new AuthenticationState(new ClaimsPrincipal(identity));
		}

		//	Asked again once the server answers: the real account (or the end of the session) replaces the one last seen
		private async Task RecheckLaterAsync()
		{
			for (var wait = 10; wait <= 160; wait *= 2)
			{
				await Task.Delay(TimeSpan.FromSeconds(wait));
				var (user, transient) = await _auth.ReadCurrentUserAsync();
				if (!transient)
				{
					var known = await _tokens.GetKnownUserAsync();
					await _tokens.SetKnownUserAsync(user);
					if (user != known)
					{
						HandleTokensChanged();
					}
					return;
				}
			}
		}

		///	<summary>
		///	Reloads the user from the API (e.g. after the e-mail was confirmed in another tab) and notifies the UI.
		///	</summary>
		public void Refresh() => HandleTokensChanged();

		private void HandleTokensChanged()
		{
			_cached = null;
			NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
		}

		///	<summary>Stops following the changes of the tokens.</summary>
		public void Dispose()
		{
			_tokens.OnChange -= HandleTokensChanged;
		}
	}
}
