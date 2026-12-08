using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Api.Wrapped;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.DTOs;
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

		//	GET: api/wrapped?year=2026 — this year by default (started from the database the first time)
		[HttpGet]
		public async Task<ActionResult<WrappedDto>> Get([FromQuery] int? year = null)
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
			var achievements = await _context.UserAchievements.CountAsync(a => a.UserId == UserId && a.RevokedAt == null && a.EarnedAt >= from && a.EarnedAt < to);
			var years = await _context.UserYearStats.AsNoTracking().Where(s => s.UserId == UserId).Select(s => s.Year).ToListAsync();
			years = years.Append(now).Distinct().OrderByDescending(y => y).ToList();

			return Ok(new WrappedDto(asked, stats.Rolls, stats.NaturalTwenties, stats.NaturalOnes, stats.BestTotal, stats.BestLabel,
				die is { Length: > 1 } && int.TryParse(die[1..], out var sides) ? sides : null, dieRolls,
				int.TryParse(hour, out var h) ? h : null, WrappedRules.Read(stats.Days).Count,
				characterName, characterName is null ? 0 : characterRolls, campaignName, campaignName is null ? 0 : campaignRolls,
				stats.CharactersCreated, stats.LevelsGained, stats.HomebrewCreated, kind, stats.CampaignsJoined, stats.SessionsPlayed, achievements,
				WrappedRules.Persona(stats.Rolls, stats.NaturalTwenties, stats.NaturalOnes, stats.HomebrewCreated, stats.SessionsPlayed, stats.CharactersCreated, stats.LevelsGained),
				years));
		}
	}
}
