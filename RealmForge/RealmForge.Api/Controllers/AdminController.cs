using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Achievements;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Email;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Identity;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Administration (only the accounts listed in "Auth:AdminEmails"): figures of the site, the accounts (suspend,
	///	reactivate, delete with the same rules as the deletion by the person) and the moderation of the Homebrew
	///	(visibility; editing and deleting go through the ordinary pages, where administrators may change anything).
	///	</summary>
	[ApiController]
	[Route("api/admin")]
	[Authorize]
	public class AdminController : ControllerBase
	{
		//	A suspension longer than this is "until reactivated"
		public const int MaxLockDays = 3650;

		private readonly RealmForgeDbContext _context;
		private readonly UserManager<ApplicationUser> _users;
		private readonly ContentAccess _access;
		private readonly HomebrewLookup _homebrew;

		public AdminController(RealmForgeDbContext context, UserManager<ApplicationUser> users, ContentAccess access, HomebrewLookup homebrew)
		{
			_context = context;
			_users = users;
			_access = access;
			_homebrew = homebrew;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/admin/stats
		[HttpGet("stats")]
		public async Task<ActionResult<AdminStatsDto>> GetStats()
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var now = DateTimeOffset.UtcNow;
			var homebrew = (await _homebrew.AllAsync(LanguageCode.En)).ToList();
			return Ok(new AdminStatsDto(
				await _context.Users.CountAsync(u => u.GuestUntil == null),
				await _context.Users.CountAsync(u => u.EmailConfirmed),
				await _context.Users.CountAsync(u => u.LockoutEnd != null && u.LockoutEnd > now),
				await _context.Characters.CountAsync(),
				await _context.Campaigns.CountAsync(),
				homebrew.Count,
				homebrew.Count(h => h.Visibility == ContentVisibility.Public),
				await _context.Users.CountAsync(u => u.GuestUntil != null)));
		}

		//	GET: api/admin/users?q=… — newest first, filtered by e-mail or nickname
		[HttpGet("users")]
		public async Task<ActionResult<List<AdminUserDto>>> GetUsers([FromQuery] string? q)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var query = _context.Users.AsNoTracking().Where(u => u.GuestUntil == null);
			if (q?.Trim() is { Length: > 0 } text)
			{
				var pattern = "%" + text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
				query = query.Where(u => EF.Functions.ILike(u.Email ?? string.Empty, pattern) || EF.Functions.ILike(u.Nickname ?? string.Empty, pattern));
			}
			var users = await query.OrderByDescending(u => u.RegisteredAt).Take(200).ToListAsync();
			var ids = users.Select(u => u.Id).ToList();

			var characters = await _context.Characters.Where(c => ids.Contains(c.OwnerId)).GroupBy(c => c.OwnerId)
				.Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
			var campaigns = await _context.CampaignMembers.Where(m => ids.Contains(m.UserId)).GroupBy(m => m.UserId)
				.Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
			var homebrew = (await _homebrew.AllAsync(LanguageCode.En)).Where(h => h.AuthorId is not null)
				.GroupBy(h => h.AuthorId!).ToDictionary(g => g.Key, g => g.Count());

			var now = DateTimeOffset.UtcNow;
			return Ok(users.Select(u => new AdminUserDto(
				u.Id,
				u.Email ?? u.UserName ?? string.Empty,
				u.Nickname,
				u.EmailConfirmed,
				u.RegisteredAt,
				u.LockoutEnd is { } end && end > now ? end : null,
				_access.IsAdmin(u.Email, u.EmailConfirmed),
				u.Id == UserId,
				characters.GetValueOrDefault(u.Id),
				homebrew.GetValueOrDefault(u.Id),
				campaigns.GetValueOrDefault(u.Id))).ToList());
		}

		//	PUT: api/admin/users/{id}/lock — suspends the sign-in for some days (0 reactivates); never oneself or an administrator
		[HttpPut("users/{id}/lock")]
		public async Task<IActionResult> Lock(string id, [FromBody] AdminLockDto dto, [FromServices] AccountNotices notices)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var user = await _users.FindByIdAsync(id);
			if (user is null)
			{
				return NotFound();
			}
			if (user.Id == UserId || _access.IsAdmin(user.Email, user.EmailConfirmed))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "An administrator cannot be suspended.");
			}
			if (dto.Days < 0 || dto.Days > MaxLockDays)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"From 0 to {MaxLockDays} days.");
			}
			var wasLocked = await _users.IsLockedOutAsync(user);
			var until = DateTimeOffset.UtcNow.AddDays(dto.Days);
			await _users.SetLockoutEnabledAsync(user, true);
			await _users.SetLockoutEndDateAsync(user, dto.Days == 0 ? null : until);
			if (dto.Days > 0)
			{
				//	The sessions already open can no longer be renewed
				await _users.UpdateSecurityStampAsync(user);
			}
			else
			{
				await _users.ResetAccessFailedCountAsync(user);
			}

			//	The person is told by e-mail (a reactivation only when the account was blocked)
			if (user.Email is { Length: > 0 } email)
			{
				if (dto.Days > 0)
				{
					await notices.SuspendedAsync(email, until);
				}
				else if (wasLocked)
				{
					await notices.ReactivatedAsync(email);
				}
			}
			return NoContent();
		}

		//	GET: api/admin/users/{id}/achievements — every achievement of the person, the hidden ones too
		[HttpGet("users/{id}/achievements")]
		public async Task<ActionResult<List<AchievementDto>>> GetAchievements(string id, [FromServices] AchievementService achievements)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			if (await _users.FindByIdAsync(id) is null)
			{
				return NotFound();
			}
			return Ok(await achievements.ListAsync(id, all: true));
		}

		//	PUT: api/admin/users/{id}/achievements/{key} — gives the achievement and its die
		[HttpPut("users/{id}/achievements/{key}")]
		public Task<IActionResult> GrantAchievement(string id, string key, [FromServices] AchievementService achievements) =>
			ChangeAchievementAsync(id, key, grant: true, achievements);

		//	DELETE: api/admin/users/{id}/achievements/{key} — takes the achievement and its die back
		[HttpDelete("users/{id}/achievements/{key}")]
		public Task<IActionResult> RevokeAchievement(string id, string key, [FromServices] AchievementService achievements) =>
			ChangeAchievementAsync(id, key, grant: false, achievements);

		private async Task<IActionResult> ChangeAchievementAsync(string id, string key, bool grant, AchievementService achievements)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			if (global::RealmForge.Shared.Dice.Achievements.Find(key) is not { } achievement || await _users.FindByIdAsync(id) is null)
			{
				return NotFound();
			}
			if (grant)
			{
				await achievements.GrantAsync(id, achievement, UserId);
			}
			else
			{
				await achievements.RevokeAsync(id, achievement, UserId);
			}
			return NoContent();
		}

		//	GET: api/admin/users/{id}/frames — the frames for the tokens of the person, the locked ones too
		[HttpGet("users/{id}/frames")]
		public async Task<ActionResult<List<AdminFrameDto>>> GetFrames(string id, [FromServices] TokenFrameService frames)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			return await _users.FindByIdAsync(id) is null ? NotFound() : Ok(await frames.ListForAdminAsync(id));
		}

		//	PUT: api/admin/users/{id}/frames/{frame} — gives the frame, with or without its trophy
		[HttpPut("users/{id}/frames/{frame}")]
		public Task<IActionResult> GrantFrame(string id, string frame, [FromServices] TokenFrameService frames) => ChangeFrameAsync(id, frame, grant: true, frames);

		//	DELETE: api/admin/users/{id}/frames/{frame} — takes the frame back (its trophy stays)
		[HttpDelete("users/{id}/frames/{frame}")]
		public Task<IActionResult> RevokeFrame(string id, string frame, [FromServices] TokenFrameService frames) => ChangeFrameAsync(id, frame, grant: false, frames);

		private async Task<IActionResult> ChangeFrameAsync(string id, string frame, bool grant, TokenFrameService frames)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			if (!global::RealmForge.Shared.Campaigns.TokenFrames.IsKnown(frame) || await _users.FindByIdAsync(id) is null)
			{
				return NotFound();
			}
			await frames.DecideAsync(id, frame, grant, UserId);
			return NoContent();
		}

		//	DELETE: api/admin/users/{id} — the account and its data, as when the person deletes it
		[HttpDelete("users/{id}")]
		public async Task<ActionResult<AccountDeletedDto>> DeleteUser(string id, [FromServices] AccountDeletion deletion, [FromServices] AccountNotices notices)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var user = await _users.FindByIdAsync(id);
			if (user is null)
			{
				return NotFound();
			}
			if (user.Id == UserId || _access.IsAdmin(user.Email, user.EmailConfirmed))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "An administrator cannot be deleted here.");
			}
			var email = user.Email;
			var outcome = await deletion.RemoveDataAsync(user.Id);
			var result = await _users.DeleteAsync(user);
			if (!result.Succeeded)
			{
				return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "The account could not be deleted.");
			}
			if (email is { Length: > 0 })
			{
				await notices.DeletedAsync(email, byAdministrator: true);
			}
			return Ok(new AccountDeletedDto(outcome.Characters, outcome.HomebrewDeleted, outcome.HomebrewKept, outcome.CampaignsDeleted, outcome.CampaignsHandedOver));
		}

		//	GET: api/admin/homebrew?visibility=0&q=… — every Homebrew entry (public ones by default), newest authors' names
		[HttpGet("homebrew")]
		public async Task<ActionResult<List<AdminHomebrewDto>>> GetHomebrew([FromQuery] ContentVisibility? visibility, [FromQuery] string? q,
			[FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var entries = (await _homebrew.AllAsync(lang))
				.Where(e => visibility is null || e.Visibility == visibility)
				.Where(e => q is not { Length: > 0 } || e.Name.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase))
				.ToList();
			var ids = entries.Select(e => e.Id).ToList();
			var shares = await _context.ContentShares.Where(s => ids.Contains(s.EntityId)).GroupBy(s => s.EntityId)
				.Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
			var campaigns = await _context.CampaignContents.Where(c => ids.Contains(c.EntityId)).GroupBy(c => c.EntityId)
				.Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
			var names = await PublicNames.LoadAsync(_context, entries.Select(e => e.AuthorId));
			return Ok(entries
				.OrderBy(e => e.Kind).ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase)
				.Select(e => new AdminHomebrewDto(e.Id, e.Kind, e.Name, e.Link, e.Ruleset, e.Visibility, e.AuthorId,
					e.AuthorId is null ? string.Empty : names.GetValueOrDefault(e.AuthorId, "•••"),
					shares.GetValueOrDefault(e.Id), campaigns.GetValueOrDefault(e.Id)))
				.ToList());
		}

		//	PUT: api/admin/homebrew/{id}/visibility — e.g. takes an inappropriate public entry out of the lists
		[HttpPut("homebrew/{id:guid}/visibility")]
		public async Task<IActionResult> SetVisibility(Guid id, [FromBody] AdminVisibilityDto dto)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			if (!Enum.IsDefined(dto.Visibility))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown visibility.");
			}
			var entity = await _homebrew.FindEntityAsync(id);
			if (entity is null)
			{
				return NotFound();
			}
			entity.Visibility = dto.Visibility;
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}
