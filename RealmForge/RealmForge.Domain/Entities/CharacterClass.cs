using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	Character class (Barbarian, Wizard...) with its core data, the features gained level by level
	///	and its subclasses. Mechanical data is structured; proficiencies, equipment and the progression table are
	///	localized texts in <see cref="CharacterClassTranslation"/>.
	///	</summary>
	public class CharacterClass : GameEntity
	{
		//	Hit die size (6, 8, 10 or 12)
		public int HitDie { get; set; } = 8;

		//	The primary abilities
		public List<AbilityScore> PrimaryAbilities { get; set; } = new();

		//	The saving throw proficiencies
		public List<AbilityScore> SavingThrows { get; set; } = new();

		//	Skill proficiencies: choose SkillChoiceCount from SkillOptions (empty list = any skill)
		public int SkillChoiceCount { get; set; } = 2;

		//	The skills to choose from
		public List<Skill> SkillOptions { get; set; } = new();

		//	Spellcasting (None for non-casters)
		public CasterProgression CasterProgression { get; set; } = CasterProgression.None;

		//	The spellcasting ability, for a caster
		public AbilityScore? SpellcastingAbility { get; set; }

		//	Class level at which the subclass is chosen
		public int SubclassLevel { get; set; } = 3;

		//	Its translations (navigation)
		public ICollection<CharacterClassTranslation> Translations { get; set; } = new List<CharacterClassTranslation>();

		//	Its features (navigation)
		public ICollection<ClassFeature> Features { get; set; } = new List<ClassFeature>();

		//	Its subclasses (navigation)
		public ICollection<Subclass> Subclasses { get; set; } = new List<Subclass>();
	}

	///	<summary>
	///	Texts of a class in one language (unique per class and language).
	///	</summary>
	public class CharacterClassTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The character class it belongs to
		public Guid CharacterClassId { get; set; }

		//	The character class it belongs to (navigation)
		public CharacterClass CharacterClass { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	Name of the subclass family, e.g. "Primal Path" / "Cammino Primordiale"
		public string? SubclassTitle { get; set; }

		//	Free texts (they may contain choices)
		public string? ArmorProficiencies { get; set; }

		//	Weapon proficiencies
		public string? WeaponProficiencies { get; set; }

		//	Tool proficiencies
		public string? ToolProficiencies { get; set; }

		//	Starting equipment
		public string? StartingEquipment { get; set; }

		//	Class table (Markdown): level, proficiency bonus, features and class-specific columns
		public string? ProgressionTable { get; set; }
	}

	///	<summary>
	///	Subclass (Path of the Berserker, School of Evocation...) of a class, with its own features.
	///	</summary>
	public class Subclass : GameEntity
	{
		//	The character class it belongs to
		public Guid CharacterClassId { get; set; }

		//	The character class it belongs to (navigation)
		public CharacterClass CharacterClass { get; set; } = null!;

		//	Subclasses that grant spellcasting to a non-caster class (Eldritch Knight, Arcane Trickster)
		public CasterProgression CasterProgression { get; set; } = CasterProgression.None;

		//	Their spellcasting ability
		public AbilityScore? SpellcastingAbility { get; set; }

		//	Its translations (navigation)
		public ICollection<SubclassTranslation> Translations { get; set; } = new List<SubclassTranslation>();

		//	Its features (navigation)
		public ICollection<ClassFeature> Features { get; set; } = new List<ClassFeature>();
	}

	///	<summary>
	///	Texts of a subclass in one language (unique per subclass and language).
	///	</summary>
	public class SubclassTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The subclass it belongs to
		public Guid SubclassId { get; set; }

		//	The subclass it belongs to (navigation)
		public Subclass Subclass { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}

	///	<summary>
	///	Feature gained at a class level, owned by a class or by one of its subclasses.
	///	</summary>
	public class ClassFeature : GameEntity
	{
		//	Homebrew rule effects (JSON list of RealmForge.Shared.Characters.RuleEffect) the sheet applies; "[]" for Base content
		public string Effects { get; set; } = "[]";

		//	The class level at which it is gained
		public int Level { get; set; } = 1;

		//	Order of the features gained at the same level
		public int SortOrder { get; set; }

		//	The character class, when there is one
		public Guid? CharacterClassId { get; set; }

		//	The class that owns it (navigation)
		public CharacterClass? CharacterClass { get; set; }

		//	The subclass, when there is one
		public Guid? SubclassId { get; set; }

		//	The subclass that owns it (navigation)
		public Subclass? Subclass { get; set; }

		//	Its translations (navigation)
		public ICollection<ClassFeatureTranslation> Translations { get; set; } = new List<ClassFeatureTranslation>();
	}

	///	<summary>
	///	Texts of a class feature in one language (unique per feature and language).
	///	</summary>
	public class ClassFeatureTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The class feature it belongs to
		public Guid ClassFeatureId { get; set; }

		//	The class feature it belongs to (navigation)
		public ClassFeature ClassFeature { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}
}
