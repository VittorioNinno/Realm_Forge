using RealmForge.Shared.Characters;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the downtime activities: the days spent are paid from the purse and stop at the end of the activity, an
///	activity without an end keeps going, and the cleaning drops the unnamed ones and keeps the numbers in range.
///	</summary>
public class DowntimeRulesTests
{
	///	<summary>Checks that days are paid and stop at the end, and that a poor purse pays nothing.</summary>
	[Fact]
	public void Days_are_paid_and_stop_at_the_end()
	{
		var purse = new CoinPurse { Gp = 10 };
		var training = new DowntimeProject { Name = "Elfico", DaysNeeded = 6, CopperPerDay = 100 };
		Assert.Equal(5, DowntimeRules.Spend(training, purse, 5));
		Assert.Equal(5, purse.Gp);
		Assert.Equal(1, DowntimeRules.Spend(training, purse, 5));
		Assert.True(DowntimeRules.Done(training));
		Assert.Equal(0, DowntimeRules.Spend(training, purse, 1));
		var costly = new DowntimeProject { Name = "Spada", DaysNeeded = 10, CopperPerDay = 10_000 };
		Assert.Equal(0, DowntimeRules.Spend(costly, purse, 1));
		Assert.Equal(0, costly.DaysDone);
		Assert.Equal(4, purse.Gp);
	}

	///	<summary>Checks that an activity without an end keeps going and never counts as done.</summary>
	[Fact]
	public void Work_has_no_end()
	{
		var work = new DowntimeProject { Name = "Taverna", Kind = DowntimeKind.Work };
		Assert.Equal(5, DowntimeRules.Spend(work, new CoinPurse(), 5));
		Assert.False(DowntimeRules.Done(work));
	}

	///	<summary>Checks that the cleaning drops the unnamed activities and keeps the numbers in range.</summary>
	[Fact]
	public void The_activities_are_cleaned()
	{
		var clean = DowntimeRules.Clean(new DowntimeProject?[]
		{
			null,
			new() { Name = "  " },
			new() { Name = "Ricerca", Kind = (DowntimeKind)99, DaysNeeded = 99_999, CopperPerDay = -5 }
		});
		Assert.Single(clean);
		Assert.Equal(DowntimeKind.Other, clean[0].Kind);
		Assert.Equal(DowntimeRules.MaxDays, clean[0].DaysNeeded);
		Assert.Equal(0, clean[0].CopperPerDay);
	}
}
