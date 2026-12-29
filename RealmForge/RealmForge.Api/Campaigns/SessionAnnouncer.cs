using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Push;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Push;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	Tells the members of a campaign about its sessions: a date set, moved or called off, and the reminders. On their
	///	devices (each with the time of its account) and, when the masters connected one, in the Discord channel.
	///	</summary>
	public class SessionAnnouncer
	{
		//	The zone of the accounts that never gave theirs
		private const string DefaultZone = "Europe/Rome";

		private readonly RealmForgeDbContext _context;
		private readonly PushNotifier _push;
		private readonly DiscordNotifier _discord;
		private readonly IConfiguration _configuration;

		///	<summary>An announcer on the database, the push notifications and Discord.</summary>
		public SessionAnnouncer(RealmForgeDbContext context, PushNotifier push, DiscordNotifier discord, IConfiguration configuration)
		{
			_context = context;
			_push = push;
			_discord = discord;
			_configuration = configuration;
		}

		///	<summary>Tells about a change of date; whoever made it is not told on their own devices.</summary>
		public async Task NewsAsync(Campaign campaign, CampaignSession session, DateTimeOffset at, SessionNews news, string byUserId)
		{
			if (news == SessionNews.None || campaign.IsTutorial)
			{
				return;
			}
			await PushAsync(campaign, session, byUserId, (when, lang) => (news, lang) switch
			{
				(SessionNews.Planned, LanguageCode.It) => $"Nuova sessione: {when}.",
				(SessionNews.Planned, _) => $"New session: {when}.",
				(SessionNews.Moved, LanguageCode.It) => $"Sessione spostata: {when}.",
				(SessionNews.Moved, _) => $"Session moved: {when}.",
				(_, LanguageCode.It) => $"Sessione annullata: era {when}.",
				_ => $"Session cancelled: it was {when}."
			}, at);
			var italian = campaign.DiscordLanguage == LanguageCode.It;
			//	Not waited for: saving a session never hangs on Discord (the notifier keeps its own errors)
			_ = ToDiscordAsync(campaign, session, at, news switch
			{
				SessionNews.Planned => italian ? "Nuova sessione" : "New session",
				SessionNews.Moved => italian ? "Sessione spostata" : "Session moved",
				_ => italian ? "Sessione annullata" : "Session cancelled"
			}, news != SessionNews.Cancelled);
		}

		///	<summary>Reminds everyone of a session: the day before (on Discord too) or in the last hour.</summary>
		public async Task RemindAsync(Campaign campaign, CampaignSession session, SessionReminders reminder)
		{
			if (session.ScheduledAt is not { } at || campaign.IsTutorial)
			{
				return;
			}
			await PushAsync(campaign, session, null, (when, lang) => lang == LanguageCode.It ? $"Si gioca {when}." : $"You play {when}.", at);
			if (reminder == SessionReminders.Day)
			{
				await ToDiscordAsync(campaign, session, at, campaign.DiscordLanguage == LanguageCode.It ? "Promemoria" : "Reminder", true);
			}
		}

		///	<summary>The message that shows a channel is connected.</summary>
		public Task<bool> TestAsync(Campaign campaign, string webhook, LanguageCode lang) => _discord.SendAsync(webhook, lang == LanguageCode.It
			? $"**{DiscordWebhook.Escape(campaign.Name)}** è collegata: qui arriveranno le date delle sessioni e i promemoria."
			: $"**{DiscordWebhook.Escape(campaign.Name)}** is connected: the dates of the sessions and the reminders will come here.");

		//	On the devices of the members, each account with the hour of its own zone
		private async Task PushAsync(Campaign campaign, CampaignSession session, string? exceptUserId, Func<string, LanguageCode, string> text, DateTimeOffset at)
		{
			var members = await _context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == campaign.Id && m.UserId != exceptUserId).Select(m => m.UserId).ToListAsync();
			var zones = await _context.UserDiceStats.AsNoTracking().Where(s => members.Contains(s.UserId)).Select(s => new { s.UserId, s.TimeZone }).ToListAsync();
			var now = DateTimeOffset.UtcNow;
			foreach (var group in members.GroupBy(m => Zone(zones.FirstOrDefault(z => z.UserId == m)?.TimeZone)))
			{
				_push.Notify(group, PushEvents.Sessions, (campaign.Name, campaign.Name),
					(text(SessionNotices.When(at, now, group.Key, LanguageCode.It), LanguageCode.It), text(SessionNotices.When(at, now, group.Key, LanguageCode.En), LanguageCode.En)),
					$"campaigns/{campaign.Id}?tab=sessions", $"session-{session.Id}");
			}
		}

		//	In the channel: Discord writes the date in the zone of whoever reads it
		private Task ToDiscordAsync(Campaign campaign, CampaignSession session, DateTimeOffset at, string what, bool on)
		{
			if (campaign.DiscordWebhook is null)
			{
				return Task.CompletedTask;
			}
			var name = DiscordWebhook.Escape(session.Title.Length > 0 ? session.Title
				: campaign.DiscordLanguage == LanguageCode.It ? $"Sessione {session.Number}" : $"Session {session.Number}");
			var date = $"<t:{at.ToUnixTimeSeconds()}:F>";
			var lines = new List<string> { $"**{DiscordWebhook.Escape(campaign.Name)}** · {what}: {name}", on ? $"{date} (<t:{at.ToUnixTimeSeconds()}:R>)" : $"~~{date}~~" };
			if (on && _configuration["Email:ClientBaseUrl"] is { Length: > 0 } site)
			{
				lines.Add($"<{site.TrimEnd('/')}/campaigns/{campaign.Id}?tab=sessions>");
			}
			return _discord.SendAsync(campaign.DiscordWebhook, string.Join('\n', lines));
		}

		///	<summary>The zone of an account, or the usual one when it never gave its own.</summary>
		internal static TimeZoneInfo Zone(string? id) =>
			!string.IsNullOrWhiteSpace(id) && TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone) ? zone
			: TimeZoneInfo.TryFindSystemTimeZoneById(DefaultZone, out var fallback) ? fallback
			: TimeZoneInfo.Utc;
	}
}
