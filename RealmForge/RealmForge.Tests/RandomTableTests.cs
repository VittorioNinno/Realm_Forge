using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;
using RealmForge.Shared.Tables;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the random tables: valid ranges, refusals with their reason, picks with inline dice, JSON round trip and the Base
///	tables.
///	</summary>
public class RandomTableTests
{
	private static RandomTableRow Row(int min, int max, string text = "x") => new() { Min = min, Max = max, Text = new() { [LanguageCode.It] = text } };

	///	<summary>Checks that valid table covers every total once.</summary>
	[Fact]
	public void ValidTableCoversEveryTotalOnce()
	{
		Assert.Null(RandomTableRules.Validate("1d6", [Row(1, 2), Row(3, 5), Row(6, 6)]));
		Assert.Null(RandomTableRules.Validate("2d6", [Row(2, 6), Row(7, 7), Row(8, 12)]));
	}

	///	<summary>Checks that invalid tables say why.</summary>
	[Theory]
	[InlineData("d", "dice")]
	[InlineData("1d6", "gap")]
	public void InvalidTablesSayWhy(string dice, string code)
	{
		Assert.Equal(code, RandomTableRules.Validate(dice, [Row(1, 2), Row(4, 6)]));
	}

	///	<summary>Checks that overlap range and text are refused.</summary>
	[Fact]
	public void OverlapRangeAndTextAreRefused()
	{
		Assert.Equal("overlap", RandomTableRules.Validate("1d6", [Row(1, 3), Row(3, 6)]));
		Assert.Equal("range", RandomTableRules.Validate("1d6", [Row(1, 7)]));
		Assert.Equal("text", RandomTableRules.Validate("1d6", [Row(1, 6, " ")]));
	}

	///	<summary>Checks range of an expression.</summary>
	[Fact]
	public void RangeOfAnExpression()
	{
		Assert.True(DiceNotation.TryParse("2d6+1", out var parsed));
		Assert.Equal((3, 13), RandomTableRules.RangeOf(parsed));
		Assert.True(DiceNotation.TryParse("4d6kh3", out var keep));
		Assert.Equal((3, 18), RandomTableRules.RangeOf(keep));
	}

	///	<summary>Checks that spread covers the die.</summary>
	[Theory]
	[InlineData(6, "1d6")]
	[InlineData(20, "1d20")]
	[InlineData(30, "1d100")]
	public void SpreadCoversTheDie(int count, string dice)
	{
		var (spread, ranges) = RandomTableRules.Spread(count);
		Assert.Equal(dice, spread);
		var rows = ranges.Select(r => Row(r.Min, r.Max)).ToList();
		Assert.Null(RandomTableRules.Validate(spread, rows));
	}

	///	<summary>Checks that pick and inline dice.</summary>
	[Fact]
	public void PickAndInlineDice()
	{
		var rows = new List<RandomTableRow> { Row(1, 3, "a"), Row(4, 6, "b") };
		Assert.Equal("b", RandomTableRules.Pick(rows, 5)!.TextIn(LanguageCode.En));
		Assert.Equal("4 monete e 2", RandomTableRules.RollInline("[[2d6]] monete e [[ 1d4 ]]", _ => 2));
		Assert.Equal("[[nope]] resta", RandomTableRules.RollInline("[[nope]] resta", _ => 1));
	}

	///	<summary>Checks that rows round trip as json.</summary>
	[Fact]
	public void RowsRoundTripAsJson()
	{
		var json = RandomTableRules.Write([Row(4, 6, "b"), Row(1, 3, "a")]);
		var back = RandomTableRules.Read(json);
		Assert.Equal(2, back.Count);
		Assert.Equal(1, back[0].Min);
		Assert.Equal("a", back[0].Text[LanguageCode.It]);
	}

	///	<summary>Checks that base tables are valid in both languages.</summary>
	[Fact]
	public void BaseTablesAreValidInBothLanguages()
	{
		var tables = RandomTableSeeder.GetDefinitions();
		Assert.NotEmpty(tables);
		Assert.Equal(tables.Count, tables.Select(t => t.Id).Distinct().Count());
		foreach (var table in tables)
		{
			var rows = RandomTableRules.Read(table.Rows);
			Assert.Null(RandomTableRules.Validate(table.Dice, rows));
			Assert.All(rows, r =>
			{
				Assert.False(string.IsNullOrWhiteSpace(r.Text.GetValueOrDefault(LanguageCode.It)));
				Assert.False(string.IsNullOrWhiteSpace(r.Text.GetValueOrDefault(LanguageCode.En)));
			});
			Assert.Equal(2, table.Translations.Count);
		}
	}
}
