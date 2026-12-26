using System.Text.Json;
using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>
	///	A safety tool of the table: a line is never crossed in the game, a veil happens off screen and is not described.
	///	</summary>
	public enum SafetyKind
	{
		Line = 1,
		Veil = 2
	}

	///	<summary>
	///	The safety tools of a campaign: the lines and veils every member adds without a name, and the X-card any of them can
	///	touch at the table, shown on every screen for a few seconds without saying who touched it.
	///	</summary>
	public static class SafetyRules
	{
		//	The most lines and veils a campaign keeps
		public const int MaxEntries = 40;

		//	The longest line or veil
		public const int MaxText = 120;

		//	How long after it was touched the X-card is still shown on the screens of the table
		public static readonly TimeSpan XCardFresh = TimeSpan.FromSeconds(20);

		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		///	<summary>Whether the X-card touched at that moment is still to be shown (server time).</summary>
		public static bool Fresh(DateTimeOffset? at, DateTimeOffset now) => at is { } touched && now - touched < XCardFresh && touched - now < XCardFresh;

		///	<summary>
		///	A text for a line or a veil on one line: control characters dropped, spaces folded and cut to MaxText; null when
		///	nothing is left.
		///	</summary>
		public static string? Clean(string? text)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			var folded = string.Join(' ', new string(text.Select(c => char.IsControl(c) ? ' ' : c).ToArray()).Split(' ', StringSplitOptions.RemoveEmptyEntries));
			return folded.Length == 0 ? null : folded.Length <= MaxText ? folded : folded[..MaxText].TrimEnd();
		}

		///	<summary>The stored lines and veils read back, without the invalid ones; an empty list when the text is not valid.</summary>
		public static List<SafetyEntryDto> Read(string? stored)
		{
			if (string.IsNullOrWhiteSpace(stored))
			{
				return new();
			}
			try
			{
				return (JsonSerializer.Deserialize<List<SafetyEntryDto?>>(stored, Json) ?? new())
					.Where(e => e is not null && Enum.IsDefined(e.Kind) && Clean(e.Text) is not null)
					.Select(e => e! with { Text = Clean(e.Text)! })
					.Take(MaxEntries)
					.ToList();
			}
			catch (JsonException)
			{
				return new();
			}
		}

		///	<summary>The lines and veils as they are stored (JSON); null when there are none.</summary>
		public static string? Write(IEnumerable<SafetyEntryDto> entries)
		{
			var list = entries.Take(MaxEntries).ToList();
			return list.Count == 0 ? null : JsonSerializer.Serialize(list, Json);
		}

		///	<summary>
		///	Whether the text is already among the entries of that kind (same words, any case), so that it is not added twice.
		///	</summary>
		public static bool Has(IEnumerable<SafetyEntryDto> entries, SafetyKind kind, string text) =>
			entries.Any(e => e.Kind == kind && string.Equals(e.Text, text, StringComparison.OrdinalIgnoreCase));
	}
}
