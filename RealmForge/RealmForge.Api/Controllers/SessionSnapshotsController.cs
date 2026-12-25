using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The highlights of the sessions: snapshots of the map taken at the table, kept with the session they were taken in and
	///	shown in the session history and in the recap of the next game. Members of the campaign take, list and read them;
	///	a master edits or removes any, a player their own. Lists carry no picture: the thumbnail and the file are served by
	///	id (unguessable, cached for good, like the account's images).
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/session-snapshots")]
	[Authorize]
	public class SessionSnapshotsController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		public SessionSnapshotsController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/campaigns/{campaignId}/session-snapshots — every snapshot of the campaign, newest first, without pictures
		[HttpGet]
		public async Task<ActionResult<List<SessionSnapshotDto>>> GetSnapshots(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var rows = await _context.CampaignSessionSnapshots.AsNoTracking()
				.Where(s => s.CampaignId == campaignId)
				.OrderByDescending(s => s.CreatedAt)
				.Select(s => new { s.Id, s.SessionId, s.Caption, s.MapName, s.Width, s.Height, s.AuthorId, s.CreatedAt })
				.ToListAsync();
			var names = await PublicNames.LoadAsync(_context, rows.Select(r => r.AuthorId).Distinct());
			return Ok(rows.Select(r => new SessionSnapshotDto(r.Id, r.SessionId, r.Caption, r.MapName, r.Width, r.Height,
				names.GetValueOrDefault(r.AuthorId, "•••"), r.CreatedAt, r.AuthorId == UserId, SessionSnapshots.CanEdit(role, r.AuthorId == UserId))).ToList());
		}

		//	POST: api/campaigns/{campaignId}/session-snapshots — saved in the session being played (the one planned around
		//	now); with none, a master's snapshot opens one, a player's is refused
		[HttpPost]
		public async Task<ActionResult<SessionSnapshotDto>> AddSnapshot(Guid campaignId, [FromBody] NewSessionSnapshotDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!SessionSnapshots.CanTake(role))
			{
				return Forbid();
			}
			var now = DateTimeOffset.UtcNow;
			var sessions = await _context.CampaignSessions.AsNoTracking().Where(s => s.CampaignId == campaignId)
				.Select(s => new { s.Id, s.Status, s.ScheduledAt }).ToListAsync();
			var sessionId = SessionSnapshots.CurrentSession(sessions.Select(s => (s.Id, s.Status, s.ScheduledAt)), now);
			if (sessionId is null && !SessionRules.CanManageSessions(role))
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "There is no session being played to keep the snapshot in.");
			}
			var inCampaign = await _context.CampaignSessionSnapshots.CountAsync(s => s.CampaignId == campaignId);
			var inSession = sessionId is { } sid ? await _context.CampaignSessionSnapshots.CountAsync(s => s.SessionId == sid) : 0;
			var mine = sessionId is { } sid2 ? await _context.CampaignSessionSnapshots.CountAsync(s => s.SessionId == sid2 && s.AuthorId == UserId) : 0;
			if (SessionSnapshots.Refusal(role, dto.Image, dto.Thumb, dto.Width, dto.Height, dto.Caption, inSession, mine, inCampaign) is { } refusal)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: refusal);
			}
			var mapName = (dto.MapName ?? string.Empty).Trim();
			if (sessionId is null)
			{
				//	A master at the table with no session planned: the evening gets one, played now
				var count = await _context.CampaignSessions.CountAsync(s => s.CampaignId == campaignId);
				if (count >= SessionRules.MaxSessions)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {SessionRules.MaxSessions} sessions per campaign.");
				}
				var number = count == 0 ? 1 : await _context.CampaignSessions.Where(s => s.CampaignId == campaignId).MaxAsync(s => s.Number) + 1;
				var created = new CampaignSession
				{
					CampaignId = campaignId, Number = number, ScheduledAt = now, Status = CampaignSessionStatus.Played, UpdatedById = UserId
				};
				_context.CampaignSessions.Add(created);
				sessionId = created.Id;
			}
			var snapshot = new CampaignSessionSnapshot
			{
				CampaignId = campaignId, SessionId = sessionId.Value, AuthorId = UserId,
				Caption = SessionSnapshots.CleanCaption(dto.Caption)!, MapName = mapName.Length > 120 ? mapName[..120] : mapName,
				Image = dto.Image, Thumb = dto.Thumb, Width = dto.Width, Height = dto.Height
			};
			_context.CampaignSessionSnapshots.Add(snapshot);
			await _context.SaveChangesAsync();
			return Ok(await ToDtoAsync(snapshot, role));
		}

		//	PUT: api/campaigns/{campaignId}/session-snapshots/{id} — the caption
		[HttpPut("{id:guid}")]
		public async Task<ActionResult<SessionSnapshotDto>> UpdateCaption(Guid campaignId, Guid id, [FromBody] SaveSnapshotCaptionDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var snapshot = await _context.CampaignSessionSnapshots.FirstOrDefaultAsync(s => s.Id == id && s.CampaignId == campaignId);
			if (snapshot is null)
			{
				return NotFound();
			}
			if (!SessionSnapshots.CanEdit(role, snapshot.AuthorId == UserId))
			{
				return Forbid();
			}
			if (SessionSnapshots.CleanCaption(dto.Caption) is not { } caption)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"A caption of at most {SessionSnapshots.MaxCaption} characters.");
			}
			snapshot.Caption = caption;
			snapshot.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(await ToDtoAsync(snapshot, role));
		}

		//	DELETE: api/campaigns/{campaignId}/session-snapshots/{id}
		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> DeleteSnapshot(Guid campaignId, Guid id)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var snapshot = await _context.CampaignSessionSnapshots.FirstOrDefaultAsync(s => s.Id == id && s.CampaignId == campaignId);
			if (snapshot is null)
			{
				return NotFound();
			}
			if (!SessionSnapshots.CanEdit(role, snapshot.AuthorId == UserId))
			{
				return Forbid();
			}
			_context.CampaignSessionSnapshots.Remove(snapshot);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	GET: api/campaigns/{campaignId}/session-snapshots/{id}/file and /thumb — the picture, or its thumbnail (anyone with
		//	the id, as for the account's images: an <img> cannot carry the token)
		[HttpGet("{id:guid}/file")]
		[AllowAnonymous]
		public Task<IActionResult> GetFile(Guid campaignId, Guid id) => ServeAsync(campaignId, id, thumb: false);

		///	<summary>The thumbnail of a snapshot.</summary>
		[HttpGet("{id:guid}/thumb")]
		[AllowAnonymous]
		public Task<IActionResult> GetThumb(Guid campaignId, Guid id) => ServeAsync(campaignId, id, thumb: true);

		private async Task<IActionResult> ServeAsync(Guid campaignId, Guid id, bool thumb)
		{
			var data = await _context.CampaignSessionSnapshots.AsNoTracking().Where(s => s.Id == id && s.CampaignId == campaignId)
				.Select(s => thumb ? s.Thumb : s.Image).FirstOrDefaultAsync();
			if (data is null || !SessionSnapshots.TryDecode(data, out var type, out var bytes))
			{
				return NotFound();
			}
			Response.Headers.CacheControl = "public, max-age=31536000, immutable";
			return File(bytes, type);
		}

		private async Task<SessionSnapshotDto> ToDtoAsync(CampaignSessionSnapshot s, CampaignRole role)
		{
			var names = await PublicNames.LoadAsync(_context, new[] { s.AuthorId });
			return new SessionSnapshotDto(s.Id, s.SessionId, s.Caption, s.MapName, s.Width, s.Height, names.GetValueOrDefault(s.AuthorId, "•••"),
				s.CreatedAt, s.AuthorId == UserId, SessionSnapshots.CanEdit(role, s.AuthorId == UserId));
		}
	}
}
