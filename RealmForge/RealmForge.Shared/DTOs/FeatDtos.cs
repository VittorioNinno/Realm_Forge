using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	Structured, language-invariant feat prerequisites.
	///	The localized text is produced by <see cref="Localization.FeatPrerequisiteFormatter"/>.
	///	</summary>
	public class FeatPrerequisiteDto
	{
		//	Minimum character level (e.g. 4 or 19), null when there is no level requirement
		public int? MinimumLevel { get; set; }

		//	Abilities of which at least ONE must reach MinimumScore (e.g. "Strength or Dexterity 13+")
		public List<AbilityScore> Abilities { get; set; } = new();

		//	Minimum score for the abilities above (usually 13)
		public int? MinimumScore { get; set; }

		//	Required class feature or training
		public FeatFeatureRequirement? Feature { get; set; }

		//	Whether the feat has no prerequisite at all
		public bool IsEmpty =>
			MinimumLevel is null && Feature is null && (Abilities.Count == 0 || MinimumScore is null);
	}

	///	<summary>
	///	Feat in the localized list (cards), with the prerequisite already formatted.
	///	</summary>
	public record FeatResponseDto(
		Guid Id,
		string Name,
		FeatCategory Category,
		string? Prerequisite,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		string ShortDescription,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Feat detail in one language.
	///	</summary>
	public record FeatDetailResponseDto(
		Guid Id,
		string Name,
		FeatCategory Category,
		string? Prerequisite,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		string Description,
		FeatPrerequisiteDto Prerequisites,
		string? PrerequisiteNote,
		bool CanEdit = false,
		ContentSource? Source = null,
ContentVisibility Visibility = ContentVisibility.Public,

		//	Rule effects the sheet applies (Homebrew)
		List<RuleEffect>? Effects = null
	);

	///	<summary>
	///	Homebrew feat sent on create, with one translation per language.
	///	</summary>
	public class CreateFeatDto
	{
		//	Who can see the feat
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The category (origin, general, fighting style, epic boon)
		public FeatCategory Category { get; set; }

		//	The prerequisites
		public FeatPrerequisiteDto Prerequisites { get; set; } = new();

		//	The edition of the feat
		public RulesetVersion Ruleset { get; set; }

		//	The texts of the feat, one per language
		public List<CreateFeatTranslationDto> Translations { get; set; } = new();

		//	The rule effects the calculator applies
		public List<RuleEffect> Effects { get; set; } = new();
	}

	///	<summary>
	///	Texts of a new Homebrew feat in one language.
	///	</summary>
	public class CreateFeatTranslationDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	Free-text prerequisite that cannot be expressed in structured form (e.g. "Elf or Half-Elf")
		public string? PrerequisiteNote { get; set; }
	}

	///	<summary>
	///	Homebrew feat sent on update.
	///	</summary>
	public class UpdateFeatDto
	{
		//	Who can see the feat
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The feat to update
		public Guid Id { get; set; }

		//	The category
		public FeatCategory Category { get; set; }

		//	The prerequisites
		public FeatPrerequisiteDto Prerequisites { get; set; } = new();

		//	The edition of the feat
		public RulesetVersion Ruleset { get; set; }

		//	The texts of the feat, one per language
		public List<UpdateFeatTranslationDto> Translations { get; set; } = new();

		//	The rule effects the calculator applies
		public List<RuleEffect> Effects { get; set; } = new();
	}

	///	<summary>
	///	Texts of a Homebrew feat in one language, on update.
	///	</summary>
	public class UpdateFeatTranslationDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	A prerequisite in words, for what the structured fields cannot say
		public string? PrerequisiteNote { get; set; }
	}
}
