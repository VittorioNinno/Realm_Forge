using RealmForge.Shared.Enums;
using RealmForge.Shared.Monsters;

namespace RealmForge.Shared.DTOs
{
	///	<summary>A file of monsters of 5etools or Foundry VTT to bring into the Homebrew of the account.</summary>
	public class ImportMonstersDto
	{
		//	The text of the file (JSON)
		public string Json { get; set; } = string.Empty;

		//	The edition the monsters follow
		public RulesetVersion Ruleset { get; set; } = RulesetVersion.Dnd5e_2014;

		//	Who can see them
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	Only read the file and tell what would come in, without saving
		public bool Preview { get; set; }
	}

	///	<summary>What a file of monsters brought in (or would bring in): its format, the names, and the entries left out.</summary>
	public record MonsterImportReportDto(MonsterImportFormat Format, List<string> Names, List<string> Skipped);
}
