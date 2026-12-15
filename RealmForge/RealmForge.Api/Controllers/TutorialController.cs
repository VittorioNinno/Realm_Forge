using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Characters;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The account's tutorial campaign: made on request from the same model as everyone's, kept for the account alone;
	///	started over (a fresh copy), hidden from the list or shown again.
	///	</summary>
	[ApiController]
	[Route("api/tutorial")]
	[Authorize]
	public class TutorialController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;
		private readonly CharacterContextBuilder _builder;
		private readonly ILogger<TutorialController> _logger;

		public TutorialController(RealmForgeDbContext context, CharacterContextBuilder builder, ILogger<TutorialController> logger)
		{
			_context = context;
			_builder = builder;
			_logger = logger;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		private IQueryable<Domain.Entities.Campaign> Mine => _context.Campaigns.Where(c => c.IsTutorial && c.CreatedById == UserId);

		//	GET: api/tutorial — the tutorial campaign of the account, if made
		[HttpGet]
		public async Task<ActionResult<TutorialStateDto>> Get()
		{
			var campaign = await Mine.AsNoTracking().Select(c => new { c.Id, c.TutorialHidden }).FirstOrDefaultAsync();
			return Ok(new TutorialStateDto(campaign?.Id, campaign?.TutorialHidden ?? false));
		}

		//	POST: api/tutorial?lang=2&restart=true — makes it (or gives back the one there is; restart: a fresh copy)
		[HttpPost]
		public async Task<ActionResult<TutorialStateDto>> Start([FromQuery] LanguageCode lang = LanguageCode.It, [FromQuery] bool restart = false)
		{
			var existing = await Mine.ToListAsync();
			if (existing.Count > 0 && !restart)
			{
				existing[0].TutorialHidden = false;
				await _context.SaveChangesAsync();
				//	A copy made before the guide had loot and a board to show gets them now
				await TutorialSamples.EnsureAsync(_context, existing[0], UserId, lang);
				return Ok(new TutorialStateDto(existing[0].Id, false));
			}
			_context.Campaigns.RemoveRange(existing);
			_context.Characters.RemoveRange(await _context.Characters.Where(c => c.OwnerId == UserId && c.IsTutorialDemo).ToListAsync());
			await _context.SaveChangesAsync();
			var campaign = await TutorialBuilder.BuildAsync(_context, UserId, lang);
			return Ok(new TutorialStateDto(campaign.Id, false));
		}

		//	PUT: api/tutorial/hidden — out of the list of campaigns (or back in it)
		[HttpPut("hidden")]
		public async Task<IActionResult> Hide([FromBody] TutorialHiddenDto dto)
		{
			var campaign = await Mine.FirstOrDefaultAsync();
			if (campaign is null)
			{
				return NotFound();
			}
			campaign.TutorialHidden = dto.Hidden;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/tutorial/demo?mapId=…&lang=2 — the guide shows the table: a demo hero of the account and an allied
		//	NPC on that map of the tutorial campaign (once: called again, nothing changes)
		[HttpPost("demo")]
		public async Task<IActionResult> AddDemo([FromQuery] Guid mapId, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			var campaign = await Mine.AsNoTracking().Select(c => new { c.Id }).FirstOrDefaultAsync();
			var map = campaign is null ? null : await _context.CampaignMaps.Include(m => m.Tokens).FirstOrDefaultAsync(m => m.Id == mapId && m.CampaignId == campaign.Id);
			if (campaign is null || map is null)
			{
				return NotFound();
			}
			if (map.Tokens.Any(t => t.IsTutorialDemo))
			{
				return NoContent();
			}
			lang = Enum.IsDefined(lang) ? lang : LanguageCode.It;
			var tutorial = await Mine.FirstAsync();
			await TutorialSamples.EnsureAsync(_context, tutorial, UserId, lang);
			var hero = await TutorialDemo.HeroAsync(_context, _builder, User, UserId, lang, _logger);
			if (!await _context.CampaignCharacters.AnyAsync(cc => cc.CampaignId == campaign.Id && cc.CharacterId == hero.Id))
			{
				_context.CampaignCharacters.Add(new Domain.Entities.CampaignCharacter { CampaignId = campaign.Id, CharacterId = hero.Id, AddedById = UserId });
			}
			_context.CampaignTokens.AddRange(await TutorialDemo.TokensAsync(_context, map, hero, lang));
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	DELETE: api/tutorial/demo — the guide leaves the table: its hero, its tokens and their place in a fight go away
		[HttpDelete("demo")]
		public async Task<IActionResult> RemoveDemo()
		{
			var heroes = await _context.Characters.Where(c => c.OwnerId == UserId && c.IsTutorialDemo).ToListAsync();
			var heroIds = heroes.Select(h => h.Id).ToList();
			var campaignIds = await Mine.Select(c => c.Id).ToListAsync();
			var maps = await _context.CampaignMaps.Include(m => m.Tokens)
				.Where(m => campaignIds.Contains(m.CampaignId) && m.Tokens.Any(t => t.IsTutorialDemo || (t.CharacterId != null && heroIds.Contains(t.CharacterId.Value))))
				.ToListAsync();
			foreach (var map in maps)
			{
				var tokens = map.Tokens.Where(t => t.IsTutorialDemo || (t.CharacterId is { } id && heroIds.Contains(id))).ToList();
				//	The fight they were in was the guide's test fight: it ends with them (as "end the fight" does)
				if (tokens.Any(t => t.CombatantId is not null) && map.EncounterId is { } encounterId
					&& await _context.CampaignEncounters.FirstOrDefaultAsync(e => e.Id == encounterId && e.Status == EncounterStatus.Running) is { } encounter)
				{
					var combatants = EncountersController.Read(encounter.Combatants);
					foreach (var token in map.Tokens.Where(t => t.CombatantId is not null))
					{
						if (combatants.FirstOrDefault(c => c.Id == token.CombatantId) is { } combatant)
						{
							MapsController.KeepState(token, combatant);
						}
						token.CombatantId = null;
					}
					encounter.Status = EncounterStatus.Finished;
					encounter.Version++;
					encounter.UpdatedAt = DateTimeOffset.UtcNow;
					map.EncounterId = null;
				}
				_context.CampaignTokens.RemoveRange(tokens);
				map.UpdatedAt = DateTimeOffset.UtcNow;
			}
			_context.Characters.RemoveRange(heroes);
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}
