using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>
///	When a magic item takes its risk: at each use, when the last charge goes, when charges come back, each dawn (the
///	long rest of the sheet).
///	</summary>
public enum ItemRiskMoment
{
	Use = 1,
	LastCharge = 2,
	Recharge = 3,
	Dawn = 4
}

///	<summary>
///	What happens to the item when the risk comes true: nothing (the text tells what happens to the character), gone,
///	an ordinary object, or left with its bonus to attack and damage only.
///	</summary>
public enum ItemRiskEffect
{
	None = 0,
	Destroyed = 1,
	Mundane = 2,
	Weakened = 3
}

///	<summary>
///	The face of the coin that tells a risk: calm (nothing happens), broken (the risk came true), golden (the lucky
///	result some items have).
///	</summary>
public enum CoinFace
{
	Calm = 1,
	Chaos = 2,
	Boon = 3
}

///	<summary>
///	The risk of a magic item: the die, the results that make it true (1 to Chance), and what follows.
///	</summary>
public sealed class ItemRisk
{
	//	When it is rolled
	public ItemRiskMoment When { get; set; } = ItemRiskMoment.Use;

	//	The die: 20 or 100 (a percentage)
	public int Die { get; set; } = 100;

	//	It comes true with this result or lower; 0 never, the size of the die always (nothing is rolled)
	public int Chance { get; set; }

	//	Added to the chance for each earlier use ("cumulative"); counted again from zero each dawn, unless Lasting
	public int Step { get; set; }
	public bool Lasting { get; set; }

	//	What happens to the item
	public ItemRiskEffect Effect { get; set; }

	//	What happens, told in a sentence, in each language (one is enough)
	public string? TextIt { get; set; }
	public string? TextEn { get; set; }

	//	The lucky result: with the highest number of the die these charges come back ("1d8+2")
	public string? BoonDice { get; set; }

	///	<summary>What happens, in the reader's language when there is a text in it.</summary>
	public string? Text(LanguageCode lang)
	{
		var (first, second) = lang == LanguageCode.It ? (TextIt, TextEn) : (TextEn, TextIt);
		return string.IsNullOrWhiteSpace(first) ? (string.IsNullOrWhiteSpace(second) ? null : second) : first;
	}
}

///	<summary>
///	The risks of the magic items: which ones a moment brings, how likely they are now, what a roll means and what it
///	leaves of the item. The number is rolled first, the coin only shows it.
///	</summary>
public static class ItemRiskRules
{
	//	The most risks of one item, and the longest text
	public const int MaxRisks = 4;
	public const int MaxText = 300;

	///	<summary>The risks of an item at a moment.</summary>
	public static IEnumerable<ItemRisk> At(InventoryItem item, ItemRiskMoment moment) =>
		item.Magic?.Risks?.Where(r => r.When == moment) ?? Enumerable.Empty<ItemRisk>();

	//	The earlier uses are counted for the item, not for the copy: another potion of the same kind counts too
	private static string Key(InventoryItem item, ItemRisk risk) => (risk.Lasting ? "!" : string.Empty) + (item.Magic?.Template ?? item.Name ?? item.Id.ToString());

	///	<summary>The results of the die that make the risk true now; each use counted by <see cref="Count"/> can raise it.</summary>
	public static int ChanceNow(CharacterSheetState sheet, InventoryItem item, ItemRisk risk) =>
		Math.Clamp(risk.Chance + risk.Step * sheet.RiskUses.GetValueOrDefault(Key(item, risk)), 0, risk.Die);

	///	<summary>Counts one use for the risks that grow.</summary>
	public static void Count(CharacterSheetState sheet, InventoryItem item, ItemRisk risk)
	{
		if (risk.Step > 0)
		{
			var key = Key(item, risk);
			sheet.RiskUses[key] = Math.Min(100, sheet.RiskUses.GetValueOrDefault(key) + 1);
		}
	}

	///	<summary>A new dawn: the uses are counted again from zero, except the ones that last.</summary>
	public static void NewDay(CharacterSheetState sheet)
	{
		foreach (var key in sheet.RiskUses.Keys.Where(k => !k.StartsWith('!')).ToList())
		{
			sheet.RiskUses.Remove(key);
		}
	}

	///	<summary>
	///	The risks a rest brings: the ones of the items that got charges back and, with a long rest, the ones of each dawn
	///	for the items that work.
	///	</summary>
	public static List<(InventoryItem Item, ItemRisk Risk)> AfterRest(CharacterSheetState sheet, IEnumerable<InventoryItem> recharged, bool longRest) =>
		recharged.SelectMany(i => At(i, ItemRiskMoment.Recharge).Select(r => (i, r)))
			.Concat(sheet.Inventory.Where(i => longRest && MagicItemRules.Works(i)).SelectMany(i => At(i, ItemRiskMoment.Dawn).Select(r => (i, r))))
			.ToList();

	///	<summary>Whether there is something to roll: a risk that cannot come true, or that always does, needs no die.</summary>
	public static bool Rolls(ItemRisk risk, int chance) => (chance > 0 && chance < risk.Die) || (risk.BoonDice is not null && chance < risk.Die);

	///	<summary>What a result of the die means.</summary>
	public static CoinFace Judge(ItemRisk risk, int chance, int roll) =>
		roll <= chance ? CoinFace.Chaos : risk.BoonDice is not null && roll == risk.Die ? CoinFace.Boon : CoinFace.Calm;

	///	<summary>What the risk leaves of the item, once the player accepts it.</summary>
	public static void Apply(CharacterSheetState sheet, InventoryItem item, ItemRiskEffect effect)
	{
		switch (effect)
		{
			case ItemRiskEffect.Destroyed:
				item.Quantity--;
				if (item.Quantity <= 0)
				{
					sheet.Inventory.Remove(item);
				}
				else if (item.Magic is { } next)
				{
					//	The next of the pile is whole
					next.ChargesUsed = 0;
				}
				break;
			case ItemRiskEffect.Mundane:
				item.Magic = null;
				item.Attuned = false;
				break;
			case ItemRiskEffect.Weakened when item.Magic is { } magic:
				magic.Effects.RemoveAll(e => e.Kind != MagicEffectKind.AttackAndDamage);
				magic.Spells.Clear();
				(magic.Charges, magic.ChargesUsed, magic.Recharge, magic.RechargeDice) = (0, 0, ItemRecharge.None, null);
				magic.Risks = new();
				break;
		}
	}

	///	<summary>The risks as they can be kept: known values, short texts; what cannot be read is left out.</summary>
	public static List<ItemRisk>? Clean(List<ItemRisk>? risks)
	{
		static string? Short(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim() is { Length: > MaxText } t ? t[..MaxText] : text.Trim();
		return risks?.Where(r => r is not null && Enum.IsDefined(r.When) && Enum.IsDefined(r.Effect)).Take(MaxRisks).Select(r => new ItemRisk
		{
			When = r.When,
			Die = r.Die == 20 ? 20 : 100,
			Chance = Math.Clamp(r.Chance, 0, r.Die == 20 ? 20 : 100),
			Step = Math.Clamp(r.Step, 0, 100),
			Lasting = r.Lasting,
			Effect = r.Effect,
			TextIt = Short(r.TextIt),
			TextEn = Short(r.TextEn),
			BoonDice = r.BoonDice is { } dice && System.Text.RegularExpressions.Regex.IsMatch(dice, @"\A\d{1,2}d\d{1,3}([+-]\d{1,3})?\z") ? dice : null
		}).ToList();
	}
}
