namespace RealmForge.Client.Services
{
	///	<summary>
	///	Where a page goes back to (?back=): a character opened or edited from a campaign returns to its section instead of
	///	"My characters". Only the app's own campaign pages are accepted, never another address.
	///	</summary>
	public static class ReturnPath
	{
		///	<summary>
		///	A path to go back to, when it is a page of a campaign; null for anything else (so a link cannot lead
		///	elsewhere).
		///	</summary>
		public static string? Safe(string? back) =>
			back is { Length: > 0 and < 300 } b && b.StartsWith("campaigns/", StringComparison.Ordinal)
				&& !b.Contains("//", StringComparison.Ordinal) && !b.Contains(':') && !b.Contains('\\')
				? b
				: null;

		//	The address with the way back in its query
		public static string With(string url, string? back) => Safe(back) is { } b
			? $"{url}{(url.Contains('?') ? '&' : '?')}back={Uri.EscapeDataString(b)}"
			: url;
	}
}
