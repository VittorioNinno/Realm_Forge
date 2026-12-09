using System.Text.Json;
using RealmForge.Api.Wrapped;
using RealmForge.Domain.Entities;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Wrapped;

namespace RealmForge.Tests;

public class WrappedRulesTests
{
	[Fact]
	public void CountersBumpAndTop()
	{
		var json = WrappedRules.Bump(null, "d20");
		json = WrappedRules.Bump(json, "d6", 3);
		json = WrappedRules.Bump(json, "d20");
		Assert.Equal(("d6", 3), WrappedRules.Top(json));
		Assert.Equal((null, 0), WrappedRules.Top("{}"));
		Assert.Equal((null, 0), WrappedRules.Top("not json"));
	}

	[Fact]
	public void TopBreaksTiesInOrder() => Assert.Equal(("a", 2), WrappedRules.Top(WrappedRules.Bump(WrappedRules.Bump("{\"b\":2}", "a"), "a")));

	[Theory]
	[InlineData(100, 9, 2, 0, 0, 0, 0, "lucky")]
	[InlineData(100, 2, 9, 0, 0, 0, 0, "cursed")]
	[InlineData(10, 0, 0, 6, 0, 0, 0, "worldbuilder")]
	[InlineData(10, 0, 0, 0, 12, 0, 0, "storyteller")]
	[InlineData(10, 0, 0, 0, 0, 4, 0, "collector")]
	[InlineData(10, 0, 0, 0, 0, 0, 12, "veteran")]
	[InlineData(600, 30, 30, 0, 0, 0, 0, "roller")]
	[InlineData(3, 0, 0, 0, 0, 0, 0, "adventurer")]
	public void PersonaOfAYear(int rolls, int twenties, int ones, int homebrew, int sessions, int characters, int levels, string expected) =>
		Assert.Equal(expected, WrappedRules.Persona(rolls, twenties, ones, homebrew, sessions, characters, levels));

	[Fact]
	public void HeaviestSumsTheWeightsOfAKey()
	{
		//	Two wizards rolled 30 times in all, one fighter 25: the wizard; nothing weighed, nothing
		Assert.Equal("Mago", WrappedRules.Heaviest(new (string?, int)[] { ("Mago", 10), ("Guerriero", 25), ("Mago", 20), (null, 99) }));
		Assert.Equal("Bardo", WrappedRules.Heaviest(new (string?, int)[] { ("Chierico", 5), ("Bardo", 5) }));
		Assert.Null(WrappedRules.Heaviest(new (string?, int)[] { ("Mago", 0), ("", 4) }));
	}

	[Fact]
	public void TheD20sOfARollAreCounted()
	{
		//	Advantage (one d20 dropped) and a d6: one d20 counted, a natural 20
		var stats = new UserYearStats();
		var dice = JsonSerializer.Serialize(new[] { new RollDieDto(20, 20), new RollDieDto(20, 3, true), new RollDieDto(6, 4) }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
		WrappedStats.ApplyRoll(stats, new CampaignRoll { Dice = dice, Total = 24, Label = "Attacco", CreatedAt = DateTimeOffset.UtcNow }, TimeZoneInfo.Utc);
		Assert.Equal(1, stats.D20Rolls);
		Assert.Equal(1, stats.NaturalTwenties);
		Assert.Equal(1, stats.Rolls);
	}

	[Theory]
	[InlineData(2026, 12, 8, 2026)]
	[InlineData(2027, 1, 20, 2026)]
	[InlineData(2026, 11, 30, null)]
	[InlineData(2026, 2, 1, null)]
	public void TheWrappedComesOutInDecemberAndJanuary(int year, int month, int day, int? expected) =>
		Assert.Equal(expected, WrappedRules.SeasonYear(new DateTime(year, month, day)));

	[Fact]
	public void TheArchiveShowsTheYearsEndedAndTheOneOut()
	{
		var june = new DateTime(2026, 6, 1);
		Assert.True(WrappedRules.Shown(2025, june));
		Assert.False(WrappedRules.Shown(2026, june));
		Assert.True(WrappedRules.Shown(2026, new DateTime(2026, 12, 1)));
		Assert.True(WrappedRules.Shown(2026, new DateTime(2027, 1, 31)));
	}
}
