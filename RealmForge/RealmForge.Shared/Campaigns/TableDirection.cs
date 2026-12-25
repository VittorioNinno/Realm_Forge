using System.Text;
using System.Text.Json;

namespace RealmForge.Shared.Campaigns;

///	<summary>
///	What a sound scene is for: played by hand only, the ambience of a map (it starts when the map is shown), or the
///	music of a fight (it starts with the fight on its map or of its encounter, and the ambience comes back after it).
///	</summary>
public enum SoundSceneUse
{
	Manual = 0,
	Ambience = 1,
	Fight = 2
}

///	<summary>
///	A sound scene as the direction of the table looks at it: what it is for, and the map and the encounter it is tied to
///	</summary>
public record SoundSceneLink(Guid Id, SoundSceneUse Use, Guid? MapId, Guid? EncounterId, DateTimeOffset CreatedAt);

///	<summary>
///	What the table played when a fight took over the music (track, ambience loops, scene), and the scene of the fight
///	</summary>
public record SoundBeforeFight(Guid? TrackId, string? Layers, Guid? SceneId, Guid FightSceneId);

///	<summary>
///	The direction of the narrative passages at the table: the curtain raised over a new location on every screen, and
///	the music that follows a fight.
///	</summary>
public static class TableDirection
{
	//	How long the curtain stays on a screen (with its fades), and how long after it the screens that arrive late still
	//	raise it (a player whose table moves to the new map a few seconds later)
	public static readonly TimeSpan CurtainShown = TimeSpan.FromSeconds(2.5);

	//	How long after the change a screen still shows the curtain
	public static readonly TimeSpan CurtainFresh = TimeSpan.FromSeconds(12);

	//	The atmospheric line under the name of a location
	public const int MaxSubtitle = 120;

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

	//	The curtain is still to be raised at this moment (server time)
	public static bool Fresh(DateTimeOffset? at, DateTimeOffset now) => at is { } raised && now - raised < CurtainFresh && raised - now < CurtainFresh;

	//	The subtitle of a location on one line: control characters dropped, spaces folded, cut to the longest allowed
	//	without splitting a character in two; null when nothing is left
	public static string? CleanSubtitle(string? text)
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
				space = builder.Length > 0;
				continue;
			}
			if (char.IsControl(c))
			{
				continue;
			}
			if (space)
			{
				builder.Append(' ');
				space = false;
			}
			builder.Append(c);
		}
		if (builder.Length > MaxSubtitle)
		{
			var cut = char.IsHighSurrogate(builder[MaxSubtitle - 1]) ? MaxSubtitle - 1 : MaxSubtitle;
			builder.Length = cut;
		}
		var clean = builder.ToString().TrimEnd();
		return clean.Length == 0 ? null : clean;
	}

	//	The ambience of a map: its first scene that is not the music of a fight (the scenes tied to a map before the uses
	//	existed are its ambience)
	public static Guid? AmbienceOf(IEnumerable<SoundSceneLink> scenes, Guid mapId) =>
		scenes.Where(s => s.Use != SoundSceneUse.Fight && s.MapId == mapId).OrderBy(s => s.CreatedAt).FirstOrDefault()?.Id;

	//	The music of a fight: the scene of its encounter first, else the one of its map
	public static Guid? FightMusicOf(IEnumerable<SoundSceneLink> scenes, Guid? mapId, Guid? encounterId)
	{
		var fights = scenes.Where(s => s.Use == SoundSceneUse.Fight).OrderBy(s => s.CreatedAt).ToList();
		return (encounterId is { } encounter ? fights.FirstOrDefault(s => s.EncounterId == encounter) : null)?.Id
			?? (mapId is { } map ? fights.FirstOrDefault(s => s.MapId == map && s.EncounterId is null) : null)?.Id;
	}

	//	What to keep when a fight takes over the music: what plays now; when the music of another fight still plays,
	//	what played before that one (two fights in a row come back to the same ambience)
	public static SoundBeforeFight Before(SoundBeforeFight? kept, Guid? trackId, string? layers, Guid? sceneId, Guid fightSceneId) =>
		kept is not null && kept.FightSceneId == sceneId
			? kept with { FightSceneId = fightSceneId }
			: new SoundBeforeFight(trackId, layers, sceneId, fightSceneId);

	//	The fight is over: back to what played before it, only while its music still plays (the masters did not change
	//	it meanwhile)
	public static bool ComesBack(SoundBeforeFight? kept, Guid? playingSceneId) => kept is not null && kept.FightSceneId == playingSceneId;

	///	<summary>The JSON of the sound kept before a fight.</summary>
	public static string Write(SoundBeforeFight before) => JsonSerializer.Serialize(before, Json);

	///	<summary>The sound kept before a fight, from its JSON; null when missing or not valid.</summary>
	public static SoundBeforeFight? ReadBefore(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<SoundBeforeFight>(json, Json);
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
