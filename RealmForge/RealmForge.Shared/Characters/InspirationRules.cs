using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Characters;

///	<summary>
///	What the table shows of the last move of an Inspiration token: passed from a character to another, given or taken
///	by a master, spent on a roll.
///	</summary>
public enum InspirationMove
{
	None = 0,
	Given = 1,
	Granted = 2,
	Taken = 3,
	Spent = 4
}

///	<summary>
///	What a player or a master does with an Inspiration token at the table.
///	</summary>
public enum InspirationAction
{
	Arm = 0,
	Disarm = 1,
	Give = 2,
	Grant = 3,
	Take = 4
}

///	<summary>
///	What happens to a request about the Inspiration token: done, or why not.
///	</summary>
public enum InspirationOutcome
{
	Done,
	NotAllowed,
	NoInspiration,
	AlreadyInspired,
	SameCharacter,
	NotAtTable
}

///	<summary>
///	The Inspiration (Heroic Inspiration in 2024) as a token on the table: the owner lights it up (armed) and the next d20
///	test of the character (attack roll, ability check, saving throw) is made with advantage and spends it; the owner can
///	give it to another character who has none; a master gives or takes it at any moment. A character has at most one.
///	Every change raises the sheet's vitals stamp, so a copy of the sheet open somewhere else does not undo it on its next
///	save (see SheetVitalsDto).
///	</summary>
public static class InspirationRules
{
	///	<summary>Arming and giving: the owner of the character, or whoever runs the table.</summary>
	public static bool CanUse(CampaignRole role, bool owner) => owner || CampaignRules.RunsTheTable(role);

	///	<summary>Giving or taking the token at will: the masters and co-masters only.</summary>
	public static bool CanGrant(CampaignRole role) => CampaignRules.RunsTheTable(role);

	///	<summary>Lights the token up (or puts it down again): only with an Inspiration to spend.</summary>
	public static InspirationOutcome Arm(CharacterSheetState sheet, bool armed)
	{
		if (armed && !sheet.Inspiration)
		{
			return InspirationOutcome.NoInspiration;
		}
		if (sheet.InspirationArmed != armed)
		{
			sheet.InspirationArmed = armed;
			sheet.VitalsStamp++;
		}
		return InspirationOutcome.Done;
	}

	///	<summary>
	///	The token passes from one character to another: the giver must have it, the receiver must not (nobody holds two).
	///	The receiver gets it unlit.
	///	</summary>
	public static InspirationOutcome Give(Guid fromId, CharacterSheetState from, Guid toId, CharacterSheetState to)
	{
		if (fromId == toId)
		{
			return InspirationOutcome.SameCharacter;
		}
		if (!from.Inspiration)
		{
			return InspirationOutcome.NoInspiration;
		}
		if (to.Inspiration)
		{
			return InspirationOutcome.AlreadyInspired;
		}
		from.Inspiration = false;
		from.InspirationArmed = false;
		from.VitalsStamp++;
		to.Inspiration = true;
		to.InspirationArmed = false;
		to.VitalsStamp++;
		return InspirationOutcome.Done;
	}

	///	<summary>A master gives (true) or takes (false) the token; whether anything changed.</summary>
	public static bool Grant(CharacterSheetState sheet, bool inspired)
	{
		if (sheet.Inspiration == inspired && (inspired || !sheet.InspirationArmed))
		{
			return false;
		}
		sheet.Inspiration = inspired;
		if (!inspired)
		{
			sheet.InspirationArmed = false;
		}
		sheet.VitalsStamp++;
		return true;
	}

	///	<summary>
	///	A d20 test of the character about to be rolled, with whether it already has advantage: whether the armed token gives
	///	advantage now (and is spent). A roll that already has advantage gains nothing and keeps the token; on a roll with
	///	disadvantage the two cancel out into a normal roll.
	///	</summary>
	public static bool Spend(CharacterSheetState sheet, bool advantage)
	{
		//	With advantage already (alone, or cancelled by a disadvantage) one more source changes nothing
		if (!sheet.Inspiration || !sheet.InspirationArmed || advantage)
		{
			return false;
		}
		sheet.Inspiration = false;
		sheet.InspirationArmed = false;
		sheet.VitalsStamp++;
		return true;
	}

	///	<summary>
	///	The expression of a d20 test with the token's advantage: "1d20 + 5" → "2d20kh1 + 5", "2d20kl1 + 5" (disadvantage)
	///	→ "1d20 + 5". Null when the expression is not one d20 test (damage, two d20s, a d20 subtracted) or already has
	///	advantage: the token is not spent on it.
	///	</summary>
	public static string? WithAdvantage(string? expression)
	{
		if (!DiceNotation.TryParse(expression, out var parsed))
		{
			return null;
		}
		var d20 = parsed.Groups.Where(g => g.Sides == 20).ToList();
		if (d20.Count != 1 || d20[0].Sign < 0)
		{
			return null;
		}
		var group = d20[0];
		DiceGroup? changed = group switch
		{
			{ Count: 1, Keep: 0 } => group with { Count = 2, Keep = 1, KeepHighest = true },
			{ Count: 2, Keep: 1, KeepHighest: false } => group with { Count = 1, Keep = 0, KeepHighest = true },
			_ => null
		};
		if (changed is null)
		{
			return null;
		}
		var groups = parsed.Groups.Select(g => ReferenceEquals(g, group) ? changed : g).ToList();
		return DiceNotation.Format(groups, parsed.Modifier);
	}

	///	<summary>
	///	A roll of the shared roller for an armed character: the expression to roll instead, with the token spent, or null
	///	(the roll stays as it is and the token stays lit).
	///	</summary>
	public static string? SpendOnRoll(CharacterSheetState sheet, string? expression)
	{
		if (!sheet.Inspiration || !sheet.InspirationArmed || WithAdvantage(expression) is not { } changed)
		{
			return null;
		}
		return Spend(sheet, false) ? changed : null;
	}
}
