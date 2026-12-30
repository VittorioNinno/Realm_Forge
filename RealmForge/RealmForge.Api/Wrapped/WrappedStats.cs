using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using RealmForge.Api.Achievements;
using RealmForge.Domain.Common;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Infrastructure.Persistence.Content;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Wrapped;
using AchievementRules = RealmForge.Shared.Dice.Achievements;

namespace RealmForge.Api.Wrapped
{
	///	<summary>
	///	How what a person does counts for their year: a roll (its d20s, total, dice, hour, character, campaign, day), a
	///	character made, levels gained, a Homebrew entry written, a campaign joined, a session played. The first time a year
	///	is counted it starts from what the database still holds of it.
	///	</summary>
	public static class WrappedStats
	{
		///	<summary>Counts a roll in the year statistics of its roller.</summary>
		public static void ApplyRoll(UserYearStats stats, CampaignRoll roll, TimeZoneInfo zone)
		{
			//	The coin of a risk is no roll of the dice
			if (roll.Coin is not null)
			{
				return;
			}
			var dice = DiceStatsRules.Dice(roll.Dice);
			stats.Rolls++;
			foreach (var value in AchievementRules.NaturalD20s(dice.Select(d => (d.Sides, d.Value, d.Dropped))))
			{
				stats.D20Rolls++;
				if (value == 20)
				{
					stats.NaturalTwenties++;
				}
				else if (value == 1)
				{
					stats.NaturalOnes++;
				}
			}
			if (roll.Total > stats.BestTotal)
			{
				stats.BestTotal = roll.Total;
				stats.BestLabel = roll.Label.Length > 120 ? roll.Label[..120] : roll.Label;
			}
			foreach (var sides in dice.Where(d => !d.Dropped).Select(d => d.Sides).Distinct())
			{
				stats.Dice = WrappedRules.Bump(stats.Dice, $"d{sides}");
			}
			var local = TimeZoneInfo.ConvertTime(roll.CreatedAt, zone);
			stats.Hours = WrappedRules.Bump(stats.Hours, local.Hour.ToString("00"));
			stats.Days = WrappedRules.Bump(stats.Days, local.ToString("MM-dd"));
			stats.Campaigns = WrappedRules.Bump(stats.Campaigns, roll.CampaignId.ToString());
			if (roll.CharacterId is { } character)
			{
				stats.Characters = WrappedRules.Bump(stats.Characters, character.ToString());
			}
		}

		///	<summary>The time zone of an account, the default one when it set none.</summary>
		public static async Task<TimeZoneInfo> ZoneAsync(RealmForgeDbContext context, string userId, CancellationToken cancel = default)
		{
			var zone = context.UserDiceStats.Local.FirstOrDefault(s => s.UserId == userId)?.TimeZone
				?? await context.UserDiceStats.AsNoTracking().Where(s => s.UserId == userId).Select(s => s.TimeZone).FirstOrDefaultAsync(cancel);
			return DiceStatsRules.Zone(zone);
		}

		///	<summary>
		///	A year not counted yet, from what is still there: the rolls the dice logs keep, the characters made, the campaigns
		///	joined and the sessions played in it (Homebrew and levels count from now on).
		///	</summary>
		public static async Task<UserYearStats> StartAsync(RealmForgeDbContext context, string userId, int year, CancellationToken cancel = default)
		{
			var stats = new UserYearStats { UserId = userId, Year = year };
			var from = new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero);
			var to = from.AddYears(1);
			var zone = await ZoneAsync(context, userId, cancel);
			var rolls = await context.CampaignRolls.AsNoTracking()
				.Where(r => r.UserId == userId && r.CreatedAt >= from && r.CreatedAt < to && !r.Campaign.IsTutorial).OrderBy(r => r.CreatedAt).ToListAsync(cancel);
			foreach (var roll in rolls)
			{
				ApplyRoll(stats, roll, zone);
			}
			stats.CharactersCreated = await context.Characters.CountAsync(c => c.OwnerId == userId && !c.IsTutorialDemo && c.CreatedAt >= from && c.CreatedAt < to, cancel);
			stats.CampaignsJoined = await context.CampaignMembers.CountAsync(m => m.UserId == userId && m.JoinedAt >= from && m.JoinedAt < to && !m.Campaign.IsTutorial, cancel);
			stats.SessionsPlayed = await context.CampaignSessions.CountAsync(s => s.Status == CampaignSessionStatus.Played && s.ScheduledAt >= from && s.ScheduledAt < to
				&& !s.Campaign.IsTutorial && s.Campaign.Members.Any(m => m.UserId == userId), cancel);
			stats.SessionsAsMaster = await context.CampaignSessions.CountAsync(s => s.Status == CampaignSessionStatus.Played && s.ScheduledAt >= from && s.ScheduledAt < to
				&& !s.Campaign.IsTutorial && s.Campaign.Members.Any(m => m.UserId == userId && (m.Role == CampaignRole.Master || m.Role == CampaignRole.CoMaster)), cancel);
			return stats;
		}

		///	<summary>The year of a person, tracked (started from the database the first time).</summary>
		public static async Task<UserYearStats> OfAsync(RealmForgeDbContext context, string userId, int year, CancellationToken cancel = default)
		{
			var stats = context.UserYearStats.Local.FirstOrDefault(s => s.UserId == userId && s.Year == year)
				?? await context.UserYearStats.FirstOrDefaultAsync(s => s.UserId == userId && s.Year == year, cancel);
			if (stats is null)
			{
				stats = await StartAsync(context, userId, year, cancel);
				context.UserYearStats.Add(stats);
			}
			return stats;
		}
	}

	///	<summary>
	///	Counts for the Wrapped what each save holds, in the same save: rolls in any dice log, characters made and levels
	///	gained, Homebrew written (imports and clones too), campaigns joined, sessions marked as played
	///	(for every member of the campaign). Nothing of the tutorial campaign counts.
	///	</summary>
	public sealed class WrappedInterceptor : SaveChangesInterceptor
	{
		private static async Task CountAsync(DbContext? db, CancellationToken cancel)
		{
			if (db is not RealmForgeDbContext context)
			{
				return;
			}
			var tracker = context.ChangeTracker;
			//	The tutorial campaign is practice: making it (its Homebrew too) and what happens in it is not the year
			if (tracker.Entries<Campaign>().Any(e => e.State == EntityState.Added && e.Entity.IsTutorial))
			{
				return;
			}
			var year = DateTimeOffset.UtcNow.Year;
			var tutorials = new Dictionary<Guid, bool>();
			async Task<bool> TutorialAsync(Guid campaignId)
			{
				if (!tutorials.TryGetValue(campaignId, out var tutorial))
				{
					tutorial = context.Campaigns.Local.FirstOrDefault(c => c.Id == campaignId)?.IsTutorial
						?? await context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.IsTutorial).FirstOrDefaultAsync(cancel);
					tutorials[campaignId] = tutorial;
				}
				return tutorial;
			}
			var touched = new List<(string User, Func<UserYearStats, Task> Apply)>();

			foreach (var roll in tracker.Entries<CampaignRoll>().Where(e => e.State == EntityState.Added && !string.IsNullOrEmpty(e.Entity.UserId)).Select(e => e.Entity).ToList())
			{
				if (await TutorialAsync(roll.CampaignId))
				{
					continue;
				}
				var user = roll.UserId;
				touched.Add((user, async stats => WrappedStats.ApplyRoll(stats, roll, await WrappedStats.ZoneAsync(context, user, cancel))));
			}
			foreach (var entry in tracker.Entries<Character>().Where(e => !string.IsNullOrEmpty(e.Entity.OwnerId)).ToList())
			{
				if (entry.State == EntityState.Added)
				{
					touched.Add((entry.Entity.OwnerId, stats => { stats.CharactersCreated++; return Task.CompletedTask; }));
				}
				else if (entry.State == EntityState.Modified && entry.Property(c => c.Level).IsModified
					&& entry.Entity.Level - entry.Property(c => c.Level).OriginalValue is var gained and > 0)
				{
					touched.Add((entry.Entity.OwnerId, stats => { stats.LevelsGained += gained; return Task.CompletedTask; }));
				}
			}
			foreach (var entry in tracker.Entries<GameEntity>().Where(e => e.State == EntityState.Added && !e.Entity.IsOfficialSRD && !string.IsNullOrEmpty(e.Entity.AuthorId)).ToList())
			{
				if (ContentCopier.KindOf(entry.Entity.GetType()) is { } kind)
				{
					touched.Add((entry.Entity.AuthorId!, stats => { stats.HomebrewCreated++; stats.HomebrewKinds = WrappedRules.Bump(stats.HomebrewKinds, kind); return Task.CompletedTask; }));
				}
			}
			foreach (var member in tracker.Entries<CampaignMember>().Where(e => e.State == EntityState.Added).Select(e => e.Entity).ToList())
			{
				if (await TutorialAsync(member.CampaignId))
				{
					continue;
				}
				touched.Add((member.UserId, stats => { stats.CampaignsJoined++; return Task.CompletedTask; }));
			}
			foreach (var entry in tracker.Entries<CampaignSession>().Where(e => e.State == EntityState.Modified && e.Entity.Status == CampaignSessionStatus.Played
				&& e.Property(s => s.Status).OriginalValue != CampaignSessionStatus.Played).ToList())
			{
				var campaignId = entry.Entity.CampaignId;
				if (await TutorialAsync(campaignId))
				{
					continue;
				}
				var members = await context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == campaignId).Select(m => new { m.UserId, m.Role }).ToListAsync(cancel);
				foreach (var member in members)
				{
					var runs = member.Role is CampaignRole.Master or CampaignRole.CoMaster;
					touched.Add((member.UserId, stats => { stats.SessionsPlayed++; stats.SessionsAsMaster += runs ? 1 : 0; return Task.CompletedTask; }));
				}
			}
			if (touched.Count == 0)
			{
				return;
			}
			foreach (var group in touched.GroupBy(t => t.User))
			{
				var stats = await WrappedStats.OfAsync(context, group.Key, year, cancel);
				foreach (var (_, apply) in group)
				{
					await apply(stats);
				}
				stats.UpdatedAt = DateTimeOffset.UtcNow;
			}
			tracker.DetectChanges();
		}

		///	<summary>Counts what a synchronous save adds to the year statistics before it is written.</summary>
		public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
		{
			CountAsync(eventData.Context, default).GetAwaiter().GetResult();
			return result;
		}

		///	<summary>Counts what a save adds to the year statistics before it is written.</summary>
		public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
		{
			await CountAsync(eventData.Context, cancellationToken);
			return result;
		}
	}
}
