using RealmForge.Shared.Enums;
using RealmForge.Shared.Text;

namespace RealmForge.Shared.Characters;

///	<summary>
///	When a spell takes its risk: cast again before a long rest, only when its target is on another plane, only when it
///	does more than copy another spell.
///	</summary>
public enum SpellRiskKind
{
	Repeat = 1,
	OtherPlane = 2,
	Stress = 3
}

///	<summary>
///	The risk of a spell, in percent. Step: added for each earlier casting since the last long rest. Secret: the roll is
///	the master's, whoever cast it is not told.
///	</summary>
public sealed record SpellRisk(SpellRiskKind Kind, int Chance, int Step, bool Secret);

///	<summary>
///	A chest hidden with Secret Chest: since which minute of the clock of a campaign, or for how many long rests when the
///	character follows no clock, and the last day whose risk was rolled.
///	</summary>
public sealed class HiddenChest
{
	//	The campaign whose clock counts the days, and the minute the chest was hidden
	public Guid? CampaignId { get; set; }
	public long Since { get; set; }

	//	Without a clock: the long rests since then
	public int Nights { get; set; }

	//	The last day already rolled
	public int Checked { get; set; }
}

///	<summary>The chances written in the text of the spells, and the ones of the two staffs that can be broken.</summary>
public static class SpellRiskRules
{
	//	Secret Chest is safe for this many days, then each day adds this chance
	public const int SafeDays = 60;
	public const int DailyStep = 5;

	//	Slow (2024): the chance that a spell with gestures fails
	public const int SlowChance = 25;

	//	Slow (2014): from this result of a d20 the spell waits for the next turn
	public const int SlowDelayFrom = 11;

	///	<summary>The Slow spell of an edition.</summary>
	public static Guid SlowId(RulesetVersion ruleset) => SrdIds.Of(ruleset, "spell", "slow");

	///	<summary>The risk of casting a spell; null when it has none.</summary>
	public static SpellRisk? Of(string? key, RulesetVersion ruleset) => key switch
	{
		"augury" or "commune" or "divination" => new(SpellRiskKind.Repeat, 0, 25, ruleset == RulesetVersion.Dnd5e_2014),
		"sending" => new(SpellRiskKind.OtherPlane, 5, 0, false),
		"wish" => new(SpellRiskKind.Stress, 33, 0, false),
		_ => null
	};

	//	Counted among the uses that a long rest forgets; the lost Wish stays
	private static string Key(string spell) => $"spell:{spell}";
	private const string LostKey = "!spell:wish:lost";

	///	<summary>The chance of this casting, which is then counted.</summary>
	public static int Cast(CharacterSheetState sheet, string spell, SpellRisk risk)
	{
		var before = sheet.RiskUses.GetValueOrDefault(Key(spell));
		if (risk.Step > 0)
		{
			sheet.RiskUses[Key(spell)] = Math.Min(100, before + 1);
		}
		return Math.Clamp(risk.Chance + risk.Step * before, 0, 100);
	}

	///	<summary>Whether the character can no longer cast this spell (Wish, after its stress).</summary>
	public static bool Lost(CharacterSheetState sheet, string? spell) => spell == "wish" && sheet.RiskUses.ContainsKey(LostKey);

	///	<summary>Wish lost, or given back by the master.</summary>
	public static void SetLost(CharacterSheetState sheet, bool lost)
	{
		if (lost)
		{
			sheet.RiskUses[LostKey] = 1;
		}
		else
		{
			sheet.RiskUses.Remove(LostKey);
		}
	}

	///	<summary>A chest hidden now, on the clock of a campaign when there is one.</summary>
	public static HiddenChest Hide(Guid? campaignId, long? minute) =>
		campaignId is not null && minute is { } now ? new HiddenChest { CampaignId = campaignId, Since = now } : new HiddenChest();

	///	<summary>The days a chest has been hidden, as far as this clock tells; the ones already rolled at least.</summary>
	public static int Days(HiddenChest chest, Guid? campaignId, long? minute) =>
		Math.Max(chest.Checked, chest.CampaignId is null ? chest.Nights
			: chest.CampaignId == campaignId && minute is { } now ? (int)Math.Clamp((now - chest.Since) / (24 * 60), 0, 100000) : 0);

	///	<summary>The chance that the spell ends at the end of a day.</summary>
	public static int ChanceOn(int day) => Math.Clamp((day - SafeDays) * DailyStep, 0, 100);

	///	<summary>
	///	Rolls the days not rolled yet, up to today: the last roll and its chance (null when there was nothing to roll); it
	///	stops at the first that ends the spell.
	///	</summary>
	public static (int Day, int Chance, int Roll)? Advance(HiddenChest chest, int today, Func<int> d100)
	{
		(int, int, int)? last = null;
		for (var day = Math.Max(SafeDays, chest.Checked) + 1; day <= today; day++)
		{
			var (chance, roll) = (ChanceOn(day), d100());
			last = (day, chance, roll);
			chest.Checked = day;
			if (roll <= chance)
			{
				break;
			}
		}
		return last;
	}

	// ===== The staffs that can be broken =====

	//	Half the times whoever breaks the staff is taken to another plane before the explosion
	public const int BreakChance = 50;
	public const int BreakDc = 17;

	private static readonly HashSet<string> Staffs = new[] { RulesetVersion.Dnd5e_2014, RulesetVersion.Dnd5e_2024 }
		.SelectMany(r => new[] { "staff-of-power", "staff-of-the-magi" }.Select(k => SrdIds.Of(r, "magic-item", k).ToString())).ToHashSet();

	///	<summary>Whether an item can be broken for a retributive strike.</summary>
	public static bool Breaks(InventoryItem item) => item.Magic?.Template is { } template && Staffs.Contains(template);

	///	<summary>The damage of the explosion: to whoever broke it, then within 10, 20 and 30 feet.</summary>
	public static (int Self, int Near, int Middle, int Far) Explosion(InventoryItem item)
	{
		var left = Math.Max(0, (item.Magic?.Charges ?? 0) - (item.Magic?.ChargesUsed ?? 0));
		return (16 * left, 8 * left, 6 * left, 4 * left);
	}
}
