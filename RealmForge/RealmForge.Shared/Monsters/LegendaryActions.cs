using System.Text.RegularExpressions;
using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.Monsters;

///	<summary>
///	The legendary and lair actions of a fight. A monster with legendary actions can take a few of them per round (3 for
///	most), each at the end of another creature's turn and at a cost (most 1, some 2 or 3); they all come back when its
///	own turn starts. A monster fought in its lair also acts at initiative 20, losing ties, once per round. The numbers
///	are read from the text of the statblock, in English or Italian.
///	</summary>
public static partial class LegendaryActions
{
	//	The legendary actions most monsters can take in a round
	public const int DefaultPerRound = 3;

	//	The most a combatant may be given
	public const int MaxPerRound = 5;

	//	The initiative of the lair actions
	public const int LairInitiative = 20;

	///	<summary>An option of the legendary actions: its name and what it costs.</summary>
	public sealed record Option(string Name, int Cost);

	[GeneratedRegex(@"(\d+)\s+(?:legendary actions|azioni leggendarie)", RegexOptions.IgnoreCase)]
	private static partial Regex PerRoundText();

	[GeneratedRegex(@"\*{2,3}([^*]+?)\*{2,3}")]
	private static partial Regex OptionName();

	[GeneratedRegex(@"\((?:costs|costa|costano)\s+(\d+)\s+(?:actions?|azion[ei])\)", RegexOptions.IgnoreCase)]
	private static partial Regex CostText();

	///	<summary>How many legendary actions a statblock gives per round: the number its text says, 3 when it says none, 0 without text.</summary>
	public static int PerRound(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return 0;
		}
		return PerRoundText().Match(text) is { Success: true } m && int.TryParse(m.Groups[1].Value, out var n)
			? Math.Clamp(n, 1, MaxPerRound)
			: DefaultPerRound;
	}

	///	<summary>The options of the legendary actions of a statblock ("***Tail Swipe.***"), with their cost (1 when not written).</summary>
	public static List<Option> Options(string? text)
	{
		var result = new List<Option>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return result;
		}
		foreach (Match m in OptionName().Matches(text))
		{
			var raw = m.Groups[1].Value.Trim().TrimEnd('.').Trim();
			var cost = CostText().Match(raw) is { Success: true } c && int.TryParse(c.Groups[1].Value, out var n) ? Math.Clamp(n, 1, MaxPerRound) : 1;
			var name = CostText().Replace(raw, string.Empty).Trim().TrimEnd('.').Trim();
			if (name.Length > 0)
			{
				result.Add(new Option(name, cost));
			}
		}
		return result;
	}

	///	<summary>The legendary actions a combatant has left this round.</summary>
	public static int Left(EncounterCombatant c) => Math.Max(0, c.LegendaryMax - c.LegendarySpent);

	///	<summary>Spends legendary actions of a combatant; false when it does not have enough left.</summary>
	public static bool Spend(EncounterCombatant c, int cost)
	{
		if (cost <= 0 || Left(c) < cost)
		{
			return false;
		}
		c.LegendarySpent += cost;
		return true;
	}

	///	<summary>
	///	The monster whose lair acts in a fight (the first one, in order, set as fought in its lair); null when none is.
	///	</summary>
	public static EncounterCombatant? LairOf(IEnumerable<EncounterCombatant> combatants) =>
		combatants.FirstOrDefault(c => c.InLair && c.Kind == CombatantKind.Monster && (c.MaxHp == 0 || c.Hp > 0));

	///	<summary>
	///	Whether the lair action of this round is due: the initiative has gone past 20 (the creature acting now has a lower
	///	initiative, or is the first of the round with a lower one) and the lair has not acted yet this round.
	///	</summary>
	public static bool LairDue(EncounterCombatant lair, int round, EncounterCombatant? current) =>
		round > 0 && lair.LairRound != round && current is not null && (current.Initiative ?? 0) < LairInitiative;

	///	<summary>Notes that the lair acted this round.</summary>
	public static void LairActed(EncounterCombatant lair, int round) => lair.LairRound = round;
}
