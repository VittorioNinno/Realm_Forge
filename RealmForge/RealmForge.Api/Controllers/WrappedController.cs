using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Api.Wrapped;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Wrapped;

namespace RealmForge.Api.Controllers
{
	///	<summary>The Wrapped: a person's year on RealmForge, from what was counted as they played.</summary>
	[ApiController]
	[Route("api/wrapped")]
	[Authorize]
	public class WrappedController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		public WrappedController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/wrapped/archive — every year counted, with its title (the client shows those out on its own day: WrappedRules.Shown)
		[HttpGet("archive")]
		public async Task<ActionResult<List<WrappedSummaryDto>>> Archive()
		{
			var years = await _context.UserYearStats.AsNoTracking().Where(s => s.UserId == UserId).OrderByDescending(s => s.Year).ToListAsync();
			return Ok(years.Select(s => new WrappedSummaryDto(s.Year,
				WrappedRules.Persona(s.Rolls, s.NaturalTwenties, s.NaturalOnes, s.HomebrewCreated, s.SessionsPlayed, s.CharactersCreated, s.LevelsGained),
				s.Rolls, s.SessionsPlayed)).ToList());
		}

		//	GET: api/wrapped?year=2026 — this year by default (started from the database the first time)
		[HttpGet]
		public async Task<ActionResult<WrappedDto>> Get([FromQuery] int? year = null, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			var now = DateTimeOffset.UtcNow.Year;
			var asked = year ?? now;
			if (asked < 2020 || asked > now)
			{
				return NotFound();
			}
			var stats = asked == now
				? await WrappedStats.OfAsync(_context, UserId, asked)
				: await _context.UserYearStats.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == UserId && s.Year == asked)
					?? await WrappedStats.StartAsync(_context, UserId, asked);
			if (_context.ChangeTracker.HasChanges())
			{
				await _context.SaveChangesAsync();
			}

			var (die, dieRolls) = WrappedRules.Top(stats.Dice);
			var (hour, _) = WrappedRules.Top(stats.Hours);
			var (character, characterRolls) = WrappedRules.Top(stats.Characters);
			var (campaign, campaignRolls) = WrappedRules.Top(stats.Campaigns);
			var (kind, _) = WrappedRules.Top(stats.HomebrewKinds);
			string? characterName = Guid.TryParse(character, out var characterId)
				? await _context.Characters.AsNoTracking().Where(c => c.Id == characterId).Select(c => c.Name).FirstOrDefaultAsync()
				: null;
			string? campaignName = Guid.TryParse(campaign, out var campaignId)
				? await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.Name).FirstOrDefaultAsync()
				: null;
			var from = new DateTimeOffset(asked, 1, 1, 0, 0, 0, TimeSpan.Zero);
			var to = from.AddYears(1);
			var achievements = await _context.UserAchievements.CountAsync(a => a.UserId == UserId && a.RevokedAt == null && !a.Key.StartsWith("frame:") && a.EarnedAt >= from && a.EarnedAt < to);
			var years = await _context.UserYearStats.AsNoTracking().Where(s => s.UserId == UserId).Select(s => s.Year).ToListAsync();
			years = years.Append(now).Distinct().OrderByDescending(y => y).ToList();

			//	The class and species of the characters rolled for, each weighing its rolls (a character deleted weighs nothing)
			var rollsByCharacter = WrappedRules.Read(stats.Characters);
			var characterIds = rollsByCharacter.Keys.Select(k => Guid.TryParse(k, out var id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToList();
			var played = await _context.Characters.AsNoTracking().Where(c => characterIds.Contains(c.Id))
				.Select(c => new
				{
					c.Id,
					Class = c.Class.Translations.Where(t => t.Language == lang).Select(t => t.Name).FirstOrDefault() ?? c.Class.Translations.Select(t => t.Name).FirstOrDefault(),
					Species = c.Species.Translations.Where(t => t.Language == lang).Select(t => t.Name).FirstOrDefault() ?? c.Species.Translations.Select(t => t.Name).FirstOrDefault()
				}).ToListAsync();
			var weight = (Guid id) => rollsByCharacter.GetValueOrDefault(id.ToString());
			var nickname = await _context.Users.AsNoTracking().Where(u => u.Id == UserId).Select(u => u.Nickname).FirstOrDefaultAsync();

			return Ok(new WrappedDto(asked, stats.Rolls, stats.NaturalTwenties, stats.NaturalOnes, stats.BestTotal, stats.BestLabel,
				die is { Length: > 1 } && int.TryParse(die[1..], out var sides) ? sides : null, dieRolls,
				int.TryParse(hour, out var h) ? h : null, WrappedRules.Read(stats.Days).Count,
				characterName, characterName is null ? 0 : characterRolls, campaignName, campaignName is null ? 0 : campaignRolls,
				stats.CharactersCreated, stats.LevelsGained, stats.HomebrewCreated, kind, stats.CampaignsJoined, stats.SessionsPlayed, achievements,
				WrappedRules.Persona(stats.Rolls, stats.NaturalTwenties, stats.NaturalOnes, stats.HomebrewCreated, stats.SessionsPlayed, stats.CharactersCreated, stats.LevelsGained),
				years)
			{
				Nickname = string.IsNullOrWhiteSpace(nickname) ? null : nickname,
				D20Rolls = stats.D20Rolls,
				FavoriteClass = WrappedRules.Heaviest(played.Select(p => (p.Class, weight(p.Id)))),
				FavoriteSpecies = WrappedRules.Heaviest(played.Select(p => (p.Species, weight(p.Id)))),
				SessionsAsMaster = stats.SessionsAsMaster,
				SessionsAsPlayer = Math.Max(0, stats.SessionsPlayed - stats.SessionsAsMaster)
			});
		}
	}
}
