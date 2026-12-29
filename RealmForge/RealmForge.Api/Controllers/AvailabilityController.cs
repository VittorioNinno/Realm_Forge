using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
	///	The search for the date of the next session. The masters ask about a week or a month and share a link; whoever has
	///	it says when they are free, with their account or just a name, until the deadline. The times of the others are for
	///	the masters only: everyone else sees who answered.
	///	</summary>
	[ApiController]
	[Authorize]
	public class AvailabilityController : ControllerBase
	{
		//	What the browser of a guest sends to show an answer is its own
		private const string KeyHeader = "X-Answer-Key";

		private readonly RealmForgeDbContext _context;
		private readonly AvailabilityDesk _desk;

		public AvailabilityController(RealmForgeDbContext context, AvailabilityDesk desk)
		{
			_context = context;
			_desk = desk;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		// ----- In the campaign -----

		//	GET: api/campaigns/{campaignId}/availability — 204 when nothing is asked
		[HttpGet("api/campaigns/{campaignId:guid}/availability")]
		public async Task<ActionResult<CampaignAvailabilityDto>> Get(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			return await FindAsync(campaignId) is { } search ? Ok(await ToDtoAsync(search)) : NoContent();
		}

		//	PUT: api/campaigns/{campaignId}/availability — the period and the deadline; a new period starts over, same link
		[HttpPut("api/campaigns/{campaignId:guid}/availability")]
		public async Task<ActionResult<CampaignAvailabilityDto>> Start(Guid campaignId, [FromBody] StartAvailabilityDto dto)
		{
			if (await RefuseAsync(campaignId) is { } refused)
			{
				return refused;
			}
			var now = DateTimeOffset.UtcNow;
			if (!AvailabilityRules.CanAsk(dto.StartsOn, dto.Monthly, DateOnly.FromDateTime(now.UtcDateTime)))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The period must be a week from Monday or a month from its first day, not over yet.");
			}
			//	To the minute, and not after the end of the period (some zone may still be in it)
			if (dto.DueAt is { } due && (due <= now || due > new DateTimeOffset(AvailabilityRules.EndOf(dto.StartsOn, dto.Monthly).AddDays(2), TimeOnly.MinValue, TimeSpan.Zero)))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The deadline must be in the future and before the period ends.");
			}

			var search = await FindAsync(campaignId);
			var isNew = search is null || search.SessionId is not null || search.Monthly != dto.Monthly || search.StartsOn != dto.StartsOn;
			if (search is null)
			{
				search = new CampaignAvailability
				{
					CampaignId = campaignId,
					Campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId),
					Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(10)).ToLowerInvariant()
				};
				_context.CampaignAvailabilities.Add(search);
			}
			if (isNew)
			{
				//	The people stay, so that who is missing is known; their times were for the other period
				foreach (var answer in search.Answers)
				{
					answer.Answered = false;
					answer.Days = "{}";
				}
				(search.Monthly, search.StartsOn, search.SessionId, search.StartedAt, search.NudgedAt) = (dto.Monthly, dto.StartsOn, null, now, null);
				search.Reminded = AvailabilityReminders.None;
			}
			search.DueAt = dto.DueAt?.ToUniversalTime();
			//	The deadline is told now: the reminders whose moment has already come are not needed
			search.Reminded = (search.Reminded & AvailabilityReminders.Complete) | AvailabilityRules.Covered(search.DueAt, now);
			await _context.SaveChangesAsync();
			if (isNew)
			{
				await _desk.OpenedAsync(search, UserId);
			}
			return Ok(await ToDtoAsync(search));
		}

		//	POST: api/campaigns/{campaignId}/availability/remind — whoever is missing, now
		[HttpPost("api/campaigns/{campaignId:guid}/availability/remind")]
		public async Task<ActionResult<CampaignAvailabilityDto>> Remind(Guid campaignId)
		{
			if (await RefuseAsync(campaignId) is { } refused)
			{
				return refused;
			}
			if (await FindAsync(campaignId) is not { } search)
			{
				return NotFound();
			}
			var now = DateTimeOffset.UtcNow;
			if (await ClosedAsync(search))
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "closed");
			}
			if (search.NudgedAt is { } last && now - last < AvailabilityRules.NudgeEvery)
			{
				return Problem(statusCode: StatusCodes.Status429TooManyRequests, title: "They were reminded a moment ago.");
			}
			search.NudgedAt = now;
			await _context.SaveChangesAsync();
			await _desk.RemindAsync(search);
			return Ok(await ToDtoAsync(search));
		}

		//	PUT: api/campaigns/{campaignId}/availability/session/{sessionId} — the date is chosen
		[HttpPut("api/campaigns/{campaignId:guid}/availability/session/{sessionId:guid}")]
		public async Task<ActionResult<CampaignAvailabilityDto>> Choose(Guid campaignId, Guid sessionId)
		{
			if (await RefuseAsync(campaignId) is { } refused)
			{
				return refused;
			}
			if (await FindAsync(campaignId) is not { } search || !await _context.CampaignSessions.AnyAsync(s => s.Id == sessionId && s.CampaignId == campaignId))
			{
				return NotFound();
			}
			search.SessionId = sessionId;
			await _context.SaveChangesAsync();
			return Ok(await ToDtoAsync(search));
		}

		//	DELETE: api/campaigns/{campaignId}/availability/people/{answerId} — a guest who no longer plays
		[HttpDelete("api/campaigns/{campaignId:guid}/availability/people/{answerId:guid}")]
		public async Task<ActionResult<CampaignAvailabilityDto>> RemoveGuest(Guid campaignId, Guid answerId)
		{
			if (await RefuseAsync(campaignId) is { } refused)
			{
				return refused;
			}
			if (await FindAsync(campaignId) is not { } search)
			{
				return NotFound();
			}
			if (search.Answers.FirstOrDefault(a => a.Id == answerId && a.UserId is null) is { } guest)
			{
				search.Answers.Remove(guest);
				_context.CampaignAvailabilityAnswers.Remove(guest);
				await _context.SaveChangesAsync();
			}
			return Ok(await ToDtoAsync(search));
		}

		//	DELETE: api/campaigns/{campaignId}/availability — with its answers: the link stops working
		[HttpDelete("api/campaigns/{campaignId:guid}/availability")]
		public async Task<IActionResult> Delete(Guid campaignId)
		{
			if (await RefuseAsync(campaignId) is { } refused)
			{
				return refused;
			}
			if (await FindAsync(campaignId) is { } search)
			{
				_context.CampaignAvailabilities.Remove(search);
				await _context.SaveChangesAsync();
			}
			return NoContent();
		}

		// ----- Behind the link -----

		//	GET: api/availability/{token}
		[HttpGet("api/availability/{token}")]
		[AllowAnonymous]
		public async Task<ActionResult<AvailabilityLinkDto>> Open(string token) =>
			await FindAsync(token) is { } search ? Ok(await ToLinkAsync(search)) : NotFound();

		//	PUT: api/availability/{token} — 409 "closed" after the deadline, "period" when another one is asked about now,
		//	"name" when someone else already answered with that name
		[HttpPut("api/availability/{token}")]
		[AllowAnonymous]
		[EnableRateLimiting(Program.AnswerRateLimit)]
		[RequestSizeLimit(64 * 1024)]
		public async Task<ActionResult<AvailabilityLinkDto>> Answer(string token, [FromBody] SaveAvailabilityDto dto)
		{
			if (await FindAsync(token) is not { } search)
			{
				return NotFound();
			}
			if (search.Monthly != dto.Monthly || search.StartsOn != dto.StartsOn)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "period");
			}
			if (await ClosedAsync(search))
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "closed");
			}
			if (AvailabilityRules.Clean(dto.Days, search.StartsOn, search.Monthly) is not { } days || dto.Offset is < -900 or > 900)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The times are not valid.");
			}

			var member = await IsMemberAsync(search);
			var answer = Mine(search, member);
			var people = await _desk.PeopleAsync(search);
			if (!member)
			{
				var key = Key;
				if (key is null || AvailabilityRules.CleanName(dto.Name) is not { } name)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A name is needed.");
				}
				//	The name of someone who already answered from elsewhere is not taken from them
				if (search.Answers.Any(a => a != answer && a.UserId is null && AvailabilityDesk.Same(a.Name, name))
					|| people.Any(p => p.UserId is not null && p.Answer != answer && p.Answered && AvailabilityDesk.Same(p.Name, name)))
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: "name");
				}
				if (answer is null && search.Answers.Count(a => a.UserId is null) >= AvailabilityRules.MaxGuests)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Too many people answered.");
				}
				answer ??= Add(search, new CampaignAvailabilityAnswer { CampaignId = search.CampaignId, Key = key });
				answer.Name = name;
			}
			else
			{
				answer ??= Add(search, new CampaignAvailabilityAnswer { CampaignId = search.CampaignId, UserId = UserId });
			}
			(answer.Answered, answer.Days, answer.Offset, answer.UpdatedAt) = (true, AvailabilityRules.Write(days), dto.Offset, DateTimeOffset.UtcNow);

			//	The last one: the masters are told once
			var complete = !search.Reminded.HasFlag(AvailabilityReminders.Complete) && (await _desk.PeopleAsync(search)).All(p => p.Answered);
			if (complete)
			{
				search.Reminded |= AvailabilityReminders.Complete;
			}
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateException)
			{
				//	The first answer of the same account from two devices at once: the other one is there, this one tries again
				return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "busy");
			}
			if (complete)
			{
				await _desk.ReadyAsync(search);
			}
			return Ok(await ToLinkAsync(search));
		}

		private CampaignAvailabilityAnswer Add(CampaignAvailability search, CampaignAvailabilityAnswer answer)
		{
			_context.CampaignAvailabilityAnswers.Add(answer);
			if (!search.Answers.Contains(answer))
			{
				search.Answers.Add(answer);
			}
			return answer;
		}

		//	A random text made by the browser of a guest, long enough not to be guessed
		private string? Key => Request.Headers[KeyHeader].ToString() is { Length: >= 24 and <= 64 } key && key.All(char.IsAsciiLetterOrDigit) ? key : null;

		private Task<CampaignAvailability?> FindAsync(Guid campaignId) =>
			_context.CampaignAvailabilities.Include(a => a.Campaign).Include(a => a.Answers).FirstOrDefaultAsync(a => a.CampaignId == campaignId);

		private async Task<CampaignAvailability?> FindAsync(string token) => token.Length is 0 or > 32 ? null
			: await _context.CampaignAvailabilities.Include(a => a.Campaign).Include(a => a.Answers).FirstOrDefaultAsync(a => a.Token == token);

		private async Task<ActionResult?> RefuseAsync(Guid campaignId) => await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role ? NotFound()
			: SessionRules.CanManageSessions(role) ? null : Forbid();

		private async Task<bool> IsMemberAsync(CampaignAvailability search) =>
			UserId.Length > 0 && await CampaignAccess.RoleAsync(_context, search.CampaignId, UserId) is not null;

		private CampaignAvailabilityAnswer? Mine(CampaignAvailability search, bool member) => member
			? search.Answers.FirstOrDefault(a => a.UserId == UserId)
			: Key is { } key ? search.Answers.FirstOrDefault(a => a.UserId is null && a.Key == key) : null;

		private async Task<bool> ClosedAsync(CampaignAvailability search) =>
			search.DueAt <= DateTimeOffset.UtcNow || await _desk.ChosenAsync(search) is not null;

		private async Task<CampaignAvailabilityDto> ToDtoAsync(CampaignAvailability search)
		{
			var people = await _desk.PeopleAsync(search);
			var chosen = await _desk.ChosenAsync(search);
			return new CampaignAvailabilityDto(search.Token, search.Monthly, search.StartsOn, search.DueAt, chosen is not null || search.DueAt <= DateTimeOffset.UtcNow, chosen,
				people.Any(p => p.UserId == UserId && p.Answered), search.NudgedAt, people.Select(p => p.ToDto()).ToList());
		}

		private async Task<AvailabilityLinkDto> ToLinkAsync(CampaignAvailability search)
		{
			var people = await _desk.PeopleAsync(search);
			var chosen = await _desk.ChosenAsync(search);
			var role = UserId.Length > 0 ? await CampaignAccess.RoleAsync(_context, search.CampaignId, UserId) : null;
			var runs = role is { } r && SessionRules.CanManageSessions(r);
			//	A member whose name was answered from a device without the account finds those times, and can change them
			var me = role is null ? Mine(search, false) : people.FirstOrDefault(p => p.UserId == UserId)?.Answer;
			var name = role is null ? me?.Name : people.FirstOrDefault(p => p.UserId == UserId)?.Name;
			return new AvailabilityLinkDto(
				role is null ? null : search.CampaignId,
				search.Campaign.Name,
				runs,
				search.Monthly,
				search.StartsOn,
				search.DueAt,
				chosen is not null || search.DueAt <= DateTimeOffset.UtcNow,
				chosen,
				new MyAvailabilityDto(name, role is not null, me is { Answered: true }, AvailabilityRules.Read(me?.Days)),
				people.Select(p => runs ? p.ToDto() : p.ToDto() with { Id = null }).ToList(),
				runs ? people.Where(p => p.Answered).Select(p => new AvailabilityAnswerDto(p.Name, p.Answer!.Offset, AvailabilityRules.Read(p.Answer.Days))).ToList() : null);
		}
	}
}
