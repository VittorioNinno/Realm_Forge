using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>
///	The cantrips and spells a 2024 class (or subclass, or the Blessed / Druidic Warrior style) recommends in its
///	Spellcasting feature, by Base key: the wizard marks them in the lists to choose from.
///	</summary>
public static class SpellRecommendations
{
	private static readonly Dictionary<string, (string[] Cantrips, string[] Spells)> ByKey = new()
	{
		["bard"] = (["dancing-lights", "vicious-mockery"], ["charm-person", "color-spray", "dissonant-whispers", "healing-word"]),
		["cleric"] = (["guidance", "sacred-flame", "thaumaturgy"], ["bless", "cure-wounds", "guiding-bolt", "shield-of-faith"]),
		["druid"] = (["druidcraft", "produce-flame"], ["animal-friendship", "cure-wounds", "faerie-fire", "thunderwave"]),
		["paladin"] = ([], ["heroism", "searing-smite"]),
		["ranger"] = ([], ["cure-wounds", "ensnaring-strike"]),
		["sorcerer"] = (["light", "prestidigitation", "shocking-grasp", "sorcerous-burst"], ["burning-hands", "detect-magic"]),
		["warlock"] = (["eldritch-blast", "prestidigitation"], ["charm-person", "hex"]),
		["wizard"] = (["light", "mage-hand", "ray-of-frost"], ["detect-magic", "feather-fall", "mage-armor", "magic-missile", "sleep", "thunderwave"]),
		["arcane-trickster"] = (["mind-sliver", "minor-illusion"], ["charm-person", "disguise-self", "fog-cloud"]),
		["eldritch-knight"] = (["ray-of-frost", "shocking-grasp"], ["burning-hands", "jump", "shield"]),
		["blessed-warrior"] = (["guidance", "sacred-flame"], []),
		["druidic-warrior"] = (["guidance", "starry-wisp"], [])
	};

	///	<summary>
	///	The recommended spells of a class, or of its subclass when that is the one that casts (Arcane Trickster,
	///	Eldritch Knight), or of a Fighting Style: cantrips and leveled spells together, by key.
	///	</summary>
	public static IReadOnlyCollection<string> For(RulesetVersion ruleset, params string?[] keys)
	{
		if (ruleset != RulesetVersion.Dnd5e_2024)
		{
			return Array.Empty<string>();
		}
		foreach (var key in keys)
		{
			if (key is not null && ByKey.TryGetValue(key, out var found))
			{
				return found.Cantrips.Concat(found.Spells).ToList();
			}
		}
		return Array.Empty<string>();
	}
}
