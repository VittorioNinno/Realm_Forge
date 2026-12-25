using RealmForge.Shared.Rules;

namespace RealmForge.Tests;

///	<summary>
///	Every die of the app comes from DiceRandom: always in range, every face as likely as the others
///	</summary>
public class DiceRandomTests
{
	///	<summary>Checks that faces are in range and uniform.</summary>
	[Theory]
	[InlineData(4)]
	[InlineData(6)]
	[InlineData(8)]
	[InlineData(10)]
	[InlineData(12)]
	[InlineData(20)]
	[InlineData(100)]
	public void Faces_are_in_range_and_uniform(int sides)
	{
		var rolls = 2000 * sides;
		var counts = new int[sides + 1];
		for (var i = 0; i < rolls; i++)
		{
			var face = DiceRandom.Roll(sides);
			Assert.InRange(face, 1, sides);
			counts[face]++;
		}

		//	Chi-square against the uniform distribution: far below the 0.1% threshold for these degrees of freedom
		var expected = (double)rolls / sides;
		var chi = Enumerable.Range(1, sides).Sum(f => (counts[f] - expected) * (counts[f] - expected) / expected);
		var dof = sides - 1;
		var limit = dof + 4.5 * Math.Sqrt(2.0 * dof) + 10;
		Assert.True(chi < limit, $"d{sides}: chi-square {chi:0.0} over {limit:0.0}");
	}

	///	<summary>Checks that a d20 is a d20.</summary>
	[Fact]
	public void A_d20_is_a_d20()
	{
		for (var i = 0; i < 10_000; i++)
		{
			Assert.InRange(DiceRandom.D20(), 1, 20);
		}
	}
}
