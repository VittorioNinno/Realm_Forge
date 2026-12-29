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
	///	The scenes the masters of a campaign prepare. Only they see them; what a scene starts goes through the endpoints of
	///	the maps, the handouts, the encounters and the sounds, each with its own checks.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/scenes")]
	[Authorize]
	public class ScenesController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		///	<summary>A controller on the database.</summary>
		public ScenesController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		///	<summary>The scenes of the campaign, in the order the masters gave them.</summary>
		[HttpGet]
		public async Task<ActionResult<List<CampaignSceneDto>>> Get(Guid campaignId)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			return Ok(CampaignScenes.Read(await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.Scenes).FirstAsync()));
		}

		///	<summary>Writes a scene: a new one goes last, one already there keeps its place.</summary>
		[HttpPut("{sceneId:guid}")]
		public async Task<IActionResult> Save(Guid campaignId, Guid sceneId, [FromBody] CampaignSceneDto dto)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			if (CampaignScenes.Clean(dto with { Id = sceneId }) is not { } scene)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A scene needs a name and something to start.");
			}
			//	Only things of this campaign
			if ((scene.MapId is { } map && !await _context.CampaignMaps.AnyAsync(m => m.Id == map && m.CampaignId == campaignId))
				|| (scene.HandoutId is { } handout && !await _context.CampaignHandouts.AnyAsync(h => h.Id == handout && h.CampaignId == campaignId))
				|| (scene.EncounterId is { } encounter && !await _context.CampaignEncounters.AnyAsync(e => e.Id == encounter && e.CampaignId == campaignId))
				|| (scene.SoundSceneId is { } sounds && !await _context.CampaignSoundScenes.AnyAsync(s => s.Id == sounds && s.CampaignId == campaignId)))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Something in the scene is not of this campaign.");
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var scenes = CampaignScenes.Read(campaign.Scenes);
			var index = scenes.FindIndex(s => s.Id == sceneId);
			if (index >= 0)
			{
				scenes[index] = scene;
			}
			else if (scenes.Count >= CampaignScenes.MaxScenes)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {CampaignScenes.MaxScenes} scenes per campaign.");
			}
			else
			{
				scenes.Add(scene);
			}
			campaign.Scenes = CampaignScenes.Write(scenes);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>Moves a scene one place up or down.</summary>
		[HttpPost("{sceneId:guid}/move")]
		public async Task<IActionResult> Move(Guid campaignId, Guid sceneId, [FromQuery] bool up)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var scenes = CampaignScenes.Read(campaign.Scenes);
			var from = scenes.FindIndex(s => s.Id == sceneId);
			if (from < 0)
			{
				return NotFound();
			}
			var to = Math.Clamp(from + (up ? -1 : 1), 0, scenes.Count - 1);
			(scenes[from], scenes[to]) = (scenes[to], scenes[from]);
			campaign.Scenes = CampaignScenes.Write(scenes);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>Takes a scene away; what it showed stays in the campaign.</summary>
		[HttpDelete("{sceneId:guid}")]
		public async Task<IActionResult> Delete(Guid campaignId, Guid sceneId)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var scenes = CampaignScenes.Read(campaign.Scenes);
			if (scenes.RemoveAll(s => s.Id == sceneId) == 0)
			{
				return NotFound();
			}
			campaign.Scenes = CampaignScenes.Write(scenes);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		private async Task<ActionResult?> MasterAsync(Guid campaignId) =>
			await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role ? NotFound() : CampaignRules.RunsTheTable(role) ? null : Forbid();
	}
}
