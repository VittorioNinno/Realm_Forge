using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	Background in the localized list (cards).
	///	</summary>
	public record BackgroundResponseDto(
		Guid Id,
		string Name,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		string ShortDescription,
		List<AbilityScore> AbilityOptions,
		List<Skill> SkillProficiencies,
		Guid? OriginFeatId,
		string? OriginFeatName,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Background detail in one language, with the origin feat, the 2014 feature and the characteristic tables.
	///	</summary>
	public record BackgroundDetailResponseDto(
		Guid Id,
		string Name,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		string Description,
		List<AbilityScore> AbilityOptions,
		List<Skill> SkillProficiencies,
		Guid? OriginFeatId,
		string? OriginFeatName,
		string? OriginFeatNote,
		string? ToolProficiencies,
		string? Languages,
		string? Equipment,
		int? EquipmentGoldAlternative,
		string? FeatureName,
		string? FeatureDescription,
		string? CharacteristicsIntro,
		List<string> PersonalityTraits,
		List<string> Ideals,
		List<string> Bonds,
		List<string> Flaws,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Homebrew background sent on create or update, with one translation per language.
	///	</summary>
	public class SaveBackgroundDto
	{
		//	Ignored on create; must match the route on update
		public Guid Id { get; set; }

		//	The edition of the background
		public RulesetVersion Ruleset { get; set; }

		//	The abilities its origin increases may go to (2024)
		public List<AbilityScore> AbilityOptions { get; set; } = new();

		//	The skill proficiencies
		public List<Skill> SkillProficiencies { get; set; } = new();

		//	The origin feat (2024)
		public Guid? OriginFeatId { get; set; }

		//	The gold taken instead of the equipment (2024)
		public int? EquipmentGoldAlternative { get; set; }

		//	Who can see the background
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The texts of the background, one per language
		public List<BackgroundTranslationDto> Translations { get; set; } = new();
	}

	///	<summary>
	///	Texts of a Homebrew background in one language.
	///	</summary>
	public class BackgroundTranslationDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	The tool proficiencies, as text
		public string? ToolProficiencies { get; set; }

		//	The languages, as text
		public string? Languages { get; set; }
		//	One item per line; the detail view renders it as a list
		public string? Equipment { get; set; }

		//	A note on the origin feat (a choice it asks for)
		public string? OriginFeatNote { get; set; }

		//	The name of the 2014 feature
		public string? FeatureName { get; set; }

		//	The text of the 2014 feature (Markdown)
		public string? FeatureDescription { get; set; }

		//	The text before the characteristic tables (2014)
		public string? CharacteristicsIntro { get; set; }

		//	The suggested personality traits, one per entry
		public List<string> PersonalityTraits { get; set; } = new();

		//	The suggested ideals
		public List<string> Ideals { get; set; } = new();

		//	The suggested bonds
		public List<string> Bonds { get; set; } = new();

		//	The suggested flaws
		public List<string> Flaws { get; set; } = new();
	}
}
