using System.Text;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Text;

namespace RealmForge.Tests;

///	<summary>What the members of a campaign are told about its sessions: the news, the reminders, the calendar file, Discord.</summary>
public class SessionNoticesTests
{
	private static readonly DateTimeOffset Now = new(2027, 1, 8, 12, 0, 0, TimeSpan.Zero);

	///	<summary>A date set, moved, called off; nothing for other changes or for a date gone by.</summary>
	[Fact]
	public void OnlyAChangeOfDateIsNews()
	{
		var (at, later) = (Now.AddDays(3), Now.AddDays(4));
		const CampaignSessionStatus on = CampaignSessionStatus.Planned;
		Assert.Equal(SessionNews.Planned, SessionNotices.News(null, on, at, on, Now));
		Assert.Equal(SessionNews.Moved, SessionNotices.News(at, on, later, on, Now));
		Assert.Equal(SessionNews.None, SessionNotices.News(at, on, at, on, Now));
		Assert.Equal(SessionNews.Cancelled, SessionNotices.News(at, on, at, CampaignSessionStatus.Cancelled, Now));
		Assert.Equal(SessionNews.Cancelled, SessionNotices.News(at, on, null, on, Now));
		Assert.Equal(SessionNews.Planned, SessionNotices.News(at, CampaignSessionStatus.Cancelled, at, on, Now));
		Assert.Equal(SessionNews.None, SessionNotices.News(at, on, at, CampaignSessionStatus.Played, Now));
		Assert.Equal(SessionNews.None, SessionNotices.News(null, on, Now.AddDays(-1), on, Now));
	}

	///	<summary>Each reminder goes once, and not right after the news that already told the date.</summary>
	[Fact]
	public void EachReminderGoesOnce()
	{
		Assert.Equal(SessionReminders.None, SessionNotices.Due(Now.AddHours(30), SessionReminders.None, Now));
		Assert.Equal(SessionReminders.Day, SessionNotices.Due(Now.AddHours(23), SessionReminders.None, Now));
		Assert.Equal(SessionReminders.None, SessionNotices.Due(Now.AddHours(23), SessionReminders.Day, Now));
		Assert.Equal(SessionReminders.Hour, SessionNotices.Due(Now.AddMinutes(50), SessionReminders.None, Now));
		Assert.Equal(SessionReminders.None, SessionNotices.Due(Now.AddMinutes(-1), SessionReminders.None, Now));
		Assert.Equal(SessionReminders.None, SessionNotices.Due(Now.AddHours(5), SessionNotices.Covered(Now.AddHours(5), Now), Now));
		Assert.Equal(SessionReminders.Hour, SessionNotices.Due(Now.AddMinutes(60), SessionNotices.Covered(Now.AddHours(5), Now), Now));
	}

	///	<summary>The date is said in the reader's zone, with today and tomorrow by name.</summary>
	[Fact]
	public void TheDateIsSaidInTheZoneOfTheReader()
	{
		var rome = TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome");
		Assert.Equal("oggi alle 21:00", SessionNotices.When(Now.AddHours(8), Now, rome, LanguageCode.It));
		Assert.Equal("tomorrow at 21:00", SessionNotices.When(Now.AddHours(32), Now, rome, LanguageCode.En));
		Assert.Equal("venerdì 15 gennaio alle 21:00", SessionNotices.When(Now.AddDays(7).AddHours(8), Now, rome, LanguageCode.It));
	}

	///	<summary>Only the webhooks of Discord are accepted.</summary>
	[Fact]
	public void OnlyDiscordIsCalled()
	{
		var key = new string('a', 68);
		Assert.True(DiscordWebhook.IsValid($"https://discord.com/api/webhooks/123456789012345678/{key}"));
		Assert.True(DiscordWebhook.IsValid($"https://canary.discord.com/api/webhooks/123456789012345678/{key}"));
		foreach (var bad in new[]
		{
			null, "", $"http://discord.com/api/webhooks/123456789012345678/{key}", $"https://discord.com.evil.org/api/webhooks/123456789012345678/{key}",
			$"https://evil.org/?https://discord.com/api/webhooks/123456789012345678/{key}", $"https://discord.com/api/webhooks/123456789012345678/{key}/../../x",
			$"https://a@discord.com/api/webhooks/123456789012345678/{key}", $"https://discord.com/api/webhooks/123456789012345678/{key}\n"
		})
		{
			Assert.False(DiscordWebhook.IsValid(bad), bad);
		}
		Assert.Equal(@"\*\*La Torre\*\* \<\@1\> x", DiscordWebhook.Escape("**La Torre** <@1>\nx"));
	}

	///	<summary>The calendar file: times in UTC, special characters escaped, lines of 75 bytes at most, the same event every time.</summary>
	[Fact]
	public void TheCalendarFileIsWellFormed()
	{
		var id = Guid.NewGuid();
		var ics = SessionCalendar.Ics(id, "La città perduta, atto II; finale", new string('è', 100) + "\nfine", "https://example.org/x", new DateTimeOffset(2027, 1, 15, 21, 0, 0, TimeSpan.FromHours(1)), Now);
		Assert.Contains("DTSTART:20270115T200000Z\r\n", ics);
		Assert.Contains("DTEND:20270116T000000Z\r\n", ics);
		Assert.Contains($"UID:session-{id:N}@realmforge\r\n", ics);
		Assert.Contains(@"SUMMARY:La città perduta\, atto II\; finale", ics);
		Assert.All(ics.Split("\r\n"), l => Assert.True(Encoding.UTF8.GetByteCount(l) <= 75, l));
		Assert.Contains(new string('è', 100) + @"\nfine", ics.Replace("\r\n ", string.Empty));
		Assert.EndsWith("END:VCALENDAR\r\n", ics);
	}

	///	<summary>After signing in only the campaign pages are gone back to.</summary>
	[Fact]
	public void TheWayBackStaysOnTheSite()
	{
		Assert.NotNull(SignInReturn.Safe("campaigns/join/AbC123?table=1"));
		Assert.NotNull(SignInReturn.Safe($"campaigns/{Guid.NewGuid()}/vtt?mode=controller"));
		foreach (var bad in new[] { null, "", "https://evil.org", "//evil.org", "/campaigns/x", "campaigns/../admin", "javascript:alert(1)", "campaigns/x?a=//evil.org", "account" })
		{
			Assert.Null(SignInReturn.Safe(bad));
		}
	}
}
