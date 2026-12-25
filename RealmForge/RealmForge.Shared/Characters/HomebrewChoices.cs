using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>
///	The choices and spells a Homebrew species or lineage declares with its rule effects (see RuleEffectKind 60-63 and
///	SpeedMode): the same selections the wizard offers for the Base species (trait skills, Versatile feat, lineage
///	spells and their ability, a cantrip), read from the effects instead of the species key.
///	</summary>
public static class HomebrewChoices
{
	//	The ability of an effect chosen by the player instead of fixed
	public const string ChosenAbility = "choice";

	//	The kinds of movement a SpeedMode effect can give
	public static readonly string[] SpeedModes = ["climb", "swim", "fly"];

	//	The word for the proficiency bonus in the value of an effect
	public const string ProficiencyBonus = "pb";

	//	What an advantage on saving throws can be against (empty: always)
	public static readonly string[] SaveAgainst = ["spells", "magic", "charmed", "frightened", "poisoned", "stunned", "paralyzed", "prone", "restrained", "grappled", "blinded", "deafened", "exhaustion"];

	///	<summary>
	///	The tool categories a ToolChoice names (any when empty); null when the text names one that does not exist.
	///	</summary>
	public static IReadOnlyList<ToolCategory>? ToolCategoriesOf(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return Enum.GetValues<ToolCategory>();
		}
		var categories = new List<ToolCategory>();
		foreach (var part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			if (!Enum.TryParse<ToolCategory>(part, true, out var category) || !Enum.IsDefined(category))
			{
				return null;
			}
			categories.Add(category);
		}
		return categories.Count == 0 ? null : categories.Distinct().ToList();
	}

	///	<summary>
	///	Tools to choose with the species: how many and of which kinds (null: none).
	///	</summary>
	public static ContextTools? Tools(ContextSpecies? species, ContextSubspecies? subspecies)
	{
		var choices = Effects(species, subspecies).Where(e => e.Kind == RuleEffectKind.ToolChoice && ToolCategoriesOf(e.Text) is not null).ToList();
		return choices.Count == 0 ? null
			: new ContextTools(new List<string>(), choices.Sum(e => Math.Clamp(e.Value, 1, 3)), choices.SelectMany(e => ToolCategoriesOf(e.Text)!).Distinct().ToList());
	}

	///	<summary>The rule effects of a species and its subspecies together.</summary>
	public static IEnumerable<RuleEffect> Effects(ContextSpecies? species, ContextSubspecies? subspecies) =>
		(species?.Effects ?? Enumerable.Empty<RuleEffect>()).Concat(subspecies?.Effects ?? Enumerable.Empty<RuleEffect>());

	//	Skills of a SkillChoice: null for any skill
	public static (bool Valid, IReadOnlyList<Skill>? Skills) SkillsOf(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return (true, null);
		}
		var skills = new List<Skill>();
		foreach (var part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			if (!Enum.TryParse<Skill>(part, true, out var skill) || !Enum.IsDefined(skill))
			{
				return (false, null);
			}
			skills.Add(skill);
		}
		return (skills.Count > 0, skills.Distinct().ToList());
	}

	///	<summary>The spell list a text names; null for none.</summary>
	public static SpellcastingClass? ListOf(string? text) =>
		Enum.TryParse<SpellcastingClass>(text?.Trim(), true, out var list) && Enum.IsDefined(list) ? list : null;

	///	<summary>
	///	Skills to choose: how many and from which (null: any skill).
	///	</summary>
	public static (int Choices, IReadOnlyList<Skill>? Options) Skills(ContextSpecies? species, ContextSubspecies? subspecies)
	{
		var choices = Effects(species, subspecies).Where(e => e.Kind == RuleEffectKind.SkillChoice).ToList();
		if (choices.Count == 0)
		{
			return (0, null);
		}
		var lists = choices.Select(e => SkillsOf(e.Text).Skills).ToList();
		return (choices.Sum(e => Math.Clamp(e.Value, 1, 6)), lists.Any(l => l is null) ? null : lists.SelectMany(l => l!).Distinct().ToList());
	}

	///	<summary>Whether the species lets choose a feat.</summary>
	public static bool GrantsFeat(ContextSpecies? species, ContextSubspecies? subspecies) =>
		Effects(species, subspecies).Any(e => e.Kind == RuleEffectKind.FeatChoice);

	///	<summary>Whether the feat it lets choose must be an origin feat.</summary>
	public static bool OriginFeatOnly(ContextSpecies? species, ContextSubspecies? subspecies) =>
		Effects(species, subspecies).Any(e => e.Kind == RuleEffectKind.FeatChoice && e.Text == "origin");

	//	Intelligence, Wisdom or Charisma chosen with the species for its spells
	public static bool ChoosesSpellAbility(ContextSpecies? species, ContextSubspecies? subspecies) =>
		Effects(species, subspecies).Any(e => e.Kind is RuleEffectKind.InnateSpell or RuleEffectKind.CantripChoice && e.Ability is null && e.AbilityKey == ChosenAbility);

	///	<summary>
	///	Cantrips to choose: how many, from which list, with which ability (the chosen one, Intelligence otherwise).
	///	</summary>
	public static (int Count, SpellcastingClass List, AbilityScore Ability)? Cantrips(ContextSpecies? species, ContextSubspecies? subspecies, AbilityScore? chosen)
	{
		var effect = Effects(species, subspecies).FirstOrDefault(e => e.Kind == RuleEffectKind.CantripChoice && ListOf(e.Text) is not null);
		if (effect is null)
		{
			return null;
		}
		return (Math.Clamp(effect.Value, 1, 4), ListOf(effect.Text)!.Value, effect.Ability ?? chosen ?? AbilityScore.Intelligence);
	}

	///	<summary>
	///	Spells of the traits, with the level they come at and their ability (the chosen one when the effect asks).
	///	</summary>
	public static IEnumerable<InnateSpell> Spells(ContextSpecies? species, ContextSubspecies? subspecies, AbilityScore? chosen) =>
		Effects(species, subspecies)
			.Where(e => e.Kind == RuleEffectKind.InnateSpell && !string.IsNullOrWhiteSpace(e.Text))
			.Select(e => new InnateSpell("species", e.Text!.Trim(), Math.Max(1, e.Level), e.Ability ?? (e.AbilityKey == ChosenAbility ? chosen : null) ?? AbilityScore.Charisma));
}
