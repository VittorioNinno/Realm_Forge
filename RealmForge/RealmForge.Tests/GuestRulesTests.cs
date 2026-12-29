using RealmForge.Shared.Security;
using RealmForge.Shared.Text;

namespace RealmForge.Tests;

public class GuestRulesTests
{
	private const string Campaign = "/api/campaigns/0f8fad5b-d9cb-469f-a165-70867728950e";

	[Theory]
	[InlineData("/api/tutorial")]
	[InlineData("/api/tutorial/demo")]
	[InlineData("/api/guest")]
	[InlineData("/api/guest/account")]
	[InlineData("/api/auth/login")]
	[InlineData("/api/auth/refresh")]
	[InlineData("/api/characters")]
	[InlineData("/api/characters/0f8fad5b-d9cb-469f-a165-70867728950e/sheet")]
	[InlineData("/api/account/timezone")]
	[InlineData(Campaign)]
	[InlineData(Campaign + "/maps/0f8fad5b-d9cb-469f-a165-70867728950e/attack")]
	[InlineData(Campaign + "/rolls")]
	[InlineData(Campaign + "/sessions")]
	[InlineData(Campaign + "/sounds")]
	public void A_guest_plays_their_campaign(string path) => Assert.True(GuestRules.Allows("POST", path));

	[Theory]
	[InlineData("/api/campaigns")]
	[InlineData("/api/campaigns/join")]
	[InlineData("/api/campaigns/invitations/0f8fad5b-d9cb-469f-a165-70867728950e/accept")]
	[InlineData("/api/images")]
	[InlineData("/api/monsters")]
	[InlineData("/api/species")]
	[InlineData("/api/lore")]
	[InlineData("/api/push")]
	[InlineData("/api/account")]
	[InlineData("/api/account/nickname")]
	[InlineData("/api/auth/manage/info")]
	[InlineData("/api/showcase/0f8fad5b-d9cb-469f-a165-70867728950e/vote")]
	[InlineData("/api/shares/content/0f8fad5b-d9cb-469f-a165-70867728950e")]
	[InlineData("/api/characters/0f8fad5b-d9cb-469f-a165-70867728950e/shares")]
	[InlineData("/api/random-tables")]
	[InlineData(Campaign + "/invites")]
	[InlineData(Campaign + "/INVITES")]
	[InlineData(Campaign + "/invite-code")]
	[InlineData(Campaign + "/members/someone")]
	[InlineData(Campaign + "/vault")]
	[InlineData(Campaign + "/vault/files")]
	[InlineData(Campaign + "/session-snapshots")]
	[InlineData(Campaign + "/sessions/discord")]
	[InlineData(Campaign + "/maps/readings/0f8fad5b-d9cb-469f-a165-70867728950e/audio/0")]
	[InlineData("/api/something-new")]
	[InlineData("/api/tutorial\n")]
	[InlineData(null)]
	public void What_reaches_others_or_stores_files_waits_for_an_account(string? path) => Assert.False(GuestRules.Allows("POST", path));

	[Fact]
	public void Reading_is_free() => Assert.True(GuestRules.Allows("GET", "/api/monsters"));

	[Fact]
	public void The_address_of_a_guest_is_recognised_and_never_shown()
	{
		var address = "ospite-1234" + GuestRules.EmailDomain;
		Assert.True(GuestRules.IsGuest(address));
		Assert.False(GuestRules.IsGuest("someone@example.org"));
		Assert.False(GuestRules.IsGuest(null));
		Assert.Equal("Ospite", Nicknames.Display(null, address));
		Assert.Equal("so•••", Nicknames.Display(null, "someone@example.org"));
	}
}
