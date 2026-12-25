using RealmForge.Shared.Campaigns;

namespace RealmForge.Tests;

///	<summary>
///	Tests of height on the map: the gap between tokens, the cost of flying or climbing, high ground and statblock speeds.
///	</summary>
public class MapHeightTests
{
	///	<summary>Checks that gap counts the height.</summary>
	[Theory]
	[InlineData(1, 0, 0, 1)]
	[InlineData(1, 30, 0, 6)]
	[InlineData(4, 10, 0, 4)]
	[InlineData(0, -15, 15, 6)]
	public void GapCountsTheHeight(int gap, int a, int b, int expected) => Assert.Equal(expected, MapHeight.Gap(gap, a, b));

	///	<summary>Checks the cost and validity.</summary>
	[Fact]
	public void CostAndValidity()
	{
		Assert.Equal(2, MapHeight.Cost(0, 10, false));
		Assert.Equal(4, MapHeight.Cost(10, 0, true));
		Assert.True(MapHeight.Valid(-500));
		Assert.False(MapHeight.Valid(7));
		Assert.False(MapHeight.Valid(5005));
	}

	///	<summary>Checks high ground from ten feet.</summary>
	[Fact]
	public void HighGroundFromTenFeet()
	{
		Assert.True(MapHeight.HighGround(10, 0));
		Assert.False(MapHeight.HighGround(5, 0));
		var effect = TableCombat.Effect([], [], 1, false, 0, highGround: true);
		Assert.True(effect.Advantage);
		Assert.Contains("highground", effect.Causes);
	}

	///	<summary>Checks speeds of a statblock.</summary>
	[Theory]
	[InlineData("9 m, volare 18 m (fluttuare), nuotare 9 m", 30, 60, 30, 0)]
	[InlineData("30 ft., fly 60 ft., climb 20 ft.", 30, 60, 0, 20)]
	[InlineData("6 m, scalare 6 m", 20, 0, 0, 20)]
	public void SpeedsOfAStatblock(string text, int walk, int fly, int swim, int climb)
	{
		var speeds = MapHeight.SpeedsOf(text);
		Assert.Equal(walk, speeds.GetValueOrDefault(TokenMovement.Walk));
		Assert.Equal(fly, speeds.GetValueOrDefault(TokenMovement.Fly));
		Assert.Equal(swim, speeds.GetValueOrDefault(TokenMovement.Swim));
		Assert.Equal(climb, speeds.GetValueOrDefault(TokenMovement.Climb));
	}
}
