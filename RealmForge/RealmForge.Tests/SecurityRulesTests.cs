using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Push;
using RealmForge.Api.Security;

namespace RealmForge.Tests;

///	<summary>Tests of who is an administrator, of the addresses the push sender calls and of what a linked device does.</summary>
public class SecurityRulesTests
{
	private const string Character = "/api/characters/0f8fad5b-d9cb-469f-a165-70867728950e";

	private static ClaimsPrincipal SignedIn(string email, bool confirmed) => new(new ClaimsIdentity(
		new[] { new Claim(ClaimTypes.Email, email) }.Concat(confirmed ? [new Claim(ContentAccess.ConfirmedEmailClaim, "true")] : Array.Empty<Claim>()), "test"));

	///	<summary>Checks that an address of the list counts only once confirmed.</summary>
	[Fact]
	public void An_administrator_has_a_confirmed_address_of_the_list()
	{
		var access = new ContentAccess(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Auth:AdminEmails:0"] = "admin@example.org" }).Build());
		Assert.True(access.IsAdmin(SignedIn("Admin@example.org", confirmed: true)));
		Assert.False(access.IsAdmin(SignedIn("admin@example.org", confirmed: false)));
		Assert.False(access.IsAdmin(SignedIn("other@example.org", confirmed: true)));
	}

	///	<summary>Checks that the push services of the browsers are called.</summary>
	[Theory]
	[InlineData("https://fcm.googleapis.com/fcm/send/abc")]
	[InlineData("https://updates.push.services.mozilla.com/wpush/v2/abc")]
	[InlineData("https://wns2-par02p.notify.windows.com/w/?token=abc")]
	[InlineData("https://web.push.apple.com/abc")]
	public void Push_services_are_called(string endpoint) => Assert.True(WebPushSender.IsPushService(endpoint));

	///	<summary>Checks that no other address is called.</summary>
	[Theory]
	[InlineData("http://fcm.googleapis.com/a")]
	[InlineData("https://192.168.1.1/a")]
	[InlineData("https://localhost/a")]
	[InlineData("https://fcm.googleapis.com.example.org/a")]
	[InlineData("https://evilfcm.googleapis.com.example.org/a")]
	[InlineData("https://xpush.apple.com/a")]
	[InlineData("https://fcm.googleapis.com:8443/a")]
	[InlineData("https://fcm.googleapis.com@example.org/a")]
	[InlineData(null)]
	public void Nothing_else_is_called(string? endpoint) => Assert.False(WebPushSender.IsPushService(endpoint));

	///	<summary>Checks what a linked device may do with a character of the table.</summary>
	[Theory]
	[InlineData("GET", "", true)]
	[InlineData("GET", "/vitals", true)]
	[InlineData("PUT", "/sheet", true)]
	[InlineData("POST", "/inventory/0f8fad5b-d9cb-469f-a165-70867728950e/identify", true)]
	[InlineData("DELETE", "", false)]
	[InlineData("PUT", "", false)]
	[InlineData("GET", "/shares", false)]
	[InlineData("POST", "/shares", false)]
	[InlineData("DELETE", "/shares/me", false)]
	public void A_linked_device_reads_and_plays_only(string method, string rest, bool allowed) =>
		Assert.Equal(allowed, TableScreen.AllowsCharacter(method, Character + rest));
}
