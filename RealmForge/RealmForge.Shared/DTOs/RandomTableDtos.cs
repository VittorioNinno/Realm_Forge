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

	public class RandomTableTranslationDto
	{
		public LanguageCode Language { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
	}

	public class SaveRandomTableDto
	{
		public RandomTableCategory Category { get; set; } = RandomTableCategory.Other;
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;
		public string Dice { get; set; } = "1d20";
		public List<RandomTableRow> Rows { get; set; } = new();
		public List<RandomTableTranslationDto> Translations { get; set; } = new();
	}

	///	<summary>A roll on a table: in a campaign it goes to the table's dice log (hidden: behind the screen).</summary>
	public class RollRandomTableDto
	{
		public Guid? CampaignId { get; set; }
		public bool Hidden { get; set; }
	}

	///	<summary>
	///	What came up: the dice, the total, which result (its index among the rows) and its text with the dice in it rolled;
	///	in a campaign, the roll as the dice log shows it.
	///	</summary>
	public record RandomTableRollDto(string Expression, List<RollDieDto> Dice, int Total, int Row, string Text, string TableName, CampaignRollDto? Roll = null);
}
