using System.Text;

namespace RealmForge.Shared.Campaigns;

///	<summary>
///	What a ping on the map says: look here (the plain ping), danger, go there (with the way to go), something worth
///	a look.
///	</summary>
public enum PingKind
{
	Look = 0,
	Danger = 1,
	Move = 2,
	Interest = 3
}

///	<summary>
///	A short sign shown for a few seconds over a token by whoever moves it: an alarm, a doubt, sleep, a few words, an
///	ability just used (its name, sent by the phone used as a controller).
///	</summary>
public enum EmoteKind
{
	Alert = 1,
	Question = 2,
	Sleep = 3,
	Text = 4,
	Ability = 5
}

///	<summary>
///	An emote over a token, kept on the map for the few seconds it is shown
///	</summary>
public record MapEmote(Guid TokenId, EmoteKind Kind, string? Text, DateTimeOffset At);

///	<summary>
///	The rules of the quick signs at the table: typed pings and emotes over the tokens (see MapRules.PingEvery for the
///	pings of the players).
///	</summary>
public static class MapSignals
{
	//	How long an emote stays over its token, and how long the map keeps it for the screens that poll late
	public static readonly TimeSpan EmoteShown = TimeSpan.FromSeconds(4.5);

	//	How long the map keeps an emote
	public static readonly TimeSpan EmoteKept = TimeSpan.FromSeconds(8);

	//	An account sends at most one emote in this time
	public static readonly TimeSpan EmoteEvery = TimeSpan.FromSeconds(1.5);

	//	The words of a text emote, and how many emotes a map keeps at once
	public const int MaxEmoteText = 32;

	//	The most emotes a map keeps at once
	public const int MaxEmotes = 24;

	//	A drag shorter than this (in pixels of the picture) gives no way to a "go there" ping
	public const double MinHeadingLength = 8;

	//	The words of a text emote on one line: control characters dropped, spaces folded, cut to the longest allowed;
	//	null when nothing is left
	public static string? CleanText(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		var builder = new StringBuilder(text.Length);
		var space = false;
		foreach (var c in text.Trim())
		{
			if (char.IsWhiteSpace(c))
			{
				space = true;
				continue;
			}
			if (char.IsControl(c))
			{
				continue;
			}
			if (space && builder.Length > 0)
			{
				builder.Append(' ');
			}
			space = false;
			builder.Append(c);
		}
		var clean = builder.ToString();
		if (clean.Length > MaxEmoteText)
		{
			//	Never cut a surrogate pair in two
			var cut = MaxEmoteText;
			if (char.IsHighSurrogate(clean[cut - 1]))
			{
				cut--;
			}
			clean = clean[..cut].TrimEnd();
		}
		return clean.Length == 0 ? null : clean;
	}

	//	The way from one point to another in degrees (0 = right, 90 = down, as on the screen); null when they are too close
	public static double? Heading(double fromX, double fromY, double toX, double toY)
	{
		var dx = toX - fromX;
		var dy = toY - fromY;
		if (Math.Sqrt(dx * dx + dy * dy) < MinHeadingLength)
		{
			return null;
		}
		var degrees = Math.Atan2(dy, dx) * 180 / Math.PI;
		return Math.Round(degrees < 0 ? degrees + 360 : degrees, 1);
	}

	//	An angle sent by a client, folded into 0..360; null when it is not a number
	public static double? Angle(double? angle) =>
		angle is { } a && double.IsFinite(a) ? Math.Round(((a % 360) + 360) % 360, 1) : null;

	//	The emotes the map keeps after a new one: the newest of each token, none older than EmoteKept, the newest first,
	//	MaxEmotes at most
	public static List<MapEmote> Keep(IEnumerable<MapEmote> emotes, MapEmote? added, DateTimeOffset now)
	{
		var all = added is null ? emotes : emotes.Append(added);
		return all
			.Where(e => now - e.At < EmoteKept && e.At <= now + TimeSpan.FromSeconds(5))
			.GroupBy(e => e.TokenId)
			.Select(g => g.OrderByDescending(e => e.At).First())
			.OrderByDescending(e => e.At)
			.Take(MaxEmotes)
			.ToList();
	}

	//	The kinds that carry words: a text emote, the name of an ability used
	public static bool HasWords(EmoteKind kind) => kind is EmoteKind.Text or EmoteKind.Ability;

	//	Whether the sign is a valid emote: a known kind, and words only (and always) for the kinds with words
	public static bool Valid(EmoteKind kind, string? cleanText) =>
		Enum.IsDefined(kind) && HasWords(kind) == (cleanText is not null);
}
