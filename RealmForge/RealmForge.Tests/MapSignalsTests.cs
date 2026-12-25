using RealmForge.Shared.Campaigns;

namespace RealmForge.Tests;

///	<summary>Tests of the table signals: cleaned emote texts, ping headings and angles, and which signals are kept.</summary>
public class MapSignalsTests
{
	private static readonly DateTimeOffset Now = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

	///	<summary>Checks that CleanText folds spaces and drops controls.</summary>
	[Theory]
	[InlineData(null, null)]
	[InlineData("   ", null)]
	[InlineData("  Attenti   al\tdrago  ", "Attenti al drago")]
	[InlineData("riga\nnuova", "riga nuova")]
	[InlineData("a\u0007b", "ab")]
	public void CleanText_FoldsSpacesAndDropsControls(string? text, string? expected) =>
		Assert.Equal(expected, MapSignals.CleanText(text));

	///	<summary>Checks that CleanText cuts to the longest allowed.</summary>
	[Fact]
	public void CleanText_CutsToTheLongestAllowed()
	{
		var clean = MapSignals.CleanText(new string('x', 100));
		Assert.Equal(MapSignals.MaxEmoteText, clean!.Length);
	}

	///	<summary>Checks that CleanText never splits a surrogate pair.</summary>
	[Fact]
	public void CleanText_NeverSplitsASurrogatePair()
	{
		//	31 letters, then an emoji (two chars) across the cut
		var clean = MapSignals.CleanText(new string('a', MapSignals.MaxEmoteText - 1) + "😀😀");
		Assert.Equal(MapSignals.MaxEmoteText - 1, clean!.Length);
		Assert.False(char.IsHighSurrogate(clean[^1]));
	}

	///	<summary>Checks that Heading is screen degrees.</summary>
	[Theory]
	[InlineData(0, 0, 100, 0, 0)]
	[InlineData(0, 0, 0, 100, 90)]
	[InlineData(0, 0, -100, 0, 180)]
	[InlineData(0, 0, 0, -100, 270)]
	[InlineData(10, 10, 110, 110, 45)]
	public void Heading_IsScreenDegrees(double fx, double fy, double tx, double ty, double expected) =>
		Assert.Equal(expected, MapSignals.Heading(fx, fy, tx, ty));

	///	<summary>Checks that Heading too short has no way.</summary>
	[Fact]
	public void Heading_TooShortHasNoWay() =>
		Assert.Null(MapSignals.Heading(0, 0, 3, 3));

	///	<summary>Checks that Angle is folded into a circle.</summary>
	[Theory]
	[InlineData(-90.0, 270.0)]
	[InlineData(720.5, 0.5)]
	[InlineData(double.NaN, null)]
	[InlineData(double.PositiveInfinity, null)]
	public void Angle_IsFoldedIntoACircle(double angle, double? expected) =>
		Assert.Equal(expected, MapSignals.Angle(angle));

	///	<summary>Checks that Valid words only for a text emote.</summary>
	[Theory]
	[InlineData(EmoteKind.Alert, null, true)]
	[InlineData(EmoteKind.Sleep, "zz", false)]
	[InlineData(EmoteKind.Text, "Ciao", true)]
	[InlineData(EmoteKind.Text, null, false)]
	[InlineData(EmoteKind.Ability, "Second Wind", true)]
	[InlineData(EmoteKind.Ability, null, false)]
	[InlineData((EmoteKind)9, null, false)]
	public void Valid_WordsOnlyForATextEmote(EmoteKind kind, string? text, bool expected) =>
		Assert.Equal(expected, MapSignals.Valid(kind, text));

	///	<summary>Checks that Keep the newest of each token and nothing stale.</summary>
	[Fact]
	public void Keep_TheNewestOfEachTokenAndNothingStale()
	{
		var a = Guid.NewGuid();
		var b = Guid.NewGuid();
		var kept = new List<MapEmote>
		{
			new(a, EmoteKind.Alert, null, Now.AddSeconds(-2)),
			new(b, EmoteKind.Sleep, null, Now - MapSignals.EmoteKept - TimeSpan.FromSeconds(1))
		};
		var added = new MapEmote(a, EmoteKind.Question, null, Now);

		var result = MapSignals.Keep(kept, added, Now);

		var only = Assert.Single(result);
		Assert.Equal(added, only);
	}

	///	<summary>Checks that Keep caps how many a map holds.</summary>
	[Fact]
	public void Keep_CapsHowManyAMapHolds()
	{
		var emotes = Enumerable.Range(0, MapSignals.MaxEmotes + 10)
			.Select(i => new MapEmote(Guid.NewGuid(), EmoteKind.Alert, null, Now.AddMilliseconds(-i)))
			.ToList();

		var result = MapSignals.Keep(emotes, null, Now);

		Assert.Equal(MapSignals.MaxEmotes, result.Count);
		Assert.Equal(Now, result[0].At);
	}
}
