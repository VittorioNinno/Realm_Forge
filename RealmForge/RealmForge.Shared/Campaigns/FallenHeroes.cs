using System.Text.Json;
using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>
	///	The hall of the fallen heroes of a campaign: the characters that died in the story, remembered with their portrait,
	///	who they were, the game day they fell, how and an epitaph. Kept on the campaign as JSON.
	///	</summary>
	public static class FallenHeroes
	{
		//	The most heroes the hall keeps
		public const int MaxHeroes = 100;

		//	The longest name
		public const int MaxName = 80;

		//	The longest line of who the hero was (species, class and level)
		public const int MaxSummary = 120;

		//	The longest line of how the hero fell
		public const int MaxCause = 160;

		//	The longest epitaph
		public const int MaxEpitaph = 500;

		//	The longest portrait (a small JPEG as a data URL)
		public const int MaxPortrait = 200_000;

		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		///	<summary>The heroes stored on the campaign, the last fallen first; an empty list when the text is not valid.</summary>
		public static List<FallenHeroDto> Read(string? stored)
		{
			if (string.IsNullOrWhiteSpace(stored))
			{
				return new();
			}
			try
			{
				return (JsonSerializer.Deserialize<List<FallenHeroDto?>>(stored, Json) ?? new())
					.Where(h => h is not null && !string.IsNullOrWhiteSpace(h.Name))
					.Select(h => h!)
					.OrderByDescending(h => h.At)
					.Take(MaxHeroes)
					.ToList();
			}
			catch (JsonException)
			{
				return new();
			}
		}

		///	<summary>The heroes as they are stored; null when there are none.</summary>
		public static string? Write(IEnumerable<FallenHeroDto> heroes)
		{
			var list = heroes.Take(MaxHeroes).ToList();
			return list.Count == 0 ? null : JsonSerializer.Serialize(list, Json);
		}

		///	<summary>Whether a portrait can be kept: a JPEG, PNG or WebP data URL not too long.</summary>
		public static bool ValidPortrait(string? portrait) => portrait is null
			|| (portrait.Length <= MaxPortrait && (portrait.StartsWith("data:image/jpeg;base64,") || portrait.StartsWith("data:image/png;base64,") || portrait.StartsWith("data:image/webp;base64,")));
	}
}
