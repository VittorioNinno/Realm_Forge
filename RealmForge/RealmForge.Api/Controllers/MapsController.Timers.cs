using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The short effects of a fight counted in rounds (see RoundTimers): a condition or a spell, a feature started on a
	///	token, tied to the turn of the token or of its caster; the initiative moves them on (NextTurn, BeginCombat) and
	///	they end at 0, taking off their condition (on the sheet for a character) and the concentration of their caster,
	///	with a line in the shared log of the campaign. The end of the fight clears them.
	///	</summary>
	public partial class MapsController
	{
		//	POST: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/timers — a master on any token; a player on a
		//	token they control, or a spell or feature of a token they control on another one
		[HttpPost("{mapId:guid}/tokens/{tokenId:guid}/timers")]
		public async Task<ActionResult<TokenTimerDto>> StartTimer(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] StartTimerDto dto, [FromQuery] LanguageCode? lang)
		{
			var italian = lang != LanguageCode.En;
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			if (await FightAsync(map, track: true) is not { } fight || token.CombatantId is not { } carrierId || fight.Combatants.All(c => c.Id != carrierId))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: T(italian, "Il segnalino non è in combattimento.", "The token is not in the fight."));
			}
			var anchorToken = dto.AnchorTokenId is { } anchorTokenId ? map.Tokens.FirstOrDefault(t => t.Id == anchorTokenId) : token;
			if (anchorToken?.CombatantId is not { } anchorId || fight.Combatants.All(c => c.Id != anchorId))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: T(italian, "Chi lo lancia non è in combattimento.", "The caster is not in the fight."));
			}
			var name = (dto.Name ?? string.Empty).Trim();
			var condition = string.IsNullOrWhiteSpace(dto.Condition) ? null : dto.Condition.Trim();
			if (condition is not null && (!EncounterRules.Conditions.Contains(condition) || condition == EncounterRules.Concentrating))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown condition.");
			}
			if (condition is null && name.Length == 0 || name.Length > RoundTimers.MaxNameLength || dto.Rounds is < 1 or > RoundTimers.MaxRounds)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: T(italian,
					$"Serve un nome (al massimo {RoundTimers.MaxNameLength} caratteri) e da 1 a {RoundTimers.MaxRounds} round.",
					$"A name (at most {RoundTimers.MaxNameLength} characters) and 1 to {RoundTimers.MaxRounds} rounds are needed."));
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			if (!runs && !await ControlsAsync(token) && !(condition is null && await ControlsAsync(anchorToken)))
			{
				return Forbid();
			}

			//	A condition tied to its target lasts to the end of its turn; a spell, a feature to the start of the caster's
			var tick = dto.Tick is { } chosen && Enum.IsDefined(chosen) ? chosen
				: condition is not null && anchorId == carrierId ? RoundTick.TurnEnd : RoundTick.TurnStart;
			var characters = await TableCharactersAsync(map);
			var ended = new List<RoundTimerEnd>();
			var timer = RoundTimers.Start(fight.Combatants, fight.Encounter.Round, fight.Encounter.CurrentId, carrierId, anchorId,
				condition ?? name, dto.Rounds, tick, condition, dto.SpellId, dto.AnchorTokenId is null && condition is not null ? null : anchorId,
				dto.Concentration, ended);
			if (condition is not null)
			{
				SetCondition(token, fight.Combatants.First(c => c.Id == carrierId), characters, condition, true);
			}
			EndTimers(map, fight, characters, ended, italian, replaced: true);
			Save(fight, fight.Combatants);
			token.UpdatedAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(TimerDto(map, fight, timer));
		}

		//	DELETE: api/campaigns/{campaignId}/maps/{mapId}/timers/{timerId} — a master takes an effect off (its condition with
		//	it); a player one on a token they control
		[HttpDelete("{mapId:guid}/timers/{timerId:guid}")]
		public async Task<IActionResult> StopTimer(Guid campaignId, Guid mapId, Guid timerId, [FromQuery] LanguageCode? lang)
		{
			var italian = lang != LanguageCode.En;
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null || await FightAsync(map, track: true) is not { } fight)
			{
				return NotFound();
			}
			var carrier = fight.Combatants.FirstOrDefault(c => RoundTimers.Live(c).Any(t => t.Id == timerId));
			var token = carrier is null ? null : map.Tokens.FirstOrDefault(t => t.CombatantId == carrier.Id);
			if (carrier is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value) && (token is null || !await ControlsAsync(token)))
			{
				return Forbid();
			}
			var characters = await TableCharactersAsync(map);
			if (RoundTimers.Stop(fight.Combatants, timerId) is { } stopped)
			{
				EndTimers(map, fight, characters, new() { stopped }, italian, replaced: true);
			}
			Save(fight, fight.Combatants);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	The characters on the map, tracked (their sheets take the conditions and the concentration of the effects)
		private async Task<List<Character>> TableCharactersAsync(CampaignMap map)
		{
			var ids = map.Tokens.Where(t => t.CharacterId is not null).Select(t => t.CharacterId!.Value).Distinct().ToList();
			return await _context.Characters.Where(c => ids.Contains(c.Id)).ToListAsync();
		}

		///	<summary>
		///	What the end of some effects changes outside the encounter: the condition on a character's sheet, the
		///	concentration of the caster (its sheet, its aura), a line in the shared log for each. Replaced: taken off by
		///	hand or by a new concentration, not run out (the log says so).
		///	</summary>
		private void EndTimers(CampaignMap map, Fight fight, List<Character> characters, List<RoundTimerEnd> ends, bool italian, bool replaced = false, bool fightOver = false)
		{
			if (ends.Count == 0)
			{
				return;
			}
			var now = DateTimeOffset.UtcNow;
			foreach (var end in ends)
			{
				var carrier = fight.Combatants.FirstOrDefault(c => c.Id == end.CarrierId);
				var token = map.Tokens.FirstOrDefault(t => t.CombatantId == end.CarrierId);
				var timer = end.Timer;

				//	A character's condition lives on its sheet: off when no other effect running keeps it. One already taken
				//	off by hand ends without a word
				var present = end.ConditionRemoved;
				if (timer.Condition is { } key && token is not null && carrier is not null
					&& !RoundTimers.Live(carrier).Any(t => t.Condition == key))
				{
					if (token.CharacterId is { } carrierCharacter && characters.FirstOrDefault(c => c.Id == carrierCharacter) is { } owner)
					{
						present = CharactersController.ReadSheet(owner.Sheet).Conditions.Contains(key);
					}
					if (present)
					{
						SetCondition(token, carrier, characters, key, false);
					}
				}
				if (timer.Condition is not null && !present)
				{
					continue;
				}

				//	The spell ends: the concentration of its caster with it (and the aura it held)
				if (timer.Concentration && timer.CasterId is { } casterId && !RoundTimers.Concentrates(fight.Combatants, casterId)
					&& map.Tokens.FirstOrDefault(t => t.CombatantId == casterId) is { } casterToken)
				{
					if (casterToken.CharacterId is { } casterCharacter && characters.FirstOrDefault(c => c.Id == casterCharacter) is { } character)
					{
						var sheet = CharactersController.ReadSheet(character.Sheet);
						if (sheet.Concentration is not null && (timer.SpellId is null || sheet.Concentration == timer.SpellId))
						{
							sheet.Concentration = null;
							sheet.VitalsStamp++;
							character.Sheet = JsonSerializer.Serialize(sheet, CharactersController.Json);
							character.UpdatedAt = now;
						}
					}
					var gear = ReadGear(casterToken.Gear);
					if (gear.Aura is { } aura && string.Equals(aura.Name, timer.Name, StringComparison.OrdinalIgnoreCase))
					{
						gear.Aura = null;
						WriteGear(casterToken, gear);
					}
					casterToken.UpdatedAt = now;
				}
				if (token is not null)
				{
					token.UpdatedAt = now;
				}

				var what = timer.Condition is { } condition ? ConditionLimits.Name(condition, italian) : timer.Name;
				var who = token?.Label ?? carrier?.Name ?? "?";
				_context.CampaignRolls.Add(new CampaignRoll
				{
					CampaignId = map.CampaignId,
					UserId = UserId,
					Roller = Cut(fight.Encounter.Name.Length > 0 ? fight.Encounter.Name : T(italian, "Combattimento", "Fight"), 100),
					Color = PlayerColors.Master,
					Label = Cut(T(italian, $"{who}: {what} termina", $"{who}: {what} ends"), 120),
					Note = Cut(fightOver ? T(italian, "fine del combattimento", "the fight is over")
						: replaced ? T(italian, $"interrotto · round {Math.Max(1, fight.Encounter.Round)}", $"stopped · round {Math.Max(1, fight.Encounter.Round)}")
						: T(italian, $"durata esaurita ({timer.Total} round) · round {Math.Max(1, fight.Encounter.Round)}", $"duration over ({timer.Total} rounds) · round {Math.Max(1, fight.Encounter.Round)}"), 200),
					Hidden = token?.Hidden == true || carrier?.Hidden == true
				});
			}
		}

		//	The effects a token carries, as the table sees them
		//	(a condition taken off by hand meanwhile hides its effect)
		private static List<TokenTimerDto>? TimersOf(CampaignMap map, Fight? fight, EncounterCombatant? combatant, ICollection<string> conditions)
		{
			if (fight is null || combatant is null || !RoundTimers.Live(combatant).Any())
			{
				return null;
			}
			var list = RoundTimers.Live(combatant).Where(t => t.Condition is null || conditions.Contains(t.Condition))
				.Select(t => TimerDto(map, fight, t)).OrderBy(t => t.Rounds).ToList();
			return list.Count == 0 ? null : list;
		}

		private static TokenTimerDto TimerDto(CampaignMap map, Fight fight, RoundTimer t)
		{
			var anchorToken = map.Tokens.FirstOrDefault(k => k.CombatantId == t.AnchorId);
			var anchorName = anchorToken?.Label ?? fight.Combatants.FirstOrDefault(c => c.Id == t.AnchorId)?.Name ?? string.Empty;
			return new TokenTimerDto(t.Id, t.Name, t.Condition, t.Rounds, t.Total, anchorToken?.Id, anchorName, t.Tick, t.Concentration, t.SpellId);
		}

		//	The effects ended at the last step of the initiative, for the notice of every table (the hidden ones to the masters)
		private static List<MapTimerEndDto>? EndedOf(CampaignMap map, Fight fight, bool runs)
		{
			var list = RoundTimers.JustEnded(fight.Combatants)
				.Select(e => (End: e, Carrier: fight.Combatants.First(c => c.Id == e.CarrierId), Token: map.Tokens.FirstOrDefault(t => t.CombatantId == e.CarrierId)))
				.Where(x => runs || (!x.Carrier.Hidden && x.Token?.Hidden != true))
				.Select(x => new MapTimerEndDto(x.End.Timer.Id, x.End.Timer.Name, x.End.Timer.Condition, x.Token?.Id, x.Token?.Label ?? x.Carrier.Name))
				.ToList();
			return list.Count == 0 ? null : list;
		}

		//	The initiative moved on from one turn to another: the counters go down, the effects at 0 end
		private void AdvanceTimers(CampaignMap map, Fight fight, List<EncounterCombatant> acting, List<Character> characters,
			int fromRound, Guid? fromId, bool italian)
		{
			var ended = RoundTimers.Advance(fight.Combatants, acting.Select(c => c.Id).ToHashSet(), fromRound, fromId,
				fight.Encounter.Round, fight.Encounter.CurrentId);
			EndTimers(map, fight, characters, ended, italian);
		}

		//	The fight is over: every effect in rounds goes (its condition and concentration with it)
		private void ClearTimers(CampaignMap map, Fight fight, List<Character> characters, bool italian)
		{
			var cleared = RoundTimers.Clear(fight.Combatants);
			EndTimers(map, fight, characters, cleared, italian, fightOver: true);
		}
	}
}
