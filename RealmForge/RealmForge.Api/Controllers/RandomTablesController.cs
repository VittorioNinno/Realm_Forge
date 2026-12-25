using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Localization;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Infrastructure.Persistence.Trash;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;
using RealmForge.Shared.Tables;
using RealmForge.Shared.Text;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Random tables: the Base ones written for RealmForge and the Homebrew ones (same rules as the other Homebrew: the
	///	author changes them, visibility and shares decide who reads them, collections share them with a campaign, deleted
	///	ones go to the bin). The server rolls them; in a campaign the roll goes to the table's dice log.
	///	</summary>
	[ApiController]
	[Route("api/random-tables")]
	public class RandomTablesController : ControllerBase
	{
		//	The most random tables an account can own
		public const int MaxTablesPerUser = 100;
		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		private readonly RealmForgeDbContext _context;
		private readonly ContentAccess _access;
		private readonly ShareService _shares;

		public RandomTablesController(RealmForgeDbContext context, ContentAccess access, ShareService shares)
		{
			_context = context;
			_access = access;
			_shares = shares;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/random-tables?lang=2&campaign=… — the tables listed for the user; with a campaign of the user also the
		//	ones its collections and shared Homebrew bring to it
		[HttpGet]
		public async Task<ActionResult<List<RandomTableResponseDto>>> GetTables([FromQuery] LanguageCode lang = LanguageCode.It, [FromQuery] Guid? campaign = null)
		{
			var tables = await ContentAccess.ListedFor(_context.RandomTables.AsNoTracking().Include(t => t.Translations), User, await _shares.SharedWithAsync(User)).ToListAsync();
			if (campaign is { } campaignId && await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not null)
			{
				var known = tables.Select(t => t.Id).ToHashSet();
				var brought = _context.CampaignContents.Where(c => c.CampaignId == campaignId && c.Status == CampaignContentStatus.Approved).Select(c => c.EntityId);
				tables.AddRange(await _context.RandomTables.AsNoTracking().Include(t => t.Translations)
					.Where(t => brought.Contains(t.Id) && !known.Contains(t.Id)).ToListAsync());
			}
			var names = await PublicNames.LoadAsync(_context, tables.Select(t => t.AuthorId));
			return Ok(tables.Select(t =>
			{
				var tr = t.Translations.Localize(lang);
				return new RandomTableResponseDto(t.Id, tr?.Name ?? "?", MarkdownPreview.ToPlainText(tr?.Description, 160), t.Category, t.Dice,
					RandomTableRules.Read(t.Rows).Count, t.IsOfficialSRD, _access.CanModify(t, User), t.Visibility,
					t.AuthorId is null ? null : names.GetValueOrDefault(t.AuthorId));
			}).OrderBy(t => t.Category).ThenBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase).ToList());
		}

		//	GET: api/random-tables/{id}?lang=2
		[HttpGet("{id:guid}")]
		public async Task<ActionResult<RandomTableDetailDto>> GetTable(Guid id, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			var table = await _context.RandomTables.AsNoTracking().Include(t => t.Translations).FirstOrDefaultAsync(t => t.Id == id);
			if (table is null || !_access.CanView(table, User, await _shares.SharedWithAsync(User)))
			{
				return NotFound();
			}
			var names = await PublicNames.LoadAsync(_context, new[] { table.AuthorId });
			return Ok(ToDetail(table, lang, names));
		}

		//	POST: api/random-tables
		[HttpPost]
		[Authorize]
		[RequireConfirmedEmail]
		public async Task<ActionResult<RandomTableDetailDto>> CreateTable([FromBody] SaveRandomTableDto dto, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (Validate(dto) is { } error)
			{
				return error;
			}
			if (await _context.RandomTables.CountAsync(t => t.AuthorId == UserId) >= MaxTablesPerUser)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MaxTablesPerUser} random tables per account.", detail: "limit");
			}
			var table = new RandomTable
			{
				IsOfficialSRD = false,
				AuthorId = UserId,
				Visibility = dto.Visibility,
				Category = dto.Category,
				Dice = Dice(dto.Dice),
				Rows = RandomTableRules.Write(dto.Rows),
				Translations = dto.Translations.Select(t => new RandomTableTranslation
				{
					Language = t.Language,
					Name = t.Name.Trim(),
					Description = t.Description?.Trim() ?? string.Empty
				}).ToList()
			};
			_context.RandomTables.Add(table);
			await _context.SaveChangesAsync();
			var names = await PublicNames.LoadAsync(_context, new[] { table.AuthorId });
			return CreatedAtAction(nameof(GetTable), new { id = table.Id }, ToDetail(table, lang, names));
		}

		//	PUT: api/random-tables/{id}
		[HttpPut("{id:guid}")]
		[Authorize]
		[RequireConfirmedEmail]
		public async Task<IActionResult> UpdateTable(Guid id, [FromBody] SaveRandomTableDto dto)
		{
			if (Validate(dto) is { } error)
			{
				return error;
			}
			var table = await _context.RandomTables.Include(t => t.Translations).FirstOrDefaultAsync(t => t.Id == id);
			if (table is null)
			{
				return NotFound();
			}
			if (this.EnsureCanModify(_access, table) is { } denied)
			{
				return denied;
			}
			table.Visibility = dto.Visibility;
			table.Category = dto.Category;
			table.Dice = Dice(dto.Dice);
			table.Rows = RandomTableRules.Write(dto.Rows);
			table.UpdatedAt = DateTimeOffset.UtcNow;

			var languages = dto.Translations.Select(t => t.Language).ToHashSet();
			foreach (var tr in table.Translations.Where(t => !languages.Contains(t.Language)).ToList())
			{
				table.Translations.Remove(tr);
			}
			foreach (var t in dto.Translations)
			{
				if (table.Translations.FirstOrDefault(x => x.Language == t.Language) is { } existing)
				{
					existing.Name = t.Name.Trim();
					existing.Description = t.Description?.Trim() ?? string.Empty;
				}
				else
				{
					_context.RandomTableTranslations.Add(new RandomTableTranslation
					{
						RandomTableId = table.Id,
						Language = t.Language,
						Name = t.Name.Trim(),
						Description = t.Description?.Trim() ?? string.Empty
					});
				}
			}
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	DELETE: api/random-tables/{id} — to the bin
		[HttpDelete("{id:guid}")]
		[Authorize]
		public async Task<IActionResult> DeleteTable(Guid id, [FromServices] TrashBin bin)
		{
			var table = await _context.RandomTables.Include(t => t.Translations).FirstOrDefaultAsync(t => t.Id == id);
			if (table is null)
			{
				return NotFound();
			}
			if (this.EnsureCanModify(_access, table) is { } denied)
			{
				return denied;
			}
			await bin.AddAsync(table, "table", UserId, table.Id);
			_context.RandomTables.Remove(table);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/random-tables/{id}/roll?lang=2 — the server rolls the table (and the dice written in the result). With a
		//	campaign: a master or co-master rolls it for the table, into its dice log (hidden: behind the screen)
		[HttpPost("{id:guid}/roll")]
		public async Task<ActionResult<RandomTableRollDto>> Roll(Guid id, [FromBody] RollRandomTableDto dto, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			var table = await _context.RandomTables.AsNoTracking().Include(t => t.Translations).FirstOrDefaultAsync(t => t.Id == id);
			if (table is null)
			{
				return NotFound();
			}
			CampaignRole? role = null;
			if (dto.CampaignId is { } campaignId)
			{
				role = await CampaignAccess.RoleAsync(_context, campaignId, UserId);
				if (role is not { } r || !CampaignRules.RunsTheTable(r))
				{
					return role is null ? NotFound() : Forbid();
				}
				if (dto.Hidden && !SessionRules.CanRollHidden(r))
				{
					return Forbid();
				}
			}
			//	Readable by the user, or brought to the campaign by its collections
			var readable = _access.CanView(table, User, await _shares.SharedWithAsync(User))
				|| (dto.CampaignId is { } c && await _context.CampaignContents.AnyAsync(x => x.CampaignId == c && x.EntityId == id && x.Status == CampaignContentStatus.Approved));
			if (!readable)
			{
				return NotFound();
			}
			var rows = RandomTableRules.Read(table.Rows);
			if (!DiceNotation.TryParse(table.Dice, out var parsed) || rows.Count == 0)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The table cannot be rolled.");
			}
			var (dice, total) = DiceNotation.Roll(parsed, sides => DiceRandom.Roll(sides));
			var row = RandomTableRules.Pick(rows, total);
			var text = row is null ? "—" : RandomTableRules.RollInline(row.TextIn(lang), sides => DiceRandom.Roll(sides));
			var name = table.Translations.Localize(lang)?.Name ?? "?";
			var rolled = dice.Select(d => new RollDieDto(d.Sides, d.Value, d.Dropped)).ToList();

			CampaignRollDto? logged = null;
			if (dto.CampaignId is { } campaign)
			{
				var colors = await CampaignAccess.EnsureColorsAsync(_context, campaign);
				var log = new CampaignRoll
				{
					CampaignId = campaign,
					UserId = UserId,
					Roller = role == CampaignRole.Master ? "Master" : "Co-master",
					Color = colors.GetValueOrDefault(UserId, PlayerColors.Master),
					Label = Cut(name, 120),
					Expression = parsed.Text,
					Dice = JsonSerializer.Serialize(rolled, Json),
					Modifier = parsed.Modifier,
					Total = total,
					Note = Cut(text, 600),
					Hidden = dto.Hidden,
					RandomTableId = table.Id
				};
				_context.CampaignRolls.Add(log);
				await _context.SaveChangesAsync();
				logged = new CampaignRollDto(log.Id, log.Roller, log.Color, false, log.Label, log.Expression, rolled, log.Modifier, log.Total, log.Note,
					log.Hidden, true, log.CreatedAt, false, true, table.Id);
				//	The log keeps the last rolls only
				var old = await _context.CampaignRolls.Where(r => r.CampaignId == campaign)
					.OrderByDescending(r => r.CreatedAt).Skip(SessionRules.MaxRolls).ToListAsync();
				if (old.Count > 0)
				{
					_context.CampaignRolls.RemoveRange(old);
					await _context.SaveChangesAsync();
				}
			}
			return Ok(new RandomTableRollDto(parsed.Text, rolled, total, row is null ? -1 : rows.IndexOf(row), text, name, logged));
		}

		private static string Cut(string text, int max) => text.Length > max ? text[..(max - 1)] + "…" : text;

		private static string Dice(string text) => DiceNotation.TryParse(text, out var parsed) ? parsed.Text : text.Trim();

		private ActionResult? Validate(SaveRandomTableDto dto)
		{
			dto.Rows ??= new();
			dto.Translations ??= new();
			if (dto.Translations.Count == 0 || dto.Translations.Any(t => !Enum.IsDefined(t.Language) || string.IsNullOrWhiteSpace(t.Name) || t.Name.Trim().Length > 100
				|| (t.Description?.Length ?? 0) > 4000) || dto.Translations.Select(t => t.Language).Distinct().Count() != dto.Translations.Count)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A table needs a name (at most 100 characters) per language.", detail: "name");
			}
			if (!Enum.IsDefined(dto.Category) || !Enum.IsDefined(dto.Visibility) || dto.Rows.Any(r => r.Text is null || r.Text.Keys.Any(k => !Enum.IsDefined(k))))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown category, visibility or language.", detail: "category");
			}
			if (RandomTableRules.Validate(dto.Dice, dto.Rows) is { } code)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid table.", detail: code);
			}
			return null;
		}

		private RandomTableDetailDto ToDetail(RandomTable t, LanguageCode lang, Dictionary<string, string> names)
		{
			var tr = t.Translations.Localize(lang);
			return new RandomTableDetailDto(t.Id, tr?.Name ?? "?", tr?.Description ?? string.Empty, t.Category, t.Dice, RandomTableRules.Read(t.Rows),
				t.Translations.OrderBy(x => x.Language).Select(x => new RandomTableTranslationDto { Language = x.Language, Name = x.Name, Description = x.Description }).ToList(),
				t.IsOfficialSRD, _access.CanModify(t, User), t.Visibility, t.AuthorId is null ? null : names.GetValueOrDefault(t.AuthorId));
		}
	}
}
