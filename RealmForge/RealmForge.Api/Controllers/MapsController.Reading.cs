using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	A text read aloud to the whole table (see TableReadings): a master starts it, sends the audio when their voice is
	///	not the one of the browsers, and every screen hears of it at its next poll.
	///	</summary>
	public partial class MapsController
	{
		private static readonly TableReadings Readings = new();

		//	The reading going on in the campaign
		private MapReadingDto? reading;

		private static MapReadingDto? ReadingOf(Guid campaignId) =>
			Readings.Current(campaignId, DateTimeOffset.UtcNow) is { At: { } at } r
				? new MapReadingDto(r.Id, r.Title, at, r.Language, r.Pieces, r.Rate, TableReadings.Seconds(r.Text, r.Rate)) : null;

		//	POST: api/campaigns/{campaignId}/maps/readings
		[HttpPost("readings")]
		public async Task<ActionResult<ReadingStartedDto>> StartReading(Guid campaignId, [FromBody] StartReadingDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role))
			{
				return Forbid();
			}
			if (!TableReadings.Valid(dto.Title, dto.Text, dto.Pieces))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The text is empty or too long to be read to the table.");
			}
			//	The screens of the players follow the map shown to them
			if (!await _context.CampaignMaps.AnyAsync(m => m.CampaignId == campaignId && m.Shown))
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "no-map");
			}
			var started = Readings.Start(campaignId, dto.Title, dto.Text, dto.Language, dto.Pieces, dto.Rate, DateTimeOffset.UtcNow);
			//	With audio to wait for, the screens hear of it when the first piece is there; the one before stops now
			await WakeScreensAsync(campaignId);
			return Ok(new ReadingStartedDto(started.Id, ReadingOf(campaignId)));
		}

		//	PUT: api/campaigns/{campaignId}/maps/readings/{id}/audio/{piece} (the bytes of an MP3)
		[HttpPut("readings/{id:guid}/audio/{piece:int}")]
		[RequestSizeLimit(TableReadings.MaxPieceBytes)]
		public async Task<ActionResult<ReadingStartedDto>> AddReadingAudio(Guid campaignId, Guid id, int piece)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role))
			{
				return Forbid();
			}
			if (Readings.Get(campaignId, id, DateTimeOffset.UtcNow) is null)
			{
				return NotFound();
			}
			using var bytes = new MemoryStream();
			await Request.Body.CopyToAsync(bytes, HttpContext.RequestAborted);
			if (Readings.AddAudio(campaignId, id, piece, bytes.ToArray(), DateTimeOffset.UtcNow) is not { } starts)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The audio is empty, too large or no longer wanted.");
			}
			if (starts)
			{
				await WakeScreensAsync(campaignId);
			}
			return Ok(new ReadingStartedDto(id, ReadingOf(campaignId)));
		}

		//	GET: api/campaigns/{campaignId}/maps/readings/{id} (204 when it is over)
		[HttpGet("readings/{id:guid}")]
		public async Task<ActionResult<ReadingTextDto>> GetReading(Guid campaignId, Guid id)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			return Readings.Get(campaignId, id, DateTimeOffset.UtcNow) is { At: not null } r ? Ok(new ReadingTextDto(r.Text)) : NoContent();
		}

		//	GET: api/campaigns/{campaignId}/maps/readings/{id}/audio/{piece} (202 while it is being made, 204 when it is over)
		[HttpGet("readings/{id:guid}/audio/{piece:int}")]
		public async Task<IActionResult> GetReadingAudio(Guid campaignId, Guid id, int piece)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			var now = DateTimeOffset.UtcNow;
			if (Readings.Piece(campaignId, id, piece, now) is { } audio)
			{
				return File(audio, "audio/mpeg");
			}
			return Readings.Get(campaignId, id, now) is { } r && piece >= 0 && piece < r.Pieces ? Accepted() : NoContent();
		}

		//	DELETE: api/campaigns/{campaignId}/maps/readings/{id} (stopped for everyone)
		[HttpDelete("readings/{id:guid}")]
		public async Task<IActionResult> StopReading(Guid campaignId, Guid id)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role))
			{
				return Forbid();
			}
			if (Readings.Stop(campaignId, id))
			{
				await WakeScreensAsync(campaignId);
			}
			return NoContent();
		}

		//	The maps shown to the players changed: every screen on them polls again at once
		private async Task WakeScreensAsync(Guid campaignId)
		{
			var now = DateTimeOffset.UtcNow;
			foreach (var shown in await _context.CampaignMaps.Where(m => m.CampaignId == campaignId && m.Shown).ToListAsync())
			{
				shown.UpdatedAt = now;
			}
			await _context.SaveChangesAsync();
		}
	}
}
