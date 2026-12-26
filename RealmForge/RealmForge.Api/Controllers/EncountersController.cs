using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Monsters;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Encounters of a campaign. Masters and co-masters prepare them (monsters from the compendium, the characters of the
	///	campaign, anything else) and run them (initiative, hit points, conditions, rounds); the players see only the
	///	encounters under way that were shown to them, without the hidden combatants, the notes and the monsters' numbers.
	///	The characters on the field show their sheet (hit points, temporary hit points, armor class, conditions) and what
	///	a master changes on them is written to the sheet (<see cref="EncounterSheetSync"/>). Non-members get 404, like
	///	the campaign itself.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/encounters")]
	[Authorize]
	public class EncountersController : ControllerBase
	{
		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		private readonly RealmForgeDbContext _context;

		public EncountersController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/campaigns/{campaignId}/encounters
		[HttpGet]
		public async Task<ActionResult<List<EncounterSummaryDto>>> GetEncounters(Guid campaignId)
		{
			var role = await RoleAsync(campaignId);
			if (role is not { } me)
			{
				return NotFound();
			}

			var rows = await _context.CampaignEncounters.AsNoTracking()
				.Where(e => e.CampaignId == campaignId)
				.OrderByDescending(e => e.UpdatedAt)
				.ToListAsync();
			var maps = await _context.CampaignMaps.AsNoTracking().Where(m => m.CampaignId == campaignId).ToDictionaryAsync(m => m.Id, m => m.Name);
			var levels = await _context.Characters.AsNoTracking()
				.Where(c => _context.CampaignCharacters.Any(cc => cc.CampaignId == campaignId && cc.CharacterId == c.Id))
				.ToDictionaryAsync(c => c.Id, c => c.Level);
			var ruleset = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.Ruleset).FirstOrDefaultAsync() ?? RulesetVersion.Dnd5e_2014;

			return Ok(rows
				.Where(e => EncounterRules.CanSee(me, e.Status, e.Shown))
				.Select(e =>
				{
					var visible = Read(e.Combatants).Where(c => EncounterRules.CanManage(me) || !c.Hidden).ToList();
					var monsters = visible.Where(c => c.Kind == CombatantKind.Monster).ToList();
					var party = e.PartyIds.Where(levels.ContainsKey).Select(id => levels[id]).ToList();
					var rating = EncounterRules.CanManage(me) && party.Count > 0
						? RealmForge.Shared.Monsters.EncounterMath.Evaluate(ruleset, party, monsters.Select(c => c.Xp).ToList()).Rating
						: (int?)null;
					return new EncounterSummaryDto(e.Id, e.Name, e.Status, e.Round, monsters.Count,
						EncounterRules.CanManage(me) ? monsters.Sum(c => c.Xp) : 0, e.Shown, e.UpdatedAt,
						e.MapId, e.MapId is { } mapId ? maps.GetValueOrDefault(mapId) : null, party.Count, rating, ruleset);
				})
				.ToList());
		}

		//	GET: api/campaigns/{campaignId}/encounters/{id}
		[HttpGet("{id:guid}")]
		public async Task<ActionResult<EncounterDto>> GetEncounter(Guid campaignId, Guid id)
		{
			var role = await RoleAsync(campaignId);
			if (role is not { } me)
			{
				return NotFound();
			}
			var encounter = await _context.CampaignEncounters.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id && e.CampaignId == campaignId);
			if (encounter is null || !EncounterRules.CanSee(me, encounter.Status, encounter.Shown))
			{
				return NotFound();
			}
			return Ok(await ToDtoAsync(encounter, me));
		}

		//	POST: api/campaigns/{campaignId}/encounters
		[HttpPost]
		public async Task<ActionResult<EncounterDto>> CreateEncounter(Guid campaignId, [FromBody] SaveEncounterDto dto)
		{
			var role = await RoleAsync(campaignId);
			if (role is not { } me)
			{
				return NotFound();
			}
			if (!EncounterRules.CanManage(me))
			{
				return Forbid();
			}
			if (await _context.CampaignEncounters.CountAsync(e => e.CampaignId == campaignId) >= EncounterRules.MaxEncounters)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: $"At most {EncounterRules.MaxEncounters} encounters per campaign.");
			}
			var error = Validate(dto);
			if (error is not null)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}

			var encounter = new CampaignEncounter { CampaignId = campaignId, CreatedById = UserId };
			await ApplyAsync(encounter, dto);

			//	A new encounter is balanced for every character of the campaign unless told otherwise
			if (dto.PartyIds.Count == 0)
			{
				encounter.PartyIds = await _context.CampaignCharacters.Where(c => c.CampaignId == campaignId && !c.Inactive).Select(c => c.CharacterId).ToListAsync();
			}

			_context.CampaignEncounters.Add(encounter);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetEncounter), new { campaignId, id = encounter.Id }, await ToDtoAsync(encounter, me));
		}

		//	PUT: api/campaigns/{campaignId}/encounters/{id} — 409 with the current encounter when someone saved it meanwhile
		[HttpPut("{id:guid}")]
		public async Task<ActionResult<EncounterDto>> UpdateEncounter(Guid campaignId, Guid id, [FromBody] SaveEncounterDto dto)
		{
			var role = await RoleAsync(campaignId);
			if (role is not { } me)
			{
				return NotFound();
			}
			var encounter = await _context.CampaignEncounters.FirstOrDefaultAsync(e => e.Id == id && e.CampaignId == campaignId);
			if (encounter is null || !EncounterRules.CanSee(me, encounter.Status, encounter.Shown))
			{
				return NotFound();
			}
			if (!EncounterRules.CanManage(me))
			{
				return Forbid();
			}
			if (dto.Version is { } version && version != encounter.Version)
			{
				return Conflict(await ToDtoAsync(encounter, me));
			}
			var error = Validate(dto);
			if (error is not null)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}

			var wasRunning = encounter.Status == EncounterStatus.Running;
			await ApplyAsync(encounter, dto);
			encounter.Version++;
			encounter.UpdatedAt = DateTimeOffset.UtcNow;
			//	The initiative starts or the fight ends in the tracker: the music of the fight follows it at the table
			if (wasRunning != (encounter.Status == EncounterStatus.Running))
			{
				var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
				var changed = wasRunning
					? SoundsController.EndFight(campaign)
					: await SoundsController.StartFightAsync(_context, campaign, encounter.MapId, encounter.Id);
				if (changed)
				{
					await SoundsController.WakeShownMapsAsync(_context, campaignId);
				}
			}
			await _context.SaveChangesAsync();
			return Ok(await ToDtoAsync(encounter, me));
		}

		//	DELETE: api/campaigns/{campaignId}/encounters/{id}
		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> DeleteEncounter(Guid campaignId, Guid id)
		{
			var role = await RoleAsync(campaignId);
			if (role is not { } me)
			{
				return NotFound();
			}
			var encounter = await _context.CampaignEncounters.FirstOrDefaultAsync(e => e.Id == id && e.CampaignId == campaignId);
			if (encounter is null || !EncounterRules.CanSee(me, encounter.Status, encounter.Shown))
			{
				return NotFound();
			}
			if (!EncounterRules.CanManage(me))
			{
				return Forbid();
			}
			_context.CampaignEncounters.Remove(encounter);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// ===== Helpers =====

		private async Task<CampaignRole?> RoleAsync(Guid campaignId) =>
			await _context.CampaignMembers.Where(m => m.CampaignId == campaignId && m.UserId == UserId).Select(m => (CampaignRole?)m.Role).FirstOrDefaultAsync();

		///	<summary>The combatants of an encounter from their JSON; an empty list when not valid.</summary>
		internal static List<EncounterCombatant> Read(string? json)
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				return new List<EncounterCombatant>();
			}
			try
			{
				return JsonSerializer.Deserialize<List<EncounterCombatant>>(json, Json) ?? new List<EncounterCombatant>();
			}
			catch (JsonException)
			{
				return new List<EncounterCombatant>();
			}
		}

		private async Task ApplyAsync(CampaignEncounter encounter, SaveEncounterDto dto)
		{
			//	Only the characters of this campaign can be in the party or on the field
			var characters = (await _context.CampaignCharacters.Where(c => c.CampaignId == encounter.CampaignId).Select(c => c.CharacterId).ToListAsync()).ToHashSet();

			var onField = dto.Combatants
				.Where(c => c.Kind != CombatantKind.Character || (c.CharacterId is { } cid && characters.Contains(cid)))
				.ToList();
			await MoveTimersAsync(encounter, dto, onField);
			await WriteSheetsAsync(onField);

			var combatants = onField
				.Select(c => new EncounterCombatant
				{
					Id = c.Id == Guid.Empty ? Guid.NewGuid() : c.Id,
					Kind = Enum.IsDefined(c.Kind) ? c.Kind : CombatantKind.Other,
					MonsterId = c.Kind == CombatantKind.Monster ? c.MonsterId : null,
					CharacterId = c.Kind == CombatantKind.Character ? c.CharacterId : null,
					Name = c.Name.Trim(),
					Initiative = c.Initiative is { } i ? Math.Clamp(i, -10, 60) : null,
					InitiativeBonus = Math.Clamp(c.InitiativeBonus, -10, 30),
					ArmorClass = Math.Clamp(c.ArmorClass, 0, 50),
					MaxHp = Math.Clamp(c.MaxHp, 0, 10000),
					Hp = Math.Clamp(c.Hp, -10000, 10000),
					TempHp = Math.Clamp(c.TempHp, 0, 10000),
					Xp = Math.Clamp(c.Xp, 0, 1000000),
					ChallengeRating = c.ChallengeRating,
					Conditions = (c.Conditions ?? new List<string>()).Where(k => EncounterRules.Conditions.Contains(k)).Distinct().ToList(),
					Note = string.IsNullOrWhiteSpace(c.Note) ? null : c.Note.Trim(),
					Hidden = c.Hidden,
					LegendaryMax = c.Kind == CombatantKind.Monster ? Math.Clamp(c.LegendaryMax, 0, LegendaryActions.MaxPerRound) : 0,
					LegendarySpent = c.Kind == CombatantKind.Monster ? Math.Clamp(c.LegendarySpent, 0, LegendaryActions.MaxPerRound) : 0,
					InLair = c.Kind == CombatantKind.Monster && c.InLair,
					LairRound = Math.Clamp(c.LairRound, 0, 10000),
					X = c.X is { } x && c.Y is not null ? Math.Clamp(x, 0, 500) : null,
					Y = c.Y is { } y && c.X is not null ? Math.Clamp(y, 0, 500) : null,
					Timers = c.Timers
				})
				.ToList();

			encounter.Name = dto.Name.Trim();
			encounter.Notes = dto.Notes?.Trim() ?? string.Empty;
			encounter.Status = Enum.IsDefined(dto.Status) ? dto.Status : EncounterStatus.Planned;
			encounter.Round = Math.Clamp(dto.Round, 0, 10000);
			encounter.CurrentId = dto.CurrentId is { } current && combatants.Any(c => c.Id == current) ? current : null;
			encounter.Shown = dto.Shown;
			encounter.Combatants = JsonSerializer.Serialize(combatants, Json);
			encounter.PartyIds = dto.PartyIds.Where(characters.Contains).Distinct().ToList();
			encounter.MapId = dto.MapId is { } mapId && await _context.CampaignMaps.AnyAsync(m => m.Id == mapId && m.CampaignId == encounter.CampaignId) ? mapId : null;
		}

		///	<summary>
		///	The effects in rounds (see RoundTimers) are the server's: they come from the encounter as stored, not from the
		///	copy sent. A step forward of the initiative moves them on (those at 0 end, with a line in the log); a fight
		///	finished or taken back to its preparation clears them. Their conditions come off the combatants here, so
		///	WriteSheetsAsync takes them off the characters' sheets too.
		///	</summary>
		private async Task MoveTimersAsync(CampaignEncounter encounter, SaveEncounterDto dto, List<EncounterCombatant> onField)
		{
			var stored = Read(encounter.Combatants).ToDictionary(c => c.Id, c => c.Timers);
			var known = stored.Values.SelectMany(t => t).Select(t => t.Id).ToHashSet();
			foreach (var c in onField)
			{
				//	The ones running as stored (those whose condition a master took off go), and the ones the tracker just
				//	started (RoundTimers.Start on its copy), checked
				var started = (c.Timers ?? new List<RoundTimer>())
					.Where(t => !known.Contains(t.Id) && !t.Ended && (t.Condition is null ? t.Name.Trim().Length > 0 : EncounterRules.Conditions.Contains(t.Condition)))
					.Select(t => new RoundTimer
					{
						Id = t.Id == Guid.Empty ? Guid.NewGuid() : t.Id,
						Name = Cut(t.Name.Trim(), RoundTimers.MaxNameLength),
						Condition = t.Condition,
						SpellId = t.SpellId,
						Concentration = t.Concentration,
						AnchorId = t.AnchorId,
						CasterId = t.CasterId,
						Tick = Enum.IsDefined(t.Tick) ? t.Tick : RoundTick.TurnStart,
						Rounds = Math.Clamp(t.Rounds, 1, RoundTimers.MaxRounds),
						Total = Math.Clamp(t.Total, 1, RoundTimers.MaxRounds),
						Ticks = t.Ticks.Take(2).ToList()
					});
				var kept = stored.TryGetValue(c.Id, out var timers)
					? timers.Where(t => t.Ended || t.Condition is null || c.Conditions.Contains(t.Condition))
					: Enumerable.Empty<RoundTimer>();
				c.Timers = kept.Concat(started).Take(RoundTimers.MaxPerCombatant * 2).ToList();
			}
			if (onField.All(c => c.Timers.Count == 0))
			{
				return;
			}
			var italian = HttpContext?.Request.Query["lang"].ToString() != ((int)LanguageCode.En).ToString();
			var running = dto.Status == EncounterStatus.Running && dto.Round > 0;
			List<RoundTimerEnd> ended;
			var fightOver = false;
			if (!running)
			{
				ended = RoundTimers.Clear(onField);
				fightOver = true;
			}
			else
			{
				var acting = EncounterRules.Order(onField).Where(c => c.Kind == CombatantKind.Character || c.MaxHp == 0 || c.Hp > 0).ToList();
				var from = acting.FindIndex(c => c.Id == encounter.CurrentId);
				var to = acting.FindIndex(c => c.Id == dto.CurrentId);
				var forward = dto.Round > encounter.Round || (dto.Round == encounter.Round && to > from && dto.CurrentId != encounter.CurrentId);
				ended = forward
					? RoundTimers.Advance(onField, acting.Select(c => c.Id).ToHashSet(), encounter.Round, encounter.CurrentId, dto.Round, dto.CurrentId)
					: new List<RoundTimerEnd>();
			}
			if (ended.Count == 0)
			{
				return;
			}

			//	The concentration of a character ends with the last spell it held it for
			var casters = ended.Where(e => e.Timer.Concentration && e.Timer.CasterId is not null && !RoundTimers.Concentrates(onField, e.Timer.CasterId.Value))
				.Select(e => (Caster: onField.FirstOrDefault(c => c.Id == e.Timer.CasterId), e.Timer.SpellId))
				.Where(x => x.Caster?.CharacterId is not null)
				.ToList();
			if (casters.Count > 0)
			{
				var ids = casters.Select(x => x.Caster!.CharacterId!.Value).Distinct().ToList();
				foreach (var character in await _context.Characters.Where(c => ids.Contains(c.Id)).ToListAsync())
				{
					var sheet = CharactersController.ReadSheet(character.Sheet);
					if (sheet.Concentration is { } spell && casters.Any(x => x.Caster!.CharacterId == character.Id && (x.SpellId is null || x.SpellId == spell)))
					{
						sheet.Concentration = null;
						sheet.VitalsStamp++;
						character.Sheet = JsonSerializer.Serialize(sheet, CharactersController.Json);
						character.UpdatedAt = DateTimeOffset.UtcNow;
						character.UpdatedById = UserId;
					}
				}
			}
			var round = Math.Max(1, Math.Max(dto.Round, encounter.Round));
			foreach (var end in ended)
			{
				var carrier = onField.FirstOrDefault(c => c.Id == end.CarrierId);
				var what = end.Timer.Condition is { } key ? ConditionLimits.Name(key, italian) : end.Timer.Name;
				var who = carrier?.Name ?? "?";
				_context.CampaignRolls.Add(new CampaignRoll
				{
					CampaignId = encounter.CampaignId,
					UserId = UserId,
					Roller = Cut(encounter.Name.Length > 0 ? encounter.Name : dto.Name.Trim(), 100),
					Color = PlayerColors.Master,
					Label = Cut(italian ? $"{who}: {what} termina" : $"{who}: {what} ends", 120),
					Note = fightOver
						? (italian ? "fine del combattimento" : "the fight is over")
						: (italian ? $"durata esaurita ({end.Timer.Total} round) · round {round}" : $"duration over ({end.Timer.Total} rounds) · round {round}"),
					Hidden = carrier?.Hidden == true
				});
			}
		}

		private static string Cut(string text, int length) => text.Length > length ? text[..length] : text;

		//	What a master changed on the characters goes to their sheets (only what differs from the values the encounter
		//	was read with, so the changes made on the sheet meanwhile stay)
		private async Task WriteSheetsAsync(List<EncounterCombatant> combatants)
		{
			var changed = combatants
				.Where(c => c.Kind == CombatantKind.Character && c.CharacterId is not null && c.SheetHp is not null)
				.Where(c => c.Conditions is not null)
				.ToList();
			if (changed.Count == 0)
			{
				return;
			}
			var ids = changed.Select(c => c.CharacterId!.Value).Distinct().ToList();
			var rows = await _context.Characters.Where(c => ids.Contains(c.Id)).ToListAsync();
			foreach (var c in changed)
			{
				var character = rows.FirstOrDefault(r => r.Id == c.CharacterId);
				if (character is null)
				{
					continue;
				}
				c.Conditions = c.Conditions.Where(k => EncounterRules.Conditions.Contains(k)).Distinct().ToList();
				var sheet = CharactersController.ReadSheet(character.Sheet);
				if (EncounterSheetSync.Apply(sheet, character.MaxHitPoints, c))
				{
					character.Sheet = JsonSerializer.Serialize(sheet, CharactersController.Json);
					character.UpdatedAt = DateTimeOffset.UtcNow;
					character.UpdatedById = UserId;
				}
			}
		}

		private static string? Validate(SaveEncounterDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Trim().Length > EncounterRules.MaxNameLength)
			{
				return $"The encounter needs a name (at most {EncounterRules.MaxNameLength} characters).";
			}
			if ((dto.Notes?.Trim().Length ?? 0) > EncounterRules.MaxNotesLength)
			{
				return $"Notes: at most {EncounterRules.MaxNotesLength} characters.";
			}
			if (dto.Combatants is null || dto.Combatants.Count > EncounterRules.MaxCombatants)
			{
				return $"At most {EncounterRules.MaxCombatants} combatants.";
			}
			if (dto.Combatants.Any(c => string.IsNullOrWhiteSpace(c.Name) || c.Name.Trim().Length > EncounterRules.MaxNameLength
				|| (c.Note?.Trim().Length ?? 0) > EncounterRules.MaxNoteLength))
			{
				return "Every combatant needs a name (at most 100 characters) and notes of at most 300 characters.";
			}
			dto.PartyIds ??= new List<Guid>();
			return null;
		}

		//	The players' view leaves out what the masters keep for themselves
		private async Task<EncounterDto> ToDtoAsync(CampaignEncounter e, CampaignRole role)
		{
			var manage = EncounterRules.CanManage(role);
			var combatants = Read(e.Combatants);
			if (!manage)
			{
				combatants = combatants
					.Where(c => !c.Hidden)
					.Select(c => c.Kind == CombatantKind.Character ? c : new EncounterCombatant
					{
						Id = c.Id,
						Kind = c.Kind,
						MonsterId = null,
						Name = c.Name,
						Initiative = c.Initiative,
						InitiativeBonus = c.InitiativeBonus,
						Conditions = c.Conditions,
						Health = EncounterRules.HiddenHealthOf(c.Hp, c.MaxHp)
					})
					.ToList();
			}

			var campaign = await _context.Campaigns.AsNoTracking().Where(c => c.Id == e.CampaignId).Select(c => new { c.Ruleset }).FirstAsync();

			//	The characters of the campaign, with their level, for the party picker and the difficulty
			var characters = await _context.Characters.AsNoTracking()
				.Where(c => _context.CampaignCharacters.Any(cc => cc.CampaignId == e.CampaignId && cc.CharacterId == c.Id))
				.Select(c => new { c.Id, c.Name, c.Level, c.OwnerId })
				.ToListAsync();
			var owners = await PublicNames.LoadAsync(_context, characters.Select(c => c.OwnerId));
			var party = characters
				.Select(c => new EncounterPartyMemberDto(c.Id, c.Name, c.Level, owners.GetValueOrDefault(c.OwnerId) ?? string.Empty))
				.OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase)
				.ToList();

			//	The characters on the field as their sheets are now
			var onField = combatants.Where(c => c.Kind == CombatantKind.Character && c.CharacterId is not null).Select(c => c.CharacterId!.Value).Distinct().ToList();
			if (onField.Count > 0)
			{
				var sheets = await _context.Characters.AsNoTracking()
					.Where(c => onField.Contains(c.Id))
					.Select(c => new { c.Id, c.Sheet, c.MaxHitPoints, c.ArmorClass })
					.ToDictionaryAsync(c => c.Id);
				foreach (var c in combatants.Where(c => c.Kind == CombatantKind.Character))
				{
					if (c.CharacterId is { } characterId && sheets.TryGetValue(characterId, out var row))
					{
						EncounterSheetSync.Show(c, CharactersController.ReadSheet(row.Sheet), row.MaxHitPoints, row.ArmorClass);
					}
				}
			}

			//	A hidden combatant's turn looks like nobody's to the players
			var current = e.CurrentId is { } id && combatants.Any(c => c.Id == id) ? e.CurrentId : null;

			return new EncounterDto(e.Id, e.CampaignId, e.Name, manage ? e.Notes : string.Empty, e.Status, e.Round, current, e.Shown,
				combatants, e.PartyIds.ToList(), party, manage, campaign.Ruleset, e.Version, e.UpdatedAt, e.MapId);
		}
	}
}
