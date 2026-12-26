using System.Text.Json;
using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>Where a quest of the campaign stands: a rumour heard, under way, completed or failed.</summary>
	public enum QuestStatus
	{
		Rumor = 1,
		Active = 2,
		Completed = 3,
		Failed = 4
	}

	///	<summary>
	///	The limits of the quests of a campaign, the cleaning of their objectives and the order they are listed in (under way
	///	first, then the rumours, then the closed ones).
	///	</summary>
	public static class QuestRules
	{
		//	The most quests a campaign keeps
		public const int MaxQuests = 60;

		//	The longest title
		public const int MaxTitle = 100;

		//	The longest summary (Markdown)
		public const int MaxSummary = 2000;

		//	The longest name of who gave the quest
		public const int MaxGiver = 80;

		//	The longest reward
		public const int MaxReward = 300;

		//	The longest note only the masters read
		public const int MaxSecret = 2000;

		//	The most objectives a quest has
		public const int MaxObjectives = 12;

		//	The longest objective
		public const int MaxObjective = 160;

		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		///	<summary>
		///	The objectives trimmed, without the empty ones, each cut to MaxObjective and at most MaxObjectives of them.
		///	</summary>
		public static List<QuestObjectiveDto> Clean(IEnumerable<QuestObjectiveDto?>? objectives) => (objectives ?? Enumerable.Empty<QuestObjectiveDto?>())
			.Where(o => o is not null && !string.IsNullOrWhiteSpace(o.Text))
			.Select(o => new QuestObjectiveDto(Cut(o!.Text.Trim(), MaxObjective), o.Done))
			.Take(MaxObjectives)
			.ToList();

		///	<summary>The objectives as they are stored (JSON).</summary>
		public static string Write(IEnumerable<QuestObjectiveDto> objectives) => JsonSerializer.Serialize(Clean(objectives), Json);

		///	<summary>The stored objectives read back; an empty list when the text is not valid.</summary>
		public static List<QuestObjectiveDto> Read(string? stored)
		{
			if (string.IsNullOrWhiteSpace(stored))
			{
				return new();
			}
			try
			{
				return Clean(JsonSerializer.Deserialize<List<QuestObjectiveDto?>>(stored, Json));
			}
			catch (JsonException)
			{
				return new();
			}
		}

		///	<summary>The place of a status in the list: under way first, then the rumours, the completed and the failed.</summary>
		public static int Rank(QuestStatus status) => status switch
		{
			QuestStatus.Active => 0,
			QuestStatus.Rumor => 1,
			QuestStatus.Completed => 2,
			_ => 3
		};

		///	<summary>Whether the quest is closed (completed or failed).</summary>
		public static bool IsClosed(QuestStatus status) => status is QuestStatus.Completed or QuestStatus.Failed;

		private static string Cut(string text, int max) => text.Length <= max ? text : text[..max];
	}
}
