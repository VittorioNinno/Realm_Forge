using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Tests;

public class SessionAwardsTests
{
	private static readonly DateTimeOffset Start = new(2026, 12, 1, 21, 0, 0, TimeSpan.Zero);
	private static int minute;

	private static CampaignRollDto Roll(string who, int d20, int total = 0, bool hidden = false, string label = "Attacco") =>
		new(Guid.NewGuid(), who, "#fff", true, label, "1d20", [new RollDieDto(20, d20)], 0, total == 0 ? d20 : total, null, hidden, false, Start.AddMinutes(minute++));

	[Fact]
	public void NoRollsNoAwards() => Assert.Empty(SessionAwards.From([]));

	[Fact]
	public void AwardsGoToWhoEarnedThem()
	{
		var rolls = new List<CampaignRollDto>
		{
			Roll("Ilsa", 20), Roll("Ilsa", 20), Roll("Ilsa", 15),
			Roll("Brann", 1), Roll("Brann", 2), Roll("Brann", 1), Roll("Brann", 4),
			Roll("Brann", 12, total: 31, label: "Danno dello spadone"),
			Roll("Master", 20, hidden: true), Roll("Master", 20, hidden: true)
		};
		var awards = SessionAwards.From(rolls).ToDictionary(a => a.Key);
		Assert.Equal("Ilsa", awards["nat20"].Roller);
		Assert.Equal(2, awards["nat20"].Value);
		Assert.Equal("Brann", awards["nat1"].Roller);
		Assert.Equal("Ilsa", awards["hot"].Roller);
		Assert.Equal("Brann", awards["cold"].Roller);
		Assert.Equal(31, awards["biggest"].Value);
		Assert.Equal("Danno dello spadone", awards["biggest"].Detail);
		Assert.Equal("Brann", awards["busiest"].Roller);
	}

	[Fact]
	public void AveragesNeedTwoRollersWithThreeD20()
	{
		var awards = SessionAwards.From([Roll("Ilsa", 10), Roll("Ilsa", 11), Roll("Ilsa", 12), Roll("Brann", 3)]);
		Assert.DoesNotContain(awards, a => a.Key is "hot" or "cold");
	}

	[Fact]
	public void ATieGoesToWhoGotThereFirst()
	{
		var awards = SessionAwards.From([Roll("Brann", 20), Roll("Ilsa", 20)]);
		Assert.Equal("Brann", awards.Single(a => a.Key == "nat20").Roller);
	}
}
