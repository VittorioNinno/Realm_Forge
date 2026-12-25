using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The Inspiration token of a character at the table (see InspirationRules): its owner lights it up for the next d20
	///	test or gives it to another character on the map; a master gives or takes it. The sheets change at once (with
	///	their vitals stamp raised) and the map keeps the move, so every screen shows it.
	///	</summary>
	public partial class MapsController
	{
		//	POST: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/inspiration
		[HttpPost("{mapId:guid}/tokens/{tokenId:guid}/inspiration")]
		public async Task<ActionResult<MapInspirationDto>> Inspiration(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] InspirationActionDto dto, [FromQuery] LanguageCode? lang)
		{
			var italian = lang != LanguageCode.En;
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			if (!Enum.IsDefined(dto.Action) || token.CharacterId is not { } characterId || (token.Hidden && !runs))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: T(italian, "Solo un personaggio ha un segnalino Ispirazione.", "Only a character has an Inspiration token."));
			}
			var character = await CharacterAtTableAsync(campaignId, characterId);
			if (character is null)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: Refusal(InspirationOutcome.NotAtTable, italian));
			}
			var master = dto.Action is InspirationAction.Grant or InspirationAction.Take;
			if (master ? !InspirationRules.CanGrant(role.Value) : !InspirationRules.CanUse(role.Value, character.OwnerId == UserId))
			{
				return Forbid();
			}

			var sheet = CharactersController.ReadSheet(character.Sheet);
			var outcome = InspirationOutcome.Done;
			var changed = new List<(Character Character, CharacterSheetState Sheet)> { (character, sheet) };
			MapInspirationDto? move = null;
			var now = DateTimeOffset.UtcNow;
			switch (dto.Action)
			{
				case InspirationAction.Arm:
				case InspirationAction.Disarm:
					outcome = InspirationRules.Arm(sheet, dto.Action == InspirationAction.Arm);
					break;
				case InspirationAction.Grant:
					if (InspirationRules.Grant(sheet, true))
					{
						move = new MapInspirationDto(null, token.Id, InspirationMove.Granted, now);
					}
					break;
				case InspirationAction.Take:
					if (InspirationRules.Grant(sheet, false))
					{
						move = new MapInspirationDto(token.Id, null, InspirationMove.Taken, now);
					}
					break;
				case InspirationAction.Give:
					var receiver = dto.ToTokenId is { } toId ? map.Tokens.FirstOrDefault(t => t.Id == toId) : null;
					if (receiver?.CharacterId is not { } receiverId || (receiver.Hidden && !runs))
					{
						return Problem(statusCode: StatusCodes.Status400BadRequest, title: Refusal(InspirationOutcome.NotAtTable, italian));
					}
					var other = receiverId == characterId ? character : await CharacterAtTableAsync(campaignId, receiverId);
					if (other is null)
					{
						return Problem(statusCode: StatusCodes.Status400BadRequest, title: Refusal(InspirationOutcome.NotAtTable, italian));
					}
					var otherSheet = receiverId == characterId ? sheet : CharactersController.ReadSheet(other.Sheet);
					outcome = InspirationRules.Give(characterId, sheet, receiverId, otherSheet);
					if (outcome == InspirationOutcome.Done)
					{
						changed.Add((other, otherSheet));
						move = new MapInspirationDto(token.Id, receiver.Id, InspirationMove.Given, now);
					}
					break;
			}
			if (outcome != InspirationOutcome.Done)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: Refusal(outcome, italian));
			}

			foreach (var (who, state) in changed)
			{
				who.Sheet = JsonSerializer.Serialize(state, CharactersController.Json);
				who.UpdatedAt = now;
			}
			if (move is not null)
			{
				Mark(map, move);
			}
			//	The tables waiting for news look again: the token lit up, given or taken shows on every screen
			map.UpdatedAt = now;
			await _context.SaveChangesAsync();
			return Ok(move ?? new MapInspirationDto(token.Id, null, InspirationMove.None, now));
		}

		//	The move kept on the map for every screen
		private static void Mark(CampaignMap map, MapInspirationDto move)
		{
			map.InspirationFromTokenId = move.FromTokenId;
			map.InspirationToTokenId = move.ToTokenId;
			map.InspirationKind = (int)move.Kind;
			map.InspirationAt = move.At;
		}

		//	A character of this campaign (tracked: its sheet changes)
		private Task<Character?> CharacterAtTableAsync(Guid campaignId, Guid characterId) =>
			_context.Characters.FirstOrDefaultAsync(c => c.Id == characterId && _context.CampaignCharacters.Any(cc => cc.CampaignId == campaignId && cc.CharacterId == c.Id));

		private static string Refusal(InspirationOutcome outcome, bool italian) => outcome switch
		{
			InspirationOutcome.NoInspiration => T(italian, "Questo personaggio non ha l'Ispirazione.", "This character has no Inspiration."),
			InspirationOutcome.AlreadyInspired => T(italian, "Quel personaggio ha già l'Ispirazione.", "That character already has Inspiration."),
			InspirationOutcome.SameCharacter => T(italian, "Scegli un altro personaggio.", "Pick another character."),
			InspirationOutcome.NotAtTable => T(italian, "Il personaggio non è a questo tavolo.", "The character is not at this table."),
			_ => T(italian, "Non è permesso.", "Not allowed.")
		};

		///	<summary>
		///	A d20 test made at the table for a character whose token is lit up: advantage, the token spent on its sheet and
		///	the burst shown on the map. Whether it was spent (the caller rolls with advantage then).
		///	</summary>
		private bool SpendInspiration(CampaignMap map, CampaignToken token, Character? character, bool advantage, DateTimeOffset now)
		{
			if (character is null || token.CharacterId != character.Id)
			{
				return false;
			}
			var sheet = CharactersController.ReadSheet(character.Sheet);
			if (!InspirationRules.Spend(sheet, advantage))
			{
				return false;
			}
			character.Sheet = JsonSerializer.Serialize(sheet, CharactersController.Json);
			character.UpdatedAt = now;
			Mark(map, new MapInspirationDto(token.Id, null, InspirationMove.Spent, now));
			return true;
		}
	}
}
