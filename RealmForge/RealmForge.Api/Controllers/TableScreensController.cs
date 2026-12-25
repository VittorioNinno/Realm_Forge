using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The links a master gives to other devices (a TV, a tablet) to show the table screen without signing in: made,
	///	listed and revoked by the masters of the campaign; a link only says where it leads.
	///	</summary>
	[ApiController]
	[Route("api")]
	public class TableScreensController : ControllerBase
	{
		//	At most this many devices at once for a campaign
		private const int MaxLinks = 10;

		private readonly RealmForgeDbContext _context;

		public TableScreensController(RealmForgeDbContext context) => _context = context;

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		private async Task<bool> RunsTheTableAsync(Guid campaignId) =>
			await CampaignAccess.RoleAsync(_context, campaignId, UserId) is { } role && CampaignRules.RunsTheTable(role);

		//	GET: api/campaigns/{id}/screens — the devices linked now
		[Authorize]
		[HttpGet("campaigns/{id:guid}/screens")]
		public async Task<ActionResult<List<TableScreenLinkDto>>> List(Guid id)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			return Ok(await _context.TableScreenLinks.AsNoTracking().Where(l => l.CampaignId == id).OrderBy(l => l.CreatedAt)
				.Select(l => new TableScreenLinkDto(l.Id, l.CreatedAt, null)).ToListAsync());
		}

		//	POST: api/campaigns/{id}/screens — a new link (its key is told now only)
		[Authorize]
		[HttpPost("campaigns/{id:guid}/screens")]
		public async Task<ActionResult<TableScreenLinkDto>> Create(Guid id)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			if (await _context.TableScreenLinks.CountAsync(l => l.CampaignId == id) >= MaxLinks)
			{
				return Conflict();
			}
			var key = Base64Url(RandomNumberGenerator.GetBytes(32));
			var link = new TableScreenLink { CampaignId = id, KeyHash = TableScreen.Hash(key), CreatedById = UserId };
			_context.TableScreenLinks.Add(link);
			await _context.SaveChangesAsync();
			return Ok(new TableScreenLinkDto(link.Id, link.CreatedAt, key));
		}

		//	DELETE: api/campaigns/{id}/screens/{linkId} — that device is let go
		[Authorize]
		[HttpDelete("campaigns/{id:guid}/screens/{linkId:guid}")]
		public async Task<IActionResult> Revoke(Guid id, Guid linkId)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			if (await _context.TableScreenLinks.FirstOrDefaultAsync(l => l.Id == linkId && l.CampaignId == id) is not { } link)
			{
				return NotFound();
			}
			_context.TableScreenLinks.Remove(link);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	GET: api/screens/{key} — where a link leads (for the device that opens it, signed in or not)
		[AllowAnonymous]
		[HttpGet("screens/{key}")]
		public async Task<ActionResult<TableScreenTargetDto>> Target(string key)
		{
			var hash = TableScreen.Hash(key);
			var target = await _context.TableScreenLinks.AsNoTracking().Where(l => l.KeyHash == hash)
				.Join(_context.Campaigns, l => l.CampaignId, c => c.Id, (l, c) => new TableScreenTargetDto(c.Id, c.Name))
				.FirstOrDefaultAsync();
			return target is null ? NotFound() : Ok(target);
		}

		private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
	}
}
