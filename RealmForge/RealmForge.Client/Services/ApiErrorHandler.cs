using System.Net;
using RealmForge.Shared.Security;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	HttpClient pipeline step that reports failed API calls to <see cref="ApiErrorState"/>.
	///	Services keep their current behavior; the user simply gets a visible message.
	///	</summary>
	public class ApiErrorHandler : DelegatingHandler
	{
		private readonly ApiErrorState _state;

		public ApiErrorHandler(ApiErrorState state)
		{
			_state = state;
		}

		///	<summary>
		///	Sends a request and reports a server or network error to ApiErrorState, except for the pages that report
		///	their own.
		///	</summary>
		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			//	The account page reports its own errors (sign-in, registration, passkeys, nickname, account deletion)
			var path = request.RequestUri?.AbsolutePath ?? string.Empty;
			//	The check for open tables runs in the background every half minute: it never shows an error
			if (path.Contains("/api/auth/") || path.Contains("/api/passkeys") || path.Contains("/api/guest") || path.EndsWith("/api/account") || path.Contains("/api/account/nickname")
				|| path.EndsWith("/api/campaigns/live") || path.EndsWith("/api/account/achievements/news") || path.EndsWith("/api/account/timezone")
				//	The special dice of the account: nothing to say for a visitor rolling the free dice
				|| path.EndsWith("/api/account/dice"))
			{
				return await base.SendAsync(request, cancellationToken);
			}

			HttpResponseMessage response;

			try
			{
				response = await base.SendAsync(request, cancellationToken);
			}
			catch (HttpRequestException)
			{
				_state.Report(ApiErrorKind.Unreachable);
				throw;
			}

			switch (response.StatusCode)
			{
				case HttpStatusCode.Unauthorized:
					_state.Report(ApiErrorKind.Unauthorized);
					break;
				case HttpStatusCode.Forbidden:
					//	The API marks the "e-mail not confirmed" case with a header, to tell it apart from ownership errors
					//	and the calls that need an account from someone trying the site without one
					var code = response.Headers.TryGetValues("X-RealmForge-Error", out var codes) ? codes.FirstOrDefault() : null;
					_state.Report(code switch
					{
						"EmailNotConfirmed" => ApiErrorKind.EmailNotConfirmed,
						GuestRules.ErrorCode => ApiErrorKind.AccountNeeded,
						_ => ApiErrorKind.Forbidden
					});
					break;
				//	An encounter saved meanwhile by another master is reloaded by its page, not an error
				case HttpStatusCode.Conflict when request.RequestUri?.AbsolutePath.Contains("/encounters") == true:
					break;
				//	An entry of the bin that cannot come back: the bin page explains why
				case HttpStatusCode.Conflict when request.RequestUri?.AbsolutePath.Contains("/api/trash") == true:
					break;
				case HttpStatusCode.BadRequest:
				case HttpStatusCode.Conflict:
					_state.Report(ApiErrorKind.Validation);
					break;
				case >= HttpStatusCode.InternalServerError:
					_state.Report(ApiErrorKind.Server);
					break;
			}

			return response;
		}
	}
}
