using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Characters;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Ready-made heroes: everyone reads them to start a character from one; only the admins change them, by replacing
	///	the rules with the ones of one of their own characters and typing the hero's name to confirm, or bring them back
	///	to the code's version.
	///	</summary>
	[ApiController]
	[Route("api")]
	public class HeroesController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;
		private readonly ContentAccess _access;
		private readonly CharacterContextBuilder _builder;

		public HeroesController(RealmForgeDbContext context, ContentAccess access, CharacterContextBuilder builder)
		{
			_context = context;
			_access = access;
			_builder = builder;
		}

		//	GET: api/heroes?ruleset=2&lang=1
		[HttpGet("heroes")]
		[AllowAnonymous]
		public async Task<ActionResult<List<HeroDto>>> List([FromQuery] RulesetVersion? ruleset, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			var rows = await _context.HeroTemplates.AsNoTracking()
				.Where(h => ruleset == null || h.Ruleset == ruleset)
				.OrderBy(h => h.Ruleset).ThenBy(h => h.Position)
				.ToListAsync();
			return Ok(rows.Select(h => new HeroDto(h.Id, h.Key, h.Ruleset, h.Position, h.Rules, Texts(lang == LanguageCode.En ? h.TextsEn : h.TextsIt))).ToList());
		}

		//	GET: api/admin/heroes
		[HttpGet("admin/heroes")]
		[Authorize]
		public async Task<ActionResult<List<AdminHeroDto>>> AdminList()
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var rows = await _context.HeroTemplates.AsNoTracking().OrderBy(h => h.Ruleset).ThenBy(h => h.Position).ToListAsync();
			var editors = rows.Select(r => r.UpdatedById).OfType<string>().Distinct().ToList();
			var names = await _context.Users.Where(u => editors.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.Nickname ?? u.UserName);
			return Ok(rows.Select(h => new AdminHeroDto(h.Id, h.Key, h.Ruleset, h.Position, h.Rules, Texts(h.TextsIt), Texts(h.TextsEn),
				h.Customized, h.UpdatedAt, h.UpdatedById is { } by ? names.GetValueOrDefault(by) : null)).ToList());
		}

		//	GET: api/admin/heroes/check — every hero made into a level 1 character with the compendium of today
		[HttpGet("admin/heroes/check")]
		[Authorize]
		public async Task<ActionResult<List<HeroCheckDto>>> Check()
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var rows = await _context.HeroTemplates.AsNoTracking().OrderBy(h => h.Ruleset).ThenBy(h => h.Position).ToListAsync();
			var contexts = new Dictionary<RulesetVersion, CharacterContextDto>();
			var result = new List<HeroCheckDto>();
			foreach (var row in rows)
			{
				if (!contexts.TryGetValue(row.Ruleset, out var context))
				{
					contexts[row.Ruleset] = context = await _builder.BuildAsync(row.Ruleset, LanguageCode.En, User);
				}
				var problems = Problems(row.Rules, Texts(row.TextsEn).Name, context);
				result.Add(new HeroCheckDto(row.Id, row.Key, problems.Count == 0, problems));
			}
			return Ok(result);
		}

		//	PUT: api/admin/heroes/{id}
		[HttpPut("admin/heroes/{id:guid}")]
		[Authorize]
		public async Task<ActionResult<AdminHeroDto>> Save(Guid id, [FromBody] SaveHeroDto dto)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var row = await _context.HeroTemplates.FirstOrDefaultAsync(h => h.Id == id);
			if (row is null)
			{
				return NotFound();
			}
			if (!Confirmed(row, dto.Confirm))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Type the hero's current name to confirm.");
			}
			if (string.IsNullOrWhiteSpace(dto.It.Name) || string.IsNullOrWhiteSpace(dto.En.Name) || dto.It.Name.Length > 100 || dto.En.Name.Length > 100)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The hero needs a name in both languages.");
			}
			if (dto.Rules is { } rules)
			{
				var context = await _builder.BuildAsync(row.Ruleset, LanguageCode.En, User);
				var problems = Problems(rules, dto.En.Name, context);
				if (problems.Count > 0)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The hero is not a valid level 1 character: " + string.Join("; ", problems.Take(5)));
				}
				using var document = JsonDocument.Parse(rules);
				row.Rules = JsonSerializer.Serialize(document.RootElement);
			}
			row.TextsIt = JsonSerializer.Serialize(Clean(dto.It), HeroTemplates.Json);
			row.TextsEn = JsonSerializer.Serialize(Clean(dto.En), HeroTemplates.Json);
			row.Customized = true;
			row.UpdatedAt = DateTimeOffset.UtcNow;
			row.UpdatedById = ContentAccess.GetUserId(User);
			await _context.SaveChangesAsync();
			return Ok(new AdminHeroDto(row.Id, row.Key, row.Ruleset, row.Position, row.Rules, Texts(row.TextsIt), Texts(row.TextsEn), row.Customized, row.UpdatedAt, null));
		}

		//	POST: api/admin/heroes/{id}/reset — back to the code's version
		[HttpPost("admin/heroes/{id:guid}/reset")]
		[Authorize]
		public async Task<ActionResult<AdminHeroDto>> Reset(Guid id, [FromBody] SaveHeroDto dto)
		{
			if (!_access.IsAdmin(User))
			{
				return Forbid();
			}
			var row = await _context.HeroTemplates.FirstOrDefaultAsync(h => h.Id == id);
			if (row is null || HeroTemplates.Default(row.Key) is not { } hero)
			{
				return NotFound();
			}
			if (!Confirmed(row, dto.Confirm))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Type the hero's current name to confirm.");
			}
			row.Customized = false;
			row.Rules = "{}";
			HeroSeeder.Apply(row, hero);
			await _context.SaveChangesAsync();
			return Ok(new AdminHeroDto(row.Id, row.Key, row.Ruleset, row.Position, row.Rules, Texts(row.TextsIt), Texts(row.TextsEn), row.Customized, row.UpdatedAt, null));
		}

		private static bool Confirmed(HeroTemplate row, string? typed)
		{
			var name = typed?.Trim() ?? string.Empty;
			return name.Length > 0 && (string.Equals(name, Texts(row.TextsIt).Name.Trim(), StringComparison.OrdinalIgnoreCase)
				|| string.Equals(name, Texts(row.TextsEn).Name.Trim(), StringComparison.OrdinalIgnoreCase));
		}

		///	<summary>Why the rules of a hero do not make a complete level 1 character (none: they do).</summary>
		public static List<string> Problems(string rules, string name, CharacterContextDto context)
		{
			var input = HeroTemplates.FromPortable(rules, context, out var missing);
			if (input is null)
			{
				return new() { "unreadable" };
			}
			if (missing.Count > 0)
			{
				return missing.Select(m => $"unknown {m}").ToList();
			}
			if (input.Build.Levels.Count != 1)
			{
				return new() { "level-1-only" };
			}
			input.Name = string.IsNullOrWhiteSpace(name) ? "Hero" : name;
			input.Sheet = new CharacterSheetState();
			(input.Sheet.Inventory, input.Sheet.Coins) = StartingEquipment.Build(input.Build, context, input.BackgroundId);
			var computed = CharacterCalculator.Compute(input, context, checkEquipment: true);
			//	Complete, not only valid: a choice still to make (a "todo") counts too
			return computed.Issues.Select(i => $"{(i.Blocking ? "error" : "todo")} {i.Area}: {i}").Distinct().ToList();
		}

		private static HeroTexts Texts(string json)
		{
			try
			{
				return JsonSerializer.Deserialize<HeroTexts>(json, HeroTemplates.Json) ?? new HeroTexts();
			}
			catch (JsonException)
			{
				return new HeroTexts();
			}
		}

		private static string? Trim(string? text, int max) => string.IsNullOrWhiteSpace(text) ? null : text.Trim()[..Math.Min(text.Trim().Length, max)];

		private static HeroTexts Clean(HeroTexts t) => new()
		{
			Name = t.Name.Trim(),
			Concept = Trim(t.Concept, 300) ?? string.Empty,
			Age = Trim(t.Age, 40),
			Height = Trim(t.Height, 40),
			Weight = Trim(t.Weight, 40),
			Appearance = Trim(t.Appearance, 2000),
			Traits = Trim(t.Traits, 2000),
			Ideals = Trim(t.Ideals, 2000),
			Bonds = Trim(t.Bonds, 2000),
			Flaws = Trim(t.Flaws, 2000),
			Backstory = Trim(t.Backstory, 8000)
		};
	}
}
