using RealmForge.Shared.Characters;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the treasures by challenge band: the bands of the challenge ratings, the pocket money without items, and the
///	hoards that grow with the danger and keep the rarities of their band.
///	</summary>
public class TreasureHoardsTests
{
	///	<summary>Checks the band of a few challenge ratings.</summary>
	[Fact]
	public void The_band_follows_the_challenge()
	{
		Assert.Equal(TreasureBand.Low, TreasureHoards.BandOf(0.25));
		Assert.Equal(TreasureBand.Mid, TreasureHoards.BandOf(5));
		Assert.Equal(TreasureBand.High, TreasureHoards.BandOf(16));
		Assert.Equal(TreasureBand.Epic, TreasureHoards.BandOf(21));
	}

	///	<summary>Checks that a creature carries coins only, and that a hoard keeps the rarities of its band.</summary>
	[Fact]
	public void A_hoard_keeps_its_band()
	{
		var random = new Random(3);
		for (var i = 0; i < 200; i++)
		{
			var pocket = TreasureHoards.Roll(TreasureBand.Mid, false, random);
			Assert.Empty(pocket.Valuables);
			Assert.Empty(pocket.MagicItems);
			Assert.True(InventoryRules.Total(pocket.Coins) > 0);
			var low = TreasureHoards.Roll(TreasureBand.Low, true, random);
			Assert.All(low.MagicItems, r => Assert.True(r <= ItemRarity.Uncommon));
			var epic = TreasureHoards.Roll(TreasureBand.Epic, true, random);
			Assert.All(epic.MagicItems, r => Assert.True(r >= ItemRarity.Rare));
			Assert.NotEmpty(epic.MagicItems);
		}
	}

	///	<summary>Checks that on average the hoards are worth more as the band grows, and that every valuable has a name.</summary>
	[Fact]
	public void The_hoards_grow_with_the_danger()
	{
		var random = new Random(11);
		double Average(TreasureBand band) => Enumerable.Range(0, 300).Average(_ => (double)TreasureHoards.Value(TreasureHoards.Roll(band, true, random)));
		var low = Average(TreasureBand.Low);
		var mid = Average(TreasureBand.Mid);
		var high = Average(TreasureBand.High);
		var epic = Average(TreasureBand.Epic);
		Assert.True(low < mid && mid < high && high < epic);
		var roll = TreasureHoards.Roll(TreasureBand.High, true, new Random(5));
		Assert.All(roll.Valuables, v => Assert.False(string.IsNullOrEmpty(TreasureHoards.NameOf(v, true))));
	}
}
