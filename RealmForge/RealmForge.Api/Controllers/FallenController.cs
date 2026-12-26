using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The hall of the fallen heroes of a campaign: every member reads it, the masters bring a hero in (its character can
	///	leave the table with it), write it again or take it away.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/fallen")]
	[Authorize]
	public class FallenController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		public FallenController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		///	<summary>The heroes of the hall, the last fallen first.</summary>
		[HttpGet]
		public async Task<ActionResult<List<FallenHeroDto>>> Get(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			var stored = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.FallenHeroes).FirstAsync();
			return Ok(FallenHeroes.Read(stored));
		}

		///	<summary>Brings a hero into the hall, at the game time of the campaign.</summary>
		[HttpPost]
		public async Task<ActionResult<FallenHeroDto>> Add(Guid campaignId, [FromBody] SaveFallenHeroDto dto)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			if (Invalid(dto) is { } error)
			{
				return error;
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var heroes = FallenHeroes.Read(campaign.FallenHeroes);
			if (heroes.Count >= FallenHeroes.MaxHeroes)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {FallenHeroes.MaxHeroes} heroes in the hall.");
			}
			Guid? characterId = null;
			if (dto.CharacterId is { } id)
			{
				var row = await _context.CampaignCharacters.FirstOrDefaultAsync(cc => cc.CampaignId == campaignId && cc.CharacterId == id);
				if (row is null)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The character is not at this table.");
				}
				characterId = id;
				if (dto.Bench)
				{
					row.Inactive = true;
				}
			}
			//	A picture that is not a small image is left out
			var hero = new FallenHeroDto(Guid.NewGuid(), characterId, dto.Name.Trim(), (dto.Summary ?? string.Empty).Trim(), FallenHeroes.ValidPortrait(dto.Portrait) ? dto.Portrait : null,
				campaign.GameMinutes, (dto.Cause ?? string.Empty).Trim(), (dto.Epitaph ?? string.Empty).Trim(), DateTimeOffset.UtcNow);
			heroes.Insert(0, hero);
			campaign.FallenHeroes = FallenHeroes.Write(heroes);
			await _context.SaveChangesAsync();
			return Ok(hero);
		}

		///	<summary>Writes a hero of the hall again: its name, who it was, how it fell and its epitaph.</summary>
		[HttpPut("{heroId:guid}")]
		public async Task<IActionResult> Update(Guid campaignId, Guid heroId, [FromBody] SaveFallenHeroDto dto)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			if (Invalid(dto) is { } error)
			{
				return error;
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var heroes = FallenHeroes.Read(campaign.FallenHeroes);
			var index = heroes.FindIndex(h => h.Id == heroId);
			if (index < 0)
			{
				return NotFound();
			}
			heroes[index] = heroes[index] with
			{
				Name = dto.Name.Trim(), Summary = (dto.Summary ?? string.Empty).Trim(), Cause = (dto.Cause ?? string.Empty).Trim(),
				Epitaph = (dto.Epitaph ?? string.Empty).Trim(), Portrait = dto.Portrait is not null && FallenHeroes.ValidPortrait(dto.Portrait) ? dto.Portrait : heroes[index].Portrait
			};
			campaign.FallenHeroes = FallenHeroes.Write(heroes);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>Takes a hero out of the hall (its character stays as it is).</summary>
		[HttpDelete("{heroId:guid}")]
		public async Task<IActionResult> Remove(Guid campaignId, Guid heroId)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var heroes = FallenHeroes.Read(campaign.FallenHeroes);
			if (heroes.RemoveAll(h => h.Id == heroId) == 0)
			{
				return NotFound();
			}
			campaign.FallenHeroes = FallenHeroes.Write(heroes);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		private ActionResult? Invalid(SaveFallenHeroDto dto)
		{
			var name = (dto.Name ?? string.Empty).Trim();
			if (name.Length is 0 or > FallenHeroes.MaxName || (dto.Summary ?? string.Empty).Trim().Length > FallenHeroes.MaxSummary
				|| (dto.Cause ?? string.Empty).Trim().Length > FallenHeroes.MaxCause || (dto.Epitaph ?? string.Empty).Trim().Length > FallenHeroes.MaxEpitaph)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A name up to 80 characters, a cause up to 160, an epitaph up to 500, a small picture.");
			}
			return null;
		}

		private async Task<ActionResult?> MasterAsync(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			return CampaignRules.RunsTheTable(role) ? null : Forbid();
		}
	}
}
