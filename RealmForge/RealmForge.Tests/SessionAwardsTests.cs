using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Tests;

///	<summary>Tests of the end-of-session awards: who earns each one, the averages, ties and the hits that count.</summary>
public class SessionAwardsTests
{
	private static readonly DateTimeOffset Start = new(2026, 12, 1, 21, 0, 0, TimeSpan.Zero);
	private static int minute;

	private static CampaignRollDto Roll(string who, int d20, int total = 0, bool hidden = false, string label = "Attacco") =>
		new(Guid.NewGuid(), who, "#fff", true, label, "1d20", [new RollDieDto(20, d20)], 0, total == 0 ? d20 : total, null, hidden, false, Start.AddMinutes(minute++));

	private static CampaignRollDto Hit(string who, int damage, bool finishing = false, string label = "Spadone", int d20 = 12) =>
		new(Guid.NewGuid(), who, "#fff", true, label, "1d20", [new RollDieDto(20, d20)], 0, d20, null, false, false, Start.AddMinutes(minute++), Damage: damage, FinishingBlow: finishing);

	private static List<CampaignRollDto> D20s(string who, params int[] values) => values.Select(v => Roll(who, v)).ToList();

	///	<summary>Checks that no rolls no awards.</summary>
	[Fact]
	public void NoRollsNoAwards() => Assert.Empty(SessionAwards.From([]));

	///	<summary>Checks that awards go to who earned them.</summary>
	[Fact]
	public void AwardsGoToWhoEarnedThem()
	{
		var rolls = new List<CampaignRollDto>
		{
			Roll("Ilsa", 20), Roll("Ilsa", 20), Roll("Ilsa", 15), Roll("Ilsa", 18), Roll("Ilsa", 14),
			Roll("Brann", 1), Roll("Brann", 2), Roll("Brann", 1), Roll("Brann", 4), Roll("Brann", 3),
			Roll("Brann", 12, total: 31, label: "Danno dello spadone"),
			Roll("Master", 20, hidden: true), Roll("Master", 20, hidden: true)
		};
		var awards = SessionAwards.From(rolls).ToDictionary(a => a.Key);
		Assert.Equal("Ilsa", awards["nat20"].Roller);
		Assert.Equal(2, awards["nat20"].Value);
		Assert.Equal("Brann", awards["nat1"].Roller);
		Assert.Equal("Ilsa", awards["sniper"].Roller);
		Assert.Equal(17.4, awards["sniper"].Value);
		Assert.Equal("Brann", awards["jinx"].Roller);
		Assert.Equal(31, awards["biggest"].Value);
		Assert.Equal("Danno dello spadone", awards["biggest"].Detail);
		Assert.Equal("Brann", awards["busiest"].Roller);
	}

	///	<summary>Checks that averages need five d20 for each of two rollers.</summary>
	[Fact]
	public void AveragesNeedFiveD20ForEachOfTwoRollers()
	{
		//	Four d20s are not a sample; a lone qualified roller has nobody to be compared with
		Assert.DoesNotContain(SessionAwards.From([.. D20s("Ilsa", 10, 11, 12, 13), .. D20s("Brann", 3, 3, 3, 3)]), a => a.Key is "sniper" or "jinx");
		Assert.DoesNotContain(SessionAwards.From([.. D20s("Ilsa", 10, 11, 12, 13, 14), .. D20s("Brann", 3, 3, 3, 3)]), a => a.Key is "sniper" or "jinx");
		var both = SessionAwards.From([.. D20s("Ilsa", 10, 11, 12, 13, 14), .. D20s("Brann", 3, 3, 3, 3, 3)]);
		Assert.Contains(both, a => a.Key == "sniper" && a.Roller == "Ilsa");
		Assert.Contains(both, a => a.Key == "jinx" && a.Roller == "Brann");
	}

	///	<summary>Checks that identical averages give neither award.</summary>
	[Fact]
	public void IdenticalAveragesGiveNeitherAward()
	{
		var awards = SessionAwards.From([.. D20s("Ilsa", 10, 10, 10, 10, 10), .. D20s("Brann", 10, 10, 10, 10, 10)]);
		Assert.DoesNotContain(awards, a => a.Key is "sniper" or "jinx");
	}

	///	<summary>Checks that the die dropped by advantage does not count in the average.</summary>
	[Fact]
	public void TheDieDroppedByAdvantageDoesNotCountInTheAverage()
	{
		//	Brann rolled 1s with advantage, each time keeping the 15: his average is 15, not 8
		var brann = Enumerable.Range(0, 5).Select(_ => new CampaignRollDto(Guid.NewGuid(), "Brann", "#fff", true, "Attacco", "1d20", [new RollDieDto(20, 1, true), new RollDieDto(20, 15)], 0, 15, null, false, false, Start.AddMinutes(minute++)));
		var awards = SessionAwards.From([.. brann, .. D20s("Ilsa", 10, 10, 10, 10, 10)]).ToDictionary(a => a.Key);
		Assert.Equal("Brann", awards["sniper"].Roller);
		Assert.Equal(15, awards["sniper"].Value);
		Assert.Equal("Ilsa", awards["jinx"].Roller);
	}

	///	<summary>Checks that heavy hand needs three hits and goes to the biggest one.</summary>
	[Fact]
	public void HeavyHandNeedsThreeHitsAndGoesToTheBiggestOne()
	{
		var two = SessionAwards.From([Hit("Ilsa", 40), Hit("Ilsa", 5)]);
		Assert.DoesNotContain(two, a => a.Key == "heavy");
		var awards = SessionAwards.From([Hit("Ilsa", 12), Hit("Ilsa", 9), Hit("Ilsa", 14, label: "Colpo furtivo"), Hit("Brann", 30), Hit("Brann", 2)]);
		var heavy = awards.Single(a => a.Key == "heavy");
		Assert.Equal("Ilsa", heavy.Roller);
		Assert.Equal(14, heavy.Value);
		Assert.Equal("Colpo furtivo", heavy.Detail);
	}

	///	<summary>Checks that heavy hand tie goes to who got there first.</summary>
	[Fact]
	public void HeavyHandTieGoesToWhoGotThereFirst()
	{
		var awards = SessionAwards.From([Hit("Brann", 10), Hit("Ilsa", 10), Hit("Brann", 3), Hit("Ilsa", 3), Hit("Brann", 4), Hit("Ilsa", 4)]);
		Assert.Equal("Brann", awards.Single(a => a.Key == "heavy").Roller);
	}

	///	<summary>Checks that hits that dealt nothing are not hits.</summary>
	[Fact]
	public void HitsThatDealtNothingAreNotHits()
	{
		var awards = SessionAwards.From([Hit("Ilsa", 0), Hit("Ilsa", 0), Hit("Ilsa", 0)]);
		Assert.DoesNotContain(awards, a => a.Key == "heavy");
	}

	///	<summary>Checks that finishing blows need two and go to the most.</summary>
	[Fact]
	public void FinishingBlowsNeedTwoAndGoToTheMost()
	{
		var one = SessionAwards.From([Hit("Ilsa", 10, finishing: true), Hit("Brann", 4)]);
		Assert.DoesNotContain(one, a => a.Key == "finisher");
		var awards = SessionAwards.From([Hit("Ilsa", 10, finishing: true), Hit("Brann", 8, finishing: true), Hit("Brann", 6, finishing: true), Hit("Ilsa", 3)]);
		var finisher = awards.Single(a => a.Key == "finisher");
		Assert.Equal("Brann", finisher.Roller);
		Assert.Equal(2, finisher.Value);
	}

	///	<summary>Checks that hidden rolls do not win the new awards.</summary>
	[Fact]
	public void HiddenRollsDoNotWinTheNewAwards()
	{
		var hidden = Enumerable.Range(0, 5).Select(_ => Hit("Master", 99, finishing: true) with { Hidden = true });
		Assert.DoesNotContain(SessionAwards.From(hidden.Append(Roll("Ilsa", 5))), a => a.Key is "heavy" or "finisher");
	}

	///	<summary>Checks that a tie goes to who got there first.</summary>
	[Fact]
	public void ATieGoesToWhoGotThereFirst()
	{
		var awards = SessionAwards.From([Roll("Brann", 20), Roll("Ilsa", 20)]);
		Assert.Equal("Brann", awards.Single(a => a.Key == "nat20").Roller);
	}
}
