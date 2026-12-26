using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the safety tools: the cleaning of a line or a veil, their storage and the time the X-card stays on screen.
///	</summary>
public class SafetyRulesTests
{
	///	<summary>Checks that a text is put on one line, cut to the longest allowed, and dropped when empty.</summary>
	[Fact]
	public void A_line_is_cleaned()
	{
		Assert.Equal("ragni giganti", SafetyRules.Clean("  ragni \n\t giganti "));
		Assert.Null(SafetyRules.Clean("   "));
		Assert.Null(SafetyRules.Clean(null));
		Assert.Equal(SafetyRules.MaxText, SafetyRules.Clean(new string('a', 300))!.Length);
	}

	///	<summary>Checks that the entries come back as they were stored, without the broken ones.</summary>
	[Fact]
	public void The_entries_are_stored_and_read_back()
	{
		var entries = new List<SafetyEntryDto> { new(Guid.NewGuid(), SafetyKind.Line, "Tortura"), new(Guid.NewGuid(), SafetyKind.Veil, "Romance") };
		Assert.Equal(entries, SafetyRules.Read(SafetyRules.Write(entries)));
		Assert.Null(SafetyRules.Write(new List<SafetyEntryDto>()));
		Assert.Empty(SafetyRules.Read("{broken"));
		Assert.Empty(SafetyRules.Read("[{\"id\":\"" + Guid.NewGuid() + "\",\"kind\":9,\"text\":\"x\"}]"));
		Assert.True(SafetyRules.Has(entries, SafetyKind.Line, "tortura"));
		Assert.False(SafetyRules.Has(entries, SafetyKind.Veil, "tortura"));
	}

	///	<summary>Checks that the X-card stays on the screens for a while and then goes.</summary>
	[Fact]
	public void The_x_card_is_fresh_for_a_while()
	{
		var now = DateTimeOffset.UtcNow;
		Assert.True(SafetyRules.Fresh(now.AddSeconds(-5), now));
		Assert.False(SafetyRules.Fresh(now - SafetyRules.XCardFresh - TimeSpan.FromSeconds(1), now));
		Assert.False(SafetyRules.Fresh(null, now));
	}
}
