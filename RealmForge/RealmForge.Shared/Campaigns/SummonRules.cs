using RealmForge.Shared.Enums;
using RealmForge.Shared.Text;

namespace RealmForge.Shared.Campaigns;

///	<summary>
///	A creature or a thing a spell or an item can bring to the table. MonsterKey names an entry of the compendium; without
///	one it stands by itself, with the armor class and the hit points of the spell. Thing: no creature (a floating
///	weapon, a sphere of fire): it takes no turn.
///	</summary>
public sealed record SummonOption(string? MonsterKey, string NameIt, string NameEn, int Size = 1, string Count = "1", int? ArmorClass = null, int? HitPoints = null, bool Thing = false)
{
	///	<summary>The name in the reader's language; empty for an entry of the compendium, which has its own.</summary>
	public string Name(LanguageCode lang) => lang == LanguageCode.It ? NameIt : NameEn;
}

///	<summary>
///	What a spell or an item calls: how far (in feet), whether it acts right after whoever called it, the ones to choose
///	among, or any creature of some types up to a challenge rating, more of them the weaker they are. Stays: a new casting
///	or the end of the concentration does not send away the ones already there.
///	</summary>
public sealed record SummonPlan(int Range, bool SharesTurn, IReadOnlyList<SummonOption> Options, IReadOnlyList<CreatureType>? Types = null, decimal MaxRating = 0,
	int Packs = 0, bool Random = false, bool Consumes = false, bool Stays = false)
{
	///	<summary>Only things, no creature: the spell goes on (its attack, its area) once they are placed.</summary>
	public bool OnlyThings => Types is null && Options.All(o => o.Thing);
}

///	<summary>
///	What a monster calls within 60 feet: each creature with its chance to answer, and the psychic damage a failure does
///	to the caller.
///	</summary>
public sealed record MonsterCall(IReadOnlyList<(SummonOption Creature, int Chance)> Creatures, string? Backlash);

///	<summary>
///	The spells and the magic items that put a creature or a thing on the map, by their Base key. Only what they call and
///	where it can stand: the numbers of a creature come from the compendium.
///	</summary>
public static class SummonRules
{
	//	The most tokens one call can bring
	public const int Most = 30;

	private static SummonOption Monster(string key, string count = "1") => new(key, string.Empty, string.Empty, Count: count);

	private static SummonOption[] Monsters(params string[] keys) => keys.Select(k => Monster(k)).ToArray();

	private static SummonOption Thing(string it, string en, int size = 1, int? ac = null, int? hp = null) => new(null, it, en, size, "1", ac, hp, true);

	private static SummonOption Spirit(string it, string en, int size, int ac, int hp) => new(null, it, en, size, "1", ac, hp);

	private static readonly string[] Familiars = new[] { "owl", "raven", "hawk", "cat", "crab", "lizard", "octopus", "bat", "quipper", "spider", "rat", "frog", "sea-horse", "poisonous-snake", "weasel" };

	private static SummonPlan One(int range, SummonOption option, bool sharesTurn = true) => new(range, sharesTurn, new[] { option });

	///	<summary>What a spell calls when cast with a slot of this level; null when it calls nothing.</summary>
	public static SummonPlan? OfSpell(string? key, RulesetVersion ruleset, int level)
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		return Either(key, level) ?? (ruleset == RulesetVersion.Dnd5e_2014 ? Of2014(key, level) : Of2024(key, level));
	}

	//	The same in both editions
	private static SummonPlan? Either(string key, int level) => key switch
	{
		"find-familiar" => new(10, false, Monsters(Familiars)),
		"phantom-steed" => One(30, Monster("riding-horse")),
		"animate-dead" => new(10, false, new[] { Monster("skeleton", Raised(level)), Monster("zombie", Raised(level)) }, Stays: true),
		"create-undead" => new(10, false, Undead(level), Stays: true),
		"unseen-servant" => One(60, Thing("Servitore inosservato", "Unseen servant", 1, 10, 1)),
		"mage-hand" => One(30, Thing("Mano magica", "Mage hand")),
		"flaming-sphere" => One(60, Thing("Sfera infuocata", "Flaming sphere")),
		"floating-disk" => One(30, Thing("Disco fluttuante", "Floating disk")),
		"spiritual-weapon" => One(60, Thing("Arma spirituale", "Spiritual weapon")),
		"arcane-hand" => One(120, Thing("Mano arcana", "Arcane hand", 2, 20)),
		"arcane-sword" => One(60, Thing("Spada arcana", "Arcane sword")),
		"faithful-hound" => One(30, Thing("Segugio fedele", "Faithful hound")),
		"guardian-of-faith" => One(30, Thing("Guardiano della fede", "Guardian of faith", 2)),
		"secret-chest" => One(5, Thing("Scrigno segreto", "Secret chest")),
		_ => null
	};

	private static string Raised(int level) => (1 + 2 * Math.Max(0, level - 3)).ToString(System.Globalization.CultureInfo.InvariantCulture);

	private static SummonOption[] Undead(int level) => level switch
	{
		>= 9 => new[] { Monster("ghoul", "6"), Monster("ghast", "3"), Monster("wight", "3"), Monster("mummy", "2") },
		8 => new[] { Monster("ghoul", "5"), Monster("ghast", "2"), Monster("wight", "2") },
		7 => new[] { Monster("ghoul", "4") },
		_ => new[] { Monster("ghoul", "3") }
	};

	private static SummonPlan? Of2014(string key, int level) => key switch
	{
		"conjure-animals" => new(60, false, Array.Empty<SummonOption>(), new[] { CreatureType.Beast }, 2, level >= 9 ? 4 : level >= 7 ? 3 : level >= 5 ? 2 : 1),
		"conjure-minor-elementals" => new(90, false, Array.Empty<SummonOption>(), new[] { CreatureType.Elemental }, 2, level >= 8 ? 3 : level >= 6 ? 2 : 1),
		"conjure-woodland-beings" => new(60, false, Array.Empty<SummonOption>(), new[] { CreatureType.Fey }, 2, level >= 8 ? 3 : level >= 6 ? 2 : 1),
		"conjure-celestial" => new(90, false, Array.Empty<SummonOption>(), new[] { CreatureType.Celestial }, level >= 9 ? 5 : 4),
		"conjure-elemental" => new(90, false, Array.Empty<SummonOption>(), new[] { CreatureType.Elemental }, Math.Max(5, level), Stays: true),
		"conjure-fey" => new(90, false, Array.Empty<SummonOption>(), new[] { CreatureType.Fey, CreatureType.Beast }, Math.Max(6, level)),
		"find-steed" => new(30, true, Monsters("warhorse", "pony", "camel", "elk", "mastiff")),
		"giant-insect" => new(30, true, new[] { Monster("giant-centipede", "10"), Monster("giant-spider", "3"), Monster("giant-wasp", "5"), Monster("giant-scorpion") }),
		"animate-objects" => new(120, true, new[]
		{
			new SummonOption(null, "Oggetto Minuscolo", "Tiny object", 1, "10", 18, 20), new SummonOption(null, "Oggetto Piccolo", "Small object", 1, "10", 16, 25),
			new SummonOption(null, "Oggetto Medio", "Medium object", 1, "5", 13, 40), new SummonOption(null, "Oggetto Grande", "Large object", 2, "2", 10, 50),
			new SummonOption(null, "Oggetto Enorme", "Huge object", 3, "1", 10, 80)
		}),
		_ => null
	};

	//	The spirits of 2024 have the numbers written in their spell, which grow with the slot
	private static SummonPlan? Of2024(string key, int level) => key switch
	{
		"find-steed" => One(30, Spirit("Destriero ultraterreno", "Otherworldly steed", 2, 10 + level, 5 + 10 * level)),
		"giant-insect" => One(60, Spirit("Insetto gigante", "Giant insect", 2, 11 + level, 30 + 10 * (level - 4))),
		"summon-beast" => new(90, true, new[]
		{
			Spirit("Spirito bestiale (aria)", "Bestial spirit (air)", 1, 11 + level, 20 + 5 * (level - 2)),
			Spirit("Spirito bestiale (terra)", "Bestial spirit (land)", 1, 11 + level, 30 + 5 * (level - 2)),
			Spirit("Spirito bestiale (acqua)", "Bestial spirit (water)", 1, 11 + level, 30 + 5 * (level - 2))
		}),
		"summon-fey" => One(90, Spirit("Spirito fatato", "Fey spirit", 1, 12 + level, 30 + 10 * (level - 3))),
		"summon-undead" => new(90, true, new[]
		{
			Spirit("Spirito non morto (spettrale)", "Undead spirit (spectral)", 1, 11 + level, 30 + 10 * (level - 3)),
			Spirit("Spirito non morto (putrescente)", "Undead spirit (rotting)", 1, 11 + level, 30 + 10 * (level - 3)),
			Spirit("Spirito non morto (scheletrico)", "Undead spirit (skeletal)", 1, 11 + level, 20 + 10 * (level - 3))
		}),
		"summon-aberration" => One(90, Spirit("Spirito aberrante", "Aberrant spirit", 1, 11 + level, 40 + 10 * (level - 4))),
		"summon-construct" => One(90, Spirit("Spirito costrutto", "Construct spirit", 1, 13 + level, 40 + 15 * (level - 4))),
		"summon-elemental" => One(90, Spirit("Spirito elementale", "Elemental spirit", 1, 11 + level, 50 + 10 * (level - 4))),
		"summon-celestial" => new(90, true, new[]
		{
			Spirit("Spirito celestiale (vendicatore)", "Celestial spirit (avenger)", 2, 11 + level, 40 + 10 * (level - 5)),
			Spirit("Spirito celestiale (custode)", "Celestial spirit (guardian)", 2, 13 + level, 40 + 10 * (level - 5))
		}),
		"summon-dragon" => One(60, Spirit("Spirito draconico", "Draconic spirit", 2, 14 + level, 50 + 10 * (level - 5))),
		"summon-fiend" => new(90, true, new[]
		{
			Spirit("Spirito immondo (demone)", "Fiendish spirit (demon)", 2, 12 + level, 50 + 15 * (level - 6)),
			Spirit("Spirito immondo (diavolo)", "Fiendish spirit (devil)", 2, 12 + level, 40 + 15 * (level - 6)),
			Spirit("Spirito immondo (mercenario)", "Fiendish spirit (mercenary)", 2, 12 + level, 60 + 15 * (level - 6))
		}),
		"conjure-animals" => One(60, Thing("Branco spettrale", "Spectral pack", 2)),
		"conjure-elemental" => One(60, Thing("Spirito elementale", "Elemental spirit", 2)),
		"conjure-fey" => One(60, Thing("Spirito fatato", "Fey spirit")),
		_ => null
	};

	private static readonly Dictionary<Guid, SummonPlan> Items = new (string Key, SummonPlan Plan)[]
	{
		("bowl-of-commanding-water-elementals", One(90, Monster("water-elemental"), false)),
		("brazier-of-commanding-fire-elementals", One(90, Monster("fire-elemental"), false)),
		("censer-of-controlling-air-elementals", One(90, Monster("air-elemental"), false)),
		("stone-of-controlling-earth-elementals", One(90, Monster("earth-elemental"), false)),
		("elemental-gem-air", new(90, false, Monsters("air-elemental"), Consumes: true)),
		("elemental-gem-earth", new(90, false, Monsters("earth-elemental"), Consumes: true)),
		("elemental-gem-fire", new(90, false, Monsters("fire-elemental"), Consumes: true)),
		("elemental-gem-water", new(90, false, Monsters("water-elemental"), Consumes: true)),
		("ring-of-djinni-summoning", One(120, Monster("djinni"), false)),
		("efreeti-bottle", One(30, Monster("efreeti"), false)),
		("horn-of-valhalla-silver", One(60, Monster("berserker", "2d4+2"), false)),
		("horn-of-valhalla-brass", One(60, Monster("berserker", "3d4+3"), false)),
		("horn-of-valhalla-bronze", One(60, Monster("berserker", "4d4+4"), false)),
		("horn-of-valhalla-iron", One(60, Monster("berserker", "5d4+5"), false)),
		("figurine-of-wondrous-power-bronze-griffon", One(60, Monster("griffon"), false)),
		("figurine-of-wondrous-power-ebony-fly", One(60, Spirit("Mosca gigante", "Giant fly", 2, 11, 19), false)),
		("figurine-of-wondrous-power-golden-lions", One(60, Monster("lion", "2"), false)),
		("figurine-of-wondrous-power-ivory-goats", new(60, false, Monsters("giant-goat", "riding-horse"))),
		("figurine-of-wondrous-power-marble-elephant", One(60, Monster("elephant"), false)),
		("figurine-of-wondrous-power-obsidian-steed", One(60, Monster("nightmare"), false)),
		("figurine-of-wondrous-power-onyx-dog", One(60, Monster("mastiff"), false)),
		("figurine-of-wondrous-power-serpentine-owl", One(60, Monster("giant-owl"), false)),
		("figurine-of-wondrous-power-silver-raven", One(60, Monster("raven"), false)),
		("feather-token-bird", new(5, false, Monsters("roc"), Consumes: true)),
		("feather-token-tree", new(5, false, new[] { Thing("Quercia", "Oak tree") }, Consumes: true)),
		("instant-fortress", One(30, Thing("Fortezza istantanea", "Instant fortress", 4), false)),
		("bag-of-tricks-gray", new(20, true, Monsters("weasel", "giant-rat", "badger", "boar", "panther", "giant-badger", "dire-wolf", "giant-elk"), Random: true)),
		("bag-of-tricks-rust", new(20, true, Monsters("rat", "owl", "mastiff", "goat", "giant-goat", "giant-boar", "lion", "brown-bear"), Random: true)),
		("bag-of-tricks-tan", new(20, true, Monsters("jackal", "ape", "baboon", "axe-beak", "black-bear", "giant-weasel", "giant-hyena", "tiger"), Random: true)),
	}.ToDictionary(i => SrdIds.Of(RulesetVersion.Dnd5e_2014, "magic-item", i.Key), i => i.Plan);

	//	The drow that call demons: which one, and how likely it answers
	private static readonly Dictionary<Guid, MonsterCall> Callers = new()
	{
		[SrdIds.Of(RulesetVersion.Dnd5e_2014, "monster", "drow-mage")] = new(new[] { (Monster("quasit"), 100), (Monster("shadow-demon"), 50) }, null),
		[SrdIds.Of(RulesetVersion.Dnd5e_2014, "monster", "drow-priestess-of-lolth")] = new(new[] { (Monster("yochlol"), 30) }, "1d10")
	};

	///	<summary>What a monster can call with one of its actions; null when it calls nothing.</summary>
	public static MonsterCall? OfMonster(Guid? monster) => monster is { } id ? Callers.GetValueOrDefault(id) : null;

	///	<summary>What a magic item calls, by the compendium entry it was made from; null when it calls nothing.</summary>
	public static SummonPlan? OfItem(string? template) => Guid.TryParse(template, out var id) ? Items.GetValueOrDefault(id) : null;

	///	<summary>The compendium entries the plans of the items name (for the tests).</summary>
	public static IEnumerable<SummonPlan> ItemPlans => Items.Values;

	///	<summary>
	///	How many creatures of a challenge rating a plan by rating brings: one of the strongest, two of half as strong, four,
	///	eight of the weakest; more with a higher slot. Without packs, always one. Zero when it is too strong.
	///	</summary>
	public static int CountOf(SummonPlan plan, decimal rating) =>
		rating > plan.MaxRating ? 0 : plan.Packs <= 0 ? 1 : plan.Packs * (rating <= 0.25m ? 8 : rating <= 0.5m ? 4 : rating <= 1 ? 2 : 1);

	///	<summary>
	///	The cells where something called can stand: within the range of the caller, whole on the map, on no creature, wall or
	///	closed door, in sight of the caller; the nearest first.
	///	</summary>
	public static List<(int Col, int Row)> Places(GridType type, int grid, int offsetX, int offsetY, int width, int height,
		(int Col, int Row, int Size) caller, int cells, int size, IReadOnlyDictionary<(int Col, int Row), TerrainKind> terrain,
		IReadOnlySet<(int Col, int Row)> closed, IReadOnlySet<(int Col, int Row)> taken)
	{
		var from = MapGeometry.Center(type, grid, offsetX, offsetY, caller.Col, caller.Row, caller.Size);
		var list = new List<(int Col, int Row, int Gap)>();
		var reach = cells + caller.Size + size;
		for (var col = caller.Col - reach; col <= caller.Col + reach; col++)
		{
			for (var row = caller.Row - reach; row <= caller.Row + reach; row++)
			{
				var gap = TableCombat.Gap(type, caller.Col, caller.Row, caller.Size, col, row, size);
				if (gap > cells)
				{
					continue;
				}
				var under = MapTerrain.Footprint(type, col, row, size).ToList();
				if (!under.All(c => MapGeometry.Inside(type, grid, offsetX, offsetY, c.Col, c.Row, 1, width, height)))
				{
					continue;
				}
				if (under.Any(c => taken.Contains(c) || closed.Contains(c) || terrain.GetValueOrDefault(c) is TerrainKind.Wall or TerrainKind.ThreeQuarterCover)
					|| !under.Any(c => MapTerrain.Visible(type, grid, offsetX, offsetY, terrain, closed, from, c)))
				{
					continue;
				}
				list.Add((col, row, gap));
			}
		}
		return list.OrderBy(c => c.Gap).ThenBy(c => Math.Abs(c.Col - caller.Col) + Math.Abs(c.Row - caller.Row)).Select(c => (c.Col, c.Row)).ToList();
	}
}
