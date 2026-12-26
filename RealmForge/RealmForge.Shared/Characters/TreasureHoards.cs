namespace RealmForge.Shared.Characters;

///	<summary>The challenge band a treasure is rolled for, by the challenge rating of the creatures that guard it.</summary>
public enum TreasureBand
{
	Low = 1,
	Mid = 2,
	High = 3,
	Epic = 4
}

///	<summary>A gem or a work of art of a hoard: whether it is a gem, its index in the list of names, and its value.</summary>
public sealed record HoardValuable(bool Gem, int NameIndex, int ValueInCopper);

///	<summary>A treasure rolled: the coins, the gems and works of art, and the rarity of each magic item.</summary>
public sealed record HoardRoll(CoinPurse Coins, List<HoardValuable> Valuables, List<ItemRarity> MagicItems);

///	<summary>
///	A treasure rolled for the creatures of a challenge band: a creature's pocket money (Individual) or the hoard of a lair,
///	with coins, gems, works of art and magic items of the rarities of the band. The amounts are the app's own, sized so
///	that the treasure grows with the danger.
///	</summary>
public static class TreasureHoards
{
	//	The names of the gems, in Italian and in English
	private static readonly (string It, string En)[] Gems =
	{
		("Agata", "Agate"), ("Ametista", "Amethyst"), ("Granato", "Garnet"), ("Giada", "Jade"), ("Perla", "Pearl"), ("Topazio", "Topaz"),
		("Opale", "Opal"), ("Zaffiro", "Sapphire"), ("Rubino", "Ruby"), ("Smeraldo", "Emerald"), ("Diamante", "Diamond"), ("Ambra", "Amber")
	};

	//	The names of the works of art, in Italian and in English
	private static readonly (string It, string En)[] Art =
	{
		("Calice d'argento", "Silver chalice"), ("Statuetta d'avorio", "Ivory statuette"), ("Arazzo ricamato", "Embroidered tapestry"),
		("Anello con sigillo", "Signet ring"), ("Maschera cerimoniale", "Ceremonial mask"), ("Corona di bronzo dorato", "Gilded bronze crown"),
		("Pettine di giada", "Jade comb"), ("Pugnale ingioiellato", "Jewelled dagger"), ("Icona dipinta", "Painted icon"),
		("Collana di perle", "Pearl necklace"), ("Brocca smaltata", "Enamelled jug"), ("Scrigno intarsiato", "Inlaid casket")
	};

	//	How many names of gems and of works of art there are
	public static int GemNames => Gems.Length;
	public static int ArtNames => Art.Length;

	///	<summary>The name of a gem or of a work of art, in Italian or in English.</summary>
	public static string NameOf(HoardValuable valuable, bool italian)
	{
		var names = valuable.Gem ? Gems : Art;
		var (it, en) = names[Math.Clamp(valuable.NameIndex, 0, names.Length - 1)];
		return italian ? it : en;
	}

	///	<summary>The band of a challenge rating: up to 4, 5 to 10, 11 to 16, 17 and more.</summary>
	public static TreasureBand BandOf(double challenge) => challenge switch
	{
		<= 4 => TreasureBand.Low,
		<= 10 => TreasureBand.Mid,
		<= 16 => TreasureBand.High,
		_ => TreasureBand.Epic
	};

	///	<summary>A treasure for a band: the pocket money of a creature, or a whole hoard.</summary>
	public static HoardRoll Roll(TreasureBand band, bool hoard, Random random)
	{
		int D(int count, int sides)
		{
			var total = 0;
			for (var i = 0; i < count; i++)
			{
				total += random.Next(1, sides + 1);
			}
			return total;
		}

		var coins = (band, hoard) switch
		{
			(TreasureBand.Low, false) => new CoinPurse { Cp = D(3, 6) * 10, Sp = D(4, 6), Gp = D(1, 6) },
			(TreasureBand.Mid, false) => new CoinPurse { Sp = D(4, 6) * 10, Gp = D(3, 6) * 5 },
			(TreasureBand.High, false) => new CoinPurse { Gp = D(4, 6) * 20, Pp = D(2, 6) * 2 },
			(TreasureBand.Epic, false) => new CoinPurse { Gp = D(8, 6) * 30, Pp = D(4, 6) * 10 },
			(TreasureBand.Low, true) => new CoinPurse { Cp = D(6, 6) * 50, Sp = D(6, 6) * 20, Gp = D(4, 6) * 20 },
			(TreasureBand.Mid, true) => new CoinPurse { Sp = D(4, 6) * 50, Gp = D(6, 6) * 40, Pp = D(3, 6) * 10 },
			(TreasureBand.High, true) => new CoinPurse { Gp = D(4, 6) * 300, Pp = D(5, 6) * 40 },
			_ => new CoinPurse { Gp = D(12, 6) * 300, Pp = D(8, 6) * 200 }
		};
		var valuables = new List<HoardValuable>();
		var magic = new List<ItemRarity>();
		if (hoard)
		{
			var (pieces, values) = band switch
			{
				TreasureBand.Low => (random.Next(2) == 0 ? 0 : D(1, 4), new[] { 10, 25, 50 }),
				TreasureBand.Mid => (D(1, 6), new[] { 25, 50, 100 }),
				TreasureBand.High => (D(1, 6), new[] { 250, 750 }),
				_ => (D(1, 8), new[] { 750, 2500, 7500 })
			};
			var gem = random.Next(2) == 0;
			var value = values[random.Next(values.Length)];
			for (var i = 0; i < pieces; i++)
			{
				valuables.Add(new HoardValuable(gem, random.Next(gem ? GemNames : ArtNames), value * 100));
			}
			var (items, chances) = band switch
			{
				TreasureBand.Low => (D(1, 4) - 1, new[] { (ItemRarity.Common, 60), (ItemRarity.Uncommon, 40) }),
				TreasureBand.Mid => (D(1, 4), new[] { (ItemRarity.Common, 30), (ItemRarity.Uncommon, 50), (ItemRarity.Rare, 20) }),
				TreasureBand.High => (D(1, 4) + 1, new[] { (ItemRarity.Uncommon, 30), (ItemRarity.Rare, 45), (ItemRarity.VeryRare, 25) }),
				_ => (D(1, 6) + 1, new[] { (ItemRarity.Rare, 35), (ItemRarity.VeryRare, 40), (ItemRarity.Legendary, 25) })
			};
			for (var i = 0; i < items; i++)
			{
				var roll = random.Next(chances.Sum(c => c.Item2));
				foreach (var (rarity, chance) in chances)
				{
					if (roll < chance)
					{
						magic.Add(rarity);
						break;
					}
					roll -= chance;
				}
			}
		}
		return new HoardRoll(coins, valuables, magic.OrderBy(r => r).ToList());
	}

	///	<summary>The value of a treasure in copper pieces: its coins and its gems and works of art.</summary>
	public static long Value(HoardRoll roll) =>
		InventoryRules.Total(roll.Coins) + roll.Valuables.Sum(v => (long)v.ValueInCopper);
}
