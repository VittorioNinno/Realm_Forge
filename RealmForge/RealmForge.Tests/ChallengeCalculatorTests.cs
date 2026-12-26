using RealmForge.Shared.Monsters;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the challenge calculator: a creature with the expected numbers of a rating gets that rating, armour class and
///	attack bonus move it by a step every two points, and resistances count on the hit points.
///	</summary>
public class ChallengeCalculatorTests
{
	///	<summary>Checks that the expected numbers of a few ratings give back those ratings.</summary>
	[Theory]
	[InlineData(1)]
	[InlineData(5)]
	[InlineData(12)]
	[InlineData(20)]
	[InlineData(25)]
	public void The_expected_numbers_give_their_rating(int rating)
	{
		var cr = (decimal)rating;
		var estimate = ChallengeCalculator.Estimate(ChallengeCalculator.HitPointsFrom(cr) + 5, ChallengeCalculator.ExpectedArmorClass(cr),
			ChallengeCalculator.DamageFrom(cr) + 2, ChallengeCalculator.ExpectedAttackBonus(cr), false, false);
		Assert.Equal(cr, estimate.Defensive);
		Assert.Equal(cr, estimate.Offensive);
		Assert.Equal(cr, estimate.Suggested);
	}

	///	<summary>Checks that four points of armour class above the expected one raise the defence by two steps.</summary>
	[Fact]
	public void The_armour_class_moves_the_defence()
	{
		var estimate = ChallengeCalculator.Estimate(ChallengeCalculator.HitPointsFrom(6), ChallengeCalculator.ExpectedArmorClass(6) + 4, 0, 3, false, false);
		Assert.Equal(8m, estimate.Defensive);
		Assert.Equal(0m, estimate.Offensive);
		Assert.Equal(4m, estimate.Suggested);
	}

	///	<summary>Checks that resistances raise a weak creature's defence, and that a tiny one is rated 0.</summary>
	[Fact]
	public void Resistances_count_on_the_hit_points()
	{
		var plain = ChallengeCalculator.Estimate(80, 13, 10, 3, false, false);
		var tough = ChallengeCalculator.Estimate(80, 13, 10, 3, false, true);
		Assert.True(tough.Defensive > plain.Defensive);
		Assert.Equal(0m, ChallengeCalculator.Estimate(3, 10, 1, 2, false, false).Suggested);
	}
}
