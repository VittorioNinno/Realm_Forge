using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Sessions of a campaign: masters and co-masters plan them (date, plan for the players, their own notes) and write
	///	the recap; every member reads them, without the masters' notes. Non-members get 404, like the campaign itself.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/sessions")]
	[Authorize]
	public class SessionsController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;
		private readonly SessionAnnouncer _announcer;

		public SessionsController(RealmForgeDbContext context, SessionAnnouncer announcer)
		{
			_context = context;
			_announcer = announcer;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/campaigns/{campaignId}/sessions — newest first
		[HttpGet]
		public async Task<ActionResult<List<CampaignSessionDto>>> GetSessions(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var rows = await _context.CampaignSessions.AsNoTracking()
				.Where(s => s.CampaignId == campaignId)
				.OrderByDescending(s => s.Number)
				.ToListAsync();
			var names = await PublicNames.LoadAsync(_context, rows.Select(s => s.UpdatedById));
			return Ok(rows.Select(s => ToDto(s, role, names)).ToList());
		}

		//	POST: api/campaigns/{campaignId}/sessions — the next number
		[HttpPost]
		public async Task<ActionResult<CampaignSessionDto>> AddSession(Guid campaignId, [FromBody] SaveCampaignSessionDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!SessionRules.CanManageSessions(role))
			{
				return Forbid();
			}
			if (Validate(dto) is { } error)
			{
				return error;
			}
			var count = await _context.CampaignSessions.CountAsync(s => s.CampaignId == campaignId);
			if (count >= SessionRules.MaxSessions)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {SessionRules.MaxSessions} sessions per campaign.");
			}
			var number = count == 0 ? 1 : await _context.CampaignSessions.Where(s => s.CampaignId == campaignId).MaxAsync(s => s.Number) + 1;
			var session = new CampaignSession { CampaignId = campaignId, Number = number };
			Apply(session, dto);
			_context.CampaignSessions.Add(session);
			var campaign = await TouchAsync(campaignId);
			await _context.SaveChangesAsync();
			await TellAsync(campaign, session, null, CampaignSessionStatus.Planned);
			var names = await PublicNames.LoadAsync(_context, new[] { UserId });
			return Ok(ToDto(session, role, names));
		}

		//	PUT: api/campaigns/{campaignId}/sessions/{id}
		[HttpPut("{id:guid}")]
		public async Task<ActionResult<CampaignSessionDto>> UpdateSession(Guid campaignId, Guid id, [FromBody] SaveCampaignSessionDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var session = await _context.CampaignSessions.FirstOrDefaultAsync(s => s.Id == id && s.CampaignId == campaignId);
			if (session is null)
			{
				return NotFound();
			}
			if (!SessionRules.CanManageSessions(role))
			{
				return Forbid();
			}
			if (Validate(dto) is { } error)
			{
				return error;
			}
			var (oldAt, oldStatus) = (session.ScheduledAt, session.Status);
			Apply(session, dto);
			var campaign = await TouchAsync(campaignId);
			await _context.SaveChangesAsync();
			await TellAsync(campaign, session, oldAt, oldStatus);
			var names = await PublicNames.LoadAsync(_context, new[] { UserId });
			return Ok(ToDto(session, role, names));
		}

		//	DELETE: api/campaigns/{campaignId}/sessions/{id}
		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> DeleteSession(Guid campaignId, Guid id)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var session = await _context.CampaignSessions.FirstOrDefaultAsync(s => s.Id == id && s.CampaignId == campaignId);
			if (session is null)
			{
				return NotFound();
			}
			if (!SessionRules.CanManageSessions(role))
			{
				return Forbid();
			}
			_context.CampaignSessions.Remove(session);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	GET: api/campaigns/{campaignId}/sessions/{id}/summary?from=&to=&tz=Europe/Rome&lang=2 — the draft recap from the
		//	table, for the masters. Without a span: the session's date (from two hours before to twelve after), or the last
		//	twelve hours
		[HttpGet("{id:guid}/summary")]
		public async Task<ActionResult<SessionSummaryDto>> Summary(Guid campaignId, Guid id, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to,
			[FromQuery] string? tz, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var session = await _context.CampaignSessions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id && s.CampaignId == campaignId);
			if (session is null)
			{
				return NotFound();
			}
			if (!SessionRules.CanManageSessions(role))
			{
				return Forbid();
			}

			var now = DateTimeOffset.UtcNow;
			var end = to ?? (session.ScheduledAt is { } at && at < now ? Min(at.AddHours(12), now) : now);
			var start = from ?? (session.ScheduledAt is { } at2 && at2 < now ? at2.AddHours(-2) : end.AddHours(-12));
			if (end <= start || end - start > TimeSpan.FromDays(2))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The span must end after it starts and last two days at most.");
			}

			var rolls = await _context.CampaignRolls.AsNoTracking()
				.Where(r => r.CampaignId == campaignId && r.CreatedAt >= start && r.CreatedAt <= end).ToListAsync();
			var encounters = await _context.CampaignEncounters.AsNoTracking()
				.Where(e => e.CampaignId == campaignId && e.UpdatedAt >= start && e.UpdatedAt <= end.AddHours(1)).ToListAsync();
			var loot = await _context.CampaignLoot.AsNoTracking()
				.Where(l => l.CampaignId == campaignId && l.CreatedAt >= start && l.CreatedAt <= end).ToListAsync();
			var journal = await _context.CampaignNotes.AsNoTracking()
				.Where(n => n.CampaignId == campaignId && n.Kind == CampaignNoteKind.Journal && n.UpdatedAt >= start && n.UpdatedAt <= end.AddHours(1)).ToListAsync();

			var shots = await _context.CampaignSessionSnapshots.AsNoTracking().Where(s => s.SessionId == id)
				.Select(s => new SnapshotInfo(s.Id, s.SessionId, s.AuthorId, s.Caption, s.CreatedAt)).ToListAsync();

			var zone = await ZoneAsync(tz);
			var markdown = RealmForge.Api.Campaigns.SessionSummary.Write(session, start, end, zone, lang, rolls, encounters, loot, journal, SessionSnapshots.RecapLines(shots, id, lang));
			return Ok(new SessionSummaryDto(markdown, start, end, rolls.Count(r => !r.Hidden), encounters.Count(e => e.Status != EncounterStatus.Planned || e.Round > 0)));
		}

		private static DateTimeOffset Min(DateTimeOffset a, DateTimeOffset b) => a < b ? a : b;

		//	The time zone asked for, else the one the account last gave (the dice stats keep it), else UTC
		private async Task<TimeZoneInfo> ZoneAsync(string? tz)
		{
			foreach (var id in new[] { tz, await _context.UserDiceStats.Where(s => s.UserId == UserId).Select(s => s.TimeZone).FirstOrDefaultAsync() })
			{
				if (!string.IsNullOrWhiteSpace(id) && TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone))
				{
					return zone;
				}
			}
			return TimeZoneInfo.Utc;
		}

		private void Apply(CampaignSession session, SaveCampaignSessionDto dto)
		{
			session.Title = dto.Title.Trim();
			if (session.ScheduledAt != dto.ScheduledAt?.ToUniversalTime() || session.Status != dto.Status)
			{
				//	A new date is told at once: the reminders whose moment has already come are not needed
				session.Reminded = SessionNotices.Covered(dto.ScheduledAt, DateTimeOffset.UtcNow);
			}
			session.ScheduledAt = dto.ScheduledAt?.ToUniversalTime();
			session.Status = dto.Status;
			session.Plan = dto.Plan.Trim();
			session.Recap = dto.Recap.Trim();
			session.MasterNotes = dto.MasterNotes.Trim();
			session.UpdatedById = UserId;
			session.UpdatedAt = DateTimeOffset.UtcNow;
		}

		private static CampaignSessionDto ToDto(CampaignSession s, CampaignRole role, Dictionary<string, string> names) =>
			new(s.Id, s.Number, s.Title, s.ScheduledAt, s.Status, s.Plan, s.Recap,
				SessionRules.CanSeeMasterNotes(role) ? s.MasterNotes : null,
				names.GetValueOrDefault(s.UpdatedById, "•••"), s.UpdatedAt, SessionRules.CanManageSessions(role));

		private ActionResult? Validate(SaveCampaignSessionDto dto)
		{
			dto.Title ??= string.Empty;
			dto.Plan ??= string.Empty;
			dto.Recap ??= string.Empty;
			dto.MasterNotes ??= string.Empty;
			if (dto.Title.Trim().Length > 120 || dto.Plan.Length > 8000 || dto.Recap.Length > 8000 || dto.MasterNotes.Length > 8000)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The session is too long.");
			}
			if (!Enum.IsDefined(dto.Status))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown session status.");
			}
			if (dto.ScheduledAt is { } at && (at.Year < 2000 || at.Year > 2200))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Date out of range.");
			}
			return null;
		}

		private async Task<Campaign?> TouchAsync(Guid campaignId)
		{
			var campaign = await _context.Campaigns.FirstOrDefaultAsync(c => c.Id == campaignId);
			if (campaign is not null)
			{
				campaign.UpdatedAt = DateTimeOffset.UtcNow;
			}
			return campaign;
		}

		//	The members told about a date set, moved or called off
		private async Task TellAsync(Campaign? campaign, CampaignSession session, DateTimeOffset? oldAt, CampaignSessionStatus oldStatus)
		{
			var news = SessionNotices.News(oldAt, oldStatus, session.ScheduledAt, session.Status, DateTimeOffset.UtcNow);
			if (campaign is not null && news != SessionNews.None && (news == SessionNews.Cancelled ? oldAt : session.ScheduledAt) is { } at)
			{
				await _announcer.NewsAsync(campaign, session, at, news, UserId);
			}
		}

		//	GET: api/campaigns/{campaignId}/sessions/discord — whether a Discord channel is told about the sessions (masters)
		[HttpGet("discord")]
		public async Task<ActionResult<DiscordChannelDto>> GetDiscord(Guid campaignId) =>
			await ManagedAsync(campaignId) is { } campaign ? Ok(new DiscordChannelDto(campaign.DiscordWebhook is not null, campaign.DiscordLanguage)) : NotFound();

		//	PUT: api/campaigns/{campaignId}/sessions/discord — the channel, kept only when a first message gets there
		[HttpPut("discord")]
		public async Task<ActionResult<DiscordChannelDto>> SaveDiscord(Guid campaignId, [FromBody] SaveDiscordChannelDto dto)
		{
			if (await ManagedAsync(campaignId) is not { } campaign)
			{
				return NotFound();
			}
			if (!Enum.IsDefined(dto.Language) || (dto.Url is null && campaign.DiscordWebhook is null) || (dto.Url is not null && !DiscordWebhook.IsValid(dto.Url.Trim())))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not the webhook of a Discord channel.");
			}
			if (dto.Url?.Trim() is { } url)
			{
				if (!await _announcer.TestAsync(campaign, url, dto.Language))
				{
					return Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Discord did not accept the message.");
				}
				campaign.DiscordWebhook = url;
			}
			campaign.DiscordLanguage = dto.Language;
			await _context.SaveChangesAsync();
			return Ok(new DiscordChannelDto(true, campaign.DiscordLanguage));
		}

		//	DELETE: api/campaigns/{campaignId}/sessions/discord — the channel is not told any more
		[HttpDelete("discord")]
		public async Task<IActionResult> RemoveDiscord(Guid campaignId)
		{
			if (await ManagedAsync(campaignId) is not { } campaign)
			{
				return NotFound();
			}
			campaign.DiscordWebhook = null;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	The campaign, when the account runs it
		private async Task<Campaign?> ManagedAsync(Guid campaignId) =>
			await CampaignAccess.RoleAsync(_context, campaignId, UserId) is { } role && SessionRules.CanManageSessions(role)
				? await _context.Campaigns.FirstOrDefaultAsync(c => c.Id == campaignId)
				: null;
	}

	///	<summary>
	///	Dice log of a campaign, shared by its members: rolls of the shared roller (rolled here, so nobody picks the numbers)
	///	and the rolls made on the sheets of the characters at the table. Masters and co-masters can roll behind the screen
	///	(hidden: seen by the masters and by whoever rolled). Only the last SessionRules.MaxRolls are kept.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/rolls")]
	[Authorize]
	public class RollsController : ControllerBase
	{
		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		private readonly RealmForgeDbContext _context;

		private readonly Realtime.TableSignals? _signals;

		///	<summary>A controller on the database, with the signals that wake the open tables.</summary>
		public RollsController(RealmForgeDbContext context, Realtime.TableSignals? signals = null)
		{
			_context = context;
			_signals = signals;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/campaigns/{campaignId}/rolls?after=… — newest first; with after only the rolls made since then; with
		//	wait the answer waits (up to 20 seconds) for a new roll, so the log of the table shows it at once. With all (an
		//	export) every roll kept, up to before when given
		[HttpGet]
		public async Task<ActionResult<List<CampaignRollDto>>> GetRolls(Guid campaignId, [FromQuery] DateTimeOffset? after, [FromQuery] bool wait = false,
			[FromQuery] bool all = false, [FromQuery] DateTimeOffset? before = null)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role);
			if (wait && after is { } waitFrom)
			{
				var from = waitFrom.ToUniversalTime();
				var until = DateTimeOffset.UtcNow.AddSeconds(20);
				var aborted = HttpContext.RequestAborted;
				try
				{
					while (DateTimeOffset.UtcNow < until
						&& !await _context.CampaignRolls.AsNoTracking().AnyAsync(r => r.CampaignId == campaignId && r.CreatedAt > from && (!r.Hidden || runs || r.UserId == UserId), aborted))
					{
						if (_signals is not null)
						{
							await _signals.WaitAsync(TimeSpan.FromSeconds(1), aborted);
						}
						else
						{
							await Task.Delay(1000, aborted);
						}
					}
				}
				catch (OperationCanceledException)
				{
					return Ok(new List<CampaignRollDto>());
				}
			}
			var query = _context.CampaignRolls.AsNoTracking()
				.Where(r => r.CampaignId == campaignId && (!r.Hidden || runs || r.UserId == UserId));
			if (after is { } since)
			{
				var utc = since.ToUniversalTime();
				query = query.Where(r => r.CreatedAt > utc);
			}
			if (before is { } until2)
			{
				var utc = until2.ToUniversalTime();
				query = query.Where(r => r.CreatedAt < utc);
			}
			var rows = await query.OrderByDescending(r => r.CreatedAt).Take(all ? SessionRules.MaxRolls : 100).ToListAsync();
			var masters = (await _context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == campaignId).ToListAsync())
				.Where(m => CampaignRules.RunsTheTable(m.Role)).Select(m => m.UserId).ToHashSet();
			return Ok(rows.Select(r => ToDto(r, masters.Contains(r.UserId))).ToList());
		}

		//	POST: api/campaigns/{campaignId}/rolls
		[HttpPost]
		public async Task<ActionResult<CampaignRollDto>> AddRoll(Guid campaignId, [FromBody] NewCampaignRollDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (dto.Hidden && !SessionRules.CanRollHidden(role))
			{
				return Forbid();
			}
			var label = dto.Label?.Trim() ?? string.Empty;
			var note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim();
			if (label.Length > 120 || (note?.Length ?? 0) > 200)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The label is too long.");
			}

			//	The roll keeps the colour of whoever made it and the name it is shown with
			var colors = await CampaignAccess.EnsureColorsAsync(_context, campaignId);
			var roll = new CampaignRoll
			{
				CampaignId = campaignId, UserId = UserId, Label = label, Note = note, Hidden = dto.Hidden,
				Color = colors.GetValueOrDefault(UserId, PlayerColors.Master)
			};
			if (dto.CharacterId is { } characterId)
			{
				//	A roll for a character of this table, by someone who can play it (the owner, a master, a co-master)
				var character = await _context.Characters.AsNoTracking()
					.Where(c => c.Id == characterId && _context.CampaignCharacters.Any(cc => cc.CampaignId == campaignId && cc.CharacterId == c.Id))
					.Select(c => new { c.Name, c.OwnerId })
					.FirstOrDefaultAsync();
				if (character is null)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The character is not at this table.");
				}
				//	...or by the player the master gave its token to
				if (!CampaignRules.CanEditCharacter(role, character.OwnerId == UserId)
					&& !await _context.CampaignTokens.AnyAsync(t => t.CharacterId == characterId && t.Map.CampaignId == campaignId && t.ControlledBy.Contains(UserId)))
				{
					return Forbid();
				}
				roll.CharacterId = characterId;
				roll.CharacterName = character.Name.Length > 100 ? character.Name[..100] : character.Name;
				roll.Roller = roll.CharacterName;
			}
			else
			{
				//	Without a character: the role for masters and co-masters, the nickname for a player
				var nickname = (await PublicNames.LoadAsync(_context, new[] { UserId })).GetValueOrDefault(UserId, "•••");
				roll.Roller = role switch
				{
					CampaignRole.Master => "Master",
					CampaignRole.CoMaster => "Co-master",
					_ => nickname.Length > 100 ? nickname[..100] : nickname
				};
			}

			if (dto.Dice is { Count: > 0 } dice)
			{
				//	Rolled on a sheet: the dice as they landed
				if (dice.Count > DiceNotation.MaxDice || dice.Any(d => d.Sides < 2 || d.Sides > DiceNotation.MaxSides || d.Value < 1 || d.Value > d.Sides)
					|| dto.Modifier is < -1000 or > 1000
					//	The coin of a creature has no character: a master's
					|| (dto.CharacterId is null && !(dto.Coin is not null && CampaignRules.RunsTheTable(role))))
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid dice.");
				}
				var kept = dice.Where(d => !d.Dropped).Sum(d => d.Value) + dto.Modifier;
				roll.Dice = JsonSerializer.Serialize(dice.Select(d => new RollDieDto(d.Sides, d.Value, d.Dropped)).ToList(), Json);
				roll.Modifier = dto.Modifier;
				//	The sheet stops a negative result at 0; any other total is the one of the dice
				roll.Total = kept < 0 && dto.Total == 0 ? 0 : kept;
				roll.Expression = Describe(dice, dto.Modifier);
				//	A coin tells one die
				roll.Coin = dto.Coin is { } coin && Enum.IsDefined(coin) && dice.Count == 1 ? (int)coin : null;
			}
			else
			{
				//	The shared roller: the server rolls the expression; a d20 test of a character whose Inspiration token is lit
				//	up gets its advantage and spends it
				var expression = dto.Expression;
				if (dto.CharacterId is { } inspiredId && await SpendInspirationAsync(campaignId, inspiredId, expression) is { } advantaged)
				{
					expression = advantaged;
					roll.Inspired = true;
				}
				if (!DiceNotation.TryParse(expression, out var parsed))
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid dice expression.");
				}
				var (rolled, total) = DiceNotation.Roll(parsed, sides => RealmForge.Shared.Rules.DiceRandom.Roll(sides));
				roll.Dice = JsonSerializer.Serialize(rolled.Select(d => new RollDieDto(d.Sides, d.Value, d.Dropped)).ToList(), Json);
				roll.Modifier = parsed.Modifier;
				roll.Total = total;
				roll.Expression = parsed.Text;
			}
			if (roll.Label.Length == 0)
			{
				roll.Label = roll.Expression;
			}

			_context.CampaignRolls.Add(roll);
			await _context.SaveChangesAsync();

			//	The log keeps the last rolls only
			var old = await _context.CampaignRolls.Where(r => r.CampaignId == campaignId)
				.OrderByDescending(r => r.CreatedAt).Skip(SessionRules.MaxRolls).ToListAsync();
			if (old.Count > 0)
			{
				_context.CampaignRolls.RemoveRange(old);
				await _context.SaveChangesAsync();
			}

			return Ok(ToDto(roll, CampaignRules.RunsTheTable(role)));
		}

		//	POST: api/campaigns/{campaignId}/rolls/secret — a risk the rules let the master roll in secret (a second Augury in a
		//	day): rolled here and kept with the master's hidden rolls; whoever cast the spell is told nothing
		[HttpPost("secret")]
		public async Task<IActionResult> AddSecretRisk(Guid campaignId, [FromBody] NewSecretRiskDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			static string? Short(string? text, int most) => string.IsNullOrWhiteSpace(text) ? null : text.Trim() is { } t && t.Length > most ? t[..most] : text.Trim();
			var character = await _context.Characters.AsNoTracking()
				.Where(c => c.Id == dto.CharacterId && _context.CampaignCharacters.Any(cc => cc.CampaignId == campaignId && cc.CharacterId == c.Id))
				.Select(c => new { c.Name, c.OwnerId })
				.FirstOrDefaultAsync();
			if (character is null || dto.Chance is < 1 or > 100 || Short(dto.Label, 120) is not { } label)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid risk.");
			}
			if (!CampaignRules.CanEditCharacter(role, character.OwnerId == UserId)
				&& !await _context.CampaignTokens.AnyAsync(t => t.CharacterId == dto.CharacterId && t.Map.CampaignId == campaignId && t.ControlledBy.Contains(UserId)))
			{
				return Forbid();
			}
			var master = await _context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == campaignId && m.Role == CampaignRole.Master).Select(m => m.UserId).FirstOrDefaultAsync();
			if (master is null)
			{
				return NotFound();
			}
			var value = RealmForge.Shared.Rules.DiceRandom.Roll(100);
			var broken = value <= dto.Chance;
			var name = character.Name.Length > 100 ? character.Name[..100] : character.Name;
			_context.CampaignRolls.Add(new CampaignRoll
			{
				CampaignId = campaignId, UserId = master, Label = label, Hidden = true, Color = PlayerColors.Master,
				CharacterId = dto.CharacterId, CharacterName = name, Roller = name,
				Dice = JsonSerializer.Serialize(new List<RollDieDto> { new(100, value) }, Json), Expression = "1d100", Total = value,
				Coin = (int)(broken ? CoinFace.Chaos : CoinFace.Calm),
				Note = Short(broken ? dto.Broken : dto.Calm, 200)
			});
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	The character's Inspiration token, if lit up and the expression a d20 test: spent on its sheet (saved with the roll),
		//	and its burst shown on the maps where the character stands. The expression with advantage, or null.
		private async Task<string?> SpendInspirationAsync(Guid campaignId, Guid characterId, string? expression)
		{
			var character = await _context.Characters.FirstOrDefaultAsync(c => c.Id == characterId);
			if (character is null)
			{
				return null;
			}
			var sheet = CharactersController.ReadSheet(character.Sheet);
			if (RealmForge.Shared.Characters.InspirationRules.SpendOnRoll(sheet, expression) is not { } advantaged)
			{
				return null;
			}
			var now = DateTimeOffset.UtcNow;
			character.Sheet = JsonSerializer.Serialize(sheet, CharactersController.Json);
			character.UpdatedAt = now;
			var tokens = await _context.CampaignTokens.Include(t => t.Map)
				.Where(t => t.CharacterId == characterId && t.Map.CampaignId == campaignId)
				.ToListAsync();
			foreach (var token in tokens)
			{
				token.Map.InspirationFromTokenId = token.Id;
				token.Map.InspirationToTokenId = null;
				token.Map.InspirationKind = (int)RealmForge.Shared.Characters.InspirationMove.Spent;
				token.Map.InspirationAt = token.Map.UpdatedAt = now;
			}
			return advantaged;
		}

		//	POST: api/campaigns/{campaignId}/rolls/{rollId}/reveal — a master shows a roll made behind the screen to the
		//	table: it comes back at the top of the log, for everyone
		[HttpPost("{rollId:guid}/reveal")]
		public async Task<ActionResult<CampaignRollDto>> RevealRoll(Guid campaignId, Guid rollId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!SessionRules.CanRollHidden(role))
			{
				return Forbid();
			}
			var roll = await _context.CampaignRolls.FirstOrDefaultAsync(r => r.Id == rollId && r.CampaignId == campaignId);
			if (roll is null)
			{
				return NotFound();
			}
			roll.Hidden = false;
			roll.CreatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(ToDto(roll, true));
		}

		//	DELETE: api/campaigns/{campaignId}/rolls — the master clears the log
		[HttpDelete]
		public async Task<IActionResult> ClearRolls(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!SessionRules.CanClearRolls(role))
			{
				return Forbid();
			}
			await _context.CampaignRolls.Where(r => r.CampaignId == campaignId).ExecuteDeleteAsync();
			return NoContent();
		}

		private CampaignRollDto ToDto(CampaignRoll r, bool byMaster) =>
			new(r.Id, r.Roller, r.Color, r.CharacterId is not null, r.Label, r.Expression, Read(r.Dice), r.Modifier, r.Total,
				r.Note, r.Hidden, r.UserId == UserId, r.CreatedAt, string.IsNullOrEmpty(r.UserId), byMaster, r.RandomTableId, r.Inspired, r.Damage, r.FinishingBlow, (CoinFace?)r.Coin);

		private static List<RollDieDto> Read(string json)
		{
			try
			{
				return JsonSerializer.Deserialize<List<RollDieDto>>(json, Json) ?? new List<RollDieDto>();
			}
			catch (JsonException)
			{
				return new List<RollDieDto>();
			}
		}

		//	"2d20kh1 + 5" from the dice of a sheet roll (advantage and disadvantage show as kept dice)
		private static string Describe(List<RollDieDto> dice, int modifier)
		{
			var groups = dice.GroupBy(d => d.Sides).Select(g =>
			{
				var dropped = g.Count(d => d.Dropped);
				var kept = g.Count() - dropped;
				var highest = dropped == 0 || g.Where(d => !d.Dropped).Min(d => d.Value) >= g.Where(d => d.Dropped).Max(d => d.Value);
				return new DiceGroup(g.Count(), g.Key, dropped > 0 ? kept : 0, highest);
			});
			var text = DiceNotation.Format(groups, modifier);
			return text.Length > 80 ? text[..80] : text;
		}
	}

	///	<summary>
	///	The role of the current account in a campaign, or null when it is not a member.
	///	</summary>
	internal static class CampaignAccess
	{
		///	<summary>The role of an account in a campaign; null when it is not a member.</summary>
		public static async Task<CampaignRole?> RoleAsync(RealmForgeDbContext context, Guid campaignId, string userId)
		{
			var role = await context.CampaignMembers.Where(m => m.CampaignId == campaignId && m.UserId == userId).Select(m => (CampaignRole?)m.Role).FirstOrDefaultAsync();
			//	The table screen of a master sees the table as the players do
			return role is { } r && CampaignRules.RunsTheTable(r) && global::RealmForge.Api.Campaigns.TableScreen.Party is not null ? CampaignRole.Player : role;
		}

		///	<summary>
		///	Gives a colour to the members who have none yet (members from before the colours, a restored campaign) and
		///	returns the colour shown for each member: orange for the masters.
		///	</summary>
		public static async Task<Dictionary<string, string>> EnsureColorsAsync(RealmForgeDbContext context, Guid campaignId)
		{
			var members = await context.CampaignMembers.Where(m => m.CampaignId == campaignId).OrderBy(m => m.JoinedAt).ToListAsync();
			var changed = false;
			foreach (var member in members.Where(m => string.IsNullOrEmpty(m.Color)))
			{
				member.Color = PlayerColors.Pick(members.Select(m => m.Color));
				changed = true;
			}
			if (changed)
			{
				await context.SaveChangesAsync();
			}
			return members.ToDictionary(m => m.UserId, m => PlayerColors.Of(m.Role, m.Color));
		}
	}
}
