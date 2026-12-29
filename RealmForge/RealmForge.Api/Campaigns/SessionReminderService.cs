using Microsoft.EntityFrameworkCore;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	Every five minutes, reminds the members of the campaigns of the sessions that start within a day and within the
	///	hour, and whoever has not said when they are free of the deadline (AvailabilityDesk). A reminder is marked as sent before it goes: after a restart it is never sent twice.
	///	</summary>
	public sealed class SessionReminderService : BackgroundService
	{
		private readonly IServiceScopeFactory _scopes;
		private readonly ILogger<SessionReminderService> _logger;

		///	<summary>A service that opens its own scope for each check.</summary>
		public SessionReminderService(IServiceScopeFactory scopes, ILogger<SessionReminderService> logger)
		{
			_scopes = scopes;
			_logger = logger;
		}

		///	<summary>Checks the sessions at intervals, until the API stops.</summary>
		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			try
			{
				//	After the migrations applied at startup
				await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
				using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
				do
				{
					try
					{
						using var scope = _scopes.CreateScope();
						await RunAsync(scope.ServiceProvider.GetRequiredService<RealmForgeDbContext>(), scope.ServiceProvider.GetRequiredService<SessionAnnouncer>(), DateTimeOffset.UtcNow, stoppingToken);
						await scope.ServiceProvider.GetRequiredService<AvailabilityDesk>().RunAsync(DateTimeOffset.UtcNow, stoppingToken);
					}
					catch (Exception ex) when (ex is not OperationCanceledException)
					{
						_logger.LogWarning(ex, "The reminders of the sessions could not be sent");
					}
				}
				while (await timer.WaitForNextTickAsync(stoppingToken));
			}
			catch (OperationCanceledException)
			{
				//	Shutting down
			}
		}

		///	<summary>Sends the reminders due now; how many sessions were told about.</summary>
		public static async Task<int> RunAsync(RealmForgeDbContext context, SessionAnnouncer announcer, DateTimeOffset now, CancellationToken stop = default)
		{
			var until = now + SessionNotices.DayBefore;
			var sessions = await context.CampaignSessions.Include(s => s.Campaign)
				.Where(s => s.Status == CampaignSessionStatus.Planned && s.ScheduledAt > now && s.ScheduledAt <= until && !s.Campaign.IsTutorial)
				.ToListAsync(stop);
			var due = sessions.Select(s => (Session: s, Reminder: SessionNotices.Due(s.ScheduledAt!.Value, s.Reminded, now)))
				.Where(x => x.Reminder != SessionReminders.None).ToList();
			foreach (var (session, _) in due)
			{
				session.Reminded |= SessionNotices.Covered(session.ScheduledAt, now);
			}
			await context.SaveChangesAsync(stop);
			foreach (var (session, reminder) in due)
			{
				await announcer.RemindAsync(session.Campaign, session, reminder);
			}
			return due.Count;
		}
	}
}
