using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A handout of a campaign. The masters get both languages (to edit them); a player reads Title and Body in their
	///	language (the other one when it has only that).
	///	</summary>
	public record CampaignHandoutDto(
		Guid Id,
		string Title,
		string Body,
		Guid? ImageId,
		DateTimeOffset? RevealedAt,
		DateTimeOffset UpdatedAt,
		string? TitleIt = null,
		string? TitleEn = null,
		string? BodyIt = null,
		string? BodyEn = null,
		bool IsScene = false,
		bool Puzzle = false,
		DateTimeOffset? SolvedAt = null,
		string? SolvedBy = null,
		string? PuzzleAnswer = null,
		Guid? PuzzleDoorId = null);

	///	<summary>
	///	A handout as it is created or changed: titles and texts in both languages, its picture and how it is shown to the players.
	///	</summary>
	public class SaveCampaignHandoutDto
	{
		//	The Italian title
		public string TitleIt { get; set; } = string.Empty;

		//	The English title
		public string TitleEn { get; set; } = string.Empty;

		//	The Italian text (Markdown)
		public string BodyIt { get; set; } = string.Empty;

		//	The English text (Markdown)
		public string BodyEn { get; set; } = string.Empty;

		//	The picture shown with it
		public Guid? ImageId { get; set; }
		//	A riddle: the answers accepted ("|" between them; empty: none) and the door it opens
		public string? PuzzleAnswer { get; set; }

		//	The door the right answer opens
		public Guid? PuzzleDoorId { get; set; }
	}

	///	<summary>The answer a player gives to the puzzle of a handout.</summary>
	public class SolvePuzzleDto
	{
		//	The answer
		public string Answer { get; set; } = string.Empty;
	}

	///	<summary>
	///	Solved: right or wrong; Door: the door it opened
	///	</summary>
	public record PuzzleResultDto(bool Solved, bool Door, DateTimeOffset? SolvedAt);

	///	<summary>
	///	A door, gate or secret passage of the campaign's maps a riddle can open
	///	</summary>
	public record PuzzleDoorDto(Guid Id, string Map, string Label);

	///	<summary>
	///	The handout revealed last at a table: the players' screens open it when it is new to them
	///	</summary>
	public record HandoutShownDto(Guid Id, DateTimeOffset RevealedAt);
}
