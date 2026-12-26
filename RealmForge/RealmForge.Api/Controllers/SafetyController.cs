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
	///	The safety tools of a campaign: every member adds lines and veils and touches the X-card, and none of them is stored
	///	with a name; the masters take away a line or a veil.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/safety")]
	[Authorize]
	public class SafetyController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		public SafetyController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		///	<summary>The lines and veils of the campaign and when the X-card was last touched.</summary>
		[HttpGet]
		public async Task<ActionResult<CampaignSafetyDto>> Get(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			var campaign = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => new { c.SafetyTools, c.XCardAt }).FirstAsync();
			return Ok(new CampaignSafetyDto(SafetyRules.Read(campaign.SafetyTools), campaign.XCardAt));
		}

		///	<summary>Adds a line or a veil, without the name of who adds it.</summary>
		[HttpPost("entries")]
		public async Task<ActionResult<CampaignSafetyDto>> Add(Guid campaignId, [FromBody] AddSafetyEntryDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			if (SafetyRules.Clean(dto.Text) is not { } text || !Enum.IsDefined(dto.Kind))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"A line or a veil up to {SafetyRules.MaxText} characters.");
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var entries = SafetyRules.Read(campaign.SafetyTools);
			if (entries.Count >= SafetyRules.MaxEntries)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {SafetyRules.MaxEntries} lines and veils per campaign.");
			}
			if (!SafetyRules.Has(entries, dto.Kind, text))
			{
				entries.Add(new SafetyEntryDto(Guid.NewGuid(), dto.Kind, text));
				campaign.SafetyTools = SafetyRules.Write(entries);
				await _context.SaveChangesAsync();
			}
			return Ok(new CampaignSafetyDto(entries, campaign.XCardAt));
		}

		///	<summary>Takes away a line or a veil (the masters).</summary>
		[HttpDelete("entries/{entryId:guid}")]
		public async Task<IActionResult> Remove(Guid campaignId, Guid entryId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role))
			{
				return Forbid();
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var entries = SafetyRules.Read(campaign.SafetyTools);
			if (entries.RemoveAll(e => e.Id == entryId) == 0)
			{
				return NotFound();
			}
			campaign.SafetyTools = SafetyRules.Write(entries);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>Touches the X-card: every screen of the table shows it for a few seconds, without saying who.</summary>
		[HttpPost("xcard")]
		public async Task<IActionResult> XCard(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			var now = DateTimeOffset.UtcNow;
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			campaign.XCardAt = now;
			//	Every map of the campaign reads the table again, the masters' hidden ones too
			foreach (var map in await _context.CampaignMaps.Where(m => m.CampaignId == campaignId).ToListAsync())
			{
				map.UpdatedAt = now;
			}
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}
