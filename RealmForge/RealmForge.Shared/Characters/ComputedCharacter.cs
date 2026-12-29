using RealmForge.Shared.Enums;
using RealmForge.Shared.Localization;
using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Characters;

///	<summary>
///	A problem found in a character: blocking ones stop the save (choices against the rules), the others are choices
///	still to make (a subclass, an Ability Score Improvement, fewer spells than allowed…).
///	</summary>
public sealed record CharacterIssue(string Code, bool Blocking, string Area, IReadOnlyList<string> Args)
{
	///	<summary>The code of the issue with its arguments, for logs and tests</summary>
	public override string ToString() => Args.Count == 0 ? Code : $"{Code} ({string.Join(", ", Args)})";
}

///	<summary>
///	The character input: the header columns and the rules choices, plus the sheet state for the values it affects
///	(equipped armor, adjustments).
///	</summary>
public sealed class CharacterInput
{
	//	The character's name
	public string Name { get; set; } = string.Empty;

	//	The edition the character is built with
	public RulesetVersion Ruleset { get; set; } = RulesetVersion.Dnd5e_2024;

	//	The species
	public Guid SpeciesId { get; set; }

	//	The subspecies or lineage, when the species has them
	public Guid? SubspeciesId { get; set; }

	//	The background
	public Guid BackgroundId { get; set; }

	//	Every rules choice
	public CharacterBuild Build { get; set; } = new();

	//	The play state, for the values it affects
	public CharacterSheetState Sheet { get; set; } = new();

	//	Rule modules of the campaigns the character plays in (they apply besides the ones of the build)
	public List<Guid> CampaignModuleIds { get; set; } = new();
}

///	<summary>
///	A class of the character with its subclass, its level, the choices made for it, and whether it is the starting class.
///	</summary>
public sealed record ClassLevelInfo(ContextClass Class, ContextSubclass? Subclass, int Level, CharacterClassBuild Build, bool Starting);

///	<summary>
///	What happens at one character level: the class and its level, and the choices it opens.
///	</summary>
public sealed record LevelPlanEntry(
	int Level,
	ContextClass Class,
	int ClassLevel,
	bool NewClass,
	bool Improvement,
	bool EpicBoon,
	bool SubclassChoice,
	int HitDie);

///	<summary>
///	A feat the character has: the feat, where it comes from (background, level, species) and the choices made for it.
///	</summary>
public sealed record TakenFeat(ContextFeat Feat, string Source, FeatChoice Choice);

///	<summary>
///	A source of spells of the character (a class, a subclass, a feat): its ability, save DC, attack bonus, spell list, and how
///	many cantrips and spells it knows or prepares.
///	</summary>
public sealed record SpellcastingInfo(
	string Source,
	ClassLevelInfo? Class,
	AbilityScore Ability,
	int SaveDc,
	int AttackBonus,
	SpellcastingClass? SpellList,
	int Cantrips,
	int Spells,
	int MaxSpellLevel,
	IReadOnlyList<Guid> ChosenCantrips,
	IReadOnlyList<Guid> ChosenSpells,
	IReadOnlyList<Guid>? AlwaysPrepared = null)
{
	//	Spells of the subclass and of the features, always prepared (domain, oath, circle, patron spells…)
	public IReadOnlyList<Guid> Always => AlwaysPrepared ?? Array.Empty<Guid>();

	//	Every spell of the source: chosen and always prepared
	public IEnumerable<Guid> Known => ChosenCantrips.Concat(ChosenSpells).Concat(Always).Distinct();
}

///	<summary>
///	A spell a trait gives (species, subclass, feat): cantrips at will, leveled spells once per long rest without a slot.
///	</summary>
public sealed record InnateSpellInfo(string Source, ContextSpell Spell, AbilityScore Ability, int SaveDc, int AttackBonus);

///	<summary>
///	InHand: the weapon is in hand now (false: carried ready, swapped with a bonus action); VersatileDamage only when the
///	other hand is free
///	</summary>
public sealed record AttackInfo(Guid InventoryId, ContextItem Item, int AttackBonus, string Damage, DamageType? DamageType, bool Proficient, string? VersatileDamage,
	bool InHand = true);

///	<summary>
///	The character computed from its choices by CharacterCalculator: every value the sheet and the wizard show (scores,
///	proficiencies, hit points, armor class, attacks, spells, resources, features) and the issues that stop a save.
///	</summary>
public sealed class ComputedCharacter
{
	//	The edition the character was computed with
	public required RulesetVersion Ruleset { get; init; }

	//	The species, as the calculator found it
	public ContextSpecies? Species { get; init; }

	//	The subspecies, as the calculator found it
	public ContextSubspecies? Subspecies { get; init; }

	//	The background, as the calculator found it
	public ContextBackground? Background { get; init; }

	//	The problems found: blocking ones and choices still to make
	public List<CharacterIssue> Issues { get; } = new();

	//	Whether no blocking issue stops the save
	public bool CanSave => Issues.All(i => !i.Blocking);

	//	The character level, the sum of the class levels
	public int Level { get; set; }

	//	The classes with their levels and subclasses
	public List<ClassLevelInfo> Classes { get; } = new();

	//	What each character level grants and the choices it opens
	public List<LevelPlanEntry> Plan { get; } = new();

	//	The base scores before any increase, from Strength to Charisma
	public int[] BaseScores { get; set; } = new int[6];

	//	The increases of the origin, from Strength to Charisma
	public int[] OriginBonuses { get; set; } = new int[6];

	//	The increases of the levels and feats, from Strength to Charisma
	public int[] LevelBonuses { get; set; } = new int[6];

	//	The scores before the improvement of each level (index 0: level 1), for the prerequisites of a feat
	public List<int[]> ScoresBeforeLevel { get; } = new();

	//	The final scores with every increase and cap, from Strength to Charisma
	public int[] FinalScores { get; set; } = new int[6];

	///	<summary>The modifier of an ability from its final score.</summary>
	public int Modifier(AbilityScore ability) => CharacterMath.Modifier(FinalScores[(int)ability - 1]);

	///	<summary>The final score of an ability.</summary>
	public int Score(AbilityScore ability) => FinalScores[(int)ability - 1];

	//	The proficiency bonus of the character level
	public int ProficiencyBonus { get; set; }

	//	The maximum hit points
	public int MaxHitPoints { get; set; }

	//	The hit dice of the classes, by die size
	public List<(int Die, int Count)> HitDice { get; } = new();

	//	The armour categories the character is trained with
	public ArmorTraining ArmorTraining { get; set; }

	//	Whether the character is proficient with martial weapons
	public bool MartialWeapons { get; set; }

	//	The armour class with the armour, shield and adjustments worn now
	public int ArmorClass { get; set; }

	//	The body armour worn, when there is one
	public ContextItem? WornArmor { get; set; }

	//	The shield held, when there is one
	public ContextItem? Shield { get; set; }

	//	The class feature that computes the armour class without armour
	public UnarmoredDefense UnarmoredDefense { get; set; }

	//	The initiative bonus
	public int Initiative { get; set; }

	//	The walking speed in feet
	public int Speed { get; set; }

	//	The passive Wisdom (Perception)
	public int PassivePerception { get; set; }

	//	Whether Jack of All Trades adds half the proficiency bonus to the other checks
	public bool JackOfAllTrades { get; set; }

	//	The saving throws the character is proficient in
	public HashSet<AbilityScore> SaveProficiencies { get; } = new();

	//	A bonus to every saving throw (magic items, features)
	public int SaveBonusAll { get; set; }

	//	The skills the character is proficient in
	public HashSet<Skill> SkillProficiencies { get; } = new();

	//	The skills with expertise
	public HashSet<Skill> Expertise { get; } = new();

	//	The languages the origin grants by itself
	public List<string> FixedLanguages { get; } = new();

	//	How many languages the player still chooses
	public int LanguageChoices { get; set; }

	//	Every language known, fixed and chosen
	public List<string> Languages { get; } = new();

	//	The feats the character has
	public List<TakenFeat> Feats { get; } = new();

	//	The spellcasting sources of the classes and feats
	public List<SpellcastingInfo> Spellcasting { get; } = new();

	//	Spell slots per spell level, index 0 for level 1
	public int[] SpellSlots { get; set; } = new int[9];

	//	Pact Magic slots
	public int PactSlots { get; set; }

	//	The level of the Pact Magic slots
	public int PactSlotLevel { get; set; }

	//	The attacks of the weapons carried
	public List<AttackInfo> Attacks { get; } = new();

	//	The beast the druid is now, when its numbers are the ones above; its attacks take the place of the weapons
	public WildShapeForm? Form { get; set; }

	///	<summary>The bonus to a saving throw: modifier, proficiency and every bonus that applies.</summary>
	public int SaveBonus(AbilityScore ability) =>
		Modifier(ability) + (SaveProficiencies.Contains(ability) ? ProficiencyBonus : 0) + SaveBonusAll + SaveBonusOne[(int)ability - 1];

	// ----- Homebrew rule modules -----

	//	Effects of the active modules with the module they come from, the abilities they add, the extra training
	public List<(RuleEffect Effect, string Module)> ModuleEffects { get; set; } = new();

	//	The active modules
	public List<ContextModule> Modules { get; set; } = new();

	//	The abilities the modules add, with their final scores
	public List<ExtraAbilityScore> ExtraAbilities { get; } = new();

	//	Bonuses of the modules to each saving throw, from Strength to Charisma
	public int[] SaveBonusOne { get; } = new int[6];

	//	Bonuses of the modules to single skills
	public Dictionary<Skill, int> SkillBonusExtra { get; } = new();

	//	Tool proficiencies the modules add
	public HashSet<string> ExtraTools { get; } = new(StringComparer.OrdinalIgnoreCase);

	//	Tool proficiencies of the background and the starting class (fixed ones and the tools picked), by name, and the
	//	compendium ids of the tools picked
	public List<string> Tools { get; } = new();

	//	The compendium ids of the tools picked
	public List<Guid> ChosenTools { get; } = new();
	//	Eldritch Invocations known, in the reader's language
	public List<ContextOption> Invocations { get; } = new();

	//	Base scores, origin and level increases of the added abilities while the calculator runs (by key)
	internal Dictionary<string, int> ExtraRunning { get; } = new(StringComparer.OrdinalIgnoreCase);

	//	Level increases of the added abilities, by key
	internal Dictionary<string, int> ExtraLevelBonus { get; } = new(StringComparer.OrdinalIgnoreCase);

	///	<summary>The sum of the values of every module effect of one kind.</summary>
	public int ModuleSum(RuleEffectKind kind) => ModuleEffects.Where(e => e.Effect.Kind == kind).Sum(e => e.Effect.Value);

	///	<summary>An ability added by a rule module, by its key; null when there is none.</summary>
	public ExtraAbilityScore? Extra(string? key) => key is null ? null : ExtraAbilities.FirstOrDefault(a => string.Equals(a.Key, key, StringComparison.OrdinalIgnoreCase));

	//	Bonus to every ability check (magic items) and the damage types resisted thanks to items
	public int CheckBonusAll { get; set; }

	//	The damage types resisted thanks to items
	public List<DamageType> Resistances { get; } = new();

	//	Senses and speeds of the traits (feet; 0: none)
	public int Darkvision { get; set; }

	//	Blindsight
	public int Blindsight { get; set; }

	//	Truesight
	public int Truesight { get; set; }

	//	Climbing speed
	public int ClimbSpeed { get; set; }

	//	Swimming speed
	public int SwimSpeed { get; set; }

	//	Flying speed
	public int FlySpeed { get; set; }

	//	The damage types the character is immune to
	public List<DamageType> Immunities { get; } = new();

	//	Heavy Armor Master: bludgeoning, piercing and slashing damage reduced by this much
	public int DamageReduction { get; set; }

	//	The breath weapon of the species, when it has one
	public BreathWeapon? Breath { get; set; }

	//	The spells the traits grant, cast without class spell slots
	public List<InnateSpellInfo> InnateSpells { get; } = new();

	//	Weapons known by name besides the categories (2014 dwarven and elven weapon training)
	public HashSet<string> ExtraWeapons { get; } = new(StringComparer.OrdinalIgnoreCase);

	//	Bonus to the checks of one ability (2024 Fey Wanderer: Wisdom to Charisma checks), and the abilities whose
	//	checks get half the Proficiency Bonus rounded up when not proficient (2014 Remarkable Athlete)
	public int[] AbilityCheckBonus { get; } = new int[6];

	//	The abilities whose checks get half the Proficiency Bonus rounded up when not proficient
	public HashSet<AbilityScore> RemarkableAthlete { get; } = new();

	//	Ability check without a skill: modifier, Jack of All Trades / Remarkable Athlete, bonuses
	public int AbilityCheck(AbilityScore ability) => Modifier(ability) + HalfProficiency(ability) + AbilityCheckBonus[(int)ability - 1] + CheckBonusAll;

	private int HalfProficiency(AbilityScore ability) =>
		RemarkableAthlete.Contains(ability) ? (ProficiencyBonus + 1) / 2 : JackOfAllTrades ? ProficiencyBonus / 2 : 0;

	///	<summary>The bonus to a skill check: modifier, proficiency or expertise, and every bonus that applies.</summary>
	public int SkillBonus(Skill skill) => SkillBase(skill) + CheckBonusAll + AbilityCheckBonus[(int)GameTerms.SkillAbility(skill) - 1] + SkillBonusExtra.GetValueOrDefault(skill);

	private int SkillBase(Skill skill)
	{
		var mod = Modifier(GameTerms.SkillAbility(skill));
		if (Expertise.Contains(skill))
		{
			return mod + 2 * ProficiencyBonus;
		}
		if (SkillProficiencies.Contains(skill))
		{
			return mod + ProficiencyBonus;
		}

		return mod + HalfProficiency(GameTerms.SkillAbility(skill));
	}

	///	<summary>The levels the character has in a class, by the class key.</summary>
	public int ClassLevel(string key) => Classes.Where(c => c.Class.Key == key).Sum(c => c.Level);

	///	<summary>
	///	The spellcasting sources and, as sources without a class, the spells of the traits grouped by where they come
	///	from (species, subclass, a feat): what the sheet, the turn summary and the PDF list.
	///	</summary>
	public IEnumerable<SpellcastingInfo> AllSpellSources()
	{
		foreach (var source in Spellcasting)
		{
			yield return source;
		}
		foreach (var group in InnateSpells.GroupBy(s => (s.Source, s.Ability)))
		{
			var first = group.First();
			var cantrips = group.Where(s => s.Spell.Level == 0).Select(s => s.Spell.Id).ToList();
			var leveled = group.Where(s => s.Spell.Level > 0).Select(s => s.Spell.Id).ToList();
			yield return new SpellcastingInfo(group.Key.Source, null, group.Key.Ability, first.SaveDc, first.AttackBonus, null,
				cantrips.Count, leveled.Count, group.Max(s => s.Spell.Level), cantrips, leveled);
		}
	}

	///	<summary>Adds a blocking issue, in the wizard step that its code belongs to.</summary>
	public void Error(string code, params object?[] args) => Add(code, true, IssueAreas.Of(code), args);

	///	<summary>Adds a choice still to make, in the wizard step that its code belongs to.</summary>
	public void Todo(string code, params object?[] args) => Add(code, false, IssueAreas.Of(code), args);

	///	<summary>Adds a blocking issue in a given wizard step.</summary>
	public void ErrorIn(string area, string code, params object?[] args) => Add(code, true, area, args);

	///	<summary>Adds a choice still to make in a given wizard step.</summary>
	public void TodoIn(string area, string code, params object?[] args) => Add(code, false, area, args);

	private void Add(string code, bool blocking, string area, object?[] args) =>
		Issues.Add(new CharacterIssue(code, blocking, area, args.Select(a => a?.ToString() ?? string.Empty).ToList()));
}

///	<summary>
///	Wizard step where an issue is fixed.
///	</summary>
public static class IssueAreas
{
	//	The identity step: name and level
	public const string Identity = "identity";

	//	The species step
	public const string Species = "species";

	//	The class step
	public const string Class = "class";

	//	The background step
	public const string Background = "background";

	//	The ability scores step
	public const string Abilities = "abilities";

	//	The progression step: the choices of each level
	public const string Progression = "progression";

	//	The languages step
	public const string Languages = "languages";

	//	The equipment step
	public const string Equipment = "equipment";

	//	The spells step
	public const string Spells = "spells";

	///	<summary>The step of a choice by where it comes from: the origin, the species, or a level.</summary>
	public static string OfSource(string source) => source switch
	{
		"origin" => Background,
		"species" => Species,
		_ => Progression
	};

	///	<summary>The step that fixes an issue, by its code.</summary>
	public static string Of(string code) => code switch
	{
		IssueCodes.Name or IssueCodes.Level => Identity,
		IssueCodes.Species or IssueCodes.Subspecies or IssueCodes.SubspeciesMissing or IssueCodes.Size or IssueCodes.SpeciesFeatMissing
			or IssueCodes.SpeciesOption or IssueCodes.SpeciesOptionMissing => Species,
		IssueCodes.Background => Background,
		IssueCodes.Class => Class,
		IssueCodes.BaseScores or IssueCodes.ScoreCap => Abilities,
		IssueCodes.Languages or IssueCodes.LanguagesMissing => Languages,
		IssueCodes.Spells or IssueCodes.CantripsMissing or IssueCodes.SpellsMissing => Spells,
		IssueCodes.Equipment => Equipment,
		_ => Progression
	};
}
