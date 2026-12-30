using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using RealmForge.Api.Controllers;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using AchievementRules = RealmForge.Shared.Dice.Achievements;

namespace RealmForge.Api.Achievements
{
	///	<summary>How what happens at a table counts for the campaign trophies of a person (the tutorial campaign never counts).</summary>
	public static class CampaignTrophyRules
	{
		///	<summary>A roll the person made in the campaign: one more roll, its natural 20s, a finishing blow.</summary>
		public static void ApplyRoll(CampaignTrophyStat stat, IEnumerable<RollDieDto> dice, bool finishingBlow)
		{
			stat.Rolls++;
			stat.NaturalTwenties += AchievementRules.NaturalD20s(dice.Select(d => (d.Sides, d.Value, d.Dropped))).Count(v => v == 20);
			if (finishingBlow)
			{
				stat.FinishingBlows++;
			}
			if (stat.PartyWipes > 0)
			{
				stat.RollsSinceWipe++;
			}
			stat.UpdatedAt = DateTimeOffset.UtcNow;
		}

		///	<summary>A fight that ended, for a person who had a character in it.</summary>
		public static void ApplyFight(CampaignTrophyStat stat, CampaignTrophies.FightOutcome outcome)
		{
			if (outcome.PartyWiped)
			{
				stat.PartyWipes++;
				stat.RollsSinceWipe = 0;
			}
			stat.BossesDefeated += outcome.BossesDefeated;
			stat.UpdatedAt = DateTimeOffset.UtcNow;
		}

		///	<summary>The sessions played from the day before the person joined (a day of grace for those who joined on the day).</summary>
		public static int PlayedSince(IEnumerable<DateTimeOffset> played, DateTimeOffset joinedAt) => played.Count(when => when >= joinedAt.AddDays(-1));

		///	<summary>
		///	The counters of a person in a campaign, from what was counted while they played and what is read from
		///	the campaign.
		///	</summary>
		public static CampaignCounters CountersOf(CampaignTrophyStat? stat, int sessionsPlayed, int boardContributions) => new(
			stat?.Rolls ?? 0, stat?.NaturalTwenties ?? 0, stat?.FinishingBlows ?? 0, stat?.BossesDefeated ?? 0,
			stat?.PartyWipes ?? 0, stat?.RollsSinceWipe ?? 0, sessionsPlayed, boardContributions);
	}

	///	<summary>
	///	Counts, in the same save, every roll of a person in a campaign and every fight that ends (who had a character in it),
	///	for the campaign trophies. The tutorial campaign is practice: nothing in it counts.
	///	</summary>
	public sealed class CampaignTrophyInterceptor : SaveChangesInterceptor
	{
		private static async Task<CampaignTrophyStat> StatAsync(RealmForgeDbContext context, string userId, Guid campaignId, CancellationToken cancel)
		{
			var stat = context.CampaignTrophyStats.Local.FirstOrDefault(s => s.UserId == userId && s.CampaignId == campaignId)
				?? await context.CampaignTrophyStats.FirstOrDefaultAsync(s => s.UserId == userId && s.CampaignId == campaignId, cancel);
			if (stat is null)
			{
				stat = new CampaignTrophyStat { UserId = userId, CampaignId = campaignId };
				context.CampaignTrophyStats.Add(stat);
			}
			return stat;
		}

		private static async Task CountAsync(DbContext? db, CancellationToken cancel)
		{
			if (db is not RealmForgeDbContext context)
			{
				return;
			}
			var rolls = context.ChangeTracker.Entries<CampaignRoll>()
				.Where(e => e.State == EntityState.Added && !string.IsNullOrEmpty(e.Entity.UserId) && e.Entity.Coin is null).Select(e => e.Entity).ToList();
			var ended = context.ChangeTracker.Entries<CampaignEncounter>()
				.Where(e => e.State == EntityState.Modified && e.Entity.Status == EncounterStatus.Finished && e.Property(x => x.Status).OriginalValue != EncounterStatus.Finished)
				.Select(e => e.Entity).ToList();
			if (rolls.Count == 0 && ended.Count == 0)
			{
				return;
			}
			var tutorials = new HashSet<Guid>();
			foreach (var campaignId in rolls.Select(r => r.CampaignId).Concat(ended.Select(e => e.CampaignId)).Distinct())
			{
				var tutorial = context.Campaigns.Local.FirstOrDefault(c => c.Id == campaignId)?.IsTutorial
					?? await context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.IsTutorial).FirstOrDefaultAsync(cancel);
				if (!CampaignTrophies.Counts(tutorial))
				{
					tutorials.Add(campaignId);
				}
			}

			foreach (var mine in rolls.Where(r => !tutorials.Contains(r.CampaignId)).GroupBy(r => (r.UserId, r.CampaignId)))
			{
				var stat = await StatAsync(context, mine.Key.UserId, mine.Key.CampaignId, cancel);
				foreach (var roll in mine.OrderBy(r => r.CreatedAt))
				{
					CampaignTrophyRules.ApplyRoll(stat, DiceStatsRules.Dice(roll.Dice), roll.FinishingBlow);
				}
			}

			foreach (var encounter in ended.Where(e => !tutorials.Contains(e.CampaignId)))
			{
				var combatants = EncountersController.Read(encounter.Combatants);
				var outcome = CampaignTrophies.Read(combatants.Select(c => (c.Kind, c.Hp, c.MaxHp, c.ChallengeRating)));
				if (!outcome.PartyWiped && outcome.BossesDefeated == 0)
				{
					continue;
				}
				//	The people with a character in the fight, who are members of the campaign
				var characterIds = combatants.Where(c => c.Kind == CombatantKind.Character && c.CharacterId is not null).Select(c => c.CharacterId!.Value).Distinct().ToList();
				var owners = await context.Characters.AsNoTracking().Where(c => characterIds.Contains(c.Id)).Select(c => c.OwnerId).Distinct().ToListAsync(cancel);
				var members = await context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == encounter.CampaignId && owners.Contains(m.UserId)).Select(m => m.UserId).ToListAsync(cancel);
				foreach (var userId in members)
				{
					CampaignTrophyRules.ApplyFight(await StatAsync(context, userId, encounter.CampaignId, cancel), outcome);
				}
			}
			context.ChangeTracker.DetectChanges();
		}

		///	<summary>Counts the rolls and the ended fights of a synchronous save before it is written.</summary>
		public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
		{
			CountAsync(eventData.Context, default).GetAwaiter().GetResult();
			return result;
		}

		///	<summary>Counts the rolls and the ended fights of a save before it is written.</summary>
		public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
		{
			await CountAsync(eventData.Context, cancellationToken);
			return result;
		}
	}

	///	<summary>
	///	The campaign trophies of a person: how far each one has come in each campaign they are in (the tutorial excluded),
	///	the ones reached now, and the ones earned and not told yet.
	///	</summary>
	public sealed class CampaignTrophyService
	{
		//	The notices look again at most this often for a person; the trophies page always looks
		private static readonly TimeSpan Every = TimeSpan.FromMinutes(2);
		private static readonly ConcurrentDictionary<string, DateTimeOffset> LastLook = new();

		private readonly RealmForgeDbContext _context;

		public CampaignTrophyService(RealmForgeDbContext context)
		{
			_context = context;
		}

		///	<summary>A campaign the person sits at: its id, its name and when they joined it.</summary>
		private sealed record Seat(Guid CampaignId, string Name, DateTimeOffset JoinedAt);

		private async Task<(List<Seat> Seats, Dictionary<Guid, CampaignCounters> Counters)> CountersAsync(string userId)
		{
			var seats = await _context.CampaignMembers.AsNoTracking().Where(m => m.UserId == userId && !m.Campaign.IsTutorial)
				.Select(m => new Seat(m.CampaignId, m.Campaign.Name, m.JoinedAt)).ToListAsync();
			var ids = seats.Select(s => s.CampaignId).ToList();
			var stats = await _context.CampaignTrophyStats.AsNoTracking().Where(s => s.UserId == userId && ids.Contains(s.CampaignId)).ToListAsync();
			var sessions = await _context.CampaignSessions.AsNoTracking().Where(s => ids.Contains(s.CampaignId) && s.Status == CampaignSessionStatus.Played)
				.Select(s => new { s.CampaignId, When = s.ScheduledAt ?? s.UpdatedAt }).ToListAsync();
			var cards = await _context.CampaignBoardCards.AsNoTracking().Where(c => c.CreatedById == userId && ids.Contains(c.CampaignId)).Select(c => c.CampaignId).ToListAsync();
			var strings = await _context.CampaignBoardStrings.AsNoTracking().Where(c => c.CreatedById == userId && ids.Contains(c.CampaignId)).Select(c => c.CampaignId).ToListAsync();
			var counters = seats.ToDictionary(s => s.CampaignId, s => CampaignTrophyRules.CountersOf(
				stats.FirstOrDefault(x => x.CampaignId == s.CampaignId),
				CampaignTrophyRules.PlayedSince(sessions.Where(x => x.CampaignId == s.CampaignId).Select(x => x.When), s.JoinedAt),
				cards.Count(c => c == s.CampaignId) + strings.Count(c => c == s.CampaignId)));
			return (seats, counters);
		}

		///	<summary>Earns what the person has reached in each of their campaigns. With <paramref name="full"/> false it looks only every few minutes.</summary>
		public async Task<List<UserCampaignTrophy>> EvaluateAsync(string userId, bool full = true)
		{
			var now = DateTimeOffset.UtcNow;
			var rows = await _context.UserCampaignTrophies.Where(t => t.UserId == userId).ToListAsync();
			if (!full && LastLook.TryGetValue(userId, out var last) && now - last < Every)
			{
				return rows;
			}
			LastLook[userId] = now;
			var (seats, counters) = await CountersAsync(userId);
			foreach (var seat in seats)
			{
				foreach (var trophy in CampaignTrophies.ReachedBy(counters[seat.CampaignId]))
				{
					if (!rows.Any(r => r.CampaignId == seat.CampaignId && r.Key == trophy.Key))
					{
						var row = new UserCampaignTrophy { UserId = userId, CampaignId = seat.CampaignId, Key = trophy.Key, EarnedAt = now };
						_context.UserCampaignTrophies.Add(row);
						rows.Add(row);
					}
				}
			}
			if (_context.ChangeTracker.HasChanges())
			{
				try
				{
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateException)
				{
					//	Another request of the same person got there first: what it saved is what counts
					_context.ChangeTracker.Clear();
					return await _context.UserCampaignTrophies.Where(t => t.UserId == userId).ToListAsync();
				}
			}
			return rows;
		}

		///	<summary>Every campaign trophy in every campaign the person is in, earned or not.</summary>
		public async Task<List<CampaignTrophyDto>> ListAsync(string userId)
		{
			var rows = await EvaluateAsync(userId);
			var (seats, counters) = await CountersAsync(userId);
			var result = new List<CampaignTrophyDto>();
			foreach (var seat in seats.OrderBy(s => s.Name))
			{
				foreach (var trophy in CampaignTrophies.All)
				{
					var row = rows.FirstOrDefault(r => r.CampaignId == seat.CampaignId && r.Key == trophy.Key);
					var progress = row is not null ? trophy.Target : Math.Min(trophy.Target, CampaignTrophies.ValueOf(trophy.Measure, counters[seat.CampaignId]));
					result.Add(new CampaignTrophyDto(seat.CampaignId, seat.Name, trophy.Key, trophy.Frame, row is not null, row?.EarnedAt, progress, trophy.Target));
				}
			}
			return result;
		}

		///	<summary>The trophies earned and not told yet.</summary>
		public async Task<List<CampaignTrophyDto>> NewsAsync(string userId)
		{
			var rows = (await EvaluateAsync(userId, full: false)).Where(r => !r.Seen).ToList();
			if (rows.Count == 0)
			{
				return new();
			}
			var names = await _context.Campaigns.AsNoTracking().Where(c => rows.Select(r => r.CampaignId).Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.Name);
			return rows.Select(r => (Row: r, Trophy: CampaignTrophies.Find(r.Key))).Where(x => x.Trophy is not null)
				.Select(x => new CampaignTrophyDto(x.Row.CampaignId, names.GetValueOrDefault(x.Row.CampaignId, string.Empty), x.Row.Key, x.Trophy!.Frame, true, x.Row.EarnedAt, x.Trophy.Target, x.Trophy.Target))
				.ToList();
		}

		///	<summary>Marks the campaign trophies of an account as seen, so they are not announced again.</summary>
		public async Task SeenAsync(string userId, IReadOnlyCollection<CampaignTrophySeenKey> told)
		{
			var rows = await _context.UserCampaignTrophies.Where(t => t.UserId == userId && !t.Seen).ToListAsync();
			foreach (var row in rows.Where(r => told.Any(t => t.CampaignId == r.CampaignId && t.Key == r.Key)))
			{
				row.Seen = true;
			}
			await _context.SaveChangesAsync();
		}
	}

	///	<summary>
	///	The frames of a person's tokens: which ones they have unlocked (from the account trophies they hold and the campaign
	///	trophies they earned), the one they picked, and the rule that a locked frame can never be picked.
	///	</summary>
	public sealed class TokenFrameService
	{
		private readonly RealmForgeDbContext _context;
		private readonly AchievementService _achievements;
		private readonly CampaignTrophyService _campaign;

		public TokenFrameService(RealmForgeDbContext context, AchievementService achievements, CampaignTrophyService campaign)
		{
			_context = context;
			_achievements = achievements;
			_campaign = campaign;
		}

		///	<summary>The token frames an account has unlocked with its trophies.</summary>
		public async Task<HashSet<string>> UnlockedAsync(string userId)
		{
			var rows = await _achievements.EvaluateAsync(userId);
			var campaign = (await _campaign.EvaluateAsync(userId)).Select(t => t.Key);
			var unlocked = TokenFrames.Unlocked(rows.Where(a => a.RevokedAt is null).Select(a => a.Key), campaign);
			//	What an administrator decided comes first: a frame given without its trophy, or taken back in spite of it
			foreach (var row in rows)
			{
				if (TokenFrames.OfGrantKey(row.Key) is not { } frame)
				{
					continue;
				}
				if (row.RevokedAt is null)
				{
					unlocked.Add(frame);
				}
				else
				{
					unlocked.Remove(frame);
				}
			}
			return unlocked;
		}

		///	<summary>The frames of an account as an administrator sees them: unlocked, given or taken back by hand, and their trophy.</summary>
		public async Task<List<AdminFrameDto>> ListForAdminAsync(string userId)
		{
			var unlocked = await UnlockedAsync(userId);
			var decided = await _context.UserAchievements.AsNoTracking().Where(a => a.UserId == userId).ToListAsync();
			return TokenFrames.All.Select(s =>
			{
				var row = decided.FirstOrDefault(a => a.Key == TokenFrames.GrantKey(s.Frame));
				return new AdminFrameDto(s.Frame, unlocked.Contains(s.Frame), row is { RevokedAt: null }, row?.RevokedAt is not null, s.AccountKey, s.CampaignKey);
			}).ToList();
		}

		///	<summary>
		///	An administrator gives a frame, with or without its trophy, or takes it back: then its trophy does not unlock it
		///	again until it is given back, and it leaves the tokens that wear it.
		///	</summary>
		public async Task DecideAsync(string userId, string frame, bool grant, string byId)
		{
			var now = DateTimeOffset.UtcNow;
			var key = TokenFrames.GrantKey(frame);
			var row = await _context.UserAchievements.FirstOrDefaultAsync(a => a.UserId == userId && a.Key == key);
			if (row is null)
			{
				row = new UserAchievement { UserId = userId, Key = key };
				_context.UserAchievements.Add(row);
			}
			row.EarnedAt = now;
			row.GrantedById = byId;
			row.RevokedAt = grant ? null : now;
			row.RevokedById = grant ? null : byId;
			row.Seen = !grant;
			if (!grant && await _context.UserTokenFrames.FirstOrDefaultAsync(f => f.UserId == userId && f.Frame == frame) is { } worn)
			{
				_context.UserTokenFrames.Remove(worn);
				await TouchTablesAsync(userId);
			}
			await _context.SaveChangesAsync();
		}

		//	The tables the person's characters are at see the frames change at once (their maps count as changed)
		private async Task TouchTablesAsync(string userId)
		{
			var mine = await _context.Characters.AsNoTracking().Where(c => c.OwnerId == userId).Select(c => c.Id).ToListAsync();
			var now = DateTimeOffset.UtcNow;
			foreach (var token in await _context.CampaignTokens.Include(t => t.Map).Where(t => t.CharacterId != null && mine.Contains(t.CharacterId.Value)).ToListAsync())
			{
				token.UpdatedAt = token.Map.UpdatedAt = now;
			}
		}

		///	<summary>The token frames of an account: every frame, whether it is unlocked, and the one chosen.</summary>
		public async Task<TokenFramesDto> GetAsync(string userId)
		{
			var unlocked = await UnlockedAsync(userId);
			var picked = await _context.UserTokenFrames.AsNoTracking().Where(f => f.UserId == userId).Select(f => f.Frame).FirstOrDefaultAsync();
			//	A frame no longer unlocked (its trophy was taken back) is not the one picked any more
			return new TokenFramesDto(picked is not null && unlocked.Contains(picked) ? picked : null,
				TokenFrames.All.Select(s => new TokenFrameOptionDto(s.Frame, unlocked.Contains(s.Frame), s.AccountKey, s.CampaignKey)).ToList());
		}

		///	<summary>Picks a frame (none: null or empty); false when it is unknown or the person has not unlocked it.</summary>
		public async Task<bool> PickAsync(string userId, string? frame)
		{
			frame = TokenFrames.Normalize(frame);
			if (!TokenFrames.CanUse(frame, await UnlockedAsync(userId)))
			{
				return false;
			}
			var row = await _context.UserTokenFrames.FirstOrDefaultAsync(f => f.UserId == userId);
			if (frame is null)
			{
				if (row is not null)
				{
					_context.UserTokenFrames.Remove(row);
				}
			}
			else if (row is null)
			{
				_context.UserTokenFrames.Add(new UserTokenFrame { UserId = userId, Frame = frame });
			}
			else
			{
				row.Frame = frame;
				row.UpdatedAt = DateTimeOffset.UtcNow;
			}
			await TouchTablesAsync(userId);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
