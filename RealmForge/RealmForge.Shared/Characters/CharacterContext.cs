using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>
///	The compendium of one edition as the character rules need it (numbers, lists and keys, names in the reader's
///	language). Homebrew species, feats and class features carry their rule effects (the levels of the class features
///	are class levels). The API builds it for the wizard and the sheet, and uses the same data to check a character on save,
///	so both sides compute the same values. Keys identify the Base content ("wizard", "hill-dwarf", "tough"…);
///	Homebrew entries have none.
///	</summary>
public sealed record CharacterContextDto(
	RulesetVersion Ruleset,
	List<ContextClass> Classes,
	List<ContextSpecies> Species,
	List<ContextBackground> Backgrounds,
	List<ContextFeat> Feats,
	List<ContextSpell> Spells,
	List<ContextItem> Items,
	List<ContextModule>? Modules = null,
	Dictionary<Guid, Guid>? Replacements = null);

///	<summary>
///	A class as the calculator sees it, in the reader's language: hit die, primary abilities, saving throws, skill choices,
///	spellcasting, subclasses, progression table, starting equipment, tools, invocations and Homebrew effects.
///	</summary>
public sealed record ContextClass(
	Guid Id,
	string Name,
	string? Key,
	int HitDie,
	List<AbilityScore> PrimaryAbilities,
	List<AbilityScore> SavingThrows,
	int SkillChoiceCount,
	List<Skill> SkillOptions,
	CasterProgression CasterProgression,
	AbilityScore? SpellcastingAbility,
	SpellcastingClass? SpellList,
	int SubclassLevel,
	string? ProgressionTable,
	List<ContextSubclass> Subclasses,
	ContextLoadout Equipment,
	List<RuleEffect>? Effects = null,
	ContextTools? Tools = null,
	List<ContextOption>? Invocations = null);

///	<summary>
///	An option of a class feature the player picks by name, such as an Eldritch Invocation: a key from the English name,
///	the name and text in the reader's language, the class level it needs and whether it may be taken more than once.
///	</summary>
public sealed record ContextOption(string Key, string Name, int Level, bool Repeatable, string Text);

///	<summary>A subclass as the calculator sees it: its key, how it casts spells and its Homebrew effects.</summary>
public sealed record ContextSubclass(Guid Id, string Name, string? Key, CasterProgression CasterProgression, AbilityScore? SpellcastingAbility, List<RuleEffect>? Effects = null);

///	<summary>A species as the calculator sees it: the sizes allowed, the speed, its subspecies and its Homebrew effects.</summary>
public sealed record ContextSpecies(Guid Id, string Name, string? Key, List<CreatureSize> Sizes, int Speed, List<ContextSubspecies> Subspecies, List<RuleEffect>? Effects = null);

///	<summary>A subspecies as the calculator sees it: an optional speed of its own and its Homebrew effects.</summary>
public sealed record ContextSubspecies(Guid Id, string Name, string? Key, int? Speed, List<RuleEffect>? Effects = null);

///	<summary>
///	A background as the calculator sees it: the abilities it can raise, its skills, its Origin feat, languages, tools and
///	starting equipment.
///	</summary>
public sealed record ContextBackground(
	Guid Id,
	string Name,
	string? Key,
	List<AbilityScore> AbilityOptions,
	List<Skill> Skills,
	Guid? OriginFeatId,
	int LanguageChoices,
	ContextLoadout Equipment,
	ContextTools? Tools = null);

///	<summary>
///	Tool proficiencies of a background or class: the fixed ones (in the reader's language) and how many tools of which
///	kinds the player picks ("One kind of Gaming Set of your choice": 1 of <see cref="ToolCategory.GamingSet"/>), with
///	the wording of that choice shown until the tools are picked.
///	</summary>
public sealed record ContextTools(List<string> Fixed, int Count, List<ToolCategory> Categories, string? Choice = null);

///	<summary>
///	A feat with its prerequisites and the abilities its "Ability Score Increase" lets you raise (read from the
///	English text; empty when it raises none), up to <paramref name="IncreaseMaximum"/>.
///	</summary>
public sealed record ContextFeat(
	Guid Id,
	string Name,
	string? Key,
	FeatCategory Category,
	int? MinimumLevel,
	List<AbilityScore> PrerequisiteAbilities,
	int? MinimumScore,
	FeatFeatureRequirement? PrerequisiteFeature,
	List<AbilityScore> Increases,
	int IncreaseMaximum,
	List<RuleEffect>? Effects = null);

///	<summary>
///	Minutes: how long it lasts when that is at least ten minutes (followed on the clock of the campaign), else null
///	</summary>
public sealed record ContextSpell(Guid Id, string Name, int Level, SpellSchool School, List<SpellcastingClass> Classes, bool Ritual, bool Concentration, string? Key = null,
	int? Minutes = null);

///	<summary>
///	An item of the compendium as the sheet needs it: names, category, weapon and armor data, weight, cost and magic properties.
///	</summary>
public sealed record ContextItem(
	Guid Id,
	string Name,
	string EnglishName,
	EquipmentCategory Category,
	WeaponCategory? WeaponCategory,
	WeaponRange? WeaponRange,
	List<WeaponProperty> WeaponProperties,
	string? DamageDice,
	DamageType? DamageType,
	string? VersatileDamageDice,
	int? NormalRange,
	int? LongRange,
	WeaponMastery? Mastery,
	ArmorCategory? ArmorCategory,
	int? ArmorClass,
	bool ArmorAddsDexterity,
	int? ArmorMaxDexterityBonus,
	int? StrengthRequirement,
	bool StealthDisadvantage,
	ToolCategory? ToolCategory,
	decimal? WeightInPounds,
	int? CostInCopper);

///	<summary>
///	Starting equipment as choices: whole kits (A/B/C) or rows of options (a/b/c). The structure always comes from the
///	English text, so the letters saved with a character mean the same in every language; labels are in the reader's
///	language.
///	</summary>
public sealed record ContextLoadout(List<ContextLoadoutOption> Kits, List<ContextLoadoutRow> Rows)
{
	//	No starting equipment
	public static readonly ContextLoadout Empty = new(new List<ContextLoadoutOption>(), new List<ContextLoadoutRow>());

	//	Whether there is no starting equipment
	public bool IsEmpty => Kits.Count == 0 && Rows.Count == 0;
}

///	<summary>A row of starting equipment: the options (A, B…) the player chooses one of.</summary>
public sealed record ContextLoadoutRow(List<ContextLoadoutOption> Options);

///	<summary>One option of a starting equipment row: its letter and the items it gives.</summary>
public sealed record ContextLoadoutOption(string Letter, List<ContextLoadoutItem> Items);

///	<summary>
///	One item of a starting option: a compendium item, coins, a generic choice ("any simple weapon": <see cref="Pick"/>)
///	or a free text.
///	</summary>
public sealed record ContextLoadoutItem(string Label, int Quantity, Guid? EquipmentId, int? CoinAmount, CoinType? CoinType, LoadoutPick? Pick);

///	<summary>The generic choices a starting equipment option can hold ("any simple weapon", "a musical instrument"…).</summary>
public enum LoadoutPickKind
{
	SimpleWeapon = 1,
	MartialWeapon = 2,
	MusicalInstrument = 3,
	GamingSet = 4,
	ArtisansTools = 5,

	//	The tool chosen as a proficiency of the same background or class ("Gaming Set (the one chosen above)")
	ChosenTool = 6
}

///	<summary>
///	A generic choice of the starting equipment: its kind, whether only melee weapons qualify, and how many to pick.
///	</summary>
public sealed record LoadoutPick(LoadoutPickKind Kind, bool MeleeOnly, int Count);
