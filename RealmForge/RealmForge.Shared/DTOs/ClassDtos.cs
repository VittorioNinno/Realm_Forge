using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	Class in the localized list (cards).
	///	</summary>
	public record ClassResponseDto(
		Guid Id,
		string Name,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		int HitDie,
		List<AbilityScore> PrimaryAbilities,
		List<AbilityScore> SavingThrows,
		CasterProgression CasterProgression,
		AbilityScore? SpellcastingAbility,
		string? SubclassTitle,
		List<string> SubclassNames,
		string ShortDescription,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Feature gained at a class level (class or subclass feature) in one language.
	///	</summary>
	public record ClassFeatureDto(
		Guid Id,
		int Level,
		int SortOrder,
		string Name,
		string Description,

		//	Rule effects of a Homebrew feature, from its level (class level)
		List<RuleEffect>? Effects = null
	);

	///	<summary>
	///	Subclass with its features in one language.
	///	</summary>
	public record SubclassResponseDto(
		Guid Id,
		Guid ClassId,
		string ClassName,
		string Name,
		string Description,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		CasterProgression CasterProgression,
		AbilityScore? SpellcastingAbility,
		List<ClassFeatureDto> Features,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Class detail in one language: core data, proficiencies, equipment, progression table, features and subclasses.
	///	</summary>
	public record ClassDetailResponseDto(
		Guid Id,
		string Name,
		string Description,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		int HitDie,
		List<AbilityScore> PrimaryAbilities,
		List<AbilityScore> SavingThrows,
		int SkillChoiceCount,
		List<Skill> SkillOptions,
		CasterProgression CasterProgression,
		AbilityScore? SpellcastingAbility,
		int SubclassLevel,
		string? SubclassTitle,
		string? ArmorProficiencies,
		string? WeaponProficiencies,
		string? ToolProficiencies,
		string? StartingEquipment,
		string? ProgressionTable,
		List<ClassFeatureDto> Features,
		List<SubclassResponseDto> Subclasses,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Homebrew class sent on create or update. Features are replaced as a whole on update, in list order.
	///	</summary>
	public class SaveClassDto
	{
		//	Ignored on create; must match the route on update
		public Guid Id { get; set; }

		//	The edition of the class
		public RulesetVersion Ruleset { get; set; }

		//	The hit die (6, 8, 10 or 12)
		public int HitDie { get; set; } = 8;

		//	The primary abilities
		public List<AbilityScore> PrimaryAbilities { get; set; } = new();

		//	The saving throw proficiencies
		public List<AbilityScore> SavingThrows { get; set; } = new();

		//	How many skills the class lets choose
		public int SkillChoiceCount { get; set; } = 2;

		//	The skills it lets choose from
		public List<Skill> SkillOptions { get; set; } = new();

		//	How the class gains spell slots (none, full, half, third, pact)
		public CasterProgression CasterProgression { get; set; }

		//	The spellcasting ability, for a caster
		public AbilityScore? SpellcastingAbility { get; set; }

		//	The level at which the subclass is chosen
		public int SubclassLevel { get; set; } = 3;

		//	Who can see the class
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The texts of the class, one per language
		public List<ClassTranslationDto> Translations { get; set; } = new();

		//	The features, in order
		public List<SaveClassFeatureDto> Features { get; set; } = new();
	}

	///	<summary>
	///	Texts of a Homebrew class in one language.
	///	</summary>
	public class ClassTranslationDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	The name of its subclasses ("Arcane Tradition")
		public string? SubclassTitle { get; set; }

		//	The armour training, as text
		public string? ArmorProficiencies { get; set; }

		//	The weapon proficiencies, as text
		public string? WeaponProficiencies { get; set; }

		//	The tool proficiencies, as text
		public string? ToolProficiencies { get; set; }

		//	The starting equipment, as text
		public string? StartingEquipment { get; set; }

		//	The progression table (Markdown)
		public string? ProgressionTable { get; set; }
	}

	///	<summary>
	///	Homebrew feature (class or subclass) with its texts in each language.
	///	</summary>
	public class SaveClassFeatureDto
	{
		//	The class level at which it is gained
		public int Level { get; set; } = 1;

		//	The texts of the feature, one per language
		public List<FeatureTextDto> Translations { get; set; } = new();

		//	The rule effects the calculator applies
		public List<RuleEffect> Effects { get; set; } = new();
	}

	///	<summary>
	///	Name and description of a feature or subclass in one language.
	///	</summary>
	public class FeatureTextDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}

	///	<summary>
	///	Homebrew subclass sent on create or update, attached to any class the author can see.
	///	</summary>
	public class SaveSubclassDto
	{
		//	Ignored on create; must match the route on update
		public Guid Id { get; set; }

		//	The class it belongs to
		public Guid ClassId { get; set; }

		//	How the subclass gains spell slots, for a subclass that casts (Eldritch Knight)
		public CasterProgression CasterProgression { get; set; }

		//	The spellcasting ability of a subclass that casts
		public AbilityScore? SpellcastingAbility { get; set; }

		//	Who can see the subclass
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The name and description, one per language
		public List<FeatureTextDto> Translations { get; set; } = new();

		//	The features, in order
		public List<SaveClassFeatureDto> Features { get; set; } = new();
	}
}
