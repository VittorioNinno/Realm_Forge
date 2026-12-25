using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>
///	A Homebrew species declares with its effects the choices and spells the Base species have by key: trait skills,
///	the ability of its spells chosen in the wizard, an innate spell from a level, a fly Speed.
///	</summary>
public class HomebrewSpeciesChoicesTests
{
	private static readonly Guid SpellId = Guid.Parse("00000000-0000-0000-0000-0000000005a1");

	private static ContextSpecies Species() => new(Guid.Parse("00000000-0000-0000-0000-0000000000a7"), "Aasimar", null, new List<CreatureSize> { CreatureSize.Medium }, 30,
		new List<ContextSubspecies>(), new List<RuleEffect>
		{
			new() { Kind = RuleEffectKind.SkillChoice, Value = 1, Text = "Insight,Perception" },
			new() { Kind = RuleEffectKind.InnateSpell, Text = SpellId.ToString(), AbilityKey = HomebrewChoices.ChosenAbility, Level = 3, NameEn = "Misty Step" },
			new() { Kind = RuleEffectKind.SpeedMode, Text = "fly" }
		});

	private static CharacterContextDto Context(ContextSpecies species) => new(
		RulesetVersion.Dnd5e_2024,
		new List<ContextClass> { new(Guid.Parse("00000000-0000-0000-0000-0000000000c1"), "fighter", "fighter", 10, new List<AbilityScore> { AbilityScore.Strength },
			new List<AbilityScore> { AbilityScore.Strength, AbilityScore.Constitution }, 2, Enum.GetValues<Skill>().ToList(), CasterProgression.None, null, null, 4, null,
			new List<ContextSubclass>(), ContextLoadout.Empty) },
		new List<ContextSpecies> { species },
		new List<ContextBackground> { new(Guid.Parse("00000000-0000-0000-0000-0000000000b1"), "Sage", "sage", new List<AbilityScore> { AbilityScore.Constitution, AbilityScore.Intelligence, AbilityScore.Wisdom }, new List<Skill> { Skill.Arcana, Skill.History }, null, 0, ContextLoadout.Empty) },
		new List<ContextFeat>(),
		new List<ContextSpell> { new(SpellId, "Misty Step", 2, SpellSchool.Conjuration, new List<SpellcastingClass> { SpellcastingClass.Wizard }, false, false) },
		new List<ContextItem>());

	private static CharacterInput Input(CharacterContextDto context, int levels, AbilityScore? ability)
	{
		var input = new CharacterInput
		{
			Name = "Test",
			Ruleset = RulesetVersion.Dnd5e_2024,
			SpeciesId = context.Species[0].Id,
			BackgroundId = context.Backgrounds[0].Id,
			Build = new CharacterBuild
			{
				BaseScores = new List<int> { 15, 14, 13, 12, 10, 8 },
				BonusMode = AbilityBonusMode.TwoAndOne,
				BonusChoices = new List<AbilityScore> { AbilityScore.Intelligence, AbilityScore.Constitution },
				SpeciesSkills = new List<Skill> { Skill.Perception },
				SpeciesSpellAbility = ability
			}
		};
		input.Build.Classes.Add(new CharacterClassBuild { ClassId = context.Classes[0].Id });
		for (var i = 0; i < levels; i++)
		{
			input.Build.Levels.Add(new CharacterLevelBuild { ClassId = context.Classes[0].Id });
		}
		return input;
	}

	///	<summary>Checks that the effects ask for skills and for the ability of the spells.</summary>
	[Fact]
	public void The_effects_ask_for_skills_and_for_the_ability_of_the_spells()
	{
		var species = Species();
		var (_, choices, options) = CharacterRules.SpeciesSkills(RulesetVersion.Dnd5e_2024, species, null);
		Assert.Equal(1, choices);
		Assert.Equal(new[] { Skill.Insight, Skill.Perception }, options);
		Assert.True(CharacterTraits.SpeciesSpellAbilityChoice(RulesetVersion.Dnd5e_2024, species, null));

		var context = Context(species);
		var missing = CharacterCalculator.Compute(Input(context, 1, null), context);
		Assert.Contains(missing.Issues, i => i.Code == IssueCodes.SpeciesOptionMissing);
	}

	///	<summary>
	///	Checks that the innate spell comes at its level with the chosen ability and the fly speed applies.
	///	</summary>
	[Fact]
	public void The_innate_spell_comes_at_its_level_with_the_chosen_ability_and_the_fly_speed_applies()
	{
		var context = Context(Species());
		var low = CharacterCalculator.Compute(Input(context, 2, AbilityScore.Wisdom), context);
		Assert.Empty(low.InnateSpells);
		Assert.Contains(Skill.Perception, low.SkillProficiencies);

		var high = CharacterCalculator.Compute(Input(context, 3, AbilityScore.Wisdom), context);
		var spell = Assert.Single(high.InnateSpells);
		Assert.Equal((SpellId, AbilityScore.Wisdom), (spell.Spell.Id, spell.Ability));
		Assert.Equal(high.Speed, high.FlySpeed);
		Assert.DoesNotContain(high.Issues, i => i.Code is IssueCodes.SpeciesOptionMissing or IssueCodes.SpeciesOption);
	}

	///	<summary>Checks that natural armor initiative and natural weapons apply.</summary>
	[Fact]
	public void Natural_armor_initiative_and_natural_weapons_apply()
	{
		var species = Species() with
		{
			Effects = new List<RuleEffect>
			{
				new() { Kind = RuleEffectKind.NaturalArmor, Value = 13, Text = "dex" },
				new() { Kind = RuleEffectKind.Initiative, Text = HomebrewChoices.ProficiencyBonus },
				new() { Kind = RuleEffectKind.UnarmedStrike, NameIt = "Morso", NameEn = "Bite", Roll = "1d6", DamageType = DamageType.Slashing },
				new() { Kind = RuleEffectKind.SaveAdvantage, Text = "charmed" }
			}
		};
		var context = Context(species);
		var input = Input(context, 1, null);
		input.Build.SpeciesSkills.Clear();
		var computed = CharacterCalculator.Compute(input, context);
		var dex = computed.Modifier(AbilityScore.Dexterity);
		Assert.Equal(Math.Max(10 + dex, 13 + dex), computed.ArmorClass);
		Assert.Equal(dex + computed.ProficiencyBonus, computed.Initiative);
		Assert.Contains(computed.ModuleEffects, e => e.Effect.Kind == RuleEffectKind.UnarmedStrike);
		Assert.Null(RuleEffectRules.Validate(species.Effects!));
	}

	///	<summary>Checks that invalid choices are refused.</summary>
	[Fact]
	public void Invalid_choices_are_refused()
	{
		Assert.Equal("Value", RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.SkillChoice, Value = 1, Text = "Flying" } }));
		Assert.Equal("Text", RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.SpeedMode, Text = "dig" } }));
		Assert.Equal("Ability", RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.InnateSpell, Text = "light", AbilityKey = "luck" } }));
		Assert.Null(RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.InnateSpell, Text = "light", AbilityKey = HomebrewChoices.ChosenAbility } }));
		Assert.Equal("Value", RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.NaturalArmor, Value = 40 } }));
		Assert.Equal("Roll", RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.UnarmedStrike, NameIt = "Corna", Roll = "1d6+STR", DamageType = DamageType.Piercing } }));
		Assert.Equal("Text", RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.SaveAdvantage, Text = "boredom" } }));
		Assert.Null(RuleEffectRules.Validate(new[] { new RuleEffect { Kind = RuleEffectKind.ToolChoice, Value = 1, Text = "MusicalInstrument" } }));
	}
}
