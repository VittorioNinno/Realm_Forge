using RealmForge.Shared.Enums;
using RealmForge.Shared.Monsters;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the import of monsters: a 5etools bestiary and a Foundry VTT actor become Homebrew statblocks with their
///	numbers and texts, the markup of each tool turned into plain words, and the entries that cannot come in left out.
///	</summary>
public class MonsterImportTests
{
	private const string FiveTools = """
	{ "monster": [
	  { "name": "Moss Lurker", "source": "HB", "size": ["S"], "type": { "type": "plant", "tags": ["shapechanger"] },
	    "alignment": ["N", "E"], "ac": [{ "ac": 14, "from": ["natural armor"] }], "hp": { "average": 27, "formula": "6d6 + 6" },
	    "speed": { "walk": 20, "climb": 20 }, "str": 12, "dex": 16, "con": 12, "int": 6, "wis": 13, "cha": 5,
	    "skill": { "stealth": "+5" }, "senses": ["darkvision 60 ft."], "passive": 11, "languages": ["understands Sylvan"],
	    "immune": ["poison"], "conditionImmune": ["poisoned"], "cr": "1/2",
	    "trait": [{ "name": "Moss Camouflage", "entries": ["It has advantage on {@skill Stealth} checks in forests."] }],
	    "action": [{ "name": "Thorny Lash", "entries": ["{@atk mw} {@hit 5} to hit, reach 10 ft., one target. {@h}7 ({@damage 1d8 + 3}) piercing damage. The target must succeed on a {@dc 11} Constitution saving throw or be {@condition poisoned}."] }]
	  },
	  { "name": "Copied Thing", "_copy": { "name": "Moss Lurker", "source": "HB" } }
	] }
	""";

	private const string Foundry = """
	{ "name": "Ember Hound", "type": "npc",
	  "system": {
	    "abilities": { "str": { "value": 15, "proficient": 0 }, "dex": { "value": 14, "proficient": 1 }, "con": { "value": 14 }, "int": { "value": 4 }, "wis": { "value": 12 }, "cha": { "value": 6 } },
	    "attributes": { "ac": { "flat": 13, "calc": "natural" }, "hp": { "value": 33, "max": 33, "formula": "6d8+6" },
	      "movement": { "walk": 40, "units": "ft" }, "senses": { "darkvision": 60, "units": "ft" } },
	    "details": { "cr": 2, "type": { "value": "monstrosity", "subtype": "" }, "alignment": "unaligned", "biography": { "value": "<p>A dog of <strong>cinders</strong>.</p>" } },
	    "traits": { "size": "med", "di": { "value": ["fire"] }, "languages": { "value": [], "custom": "" } },
	    "skills": { "prc": { "value": 1 } }
	  },
	  "items": [
	    { "name": "Bite", "type": "weapon", "system": { "description": { "value": "<p><em>Melee Weapon Attack:</em> [[/r 1d20+4]] to hit. <em>Hit:</em> [[/damage 2d6+2 fire]].</p>" } } },
	    { "name": "Fire Breath (Recharge 5-6)", "type": "feat", "system": { "activities": { "a1": { "activation": { "type": "action" } } }, "description": { "value": "<p>A cone of @UUID[Compendium.x]{flame}.</p>" } } },
	    { "name": "Heated Body", "type": "feat", "system": { "description": { "value": "<p>Touching it burns.</p>" } } }
	  ] }
	""";

	///	<summary>Checks that a 5etools bestiary becomes a statblock with its numbers and plain texts, and that a copy is left out.</summary>
	[Fact]
	public void A_5etools_bestiary_is_read()
	{
		var result = MonsterImport.Read(FiveTools, RulesetVersion.Dnd5e_2014);
		Assert.Equal(MonsterImportFormat.FiveTools, result.Format);
		var m = Assert.Single(result.Monsters);
		Assert.Single(result.Skipped);
		Assert.Equal(CreatureSize.Small, m.Size);
		Assert.Equal(CreatureType.Plant, m.Type);
		Assert.Equal(14, m.ArmorClass);
		Assert.Equal(27, m.HitPoints);
		Assert.Equal(0.5m, m.ChallengeRating);
		Assert.Equal(100, m.Xp);
		Assert.Equal(20, m.Speed);
		var t = m.Translations[0];
		Assert.Equal("Small plant (shapechanger), neutral evil", t.Subtitle);
		Assert.Equal("14 (natural armor)", t.ArmorClass);
		Assert.Equal("20 ft., climb 20 ft.", t.Speed);
		Assert.Equal("Stealth +5", t.Skills);
		Assert.Contains("passive Perception 11", t.Senses);
		Assert.Equal("***Moss Camouflage.*** It has advantage on Stealth checks in forests.", t.Traits);
		Assert.Contains("Melee Weapon Attack: +5 to hit", t.Actions);
		Assert.Contains("Hit: 7 (1d8 + 3) piercing damage", t.Actions);
		Assert.Contains("DC 11 Constitution saving throw or be poisoned.", t.Actions);
		Assert.DoesNotContain("{@", t.Actions);
	}

	///	<summary>Checks that a Foundry actor becomes a statblock, its items sorted into actions and traits, HTML and rolls as words.</summary>
	[Fact]
	public void A_Foundry_actor_is_read()
	{
		var result = MonsterImport.Read(Foundry, RulesetVersion.Dnd5e_2024);
		Assert.Equal(MonsterImportFormat.Foundry, result.Format);
		var m = Assert.Single(result.Monsters);
		Assert.Equal(RulesetVersion.Dnd5e_2024, m.Ruleset);
		Assert.Equal(13, m.ArmorClass);
		Assert.Equal(33, m.HitPoints);
		Assert.Equal(2m, m.ChallengeRating);
		Assert.Equal(40, m.Speed);
		Assert.Equal(13, m.PassivePerception);
		var t = m.Translations[0];
		Assert.Equal("Medium monstrosity, unaligned", t.Subtitle);
		Assert.Equal("Dex +4", t.SavingThrows);
		Assert.Equal("fire", t.DamageImmunities);
		Assert.Contains("***Bite.*** Melee Weapon Attack: 1d20+4 to hit. Hit: 2d6+2 fire.", t.Actions);
		Assert.Contains("***Fire Breath (Recharge 5-6).*** A cone of flame.", t.Actions);
		Assert.Equal("***Heated Body.*** Touching it burns.", t.Traits);
		Assert.Equal("A dog of **cinders**.", t.Description);
	}

	///	<summary>Checks that a file that is not JSON, or holds no monster, is reported and nothing comes in.</summary>
	[Fact]
	public void A_wrong_file_brings_nothing()
	{
		Assert.Empty(MonsterImport.Read("not json", RulesetVersion.Dnd5e_2014).Monsters);
		var other = MonsterImport.Read("""{ "name": "Hero", "type": "character", "system": {} }""", RulesetVersion.Dnd5e_2014);
		Assert.Empty(other.Monsters);
		Assert.Single(other.Skipped);
	}
}
