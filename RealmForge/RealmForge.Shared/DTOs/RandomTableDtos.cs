using RealmForge.Shared.Enums;
using RealmForge.Shared.Tables;

namespace RealmForge.Shared.DTOs
{
	///	<summary>A random table in the list.</summary>
	public record RandomTableResponseDto(
		Guid Id,
		string Name,
		string ShortDescription,
		RandomTableCategory Category,
		string Dice,
		int Results,
		bool IsBase,
		bool CanEdit,
		ContentVisibility Visibility,
		string? Author);

	///	<summary>A random table with its results and both translations (for the page and the editor).</summary>
	public record RandomTableDetailDto(
		Guid Id,
		string Name,
		string Description,
		RandomTableCategory Category,
		string Dice,
		List<RandomTableRow> Rows,
		List<RandomTableTranslationDto> Translations,
		bool IsBase,
		bool CanEdit,
		ContentVisibility Visibility,
		string? Author);

	///	<summary>The texts of a random table in one language.</summary>
	public class RandomTableTranslationDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}

	///	<summary>A random table as it is created or changed: category, visibility, die expression, results and texts.</summary>
	public class SaveRandomTableDto
	{
		//	The category of the table
		public RandomTableCategory Category { get; set; } = RandomTableCategory.Other;

		//	Who can see the table
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The dice rolled ("1d20", "2d6")
		public string Dice { get; set; } = "1d20";

		//	The results, each with the range of totals it covers
		public List<RandomTableRow> Rows { get; set; } = new();

		//	The texts of the table, one per language
		public List<RandomTableTranslationDto> Translations { get; set; } = new();
	}

	///	<summary>A roll on a table: in a campaign it goes to the table's dice log (hidden: behind the screen).</summary>
	public class RollRandomTableDto
	{
		//	The campaign whose dice log the roll goes to; null outside a campaign
		public Guid? CampaignId { get; set; }

		//	Whether the roll is behind the screen
		public bool Hidden { get; set; }
	}

	///	<summary>
	///	What came up: the dice, the total, which result (its index among the rows) and its text with the dice in it rolled;
	///	in a campaign, the roll as the dice log shows it.
	///	</summary>
	public record RandomTableRollDto(string Expression, List<RollDieDto> Dice, int Total, int Row, string Text, string TableName, CampaignRollDto? Roll = null);
}
