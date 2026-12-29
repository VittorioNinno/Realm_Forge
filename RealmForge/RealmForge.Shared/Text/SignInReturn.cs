using System.Text.RegularExpressions;

namespace RealmForge.Shared.Text
{
	///	<summary>
	///	The page to go back to after signing in (a QR code at the table, an invite link, the search for a date): only the
	///	campaign pages of this site and the scheduler, never an address that leads elsewhere.
	///	</summary>
	public static partial class SignInReturn
	{
		///	<summary>The path when it is one of the pages allowed; null otherwise.</summary>
		public static string? Safe(string? path) => path is { Length: > 0 and <= 200 } && Allowed().IsMatch(path) ? path : null;

		///	<summary>Whether the page is outside the app (the scheduler): the browser has to load it.</summary>
		public static bool IsOutsideApp(string? path) => path?.StartsWith("scheduler/", StringComparison.Ordinal) == true;

		[GeneratedRegex(@"\A(?:scheduler/index\.html\?table=[a-f0-9]{8,32}|campaigns/[A-Za-z0-9\-]+(?:/[A-Za-z0-9_\-]+)?(?:\?[a-z]+=[A-Za-z0-9]+(?:&[a-z]+=[A-Za-z0-9]+)*)?)\z", RegexOptions.CultureInvariant)]
		private static partial Regex Allowed();
	}
}
