using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Text;

namespace RealmForge.Tests;

///	<summary>Tests of what spells and magic items call at the table: the creatures, how many, and where they can stand.</summary>
public class SummonRulesTests
{
	private static readonly Dictionary<(int Col, int Row), TerrainKind> Open = new();
	private static readonly HashSet<(int Col, int Row)> None = new();

	private static List<(int Col, int Row)> Places(int cells, int size = 1, Dictionary<(int Col, int Row), TerrainKind>? terrain = null, HashSet<(int Col, int Row)>? closed = null, HashSet<(int Col, int Row)>? taken = null) =>
		SummonRules.Places(GridType.Square, 50, 0, 0, 500, 500, (5, 5, 1), cells, size, terrain ?? Open, closed ?? None, taken ?? new() { (5, 5) });

	[Fact]
	public void Every_spell_and_creature_named_is_in_the_compendium()
	{
		var monsters = MonsterSeeder.GetDefinitions().Select(m => m.Id).ToHashSet();
		var items = MagicItemSeeder.GetDefinitions().Select(i => i.Id).ToHashSet();
		var plans = SpellSeeder.GetDefinitions()
			.SelectMany(s => SpellKeys.Where(k => SrdIds.Of(s.Ruleset, "spell", k) == s.Id).Select(k => (Key: k, s.Ruleset, Plan: SummonRules.OfSpell(k, s.Ruleset, s.Level))))
			.Where(p => p.Plan is not null).ToList();
		Assert.True(plans.Count > 40, plans.Count.ToString());
		foreach (var option in plans.SelectMany(p => p.Plan!.Options).Concat(SummonRules.ItemPlans.SelectMany(p => p.Options)))
		{
			if (option.MonsterKey is { } key)
			{
				Assert.Contains(SrdIds.Of(RulesetVersion.Dnd5e_2014, "monster", key), monsters);
			}
			else
			{
				Assert.False(string.IsNullOrWhiteSpace(option.NameIt) || string.IsNullOrWhiteSpace(option.NameEn));
				Assert.True(option.HitPoints is null or > 0, option.NameEn);
			}
		}
		foreach (var plan in SummonRules.ItemPlans)
		{
			Assert.True(plan.Options.Count > 0);
		}
		Assert.All(ItemKeys, k => Assert.Contains(SrdIds.Of(RulesetVersion.Dnd5e_2014, "magic-item", k), items));
		Assert.All(ItemKeys, k => Assert.NotNull(SummonRules.OfItem(SrdIds.Of(RulesetVersion.Dnd5e_2014, "magic-item", k).ToString())));
	}

	private static readonly string[] SpellKeys =
	{
		"find-familiar", "phantom-steed", "animate-dead", "create-undead", "unseen-servant", "mage-hand", "flaming-sphere", "floating-disk", "spiritual-weapon", "arcane-hand",
		"arcane-sword", "faithful-hound", "guardian-of-faith", "secret-chest", "conjure-animals", "conjure-minor-elementals", "conjure-woodland-beings", "conjure-celestial",
		"conjure-elemental", "conjure-fey", "find-steed", "giant-insect", "animate-objects", "summon-beast", "summon-fey", "summon-undead", "summon-aberration", "summon-construct",
		"summon-elemental", "summon-celestial", "summon-dragon", "summon-fiend"
	};

	private static readonly string[] ItemKeys =
	{
		"bowl-of-commanding-water-elementals", "brazier-of-commanding-fire-elementals", "censer-of-controlling-air-elementals", "stone-of-controlling-earth-elementals",
		"elemental-gem-air", "ring-of-djinni-summoning", "efreeti-bottle", "horn-of-valhalla-iron", "figurine-of-wondrous-power-silver-raven", "feather-token-tree", "instant-fortress", "bag-of-tricks-tan"
	};

	[Theory]
	[InlineData(3, 2, 1)]
	[InlineData(3, 1, 2)]
	[InlineData(3, 0.25, 8)]
	[InlineData(5, 0.5, 8)]
	[InlineData(9, 0, 32)]
	[InlineData(3, 3, 0)]
	public void Weaker_animals_come_in_packs(int level, double rating, int count) =>
		Assert.Equal(count, SummonRules.CountOf(SummonRules.OfSpell("conjure-animals", RulesetVersion.Dnd5e_2014, level)!, (decimal)rating));

	[Fact]
	public void The_spirits_grow_with_the_slot()
	{
		var beast = SummonRules.OfSpell("summon-beast", RulesetVersion.Dnd5e_2024, 4)!.Options[1];
		Assert.Equal((15, 40), (beast.ArmorClass, beast.HitPoints));
		Assert.Equal("5", SummonRules.OfSpell("animate-dead", RulesetVersion.Dnd5e_2014, 5)!.Options[0].Count);
		Assert.Null(SummonRules.OfSpell("fireball", RulesetVersion.Dnd5e_2014, 3));
		Assert.Null(SummonRules.OfSpell("summon-beast", RulesetVersion.Dnd5e_2014, 3));
	}

	[Fact]
	public void It_stands_on_free_cells_in_range_nearest_first()
	{
		var places = Places(1);
		Assert.Equal(8, places.Count);
		Assert.DoesNotContain((5, 5), places);
		Assert.Equal(99, Places(20).Count);
		Assert.Equal(1, Math.Abs(places[0].Col - 5) + Math.Abs(places[0].Row - 5));
	}

	[Fact]
	public void A_wall_a_closed_door_and_what_they_hide_are_left_out()
	{
		var wall = Enumerable.Range(0, 10).ToDictionary(r => (7, r), _ => TerrainKind.Wall);
		wall.Remove((7, 5));
		Assert.All(Places(20, terrain: wall, closed: new() { (7, 5) }), p => Assert.True(p.Col < 7));
		Assert.Contains((8, 5), Places(20, terrain: wall));
		Assert.DoesNotContain((7, 4), Places(20, terrain: wall));
	}

	[Fact]
	public void A_big_creature_needs_all_its_cells()
	{
		var places = Places(1, 2);
		Assert.Contains((3, 3), places);
		Assert.DoesNotContain((4, 4), places);
		Assert.DoesNotContain((9, 9), Places(20, 2));
	}
}
