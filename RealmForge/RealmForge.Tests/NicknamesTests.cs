using RealmForge.Shared.Text;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the nicknames: valid forms, cleaning and comparison without case, and the e-mail never shown in their place.
///	</summary>
public class NicknamesTests
{
	///	<summary>Checks that valid nicknames.</summary>
	[Theory]
	[InlineData("Sylas", true)]
	[InlineData("Elminster il Saggio", true)]
	[InlineData("Ser Àlvaro_2", true)]
	[InlineData("ab", false)]
	[InlineData(" leading", false)]
	[InlineData("-dash", false)]
	[InlineData("tag<script>", false)]
	[InlineData("a-very-long-nickname-over-24", false)]
	public void Valid_nicknames(string value, bool valid) => Assert.Equal(valid, Nicknames.IsValid(value));

	///	<summary>Checks that nicknames are cleaned and compared without case.</summary>
	[Fact]
	public void Nicknames_are_cleaned_and_compared_without_case()
	{
		Assert.Equal("Sylas il Bardo", Nicknames.Clean("  Sylas   il  Bardo "));
		Assert.Null(Nicknames.Clean("   "));
		Assert.Equal(Nicknames.Normalize("Sylas"), Nicknames.Normalize("SYLAS"));
	}

	///	<summary>Checks that without a nickname the address is never shown.</summary>
	[Fact]
	public void Without_a_nickname_the_address_is_never_shown()
	{
		Assert.Equal("Sylas", Nicknames.Display("Sylas", "vittorio@example.com"));
		Assert.Equal("vi•••", Nicknames.Display(null, "vittorio@example.com"));
		Assert.DoesNotContain("@", Nicknames.Display(null, "a@example.com"));
	}
}
