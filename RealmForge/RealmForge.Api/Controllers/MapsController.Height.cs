using Microsoft.AspNetCore.Mvc;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Height at the table: how a creature moves (on foot, flying, climbing, swimming, burrowing) and how high it is. Rising
	///	or sinking spends its movement on its turn (double without the speed for it); reach and range count the height; the
	///	masters may turn on the high ground for a map (advantage from 10 feet above the target).
	///	</summary>
	public partial class MapsController
	{
		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/height
		[HttpPut("{mapId:guid}/tokens/{tokenId:guid}/height")]
		public async Task<IActionResult> SetHeight(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] TokenHeightDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null || (!CampaignRules.RunsTheTable(role.Value) && token.Hidden))
			{
				return NotFound();
			}
			if (!MapRules.CanMove(role.Value, await ControlsAsync(token), map.Shown, token.Hidden))
			{
				return Forbid();
			}
			if (!MapHeight.Valid(dto.Elevation) || !Enum.IsDefined(dto.Movement) || token.Kind == TokenKind.Prop)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A height from -500 to 5000 feet, in steps of 5.");
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			var fight = token.CombatantId is not null ? await FightAsync(map, track: true) : null;
			var moving = fight?.Combatants.FirstOrDefault(c => c.Id == token.CombatantId);
			var cost = MapHeight.Cost(token.Elevation, dto.Elevation, dto.Hard);
			if (!runs && cost > 0)
			{
				//	The same limits as a move: its own turn in a fight, not held, not stopped by a condition
				if (fight is { Encounter.Round: > 0 } && moving is not null && fight.Encounter.CurrentId != moving.Id)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: "Not its turn.", detail: "turn");
				}
				if (moving is { GrappledBy: not null })
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: "Grappled: its speed is 0.", detail: "grappled");
				}
				if (ConditionLimits.MoveBlocker(await MoveConditionsAsync(map, token)) is { } stuck)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: ConditionLimits.NoMoveText(stuck, false), detail: stuck);
				}
			}
			var before = TokensBefore(map, role.Value);
			token.Elevation = dto.Elevation;
			token.Movement = dto.Movement;
			token.UpdatedAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			//	Its riders go up and down with it
			foreach (var rider in map.Tokens.Where(t => t.Id != token.Id && ReadGear(t.Gear).MountedOn == token.Id))
			{
				rider.Elevation = token.Elevation;
				rider.UpdatedAt = map.UpdatedAt;
			}
			if (fight is { Encounter.Round: > 0 } && moving is not null && fight.Encounter.CurrentId == moving.Id && cost > 0)
			{
				moving.Moved += cost;
				Save(fight, fight.Combatants);
			}
			await RememberTokensAsync(map, before);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/highground — the masters turn the optional rule on or off
		[HttpPut("{mapId:guid}/highground")]
		public async Task<IActionResult> SetHighGround(Guid campaignId, Guid mapId, [FromBody] HighGroundDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: false);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			map.HighGround = dto.On;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}
