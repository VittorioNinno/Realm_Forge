using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Traps: a prop of type Trap hidden from the players, whose cells are its area. Armed (Closed), it springs when a
	///	creature enters it during the session (the map shown to the players): the creature stops on its first cell (unless
	///	the master set otherwise), the trap is sprung (Open) and revealed if so set, the masters are told, and the save it
	///	calls for waits with its damage rolled, one click away (see CallSaves / ResolveSave).
	///	</summary>
	public partial class MapsController
	{
		//	How long a sprung trap is news for the tables that poll (the notice is shown once on each screen)
		private static readonly TimeSpan TrapNews = TimeSpan.FromMinutes(2);

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/trap — what a trap does (masters)
		[HttpPut("{mapId:guid}/tokens/{tokenId:guid}/trap")]
		public async Task<IActionResult> SaveTrap(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] TrapSetup dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var trap = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || trap is null || trap.PropType != PropType.Trap)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (MapTraps.Clean(dto) is not { } setup)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest,
					title: "DCs from 1 to 40; damage (dice or a number) and a condition only with a save; a known condition.");
			}
			var gear = ReadGear(trap.Gear);
			gear.Trap = setup;
			WriteGear(trap, gear);
			trap.UpdatedAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	The armed traps a creature may spring on this map: only while the map is shown to the players (not while a
		//	master prepares it), and never for props and markers
		private static List<TrapZone> ArmedTraps(CampaignMap map, CampaignToken mover)
		{
			if (!map.Shown || mover.Kind is TokenKind.Prop or TokenKind.Marker)
			{
				return new List<TrapZone>();
			}
			return map.Tokens
				.Where(t => t.Kind == TokenKind.Prop && t.PropType == PropType.Trap && t.PropState == PropState.Closed)
				.Select(t => new TrapZone(t.Id, MapTraps.Area(map.GridType, t.X, t.Y, t.Size), ReadGear(t.Gear).Trap?.Stops ?? true))
				.ToList();
		}

		//	The way a token takes to a cell: the given one (around the walls) or the shortest across the map, near the straight
		//	line; just the end when it is too far to work out
		private static List<(int Col, int Row)> WayOf(CampaignMap map, CampaignToken token, (int Col, int Row) to, List<(int Col, int Row)>? known) =>
			known ?? MapTerrain.FindPath(map.GridType, new Dictionary<(int Col, int Row), TerrainKind>(), new HashSet<(int Col, int Row)>(), (token.X, token.Y), to,
				token.Size, MapTerrain.MaxPath, (col, row) => MapGeometry.Inside(map.GridType, map.GridSize, map.GridOffsetX, map.GridOffsetY, col, row, token.Size, map.Width, map.Height))?.Path
			?? new List<(int Col, int Row)> { to };

		//	The traps the creature sprang: sprung (revealed if so set), the save they call for waiting with its damage rolled,
		//	the log told (to the masters while the trap is hidden), the masters' notice set
		private async Task SpringTrapsAsync(CampaignMap map, CampaignToken mover, IReadOnlyList<TrapHit> hits, bool italian)
		{
			if (hits.Count == 0)
			{
				return;
			}
			var now = DateTimeOffset.UtcNow;
			var calls = ReadSaves(map.SaveCalls);
			var colors = await CampaignAccess.EnsureColorsAsync(_context, map.CampaignId);
			foreach (var hit in hits)
			{
				if (map.Tokens.FirstOrDefault(t => t.Id == hit.TrapId) is not { } trap)
				{
					continue;
				}
				var setup = ReadGear(trap.Gear).Trap ?? new TrapSetup();
				trap.PropState = PropState.Open;
				if (setup.Reveal)
				{
					trap.Hidden = false;
				}
				trap.UpdatedAt = now;

				int? damage = null;
				var rolled = new List<RollDieDto>();
				if (setup.SaveAbility is >= 1 and <= 6 && setup.Damage is { } text && TryDamage(text, out var dice, out var flat))
				{
					if (dice is not null)
					{
						var (faces, sum) = DiceNotation.Roll(dice, sides => DiceRandom.Roll(sides));
						rolled = faces.Select(d => new RollDieDto(d.Sides, d.Value, d.Dropped)).ToList();
						damage = Math.Max(0, sum);
					}
					else
					{
						damage = Math.Max(0, flat);
					}
				}
				var name = string.IsNullOrWhiteSpace(trap.Label) ? T(italian, "Trappola", "Trap") : trap.Label;
				if (setup.SaveAbility is >= 1 and <= 6)
				{
					calls.Add(new MapSaveCall
					{
						CasterTokenId = trap.Id,
						Caster = Cut(name, 60),
						Spell = Cut(name, 60),
						Ability = setup.SaveAbility,
						Dc = Math.Max(1, setup.SaveDc),
						Damage = damage,
						DamageType = setup.DamageType,
						Half = setup.Half,
						Condition = setup.Condition,
						CasterHidden = trap.Hidden,
						Targets = new() { new MapSaveTarget { TokenId = mover.Id, Label = Cut(mover.Label, 60) } }
					});
				}
				var save = setup.SaveAbility is >= 1 and <= 6
					? T(italian, $"TS {AbilityName(setup.SaveAbility, true)} CD {setup.SaveDc}", $"{AbilityName(setup.SaveAbility, false)} save DC {setup.SaveDc}")
					: T(italian, "scattata", "sprung");
				_context.CampaignRolls.Add(new CampaignRoll
				{
					CampaignId = map.CampaignId,
					UserId = UserId,
					Roller = Cut(name, 100),
					Color = colors.GetValueOrDefault(UserId, PlayerColors.Master),
					Label = Cut($"{name} → {mover.Label}", 120),
					Expression = damage is null ? string.Empty : setup.Damage ?? string.Empty,
					Dice = JsonSerializer.Serialize(rolled, GearJson),
					Total = damage ?? 0,
					Note = Cut(damage is { } d ? $"{save} · {d}{(setup.DamageType is { } dt ? " " + dt : string.Empty)}" : save, 200),
					Hidden = trap.Hidden || mover.Hidden
				});
				map.TrapAt = now;
				map.TrapTokenId = trap.Id;
				map.TrapVictimId = mover.Id;
			}
			WriteSaves(map, calls);
		}

		//	The last trap sprung while it is news: to the masters with its notes and the DC to find it, to the players once
		//	revealed (never the notes)
		private static MapTrapSprungDto? TrapOf(CampaignMap map, bool runs)
		{
			if (map.TrapAt is not { } at || DateTimeOffset.UtcNow - at > TrapNews
				|| map.Tokens.FirstOrDefault(t => t.Id == map.TrapTokenId) is not { } trap
				|| map.Tokens.FirstOrDefault(t => t.Id == map.TrapVictimId) is not { } victim
				|| (!runs && (trap.Hidden || victim.Hidden)))
			{
				return null;
			}
			var setup = ReadGear(trap.Gear).Trap ?? new TrapSetup();
			return runs
				? new MapTrapSprungDto(trap.Id, trap.Label, victim.Id, victim.Label, at, !trap.Hidden, setup.Notes, setup.SpotDc, setup.SpotSkill, setup.SaveAbility is >= 1 and <= 6)
				: new MapTrapSprungDto(trap.Id, trap.Label, victim.Id, victim.Label, at, true);
		}
	}
}
