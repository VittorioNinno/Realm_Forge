using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;

namespace RealmForge.Tests;

///	<summary>
///	The Inspiration token at the table: lit up by its owner, spent by the next d20 test with advantage, given to a
///	companion who has none, given or taken by a master; only the owner or whoever runs the table handles it, and every
///	change raises the vitals stamp so an open sheet does not undo it.
///	</summary>
public class InspirationRulesTests
{
	private static CharacterSheetState Inspired(bool armed = false) => new() { Inspiration = true, InspirationArmed = armed };

	// ----- Who -----

	///	<summary>Checks that only the owner or the masters light up and give the token.</summary>
	[Theory]
	[InlineData(CampaignRole.Player, true, true)]
	[InlineData(CampaignRole.Player, false, false)]
	[InlineData(CampaignRole.Master, false, true)]
	[InlineData(CampaignRole.CoMaster, false, true)]
	public void Only_the_owner_or_the_masters_light_up_and_give_the_token(CampaignRole role, bool owner, bool allowed) =>
		Assert.Equal(allowed, InspirationRules.CanUse(role, owner));

	///	<summary>Checks that only the masters give or take the token at will.</summary>
	[Theory]
	[InlineData(CampaignRole.Player, false)]
	[InlineData(CampaignRole.Master, true)]
	[InlineData(CampaignRole.CoMaster, true)]
	public void Only_the_masters_give_or_take_the_token_at_will(CampaignRole role, bool allowed) =>
		Assert.Equal(allowed, InspirationRules.CanGrant(role));

	// ----- Arm -----

	///	<summary>Checks that lighting up needs an Inspiration.</summary>
	[Fact]
	public void Lighting_up_needs_an_Inspiration()
	{
		var sheet = new CharacterSheetState();

		Assert.Equal(InspirationOutcome.NoInspiration, InspirationRules.Arm(sheet, true));
		Assert.False(sheet.InspirationArmed);
		Assert.Equal(0, sheet.VitalsStamp);
	}

	///	<summary>Checks that lighting up and putting down raise the stamp once each.</summary>
	[Fact]
	public void Lighting_up_and_putting_down_raise_the_stamp_once_each()
	{
		var sheet = Inspired();

		Assert.Equal(InspirationOutcome.Done, InspirationRules.Arm(sheet, true));
		Assert.True(sheet.InspirationArmed);
		Assert.Equal(InspirationOutcome.Done, InspirationRules.Arm(sheet, true));
		Assert.Equal(1, sheet.VitalsStamp);

		Assert.Equal(InspirationOutcome.Done, InspirationRules.Arm(sheet, false));
		Assert.False(sheet.InspirationArmed);
		Assert.True(sheet.Inspiration);
		Assert.Equal(2, sheet.VitalsStamp);
	}

	// ----- Consume -----

	///	<summary>Checks that a d20 test gets the advantage.</summary>
	[Theory]
	[InlineData("1d20+5", "2d20kh1 + 5")]
	[InlineData("1d20 - 1", "2d20kh1 - 1")]
	[InlineData("d20", "2d20kh1")]
	[InlineData("2d20kl1+3", "1d20 + 3")]
	[InlineData("1d20+2+1d4", "2d20kh1 + 1d4 + 2")]
	public void A_d20_test_gets_the_advantage(string expression, string expected) =>
		Assert.Equal(expected, InspirationRules.WithAdvantage(expression));

	///	<summary>Checks that damage two d20s or an advantage already are not d20 tests for the token.</summary>
	[Theory]
	[InlineData("2d6+3")]
	[InlineData("2d20kh1+5")]
	[InlineData("1d20+1d20")]
	[InlineData("10-1d20")]
	[InlineData("not dice")]
	[InlineData(null)]
	public void Damage_two_d20s_or_an_advantage_already_are_not_d20_tests_for_the_token(string? expression) =>
		Assert.Null(InspirationRules.WithAdvantage(expression));

	///	<summary>Checks that the next d20 test spends the lit token.</summary>
	[Fact]
	public void The_next_d20_test_spends_the_lit_token()
	{
		var sheet = Inspired(armed: true);

		Assert.Equal("2d20kh1 + 4", InspirationRules.SpendOnRoll(sheet, "1d20+4"));
		Assert.False(sheet.Inspiration);
		Assert.False(sheet.InspirationArmed);
		Assert.Equal(1, sheet.VitalsStamp);

		//	Spent: the next roll is a plain one
		Assert.Null(InspirationRules.SpendOnRoll(sheet, "1d20+4"));
	}

	///	<summary>Checks that a token not lit or a damage roll keeps the token.</summary>
	[Fact]
	public void A_token_not_lit_or_a_damage_roll_keeps_the_token()
	{
		var unlit = Inspired();
		Assert.Null(InspirationRules.SpendOnRoll(unlit, "1d20+4"));
		Assert.True(unlit.Inspiration);

		var lit = Inspired(armed: true);
		Assert.Null(InspirationRules.SpendOnRoll(lit, "2d6+3"));
		Assert.True(lit.Inspiration);
		Assert.True(lit.InspirationArmed);
		Assert.Equal(0, lit.VitalsStamp);
	}

	///	<summary>Checks that an attack with advantage already keeps the token and a disadvantage spends it.</summary>
	[Fact]
	public void An_attack_with_advantage_already_keeps_the_token_and_a_disadvantage_spends_it()
	{
		var sheet = Inspired(armed: true);
		Assert.False(InspirationRules.Spend(sheet, advantage: true));
		Assert.True(sheet.Inspiration);

		Assert.True(InspirationRules.Spend(sheet, advantage: false));
		Assert.False(sheet.Inspiration);
		Assert.False(sheet.InspirationArmed);
	}

	// ----- Give -----

	///	<summary>Checks that giving moves the token unlit to the companion.</summary>
	[Fact]
	public void Giving_moves_the_token_unlit_to_the_companion()
	{
		var (fromId, toId) = (Guid.NewGuid(), Guid.NewGuid());
		var from = Inspired(armed: true);
		var to = new CharacterSheetState();

		Assert.Equal(InspirationOutcome.Done, InspirationRules.Give(fromId, from, toId, to));
		Assert.False(from.Inspiration);
		Assert.False(from.InspirationArmed);
		Assert.True(to.Inspiration);
		Assert.False(to.InspirationArmed);
		Assert.Equal(1, from.VitalsStamp);
		Assert.Equal(1, to.VitalsStamp);
	}

	///	<summary>Checks that nobody gives what they do not have nor to who has one nor to themselves.</summary>
	[Fact]
	public void Nobody_gives_what_they_do_not_have_nor_to_who_has_one_nor_to_themselves()
	{
		var (fromId, toId) = (Guid.NewGuid(), Guid.NewGuid());

		Assert.Equal(InspirationOutcome.NoInspiration, InspirationRules.Give(fromId, new CharacterSheetState(), toId, new CharacterSheetState()));

		var from = Inspired();
		var to = Inspired();
		Assert.Equal(InspirationOutcome.AlreadyInspired, InspirationRules.Give(fromId, from, toId, to));
		Assert.True(from.Inspiration);

		Assert.Equal(InspirationOutcome.SameCharacter, InspirationRules.Give(fromId, from, fromId, from));
		Assert.True(from.Inspiration);
		Assert.Equal(0, from.VitalsStamp);
	}

	// ----- Master -----

	///	<summary>Checks that a master gives and takes the token.</summary>
	[Fact]
	public void A_master_gives_and_takes_the_token()
	{
		var sheet = new CharacterSheetState();

		Assert.True(InspirationRules.Grant(sheet, true));
		Assert.True(sheet.Inspiration);
		Assert.False(InspirationRules.Grant(sheet, true));

		InspirationRules.Arm(sheet, true);
		Assert.True(InspirationRules.Grant(sheet, false));
		Assert.False(sheet.Inspiration);
		Assert.False(sheet.InspirationArmed);
		Assert.False(InspirationRules.Grant(sheet, false));
		Assert.Equal(3, sheet.VitalsStamp);
	}

	// ----- The sheet open somewhere else -----

	///	<summary>Checks that the vitals of the server carry the token to a stale sheet.</summary>
	[Fact]
	public void The_vitals_of_the_server_carry_the_token_to_a_stale_sheet()
	{
		var server = Inspired();
		InspirationRules.Arm(server, true);
		var stale = new CharacterSheetState();

		SheetVitalsDto.From(server, 10, DateTimeOffset.UtcNow).ApplyTo(stale);

		Assert.True(stale.Inspiration);
		Assert.True(stale.InspirationArmed);
		Assert.Equal(server.VitalsStamp, stale.VitalsStamp);
	}
}
