using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the campaign clock: durations read in both languages, days and times, ammunition recovered and rations eaten.
///	</summary>
public class GameClockTests
{
	///	<summary>Checks that durations are read in both languages.</summary>
	[Theory]
	[InlineData("8 hours", 480)]
	[InlineData("8 ore", 480)]
	[InlineData("Concentration, up to 1 hour", 60)]
	[InlineData("Concentrazione, fino a 10 minuti", 10)]
	[InlineData("10 days", 14400)]
	[InlineData("24 ore", 1440)]
	[InlineData("Concentration, up to 1 minute", null)]
	[InlineData("1 round", null)]
	[InlineData("Instantaneous", null)]
	[InlineData("Until dispelled", null)]
	[InlineData(null, null)]
	public void Durations_are_read_in_both_languages(string? text, int? minutes) =>
		Assert.Equal(minutes, GameClock.DurationMinutes(text));

	///	<summary>Checks that days and times follow the minutes.</summary>
	[Fact]
	public void Days_and_times_follow_the_minutes()
	{
		Assert.Equal(1, GameClock.Day(GameClock.Start));
		Assert.Equal(8, GameClock.Hour(GameClock.Start));
		Assert.Equal(3, GameClock.Day(2 * GameClock.MinutesPerDay + 5));
		Assert.Equal(1, GameClock.DaysCrossed(540, 1980));
		Assert.Equal(0, GameClock.DaysCrossed(540, 1400));
	}

	///	<summary>Checks that half the ammunition shot comes back.</summary>
	[Fact]
	public void Half_the_ammunition_shot_comes_back()
	{
		var arrows = new InventoryItem { Name = "Frecce", Quantity = 5 };
		var sheet = new CharacterSheetState { Inventory = { arrows } };
		for (var i = 0; i < 5; i++)
		{
			InventoryRules.Shoot(sheet, sheet.Inventory.First(x => x.Name == "Frecce"));
		}
		Assert.Empty(sheet.Inventory);
		Assert.Equal(5, InventoryRules.SpentAmmunitionCount(sheet));
		Assert.Equal(2, InventoryRules.RecoverAmmunition(sheet));
		Assert.Equal(2, sheet.Inventory.Single().Quantity);
		Assert.Empty(sheet.SpentAmmunition);
	}

	///	<summary>Checks that rations are eaten one a day.</summary>
	[Fact]
	public void Rations_are_eaten_one_a_day()
	{
		var sheet = new CharacterSheetState { Inventory = { new InventoryItem { Name = "Razioni", Quantity = 2 }, new InventoryItem { Name = "Torcia", Quantity = 3 } } };
		Assert.Equal(1, InventoryRules.EatRations(sheet, _ => null, 3));
		Assert.Equal("Torcia", sheet.Inventory.Single().Name);
		Assert.Equal(InventoryRules.Supply.Torches, InventoryRules.SupplyOf(sheet.Inventory[0], null));
	}
}
