using System.Text.Json;
using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>
	///	The scenes the masters prepare for a session: what goes on the table together, with one tap (a map, a handout, an
	///	encounter, the sounds). Kept on the campaign as JSON.
	///	</summary>
	public static class CampaignScenes
	{
		//	The most scenes a campaign keeps
		public const int MaxScenes = 60;

		//	The longest name
		public const int MaxName = 80;

		//	The longest note
		public const int MaxNote = 1000;

		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		///	<summary>The scenes stored on the campaign, in the order the masters gave them; an empty list when the text is not valid.</summary>
		public static List<CampaignSceneDto> Read(string? stored)
		{
			if (string.IsNullOrWhiteSpace(stored))
			{
				return new();
			}
			try
			{
				return (JsonSerializer.Deserialize<List<CampaignSceneDto?>>(stored, Json) ?? new())
					.Where(s => s is not null && !string.IsNullOrWhiteSpace(s.Name)).Select(s => s!).Take(MaxScenes).ToList();
			}
			catch (JsonException)
			{
				return new();
			}
		}

		///	<summary>The scenes as they are stored; null when there are none.</summary>
		public static string? Write(IReadOnlyCollection<CampaignSceneDto> scenes) => scenes.Count == 0 ? null : JsonSerializer.Serialize(scenes, Json);

		///	<summary>A scene as it is kept: trimmed, an encounter only with the map it is fought on; null when it has no name, is too long or sets nothing.</summary>
		public static CampaignSceneDto? Clean(CampaignSceneDto scene)
		{
			var clean = scene with { Name = (scene.Name ?? string.Empty).Trim(), Note = (scene.Note ?? string.Empty).Trim(), EncounterId = scene.MapId is null ? null : scene.EncounterId };
			return clean.Name.Length is 0 or > MaxName || clean.Note.Length > MaxNote
				|| (clean.MapId ?? clean.HandoutId ?? clean.EncounterId ?? clean.SoundSceneId) is null ? null : clean;
		}

		///	<summary>What starting a scene does, in order. The picture of a handout covers the map: the map is put under it first.</summary>
		public static List<SceneStep> Steps(CampaignSceneDto scene)
		{
			var steps = new List<SceneStep>();
			if (scene.MapId is not null)
			{
				steps.Add(SceneStep.Map);
			}
			if (scene.HandoutId is not null)
			{
				steps.Add(scene.HandoutFull ? SceneStep.FullHandout : SceneStep.Handout);
			}
			if (scene.MapId is not null && !(scene.HandoutId is not null && scene.HandoutFull))
			{
				//	A handout left in place of the map would hide it
				steps.Insert(0, SceneStep.ClearHandout);
			}
			if (scene.EncounterId is not null && scene.MapId is not null)
			{
				steps.Add(SceneStep.Encounter);
			}
			//	Last: the sounds chosen for the scene win over the ones its map or its fight start
			if (scene.SoundSceneId is not null)
			{
				steps.Add(SceneStep.Sounds);
			}
			return steps;
		}
	}

	///	<summary>One thing a scene does when it starts.</summary>
	public enum SceneStep
	{
		ClearHandout,
		Map,
		Handout,
		FullHandout,
		Encounter,
		Sounds
	}
}
