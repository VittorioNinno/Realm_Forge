using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The quick signs at the table besides the pings: an emote shown for a few seconds over a token by whoever moves
	///	it (see MapSignals). The map keeps the last ones, so every screen shows them at its next poll.
	///	</summary>
	public partial class MapsController
	{
		private static readonly ConcurrentDictionary<string, DateTimeOffset> LastEmotes = new();

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/emote
		[HttpPost("{mapId:guid}/tokens/{tokenId:guid}/emote")]
		public async Task<ActionResult<MapEmoteDto>> Emote(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] SendEmoteDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			var text = MapSignals.HasWords(dto.Kind) ? MapSignals.CleanText(dto.Text) : null;
			if (!MapSignals.Valid(dto.Kind, text))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown emote, or a text emote without words.");
			}
			//	A player: over a token of theirs that the table sees, not while the masters keep the table quiet, one every
			//	moment or so
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				if (token.Hidden || map.PlayersLocked || !await ControlsAsync(token))
				{
					return Forbid();
				}
				var now = DateTimeOffset.UtcNow;
				var key = $"{UserId}:{map.Id}";
				if (LastEmotes.TryGetValue(key, out var last) && now - last < MapSignals.EmoteEvery)
				{
					return Problem(statusCode: StatusCodes.Status429TooManyRequests, title: "One emote at a time.");
				}
				LastEmotes[key] = now;
				if (LastEmotes.Count > 5000)
				{
					LastEmotes.Clear();
				}
			}
			var emote = new MapEmote(token.Id, dto.Kind, text, DateTimeOffset.UtcNow);
			map.Emotes = JsonSerializer.Serialize(MapSignals.Keep(ReadEmotes(map), emote, emote.At));
			map.UpdatedAt = emote.At;
			await _context.SaveChangesAsync();
			return Ok(new MapEmoteDto(emote.TokenId, emote.Kind, emote.Text, emote.At));
		}

		//	The emotes of the map still shown, without those over tokens hidden from the players
		private static List<MapEmoteDto> EmotesOf(CampaignMap map, bool runs)
		{
			var emotes = MapSignals.Keep(ReadEmotes(map), null, DateTimeOffset.UtcNow);
			if (emotes.Count == 0)
			{
				return new();
			}
			var seen = map.Tokens.Where(t => runs || !t.Hidden).Select(t => t.Id).ToHashSet();
			return emotes.Where(e => seen.Contains(e.TokenId)).Select(e => new MapEmoteDto(e.TokenId, e.Kind, e.Text, e.At)).ToList();
		}

		private static List<MapEmote> ReadEmotes(CampaignMap map)
		{
			if (string.IsNullOrEmpty(map.Emotes))
			{
				return new();
			}
			try
			{
				return JsonSerializer.Deserialize<List<MapEmote>>(map.Emotes) ?? new();
			}
			catch (JsonException)
			{
				return new();
			}
		}
	}
}
