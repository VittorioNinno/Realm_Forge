using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Campaigns;

///	<summary>
///	What the table needs to know about a saved snapshot to decide things (no picture): the session it belongs to, who took
///	it and when.
///	</summary>
public sealed record SnapshotInfo(Guid Id, Guid SessionId, string AuthorId, string Caption, DateTimeOffset CreatedAt);

///	<summary>
///	The highlights of a session: pictures of the map as the table sees it, kept with the session and told again in the
///	recap of the next game. The rules here are shared by the API (which enforces them) and the client (which hides what
///	would be refused).
///	</summary>
public static class SessionSnapshots
{
	//	Snapshots kept per session, per person in a session (a master has no such limit), and per campaign
	public const int MaxPerSession = 12;

	//	Snapshots per person in a session
	public const int MaxPerPlayer = 3;

	//	Snapshots per campaign
	public const int MaxPerCampaign = 400;

	//	The longest caption
	public const int MaxCaption = 140;

	//	The picture is a WebP (JPEG as a fallback) data URL, at most MaxEdge pixels on its longest side; the thumbnail
	//	served in lists and recaps is much smaller. Limits are in characters of the data URL
	public const int MaxEdge = 1600;

	//	The longest side of the thumbnail in pixels
	public const int ThumbEdge = 320;

	//	The longest picture, in characters of its data URL
	public const int MaxImageLength = 650_000;

	//	The longest thumbnail, in characters of its data URL
	public const int MaxThumbLength = 60_000;

	//	How far from the planned date a session still counts as "the one being played"
	public static readonly TimeSpan WindowBefore = TimeSpan.FromHours(18);

	//	After the planned date
	public static readonly TimeSpan WindowAfter = TimeSpan.FromHours(6);

	///	<summary>Every member of the table can take a snapshot of what they see; the masters keep and curate them.</summary>
	public static bool CanTake(CampaignRole role) => Enum.IsDefined(role);

	///	<summary>A master edits or removes any snapshot; a player only their own.</summary>
	public static bool CanEdit(CampaignRole role, bool mine) => CampaignRules.RunsTheTable(role) || mine;

	///	<summary>
	///	The masters' snapshots are made as the players see the table (nothing hidden, no fog the players cannot see
	///	through): the picture ends up in the recap, which every member reads.
	///	</summary>
	public static bool NeedsPlayerView(CampaignRole role) => CampaignRules.RunsTheTable(role);

	///	<summary>
	///	The session a snapshot taken now belongs to: of the sessions not cancelled, the one planned closest to now within
	///	the window around it. Null when there is none.
	///	</summary>
	public static Guid? CurrentSession(IEnumerable<(Guid Id, CampaignSessionStatus Status, DateTimeOffset? ScheduledAt)> sessions, DateTimeOffset now)
	{
		Guid? best = null;
		var bestDistance = TimeSpan.MaxValue;
		foreach (var (id, status, at) in sessions)
		{
			if (status == CampaignSessionStatus.Cancelled || at is not { } when)
			{
				continue;
			}
			var delta = when - now;
			if (delta < -WindowBefore || delta > WindowAfter)
			{
				continue;
			}
			var distance = delta < TimeSpan.Zero ? -delta : delta;
			if (distance < bestDistance)
			{
				best = id;
				bestDistance = distance;
			}
		}
		return best;
	}

	///	<summary>The caption trimmed, without control characters, empty when blank; null when too long.</summary>
	public static string? CleanCaption(string? caption)
	{
		var text = new string((caption ?? string.Empty).Where(c => !char.IsControl(c)).ToArray()).Trim();
		return text.Length > MaxCaption ? null : text;
	}

	///	<summary>
	///	Why a new snapshot is refused (a short English reason), or null when it may be saved: the picture and its
	///	thumbnail must be WebP or JPEG data URLs within the limits, the session must have room, and a player has only a
	///	few of their own.
	///	</summary>
	public static string? Refusal(CampaignRole role, string? image, string? thumb, int width, int height, string? caption,
		int inSession, int byAuthorInSession, int inCampaign)
	{
		if (!CanTake(role))
		{
			return "Not allowed.";
		}
		if (CleanCaption(caption) is null)
		{
			return $"A caption of at most {MaxCaption} characters.";
		}
		if (!IsPicture(image, MaxImageLength) || !IsPicture(thumb, MaxThumbLength))
		{
			return "A WebP or JPEG picture within the size limit is required.";
		}
		if (width is < 16 or > MaxEdge || height is < 16 or > MaxEdge)
		{
			return $"The picture must be at most {MaxEdge} pixels on each side.";
		}
		if (inCampaign >= MaxPerCampaign)
		{
			return $"At most {MaxPerCampaign} snapshots per campaign.";
		}
		if (inSession >= MaxPerSession)
		{
			return $"At most {MaxPerSession} snapshots per session.";
		}
		if (!CampaignRules.RunsTheTable(role) && byAuthorInSession >= MaxPerPlayer)
		{
			return $"At most {MaxPerPlayer} snapshots per player in a session.";
		}
		return null;
	}

	///	<summary>A base64 data URL of a WebP or JPEG whose bytes start as such a file, within the length limit.</summary>
	public static bool IsPicture(string? dataUrl, int maxLength)
	{
		if (dataUrl is null || dataUrl.Length > maxLength || !TryDecode(dataUrl, out var type, out var bytes))
		{
			return false;
		}
		return type == "image/jpeg"
			? bytes.Length > 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF
			: bytes.Length > 12 && bytes[0] == 'R' && bytes[1] == 'I' && bytes[2] == 'F' && bytes[3] == 'F' && bytes[8] == 'W' && bytes[9] == 'E' && bytes[10] == 'B' && bytes[11] == 'P';
	}

	///	<summary>"data:image/webp;base64,…" → its type and bytes.</summary>
	public static bool TryDecode(string data, out string type, out byte[] bytes)
	{
		type = string.Empty;
		bytes = Array.Empty<byte>();
		var comma = data.IndexOf(',');
		if (!data.StartsWith("data:image/", StringComparison.Ordinal) || comma < 0 || !data[..comma].EndsWith(";base64", StringComparison.Ordinal))
		{
			return false;
		}
		type = data[5..data.IndexOf(';')];
		if (type is not ("image/webp" or "image/jpeg"))
		{
			return false;
		}
		try
		{
			bytes = Convert.FromBase64String(data[(comma + 1)..]);
			return bytes.Length > 0;
		}
		catch (FormatException)
		{
			return false;
		}
	}

	///	<summary>
	///	What the recap of a session tells of its snapshots: those of that session in the order they were taken, each by its
	///	caption (or "Snapshot n" when it has none), at most MaxPerSession.
	///	</summary>
	public static List<string> RecapLines(IEnumerable<SnapshotInfo> snapshots, Guid sessionId, LanguageCode lang)
	{
		var name = lang == LanguageCode.En ? "Snapshot" : "Istantanea";
		return snapshots.Where(s => s.SessionId == sessionId).OrderBy(s => s.CreatedAt).Take(MaxPerSession)
			.Select((s, i) => string.IsNullOrWhiteSpace(s.Caption) ? $"{name} {i + 1}" : s.Caption.Trim()).ToList();
	}
}
