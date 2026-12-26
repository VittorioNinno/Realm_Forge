using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the roll macros of the sheet: the words of a dice step replaced by the numbers of the character, and the
///	cleaning of what a sheet sends.
///	</summary>
public class RollMacrosTests
{
	private static int Modifier(AbilityScore ability) => ability switch
	{
		AbilityScore.Dexterity => 3,
		AbilityScore.Intelligence => -1,
		_ => 0
	};

	///	<summary>Checks that the words of a dice step become the numbers of the character, in English and Italian.</summary>
	[Theory]
	[InlineData("1d20+DEX+PB", "1d20+3+2")]
	[InlineData("1d20+DES+BC", "1d20+3+2")]
	[InlineData("2d20kh1+INT", "2d20kh1-1")]
	[InlineData("1d6 + LV", "1d6+5")]
	[InlineData("1d20-int", "1d20+1")]
	[InlineData("2d8", "2d8")]
	public void Words_become_the_numbers_of_the_character(string dice, string expected)
	{
		Assert.Equal(expected, RollMacros.Resolve(dice, Modifier, 2, 5));
		Assert.True(DiceNotation.TryParse(expected, out _));
	}

	///	<summary>Checks that an unknown word makes the dice unreadable.</summary>
	[Fact]
	public void An_unknown_word_cannot_be_rolled()
	{
		Assert.Null(RollMacros.Resolve("1d20+LUCK", Modifier, 2, 5));
		Assert.False(RollMacros.ValidDice("1d20+LUCK"));
		Assert.True(RollMacros.ValidDice("1d20+STR+PB"));
	}

	///	<summary>Checks that cleaning drops the steps that cannot be rolled and the macros left empty.</summary>
	[Fact]
	public void Cleaning_drops_what_cannot_be_rolled()
	{
		var macros = new List<RollMacro>
		{
			new()
			{
				Name = "  Attacco + Punizione  ",
				Steps =
				{
					new MacroStep { Kind = MacroStepKind.Attack, Key = Guid.NewGuid().ToString(), Mode = 5 },
					new MacroStep { Kind = MacroStepKind.Dice, Dice = "2d8" },
					new MacroStep { Kind = MacroStepKind.Dice, Dice = "banana" },
					new MacroStep { Kind = MacroStepKind.Skill, Key = "Flying" }
				}
			},
			new() { Name = "Vuota", Steps = { new MacroStep { Kind = MacroStepKind.Check, Key = "Luck" } } },
			new() { Name = "   ", Steps = { new MacroStep { Kind = MacroStepKind.Initiative } } }
		};
		var cleaned = RollMacros.Clean(macros);
		var macro = Assert.Single(cleaned);
		Assert.Equal("Attacco + Punizione", macro.Name);
		Assert.Equal(2, macro.Steps.Count);
		Assert.Equal(1, macro.Steps[0].Mode);
		Assert.Null(macro.Steps[1].Key);
	}

	///	<summary>Checks that a sheet keeps at most the macros and steps allowed.</summary>
	[Fact]
	public void The_limits_are_kept()
	{
		var many = Enumerable.Range(0, RollMacros.MaxMacros + 5).Select(i => new RollMacro
		{
			Name = $"M{i}",
			Steps = Enumerable.Range(0, RollMacros.MaxSteps + 3).Select(_ => new MacroStep { Kind = MacroStepKind.Initiative }).ToList()
		}).ToList();
		var cleaned = RollMacros.Clean(many);
		Assert.Equal(RollMacros.MaxMacros, cleaned.Count);
		Assert.All(cleaned, m => Assert.Equal(RollMacros.MaxSteps, m.Steps.Count));
	}
}
