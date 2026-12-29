using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>The Wild Shape of a druid: what it can become, and what happens to its hit points in the two editions.</summary>
public class WildShapeTests
{
	private const RulesetVersion Old = RulesetVersion.Dnd5e_2014;
	private const RulesetVersion New = RulesetVersion.Dnd5e_2024;

	private static WildShapeForm Bear() => new() { MonsterId = Guid.NewGuid(), Name = "Orso bruno", ArmorClass = 11, HitPoints = 34, Speed = 40, Strength = 19, Dexterity = 10, Constitution = 16 };

	///	<summary>The challenge rating grows with the level, sooner for the Circle of the Moon.</summary>
	[Fact]
	public void TheChallengeGrowsWithTheLevel()
	{
		Assert.Equal(0m, WildShapeRules.MaxChallenge(Old, 1, false));
		Assert.Equal(0.25m, WildShapeRules.MaxChallenge(Old, 2, false));
		Assert.Equal(0.5m, WildShapeRules.MaxChallenge(New, 4, false));
		Assert.Equal(1m, WildShapeRules.MaxChallenge(Old, 20, false));
		Assert.Equal(1m, WildShapeRules.MaxChallenge(Old, 2, true));
		Assert.Equal(0.25m, WildShapeRules.MaxChallenge(New, 2, true));
		Assert.Equal(3m, WildShapeRules.MaxChallenge(New, 9, true));
		Assert.False(WildShapeRules.CanSwim(Old, 3));
		Assert.True(WildShapeRules.CanSwim(New, 2));
	}

	///	<summary>2014: the damage wears the beast out, the rest passes to the druid, who is itself again with the points of before.</summary>
	[Fact]
	public void TheOldFormTakesTheDamageFirst()
	{
		var sheet = new CharacterSheetState { CurrentHitPoints = 20, TemporaryHitPoints = 5 };
		WildShapeRules.Take(sheet, Bear(), Old, 5, true);
		Assert.Equal(34, sheet.TemporaryHitPoints);
		CharacterVitals.Damage(sheet, 38, 30, false, Old);
		Assert.False(WildShapeRules.Over(sheet, Old));
		CharacterVitals.Damage(sheet, 38, 10, false, Old);
		Assert.True(WildShapeRules.Over(sheet, Old));
		Assert.Equal(14, sheet.CurrentHitPoints);
		WildShapeRules.Leave(sheet, Old);
		Assert.Null(sheet.WildShape);
		Assert.Equal(5, sheet.TemporaryHitPoints);
	}

	///	<summary>2024: temporary hit points by level, never fewer than the ones it had; the form does not end with them.</summary>
	[Fact]
	public void TheNewFormGivesTemporaryHitPoints()
	{
		var sheet = new CharacterSheetState { TemporaryHitPoints = 7 };
		WildShapeRules.Take(sheet, Bear(), New, 4, false);
		Assert.Equal(7, sheet.TemporaryHitPoints);
		WildShapeRules.Take(sheet, Bear(), New, 4, true);
		Assert.Equal(12, sheet.TemporaryHitPoints);
		sheet.TemporaryHitPoints = 0;
		Assert.False(WildShapeRules.Over(sheet, New));
		sheet.CurrentHitPoints = 0;
		Assert.True(WildShapeRules.Over(sheet, New));
	}

	///	<summary>What a sheet says of a form is kept within bounds.</summary>
	[Fact]
	public void AFormIsCleaned()
	{
		Assert.Null(WildShapeRules.Clean(new WildShapeForm { Name = "x" }));
		var form = Bear();
		(form.ArmorClass, form.Strength, form.HitPoints) = (99, 99, 99999);
		form.Attacks = Enumerable.Range(0, 40).Select(i => new WildShapeAttack { Name = $"a{i}", Bonus = 99 }).ToList();
		var clean = WildShapeRules.Clean(form)!;
		Assert.Equal((30, 30, 999, WildShapeRules.MaxAttacks, 30), (clean.ArmorClass, clean.Strength, clean.HitPoints, clean.Attacks.Count, clean.Attacks[0].Bonus));
	}
}
