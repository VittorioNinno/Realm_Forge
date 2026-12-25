using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Characters;

///	<summary>
///	What a rule effect does. Written as data by Homebrew rule modules (and, later, by Homebrew feats, traits and
///	features), applied by the calculator: numbers (+N), training, defences and senses, an extra ability score, a
///	resource with uses.
///	</summary>
public enum RuleEffectKind
{
	//	+N to a value (Initiative with Text "pb": the Proficiency Bonus instead of a number)
	ArmorClass = 1,
	SavingThrows = 2,
	AbilityChecks = 3,
	Initiative = 4,
	Speed = 5,
	MaxHitPoints = 6,
	MaxHitPointsPerLevel = 7,
	SpellAttack = 8,
	SpellSaveDc = 9,
	AbilityScore = 10,
	Skill = 11,
	SavingThrow = 12,

	//	Training
	SkillProficiency = 20,
	Expertise = 21,
	SaveProficiency = 22,
	WeaponTraining = 23,
	ArmorTraining = 24,
	ToolProficiency = 25,
	Language = 26,

	//	Defences and senses
	Resistance = 30,
	Immunity = 31,
	Darkvision = 32,

	//	Another way to move: Text "climb", "swim" or "fly", Value in feet (0: as the walking Speed)
	SpeedMode = 33,

	//	A base Armor Class of the body (scales, a shell): Value, plus Dexterity with Text "dex"; used when better than
	//	what the armor worn gives, shields add as usual
	NaturalArmor = 34,

	//	Advantage on saving throws: of an ability (Ability, all when null) against something (Text: spells or a
	//	condition, always when empty)
	SaveAdvantage = 35,

	//	Building blocks of a module
	ExtraAbility = 40,
	Resource = 41,

	//	Automations: a feature used at the table (its part of the turn, its dice, what the roll does, the resource it
	//	spends) and extra damage on the hits of an attack (asked before rolling, or always added)
	Ability = 50,
	OnHitDamage = 51,

	//	A natural weapon for Unarmed Strikes (claws, horns, a bite): its name, Roll + Strength of DamageType
	UnarmedStrike = 52,

	//	Choices of a species or lineage made in the wizard, and the spells of its traits: skills to choose (Value, from
	//	Text: skill names joined by ",", any when empty), a feat (Text "origin" for an Origin feat), a spell always
	//	known (Text: its id or Base key, from the character level Level; Ability, or AbilityKey "choice" for
	//	Intelligence, Wisdom or Charisma chosen with the species), cantrips to choose (Value, of the list in Text)
	SkillChoice = 60,
	FeatChoice = 61,
	InnateSpell = 62,
	CantripChoice = 63,

	//	Tools to choose (Value, of the kinds in Text: tool categories joined by ",", any tool when empty)
	ToolChoice = 64
}

///	<summary>Which attacks extra damage on the hits joins.</summary>
public enum AttackReachFilter
{
	Any = 0,
	Melee = 1,
	Ranged = 2
}

///	<summary>
///	How many uses a resource has.
///	</summary>
public enum ResourceUses
{
	Fixed = 1,
	AbilityModifier = 2,
	ProficiencyBonus = 3,
	CharacterLevel = 4
}

///	<summary>
///	One rule effect. Which fields count depends on the kind:
///	numbers: Value (and Ability or AbilityKey for AbilityScore / SavingThrow, Skill for Skill);
///	training: Skill, Ability / AbilityKey (save), Text (weapon "simple" / "martial" / a weapon's English name, armor
///	"light" / "medium" / "heavy" / "shield", a tool, a language);
///	defences: DamageType; Darkvision: Value in feet;
///	ExtraAbility: Key, NameIt / NameEn, ShortIt / ShortEn (three letters), Value = its value in the standard array
///	(default 10), Points = extra points for the point buy, Save = it has a saving throw;
///	Resource: NameIt / NameEn, Uses (with Value, Ability / AbilityKey), Reset.
///	Ability: NameIt / NameEn, Slot, Roll (dice with MOD, PB, LV: the modifier of Ability / AbilityKey, the proficiency
///	bonus, the character level), Outcome ("heal", "temp" or "none"), Resource (the name of a resource of the same
///	entry: one use spent), Text (a note).
///	OnHitDamage: NameIt / NameEn, Roll, DamageType, Attacks, OncePerTurn, Automatic (added without asking), Resource.
///	Level: the character level from which it works (1 for modules).
///	</summary>
public sealed class RuleEffect
{
	//	What the effect does
	public RuleEffectKind Kind { get; set; }

	//	The number of the effect: a bonus, feet of a sense, the array value of an added ability, the uses of a
	//	resource
	public int Value { get; set; }

	//	The ability it applies to, one of the six
	public AbilityScore? Ability { get; set; }

	//	The key of an ability added by a module, instead of one of the six
	public string? AbilityKey { get; set; }

	//	The skill it applies to
	public Skill? Skill { get; set; }

	//	The damage type of a defence or of extra damage
	public DamageType? DamageType { get; set; }

	//	A text: the weapon, armour, tool or language of a training, or the note of an ability
	public string? Text { get; set; }

	//	The character level from which it works
	public int Level { get; set; } = 1;

	//	The key of an added ability ("luck")
	public string? Key { get; set; }

	//	The Italian name
	public string? NameIt { get; set; }

	//	The English name
	public string? NameEn { get; set; }

	//	The Italian abbreviation of an added ability (three letters)
	public string? ShortIt { get; set; }

	//	The English abbreviation of an added ability (three letters)
	public string? ShortEn { get; set; }

	//	The extra points of the point buy that an added ability brings
	public int Points { get; set; }

	//	Whether an added ability has a saving throw
	public bool Save { get; set; }

	//	How the uses of a resource are counted
	public ResourceUses Uses { get; set; } = ResourceUses.Fixed;

	//	When a resource comes back
	public ResourceReset Reset { get; set; } = ResourceReset.LongRest;

	//	The part of the turn an ability takes (action, bonus action, reaction…)
	public FeatureSlot? Slot { get; set; }

	//	The dice an ability or extra damage rolls, with the words MOD, PB and LV
	public string? Roll { get; set; }

	//	What an ability does with its roll: "heal", "temp" or "none"
	public string? Outcome { get; set; }

	//	The name of a resource of the same entry that loses one use each time
	public string? Resource { get; set; }

	//	Which attacks extra damage joins
	public AttackReachFilter Attacks { get; set; }

	//	Whether extra damage applies once per turn only
	public bool OncePerTurn { get; set; }

	//	Whether extra damage is added without asking
	public bool Automatic { get; set; }

	///	<summary>The name in a language, the other one when missing, else the key.</summary>
	public string Name(LanguageCode lang) => (lang == LanguageCode.It ? NameIt ?? NameEn : NameEn ?? NameIt) ?? Key ?? string.Empty;

	///	<summary>The abbreviation in a language, or the first three letters of the name.</summary>
	public string Short(LanguageCode lang)
	{
		var value = lang == LanguageCode.It ? ShortIt ?? ShortEn : ShortEn ?? ShortIt;
		return string.IsNullOrWhiteSpace(value) ? Name(lang).Length >= 3 ? Name(lang)[..3].ToUpperInvariant() : Name(lang).ToUpperInvariant() : value;
	}
}

///	<summary>
///	A Homebrew rule module as the calculator sees it (the modules the user can read, see CharacterContextDto).
///	</summary>
public sealed record ContextModule(Guid Id, string Name, List<RuleEffect> Effects);

///	<summary>
///	An ability score added by a module (Fortuna): its definition (names, array value, saving throw), the final score
///	(base, increases, effects) and its saving throw.
///	</summary>
public sealed record ExtraAbilityScore(string Key, RuleEffect Definition, int Score, int Modifier, bool SaveProficient, int SaveBonus, string Module)
{
	//	Whether the added ability has a saving throw
	public bool HasSave => Definition.Save;
}

///	<summary>
///	How the calculator uses the modules of a character: the active ones (chosen in the build, or of its campaigns),
///	their effects from the level they unlock at, the added abilities.
///	</summary>
public static class RuleModules
{
	//	The highest score an added ability can reach
	public const int MaxScore = 30;

	///	<summary>
	///	Turns on the modules of a character (those of the build and of its campaigns), adding their effects and
	///	abilities to the result; a module the user cannot read is an issue.
	///	</summary>
	public static void Activate(CharacterInput input, CharacterContextDto context, ComputedCharacter result)
	{
		var available = context.Modules ?? new List<ContextModule>();
		foreach (var id in input.Build.ModuleIds.Where(id => available.All(m => m.Id != id)))
		{
			result.Error(IssueCodes.Module, id.ToString());
		}
		var ids = input.Build.ModuleIds.Concat(input.CampaignModuleIds).ToHashSet();
		result.Modules = available.Where(m => ids.Contains(m.Id)).ToList();
		result.ModuleEffects = result.Modules
			.SelectMany(m => m.Effects.Where(e => e.Level <= result.Level).Select(e => (e, m.Name)))
			.ToList();

		//	The effects of the Homebrew the character uses: species and lineage, feats (from the character level), class
		//	and subclass features (from the class level)
		void From(IEnumerable<RuleEffect>? effects, string? source, int reach)
		{
			if (effects is not null)
			{
				result.ModuleEffects.AddRange(effects.Where(e => e.Level <= reach).Select(e => (e, source ?? string.Empty)));
			}
		}
		var build = input.Build;
		var species = context.Species.FirstOrDefault(s => s.Id == input.SpeciesId);
		From(species?.Effects, species?.Name, result.Level);
		var subspecies = species?.Subspecies.FirstOrDefault(s => s.Id == input.SubspeciesId);
		From(subspecies?.Effects, subspecies?.Name, result.Level);

		var originFeat = context.Backgrounds.FirstOrDefault(b => b.Id == input.BackgroundId)?.OriginFeatId;
		var feats = new[] { build.SpeciesFeatId, originFeat }
			.Concat(build.Levels.Select(l => l.FeatId))
			.Concat(build.Classes.Select(c => c.FightingStyleFeatId))
			.OfType<Guid>()
			.Distinct();
		foreach (var id in feats)
		{
			if (context.Feats.FirstOrDefault(f => f.Id == id) is { Effects: not null } feat)
			{
				From(feat.Effects, feat.Name, result.Level);
			}
		}

		foreach (var entry in build.Classes)
		{
			if (context.Classes.FirstOrDefault(c => c.Id == entry.ClassId) is not { } cls)
			{
				continue;
			}
			var classLevel = build.Levels.Count(l => l.ClassId == cls.Id);
			From(cls.Effects, cls.Name, classLevel);
			var subclass = cls.Subclasses.FirstOrDefault(s => s.Id == entry.SubclassId);
			From(subclass?.Effects, subclass?.Name, classLevel);
		}
	}

	///	<summary>
	///	The abilities added by the active modules, once each (the first module with a key wins), in module order.
	///	</summary>
	public static List<(RuleEffect Definition, string Module)> ExtraDefinitions(ComputedCharacter result) => result.ModuleEffects
		.Where(e => e.Effect.Kind == RuleEffectKind.ExtraAbility && !string.IsNullOrWhiteSpace(e.Effect.Key))
		.GroupBy(e => e.Effect.Key!.Trim().ToLowerInvariant())
		.Select(g => g.First())
		.ToList();

	///	<summary>
	///	Base scores of the added abilities from the build (10 when missing), validated with the six by the caller.
	///	</summary>
	public static List<int> ExtraBaseScores(CharacterBuild build, List<(RuleEffect Definition, string Module)> extras) => extras
		.Select(e => build.ExtraScores.FirstOrDefault(kv => string.Equals(kv.Key, e.Definition.Key, StringComparison.OrdinalIgnoreCase)) is { Key: not null } kv ? kv.Value : 10)
		.ToList();

	///	<summary>The value of an added ability in the standard array, 10 when outside 3 to 18.</summary>
	public static int ArrayValue(RuleEffect definition) => definition.Value is >= 3 and <= 18 ? definition.Value : 10;

	//	+N to one of the six scores
	public static void ApplyToScores(ComputedCharacter result, int[] running)
	{
		foreach (var (effect, _) in result.ModuleEffects.Where(e => e.Effect.Kind == RuleEffectKind.AbilityScore && e.Effect.Ability is { } a && Enum.IsDefined(a)))
		{
			var index = (int)effect.Ability!.Value - 1;
			running[index] = Math.Min(MaxScore, running[index] + effect.Value);
		}
	}

	//	The added abilities with their final score and saving throw
	public static void FinishExtras(ComputedCharacter result)
	{
		foreach (var (definition, module) in ExtraDefinitions(result))
		{
			var key = definition.Key!;
			var score = result.ExtraRunning.GetValueOrDefault(key, 10)
				+ result.ModuleEffects.Where(e => e.Effect.Kind == RuleEffectKind.AbilityScore && e.Effect.Ability is null && Is(e.Effect.AbilityKey, key)).Sum(e => e.Effect.Value);
			score = Math.Clamp(score, 1, MaxScore);
			var modifier = CharacterMath.Modifier(score);
			var proficient = result.ModuleEffects.Any(e => e.Effect.Kind == RuleEffectKind.SaveProficiency && Is(e.Effect.AbilityKey, key));
			var save = modifier + (proficient ? result.ProficiencyBonus : 0) + result.SaveBonusAll
				+ result.ModuleEffects.Where(e => e.Effect.Kind == RuleEffectKind.SavingThrow && Is(e.Effect.AbilityKey, key)).Sum(e => e.Effect.Value);
			result.ExtraAbilities.Add(new ExtraAbilityScore(key, definition, score, modifier, proficient, save, module));
		}
	}

	//	Training, per-save and per-skill bonuses, defences and senses
	public static void ApplyTraining(ComputedCharacter result)
	{
		foreach (var (e, _) in result.ModuleEffects)
		{
			switch (e.Kind)
			{
				case RuleEffectKind.SaveProficiency when e.Ability is { } a && Enum.IsDefined(a):
					result.SaveProficiencies.Add(a);
					break;
				case RuleEffectKind.SavingThrow when e.Ability is { } a && Enum.IsDefined(a):
					result.SaveBonusOne[(int)a - 1] += e.Value;
					break;
				case RuleEffectKind.SkillProficiency when e.Skill is { } skill:
					result.SkillProficiencies.Add(skill);
					break;
				case RuleEffectKind.Expertise when e.Skill is { } skill:
					result.SkillProficiencies.Add(skill);
					result.Expertise.Add(skill);
					break;
				case RuleEffectKind.Skill when e.Skill is { } skill:
					result.SkillBonusExtra[skill] = result.SkillBonusExtra.GetValueOrDefault(skill) + e.Value;
					break;
				case RuleEffectKind.WeaponTraining when e.Text is { } text:
					if (string.Equals(text, "martial", StringComparison.OrdinalIgnoreCase))
					{
						result.MartialWeapons = true;
					}
					else if (!string.Equals(text, "simple", StringComparison.OrdinalIgnoreCase))
					{
						result.ExtraWeapons.Add(text.Trim());
					}
					break;
				case RuleEffectKind.ArmorTraining when e.Text is { } text:
					result.ArmorTraining |= text.ToLowerInvariant() switch
					{
						"light" => ArmorTraining.Light,
						"medium" => ArmorTraining.Medium,
						"heavy" => ArmorTraining.Heavy,
						"shield" => ArmorTraining.Shield,
						_ => ArmorTraining.None
					};
					break;
				case RuleEffectKind.ToolProficiency when !string.IsNullOrWhiteSpace(e.Text):
					result.ExtraTools.Add(e.Text.Trim());
					break;
				case RuleEffectKind.Resistance when e.DamageType is { } damage && !result.Resistances.Contains(damage):
					result.Resistances.Add(damage);
					break;
				case RuleEffectKind.Immunity when e.DamageType is { } damage && !result.Immunities.Contains(damage):
					result.Immunities.Add(damage);
					break;
				case RuleEffectKind.Darkvision:
					result.Darkvision = Math.Max(result.Darkvision, e.Value);
					break;
			}
		}
		result.Resistances.RemoveAll(d => result.Immunities.Contains(d));
	}

	///	<summary>
	///	Uses of a module resource for this character (at least 1).
	///	</summary>
	public static int Uses(RuleEffect e, ComputedCharacter c) => Math.Max(1, e.Uses switch
	{
		ResourceUses.AbilityModifier when e.Ability is { } a && Enum.IsDefined(a) => c.Modifier(a) + e.Value,
		ResourceUses.AbilityModifier => (c.Extra(e.AbilityKey)?.Modifier ?? 0) + e.Value,
		ResourceUses.ProficiencyBonus => c.ProficiencyBonus + e.Value,
		ResourceUses.CharacterLevel => c.Level + e.Value,
		_ => e.Value
	});

	private static bool Is(string? key, string other) => key is not null && string.Equals(key.Trim(), other, StringComparison.OrdinalIgnoreCase);

	///	<summary>
	///	The dice of an automation for this character: MOD, PB and LV replaced by the modifier of its ability, the
	///	proficiency bonus and the character level ("1d8+MOD" → "1d8+3"); null when it has none or it does not read as dice.
	///	</summary>
	public static string? RollOf(RuleEffect e, ComputedCharacter c)
	{
		if (string.IsNullOrWhiteSpace(e.Roll))
		{
			return null;
		}
		var modifier = e.Ability is { } a && Enum.IsDefined(a) ? c.Modifier(a) : c.Extra(e.AbilityKey)?.Modifier ?? 0;
		var text = AutomationRules.Resolve(e.Roll, modifier, c.ProficiencyBonus, c.Level);
		return Rules.DiceNotation.TryParse(text, out var parsed) ? parsed.Text : null;
	}

	///	<summary>The key of the resource of an entry an automation spends (as CharacterResources keys it), or null.</summary>
	public static string? ResourceKeyOf(RuleEffect e, string source) =>
		string.IsNullOrWhiteSpace(e.Resource) ? null : $"module:{source}:{e.Resource.Trim()}".ToLowerInvariant();
}

///	<summary>
///	The dice of the automations: the words they may use for numbers of the character, replaced before rolling.
///	</summary>
public static class AutomationRules
{
	//	What an ability can do with its roll
	public static readonly string[] Outcomes = ["none", "heal", "temp"];

	///	<summary>Replaces MOD, PB and LV of a roll with the modifier, the proficiency bonus and the character level.</summary>
	public static string Resolve(string roll, int modifier, int proficiency, int level)
	{
		static string Signed(int n) => n < 0 ? $"-{-n}" : n.ToString(System.Globalization.CultureInfo.InvariantCulture);
		var text = roll.Replace(" ", string.Empty).Replace('−', '-').ToUpperInvariant();
		text = text.Replace("+MOD", modifier < 0 ? $"-{-modifier}" : $"+{modifier}").Replace("MOD", Signed(modifier));
		text = text.Replace("PB", proficiency.ToString(System.Globalization.CultureInfo.InvariantCulture))
			.Replace("LV", level.ToString(System.Globalization.CultureInfo.InvariantCulture));
		return text.Replace("+-", "-").Replace("--", "+").ToLowerInvariant();
	}

	///	<summary>Whether a roll reads as dice once its words are replaced (any numbers).</summary>
	public static bool Valid(string? roll) => !string.IsNullOrWhiteSpace(roll) && roll.Length <= 30
		&& Rules.DiceNotation.TryParse(Resolve(roll, 2, 2, 5), out _);
}

///	<summary>
///	Checks of the effects written by a person (the API refuses the module otherwise).
///	</summary>
public static class RuleEffectRules
{
	//	The most effects an entry may have
	public const int MaxEffects = 30;

	//	The most abilities a module may add
	public const int MaxExtraAbilities = 3;

	//	The weapon categories a training may name
	public static readonly string[] WeaponTexts = ["simple", "martial"];

	//	The armour categories a training may name
	public static readonly string[] ArmorTexts = ["light", "medium", "heavy", "shield"];

	///	<summary>
	///	The first problem of a list of effects (a code for the client), or null.
	///	</summary>
	public static string? Validate(IReadOnlyList<RuleEffect> effects)
	{
		if (effects.Count > MaxEffects)
		{
			return "TooManyEffects";
		}
		var keys = effects.Where(e => e.Kind == RuleEffectKind.ExtraAbility).Select(e => e.Key?.Trim().ToLowerInvariant()).ToList();
		if (keys.Count > MaxExtraAbilities || keys.Any(string.IsNullOrEmpty) || keys.Distinct().Count() != keys.Count)
		{
			return "ExtraAbility";
		}
		foreach (var e in effects)
		{
			if (!Enum.IsDefined(e.Kind) || e.Level is < 1 or > 20 || Math.Abs(e.Value) > 100 || (e.Text?.Length ?? 0) > 60
				|| (e.NameIt?.Length ?? 0) > 40 || (e.NameEn?.Length ?? 0) > 40 || (e.ShortIt?.Length ?? 0) > 4 || (e.ShortEn?.Length ?? 0) > 4
				|| (e.Roll?.Length ?? 0) > 30 || (e.Resource?.Length ?? 0) > 40 || (e.Outcome?.Length ?? 0) > 10)
			{
				return "Invalid";
			}
			var problem = e.Kind switch
			{
				RuleEffectKind.AbilityScore or RuleEffectKind.SavingThrow or RuleEffectKind.SaveProficiency
					when e.Ability is null && string.IsNullOrWhiteSpace(e.AbilityKey) => "Ability",
				RuleEffectKind.Skill or RuleEffectKind.SkillProficiency or RuleEffectKind.Expertise when e.Skill is null => "Skill",
				RuleEffectKind.WeaponTraining when string.IsNullOrWhiteSpace(e.Text) => "Text",
				RuleEffectKind.ArmorTraining when !ArmorTexts.Contains(e.Text) => "Text",
				RuleEffectKind.ToolProficiency or RuleEffectKind.Language when string.IsNullOrWhiteSpace(e.Text) => "Text",
				RuleEffectKind.Resistance or RuleEffectKind.Immunity when e.DamageType is null => "DamageType",
				RuleEffectKind.Darkvision when e.Value is <= 0 or > 300 => "Value",
				RuleEffectKind.Initiative when e.Text is not (null or "" or HomebrewChoices.ProficiencyBonus) => "Text",
				RuleEffectKind.NaturalArmor when e.Value is < 10 or > 25 => "Value",
				RuleEffectKind.NaturalArmor when e.Text is not (null or "" or "dex") => "Text",
				RuleEffectKind.SaveAdvantage when !string.IsNullOrEmpty(e.Text) && !HomebrewChoices.SaveAgainst.Contains(e.Text) => "Text",
				RuleEffectKind.UnarmedStrike when string.IsNullOrWhiteSpace(e.NameIt ?? e.NameEn) => "Name",
				RuleEffectKind.UnarmedStrike when !System.Text.RegularExpressions.Regex.IsMatch(e.Roll ?? string.Empty, @"^\d{1,2}d(4|6|8|10|12)$") || e.DamageType is null => "Roll",
				RuleEffectKind.ToolChoice when e.Value is < 1 or > 3 || HomebrewChoices.ToolCategoriesOf(e.Text) is null => "Value",
				RuleEffectKind.SpeedMode when !HomebrewChoices.SpeedModes.Contains(e.Text) || e.Value is < 0 or > 300 => "Text",
				RuleEffectKind.SkillChoice when e.Value is < 1 or > 6 || !HomebrewChoices.SkillsOf(e.Text).Valid => "Value",
				RuleEffectKind.FeatChoice when e.Text is not (null or "" or "origin") => "Text",
				RuleEffectKind.InnateSpell when string.IsNullOrWhiteSpace(e.Text) => "Text",
				RuleEffectKind.InnateSpell when e.Ability is null && e.AbilityKey is not (null or HomebrewChoices.ChosenAbility) => "Ability",
				RuleEffectKind.CantripChoice when e.Value is < 1 or > 4 || HomebrewChoices.ListOf(e.Text) is null => "Value",
				RuleEffectKind.ExtraAbility when string.IsNullOrWhiteSpace(e.NameIt) && string.IsNullOrWhiteSpace(e.NameEn) => "Name",
				RuleEffectKind.ExtraAbility when e.Value is < 3 or > 18 && e.Value != 0 => "Value",
				RuleEffectKind.Resource when string.IsNullOrWhiteSpace(e.NameIt) && string.IsNullOrWhiteSpace(e.NameEn) => "Name",
				RuleEffectKind.Resource when e.Uses == ResourceUses.Fixed && e.Value is < 1 or > 50 => "Value",
				RuleEffectKind.Resource when e.Uses == ResourceUses.AbilityModifier && e.Ability is null && string.IsNullOrWhiteSpace(e.AbilityKey) => "Ability",
				RuleEffectKind.Ability or RuleEffectKind.OnHitDamage when string.IsNullOrWhiteSpace(e.NameIt) && string.IsNullOrWhiteSpace(e.NameEn) => "Name",
				RuleEffectKind.Ability when e.Roll is not null && !AutomationRules.Valid(e.Roll) => "Roll",
				RuleEffectKind.Ability when e.Slot is { } slot && !Enum.IsDefined(slot) => "Invalid",
				RuleEffectKind.Ability when e.Outcome is not null && !AutomationRules.Outcomes.Contains(e.Outcome) => "Invalid",
				RuleEffectKind.OnHitDamage when !AutomationRules.Valid(e.Roll) => "Roll",
				RuleEffectKind.OnHitDamage when !Enum.IsDefined(e.Attacks) => "Invalid",
				RuleEffectKind.Ability or RuleEffectKind.OnHitDamage when e.Resource is { } resource && !effects.Any(r => r.Kind == RuleEffectKind.Resource
					&& (string.Equals(r.NameEn?.Trim() ?? r.NameIt?.Trim(), resource.Trim(), StringComparison.OrdinalIgnoreCase))) => "Resource",
				_ => null
			};
			if (problem is not null)
			{
				return problem;
			}
		}
		return null;
	}
}

///	<summary>
///	The JSON of a list of effects as stored with a module, a feat, a species or a class feature.
///	</summary>
public static class RuleEffectJson
{
	private static readonly System.Text.Json.JsonSerializerOptions Options = new(System.Text.Json.JsonSerializerDefaults.Web);

	///	<summary>The effects of a JSON text; an empty list when it is missing or not valid.</summary>
	public static List<RuleEffect> Read(string? json)
	{
		try
		{
			return string.IsNullOrWhiteSpace(json) ? new() : System.Text.Json.JsonSerializer.Deserialize<List<RuleEffect>>(json, Options) ?? new();
		}
		catch (System.Text.Json.JsonException)
		{
			return new();
		}
	}

	///	<summary>
	///	Cleaned JSON (keys in lower case, texts trimmed, empty names dropped) of the effects of a Homebrew entry.
	///	</summary>
	public static string Write(IEnumerable<RuleEffect>? effects) => System.Text.Json.JsonSerializer.Serialize(Clean(effects?.ToList() ?? new()), Options);

	///	<summary>Cleans a list of effects in place: keys in lower case, texts trimmed, empty names dropped.</summary>
	public static List<RuleEffect> Clean(List<RuleEffect> effects)
	{
		static string? Trim(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
		foreach (var e in effects)
		{
			e.Key = Trim(e.Key)?.ToLowerInvariant();
			e.AbilityKey = Trim(e.AbilityKey)?.ToLowerInvariant();
			e.Text = Trim(e.Text);
			e.NameIt = Trim(e.NameIt);
			e.NameEn = Trim(e.NameEn);
			e.ShortIt = Trim(e.ShortIt)?.ToUpperInvariant();
			e.ShortEn = Trim(e.ShortEn)?.ToUpperInvariant();
			e.Roll = Trim(e.Roll);
			e.Outcome = Trim(e.Outcome)?.ToLowerInvariant();
			e.Resource = Trim(e.Resource);
		}
		return effects;
	}
}
