using System.Text.RegularExpressions;

namespace RealmForge.Shared.Security
{
	///	<summary>
	///	What a guest can do: someone who tries the tutorial campaign without an account. Everything can be read as anybody
	///	else does; of what is written, only the calls listed here go through: their own tutorial campaign and their
	///	characters. Whatever reaches other people, or would keep files on the server, waits for an account.
	///	</summary>
	public static partial class GuestRules
	{
		//	The addresses of the guests: a domain that can never exist, so that no message ever leaves for it
		public const string EmailDomain = "@guest.invalid";

		//	The claim of the sign-in of a guest
		public const string Claim = "realmforge:guest";

		//	The code of a call refused because an account is needed
		public const string ErrorCode = "GuestAccount";

		//	How long a guest is kept after the last visit
		public static readonly TimeSpan Kept = TimeSpan.FromDays(14);

		//	The guests kept at once, and how long one is safe when a newcomer needs the place
		public const int MaxGuests = 300;
		public static readonly TimeSpan SafeFor = TimeSpan.FromDays(2);

		//	What a guest can send in all, and in one call, in bytes
		public const long MaxBytes = 12 * 1024 * 1024;
		public const long MaxCallBytes = 6 * 1024 * 1024;

		///	<summary>Whether an e-mail address is the one of a guest.</summary>
		public static bool IsGuest(string? email) => email?.EndsWith(EmailDomain, StringComparison.OrdinalIgnoreCase) == true;

		///	<summary>Whether a guest can make this call; anything new is refused until it is added here.</summary>
		public static bool Allows(string method, string? path)
		{
			if (method is "GET" or "HEAD" or "OPTIONS")
			{
				return true;
			}
			return path is not null && Written().IsMatch(path) && !Withheld().IsMatch(path);
		}

		[GeneratedRegex(@"\A/api/(?:guest(?:/account)?|tutorial(?:/.*)?|auth/(?:login|register|refresh|forgotPassword|resetPassword|resendConfirmationEmail)|passkeys/(?:request-options|sign-in)"
			+ @"|availability/[^/]+|account/(?:timezone|token-frame|achievements/seen|campaign-trophies/seen)|random-tables/[^/]+/roll"
			+ @"|characters(?:/[^/]+(?:/sheet|/inventory/[^/]+/identify)?)?|campaigns/[0-9a-f\-]{36}(?:/.*)?)/?\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
		private static partial Regex Written();

		//	In the campaign: other people, files, addresses outside
		[GeneratedRegex(@"\A/api/campaigns/[^/]+/(?:invites|invite-code|members|vault|session-snapshots|collections|sessions/discord|sounds/file|maps/readings/[^/]+/audio)(?:/|\z)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
		private static partial Regex Withheld();
	}
}
