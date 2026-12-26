namespace RealmForge.Shared.Monsters;

///	<summary>
///	A challenge rating worked out for a Homebrew statblock: Defensive from its hit points (multiplied for resistances)
///	moved by how far its armour class is from the expected one, Offensive from its damage per round moved by its attack
///	bonus or save DC, Suggested as the average of the two.
///	</summary>
public sealed record ChallengeEstimate(decimal Defensive, decimal Offensive, decimal Suggested);

///	<summary>
///	The rule of thumb that rates a Homebrew creature: each challenge rating expects a band of hit points and of damage
///	per round, an armour class, an attack bonus and a save DC; every two points above or below the expected armour class,
///	attack bonus or DC move the rating by one step.
///	</summary>
public static class ChallengeCalculator
{
	//	The ratings in order (0, 1/8, 1/4, 1/2, 1 … 30)
	private static readonly decimal[] Ratings = MonsterMath.Challenges.Select(c => c.Rating).ToArray();

	///	<summary>The lowest hit points of a rating's band.</summary>
	public static int HitPointsFrom(decimal rating) => rating switch
	{
		0m => 1,
		0.125m => 7,
		0.25m => 36,
		0.5m => 50,
		<= 20m => 56 + 15 * (int)rating,
		_ => 401 + 45 * ((int)rating - 21)
	};

	///	<summary>The lowest damage per round of a rating's band.</summary>
	public static int DamageFrom(decimal rating) => rating switch
	{
		0m => 0,
		0.125m => 2,
		0.25m => 4,
		0.5m => 6,
		<= 20m => 9 + 6 * ((int)rating - 1),
		_ => 141 + 18 * ((int)rating - 21)
	};

	///	<summary>The armour class expected at a rating.</summary>
	public static int ExpectedArmorClass(decimal rating) => rating switch
	{
		<= 3m => 13,
		4m => 14,
		<= 7m => 15,
		<= 9m => 16,
		<= 12m => 17,
		<= 16m => 18,
		_ => 19
	};

	///	<summary>The attack bonus expected at a rating.</summary>
	public static int ExpectedAttackBonus(decimal rating) => rating switch
	{
		<= 2m => 3,
		3m => 4,
		4m => 5,
		<= 7m => 6,
		<= 10m => 7,
		<= 15m => 8,
		16m => 9,
		<= 20m => 10,
		<= 23m => 11,
		<= 26m => 12,
		<= 29m => 13,
		_ => 14
	};

	///	<summary>The save DC expected at a rating.</summary>
	public static int ExpectedSaveDc(decimal rating) => rating switch
	{
		<= 3m => 13,
		4m => 14,
		<= 7m => 15,
		<= 10m => 16,
		<= 12m => 17,
		<= 16m => 18,
		<= 20m => 19,
		<= 23m => 20,
		<= 26m => 21,
		<= 29m => 22,
		_ => 23
	};

	///	<summary>
	///	How much the resistances to the common damage (bludgeoning, piercing, slashing) are worth on the hit points, by the
	///	rating the hit points alone give: much at low ratings, nothing at the highest.
	///	</summary>
	public static double ResistanceFactor(decimal rating) => rating switch
	{
		<= 4m => 2,
		<= 10m => 1.5,
		<= 16m => 1.25,
		_ => 1
	};

	///	<summary>The challenge rating of a creature from its numbers.</summary>
	///	<param name="hitPoints">Its hit points.</param>
	///	<param name="armorClass">Its armour class.</param>
	///	<param name="damagePerRound">The damage it deals in a round, at most, over three rounds on average.</param>
	///	<param name="toHit">Its attack bonus, or its save DC when it relies on saving throws.</param>
	///	<param name="usesSaves">Whether toHit is a save DC.</param>
	///	<param name="resistant">Whether it resists or is immune to the common damage.</param>
	public static ChallengeEstimate Estimate(int hitPoints, int armorClass, int damagePerRound, int toHit, bool usesSaves, bool resistant)
	{
		var byHp = IndexOf(Math.Max(1, hitPoints), HitPointsFrom);
		if (resistant)
		{
			byHp = IndexOf((int)Math.Round(Math.Max(1, hitPoints) * ResistanceFactor(Ratings[byHp])), HitPointsFrom);
		}
		var defensive = Shift(byHp, (armorClass - ExpectedArmorClass(Ratings[byHp])) / 2);
		var byDamage = IndexOf(Math.Max(0, damagePerRound), DamageFrom);
		var expected = usesSaves ? ExpectedSaveDc(Ratings[byDamage]) : ExpectedAttackBonus(Ratings[byDamage]);
		var offensive = Shift(byDamage, (toHit - expected) / 2);
		return new ChallengeEstimate(Ratings[defensive], Ratings[offensive], Nearest((Ratings[defensive] + Ratings[offensive]) / 2));
	}

	//	The highest rating whose band starts at or below the value
	private static int IndexOf(int value, Func<decimal, int> from)
	{
		var index = 0;
		for (var i = 0; i < Ratings.Length; i++)
		{
			if (from(Ratings[i]) <= value)
			{
				index = i;
			}
		}
		return index;
	}

	private static int Shift(int index, int steps) => Math.Clamp(index + steps, 0, Ratings.Length - 1);

	//	The rating closest to a value (the higher one on a tie)
	private static decimal Nearest(decimal value) =>
		Ratings.OrderBy(r => Math.Abs(r - value)).ThenByDescending(r => r).First();
}
