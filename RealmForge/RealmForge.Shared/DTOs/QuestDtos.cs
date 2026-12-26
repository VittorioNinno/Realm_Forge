using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>An objective of a quest and whether it is done.</summary>
	public record QuestObjectiveDto(string Text, bool Done);

	///	<summary>
	///	A quest of the campaign: title, summary, who gave it, the reward, where it stands, whether the players see it, its
	///	objectives and the note only the masters read (null for a player).
	///	</summary>
	public record QuestDto(Guid Id, string Title, string Summary, string Giver, string Reward, QuestStatus Status, bool Shown,
		List<QuestObjectiveDto> Objectives, string? Secret, DateTimeOffset UpdatedAt);

	///	<summary>A quest as it is created or changed.</summary>
	public class SaveQuestDto
	{
		//	The title
		public string Title { get; set; } = string.Empty;

		//	The summary (Markdown)
		public string Summary { get; set; } = string.Empty;

		//	Who gave the quest
		public string Giver { get; set; } = string.Empty;

		//	The promised reward
		public string Reward { get; set; } = string.Empty;

		//	Where it stands
		public QuestStatus Status { get; set; } = QuestStatus.Active;

		//	Whether the players see it
		public bool Shown { get; set; } = true;

		//	The objectives
		public List<QuestObjectiveDto> Objectives { get; set; } = new();

		//	The note only the masters read
		public string? Secret { get; set; }
	}
}
