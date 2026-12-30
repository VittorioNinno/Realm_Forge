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
	///	The virtual tabletop of a campaign: maps with a grid and tokens. Masters and co-masters prepare the maps, show them
	///	to the table and move every token; a player sees the maps shown and moves the tokens of their own characters. The
	///	table polls the tokens (without the picture) every few seconds. Non-members get 404, like the campaign itself.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/maps")]
	[Authorize]
	public partial class MapsController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		private readonly Realtime.TableSignals? _signals;

		///	<summary>A controller on the database, with the signals that wake the open tables.</summary>
		public MapsController(RealmForgeDbContext context, Realtime.TableSignals? signals = null)
		{
			_context = context;
			_signals = signals;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/campaigns/{campaignId}/maps — the masters see every map, the players the ones shown
		[HttpGet]
		public async Task<ActionResult<List<CampaignMapSummaryDto>>> GetMaps(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role);
			var maps = await _context.CampaignMaps.AsNoTracking()
				.Where(m => m.CampaignId == campaignId && (runs || m.Shown))
				.OrderBy(m => m.CreatedAt)
				.Select(m => new CampaignMapSummaryDto(m.Id, m.Name, m.Shown, m.Width, m.Height, m.UpdatedAt))
				.ToListAsync();
			return Ok(maps);
		}

		//	GET: api/campaigns/{campaignId}/maps/{mapId} — with the picture
		[HttpGet("{mapId:guid}")]
		public async Task<ActionResult<CampaignMapDto>> GetMap(Guid campaignId, Guid mapId)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			var fight = await FightAsync(map);
			var tokens = await TokensAsync(map, role.Value, fight);
			return Ok(new CampaignMapDto(map.Id, map.Name, map.Image, map.Width, map.Height, map.GridSize, map.GridOffsetX, map.GridOffsetY,
				map.Shown, CampaignRules.RunsTheTable(role.Value), Latest(map, fight), tokens, map.GridType, ShapesOf(map, role.Value), TableOf(map, role.Value),
				CombatOf(map, fight, role.Value), TerrainOf(map, role.Value), map.Subtitle));
		}

		//	The terrain as the account sees it: the masters all of it, the players the walls and the difficult cells (the
		//	doors are told by the door tokens they may see, so a secret passage stays secret)
		private static MapTerrainDto TerrainOf(CampaignMap map, CampaignRole role)
		{
			if (CampaignRules.RunsTheTable(role))
			{
				return new MapTerrainDto(map.Terrain.ToList(), map.TerrainBlocks);
			}
			var cells = new List<int>();
			for (var i = 0; i + 2 < map.Terrain.Count; i += 3)
			{
				if (map.Terrain[i + 2] != (int)TerrainKind.Door)
				{
					cells.AddRange(new[] { map.Terrain[i], map.Terrain[i + 1], map.Terrain[i + 2] });
				}
			}
			return new MapTerrainDto(cells, map.TerrainBlocks);
		}

		//	GET: api/campaigns/{campaignId}/maps/{mapId}/state — what the table polls: the grid and the tokens
		//	With after: the answer waits (up to 20 seconds) for something to change after that moment, so that the table
		//	sees a move as soon as it happens instead of at the next poll
		[HttpGet("{mapId:guid}/state")]
		public async Task<ActionResult<MapStateDto>> GetState(Guid campaignId, Guid mapId, [FromQuery] DateTimeOffset? after)
		{
			if (after is { } since)
			{
				await WaitForChangeAsync(campaignId, mapId, since, HttpContext.RequestAborted);
			}
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			var fight = await FightAsync(map);
			return Ok(new MapStateDto(map.Id, map.Name, map.GridSize, map.GridOffsetX, map.GridOffsetY, map.Shown, Latest(map, fight),
				await TokensAsync(map, role.Value, fight), map.GridType, ShapesOf(map, role.Value), TableOf(map, role.Value), CombatOf(map, fight, role.Value),
				TerrainOf(map, role.Value)));
		}

		//	POST: api/campaigns/{campaignId}/maps — masters and co-masters
		[HttpPost]
		public async Task<ActionResult<CampaignMapSummaryDto>> CreateMap(Guid campaignId, [FromBody] SaveMapDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role))
			{
				return Forbid();
			}
			if (Validate(dto, requireImage: true) is { } error)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}
			if (await _context.CampaignMaps.CountAsync(m => m.CampaignId == campaignId) >= MapRules.MaxMaps)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MapRules.MaxMaps} maps per campaign.");
			}
			var map = new CampaignMap { CampaignId = campaignId, CreatedById = UserId };
			Apply(map, dto);
			if (dto.Import is { } import && ApplyImport(map, import) is { } invalid)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: invalid);
			}
			_context.CampaignMaps.Add(map);
			await _context.SaveChangesAsync();
			return Ok(new CampaignMapSummaryDto(map.Id, map.Name, map.Shown, map.Width, map.Height, map.UpdatedAt));
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId} — name, grid, shown to the table, a new picture
		[HttpPut("{mapId:guid}")]
		public async Task<IActionResult> UpdateMap(Guid campaignId, Guid mapId, [FromBody] SaveMapDto dto)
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
			if (Validate(dto, requireImage: false) is { } error)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}
			Apply(map, dto);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/duplicate — a copy with its tokens, put away from the players
		[HttpPost("{mapId:guid}/duplicate")]
		public async Task<ActionResult<CampaignMapSummaryDto>> DuplicateMap(Guid campaignId, Guid mapId, [FromQuery] string? name)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (await _context.CampaignMaps.CountAsync(m => m.CampaignId == campaignId) >= MapRules.MaxMaps)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MapRules.MaxMaps} maps per campaign.");
			}
			var title = string.IsNullOrWhiteSpace(name) ? $"{map.Name} (2)" : name.Trim();
			var copy = new CampaignMap
			{
				CampaignId = campaignId,
				Name = title.Length > 120 ? title[..120] : title,
				Image = map.Image,
				Width = map.Width,
				Height = map.Height,
				GridType = map.GridType,
				GridSize = map.GridSize,
				GridOffsetX = map.GridOffsetX,
				GridOffsetY = map.GridOffsetY,
				Shown = false,
				FogEnabled = map.FogEnabled,
				Fog = map.Fog.ToList(),
				Terrain = map.Terrain.ToList(),
				TerrainBlocks = map.TerrainBlocks,
				HighGround = map.HighGround
			};
			foreach (var t in map.Tokens)
			{
				copy.Tokens.Add(new CampaignToken
				{
					Label = t.Label, Color = t.Color, Kind = t.Kind, CharacterId = t.CharacterId, MonsterId = t.MonsterId,
					X = t.X, Y = t.Y, Size = t.Size, Hidden = t.Hidden, Layer = t.Layer, Elevation = t.Elevation, Movement = t.Movement,
					ControlledBy = t.ControlledBy.ToList(), Hp = t.Hp, MaxHp = t.MaxHp, Conditions = t.Conditions.ToList(),
					PropType = t.PropType, PropState = t.PropState, PlayersInteract = t.PlayersInteract, ImageId = t.ImageId
				});
			}
			foreach (var shape in map.Shapes)
			{
				copy.Shapes.Add(new CampaignMapShape
				{
					OwnerId = shape.OwnerId, Kind = shape.Kind, Points = shape.Points.ToList(), Color = shape.Color, Text = shape.Text,
					Size = shape.Size, MasterOnly = shape.MasterOnly
				});
			}
			_context.CampaignMaps.Add(copy);
			await _context.SaveChangesAsync();
			return Ok(new CampaignMapSummaryDto(copy.Id, copy.Name, copy.Shown, copy.Width, copy.Height, copy.UpdatedAt));
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/display — the map on the players' table; the others are put away
		[HttpPost("{mapId:guid}/display")]
		public async Task<IActionResult> DisplayMap(Guid campaignId, Guid mapId)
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
			var now = DateTimeOffset.UtcNow;
			foreach (var other in await _context.CampaignMaps.Where(m => m.CampaignId == campaignId && m.Id != mapId && m.Shown).ToListAsync())
			{
				other.Shown = false;
				other.UpdatedAt = now;
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			//	A map new to the players raises the curtain with its name on every screen
			if (!map.Shown)
			{
				campaign.CurtainAt = now;
				campaign.CurtainMapId = mapId;
				campaign.CurtainHandoutId = null;
			}
			map.Shown = true;
			map.UpdatedAt = now;
			//	The sound scene tied to the map starts with it
			await SoundsController.StartForMapAsync(_context, campaign, mapId);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	DELETE: api/campaigns/{campaignId}/maps/{mapId}/display — the map taken off the players' table
		[HttpDelete("{mapId:guid}/display")]
		public async Task<IActionResult> HideMap(Guid campaignId, Guid mapId)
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
			map.Shown = false;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	DELETE: api/campaigns/{campaignId}/maps/{mapId}
		[HttpDelete("{mapId:guid}")]
		public async Task<IActionResult> DeleteMap(Guid campaignId, Guid mapId)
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
			foreach (var scene in await _context.CampaignSoundScenes.Where(s => s.MapId == map.Id).ToListAsync())
			{
				scene.MapId = null;
			}
			_context.CampaignMaps.Remove(map);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/tokens — masters and co-masters
		[HttpPost("{mapId:guid}/tokens")]
		public async Task<ActionResult<MapTokenDto>> AddToken(Guid campaignId, Guid mapId, [FromBody] SaveTokenDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (map.Tokens.Count >= MapRules.MaxTokens)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MapRules.MaxTokens} tokens per map.");
			}
			if (await ValidateTokenAsync(campaignId, map, dto) is { } error)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}
			var before = TokensBefore(map, role.Value);
			var token = new CampaignToken { MapId = map.Id };
			await ApplyAsync(campaignId, token, dto);
			_context.CampaignTokens.Add(token);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberTokensAsync(map, before, token);
			await _context.SaveChangesAsync();
			return Ok(ToDto(token, true));
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId} — masters and co-masters
		[HttpPut("{mapId:guid}/tokens/{tokenId:guid}")]
		public async Task<IActionResult> UpdateToken(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] SaveTokenDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				//	Whoever controls a token chooses the colour of its ring, nothing else
				if (!await ControlsAsync(token))
				{
					return Forbid();
				}
				if (dto.Color is not { } ring || !System.Text.RegularExpressions.Regex.IsMatch(ring, "^#[0-9a-fA-F]{6}$"))
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Choose a colour.");
				}
				token.Color = ring.ToLowerInvariant();
				token.UpdatedAt = map.UpdatedAt = DateTimeOffset.UtcNow;
				await _context.SaveChangesAsync();
				return NoContent();
			}
			if (await ValidateTokenAsync(campaignId, map, dto) is { } error)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}
			var before = TokensBefore(map, role.Value);
			await ApplyAsync(campaignId, token, dto);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberTokensAsync(map, before);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/interact — a player opens or closes an object the
		//	masters let them use (a locked or barred one stays as it is: 409); a master toggles any
		[HttpPost("{mapId:guid}/tokens/{tokenId:guid}/interact")]
		public async Task<ActionResult<MapTokenDto>> Interact(Guid campaignId, Guid mapId, Guid tokenId)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			var runs = role is { } r && CampaignRules.RunsTheTable(r);
			if (map is null || role is null || token is null || token.Kind != TokenKind.Prop || (!runs && token.Hidden))
			{
				return NotFound();
			}
			if (!runs && (!token.PlayersInteract || !map.Shown || (map.FogEnabled && UnderFog(map, token)) || PropRules.Leads(token.PropType)))
			{
				return Forbid();
			}
			if (PropRules.Toggle(token.PropState) is not { } next)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "It does not move.", detail: token.PropState.ToString());
			}
			var before = TokensBefore(map, role.Value);
			token.PropState = next;
			token.UpdatedAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberTokensAsync(map, before);
			await _context.SaveChangesAsync();
			return Ok(ToDto(token, runs));
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/move — a master any token, a player their own
		[HttpPost("{mapId:guid}/tokens/{tokenId:guid}/move")]
		public async Task<IActionResult> MoveToken(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] MoveTokenDto dto, [FromQuery] LanguageCode? lang)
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
			if (!OnMap(map, dto.X, dto.Y, token.Size))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The token would leave the map.");
			}
			//	The cells the move costs: the way around the walls for a player, else the straight distance
			var cost = MapGeometry.Distance(map.GridType, token.X, token.Y, dto.X, dto.Y);
			List<(int Col, int Row)>? route = null;
			//	A player's token goes around the walls and the closed doors: no way there, no move
			if (!CampaignRules.RunsTheTable(role.Value) && map.TerrainBlocks && token.Kind != TokenKind.Prop
				&& Math.Max(Math.Abs(dto.X - token.X), Math.Abs(dto.Y - token.Y)) <= MapTerrain.MaxPath)
			{
				var closed = map.Tokens.Where(t => t.Kind == TokenKind.Prop && t.PropType is { } type && MapTerrain.Closes(type, t.PropState))
					.SelectMany(t => MapTerrain.Footprint(map.GridType, t.X, t.Y, t.Size));
				if (MapTerrain.Route(map.GridType, map.GridSize, map.GridOffsetX, map.GridOffsetY, map.Width, map.Height, map.Terrain, closed,
					(token.X, token.Y), (dto.X, dto.Y), token.Size) is not { } way)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: "Walls or closed doors are in the way.");
				}
				cost = way.Cost;
				route = way.Path;
			}
			//	In a fight a player moves a creature only on its own turn
			if (!CampaignRules.RunsTheTable(role.Value) && token.Kind != TokenKind.Prop && token.CombatantId is { } moverId
				&& await FightAsync(map, track: false) is { } current && current.Encounter.Round > 0 && current.Encounter.CurrentId != moverId
				&& current.Combatants.Any(c => c.Id == moverId))
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "Not its turn.", detail: "turn");
			}
			//	A grappled creature does not move by itself (its speed is 0); a master moves it anyway
			if (!CampaignRules.RunsTheTable(role.Value) && token.CombatantId is { } heldId
				&& await FightAsync(map, track: false) is { } held && held.Combatants.FirstOrDefault(c => c.Id == heldId) is { GrappledBy: not null })
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "Grappled: its speed is 0.", detail: "grappled");
			}
			//	Unconscious, paralyzed, petrified, restrained, grappled: speed 0 (the detail names the condition)
			if (!CampaignRules.RunsTheTable(role.Value) && token.Kind != TokenKind.Prop && ConditionLimits.MoveBlocker(await MoveConditionsAsync(map, token)) is { } stuck)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: ConditionLimits.NoMoveText(stuck, false), detail: stuck);
			}
			var before = TokensBefore(map, role.Value);
			var from = (token.X, token.Y);
			//	An armed trap on the way springs: the creature stops on its first cell (unless the trap lets it go on)
			(int Col, int Row) to = (dto.X, dto.Y);
			var traps = ArmedTraps(map, token);
			var hits = traps.Count == 0 ? new List<TrapHit>() : MapTraps.Hits(map.GridType, from, WayOf(map, token, to, route), token.Size, traps);
			var stop = MapTraps.StopAt(hits, traps, to);
			if (stop != to)
			{
				cost = MapGeometry.Distance(map.GridType, token.X, token.Y, stop.Col, stop.Row);
			}
			token.X = stop.Col;
			token.Y = stop.Row;
			token.UpdatedAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			//	A rider moving by itself gets off its mount; the riders of a mount move with it
			var riding = ReadGear(token.Gear);
			if (riding.MountedOn is not null)
			{
				riding.MountedOn = null;
				WriteGear(token, riding);
			}
			foreach (var rider in map.Tokens.Where(t => t.Id != token.Id && ReadGear(t.Gear).MountedOn == token.Id))
			{
				rider.X = token.X;
				rider.Y = token.Y;
				rider.UpdatedAt = map.UpdatedAt;
			}
			await AfterMoveAsync(map, token, from, cost);
			await SpringTrapsAsync(map, token, hits, lang != LanguageCode.En);
			await RememberTokensAsync(map, before);
			await _context.SaveChangesAsync();
			//	A player hears of a hidden trap that let it go on only from the masters
			var told = CampaignRules.RunsTheTable(role.Value) || stop != to
				|| hits.Any(h => map.Tokens.FirstOrDefault(t => t.Id == h.TrapId) is { Hidden: false });
			return Ok(new MoveTokenResultDto(token.X, token.Y, hits.Count > 0 && told));
		}

		//	A token that leaves the reach of a creature of the other side, in a fight and without Disengage, offers it an attack
		//	of opportunity: whoever controls that creature sees it and takes it (with its reaction) or lets it go
		//	On its own turn the cells moved are counted (the speed left); then the attacks of opportunity
		private async Task AfterMoveAsync(CampaignMap map, CampaignToken mover, (int X, int Y) from, int cost)
		{
			if (mover.Kind == TokenKind.Prop || mover.CombatantId is null)
			{
				return;
			}
			var fight = await FightAsync(map, track: true);
			if (fight is null || fight.Encounter.Round <= 0 || fight.Combatants.FirstOrDefault(c => c.Id == mover.CombatantId) is not { } moving)
			{
				return;
			}
			var offered = false;

			//	The creatures it grapples come along (dragging costs double); a grapple ends when the two are apart
			var dragged = fight.Combatants.Where(c => c.GrappledBy == moving.Id).ToList();
			foreach (var heldOne in dragged)
			{
				if (map.Tokens.FirstOrDefault(t => t.CombatantId == heldOne.Id) is { } heldToken && OnMap(map, heldToken.X + mover.X - from.X, heldToken.Y + mover.Y - from.Y, heldToken.Size))
				{
					heldToken.X += mover.X - from.X;
					heldToken.Y += mover.Y - from.Y;
					heldToken.UpdatedAt = map.UpdatedAt;
				}
			}
			if (fight.Encounter.CurrentId == moving.Id)
			{
				moving.Moved += dragged.Count > 0 ? cost * 2 : cost;
				offered = true;
			}
			offered |= await ReleaseGrapplesAsync(map, fight);
			//	A creature that enters an aura (dragged ones too), the creatures an aura reaches as its owner moves
			await TouchAurasAsync(map, fight, mover, from);
			foreach (var heldOne in dragged)
			{
				if (map.Tokens.FirstOrDefault(t => t.CombatantId == heldOne.Id) is { } heldToken)
				{
					await TouchAurasAsync(map, fight, heldToken, (heldToken.X - mover.X + from.X, heldToken.Y - mover.Y + from.Y));
				}
			}
			if (moving.Disengaged)
			{
				Save(fight, fight.Combatants);
				return;
			}
			static bool PartySide(CampaignToken t) => t.CharacterId is not null || t.ControlledBy.Count > 0;
			foreach (var other in map.Tokens.Where(t => t.Id != mover.Id && t.Kind != TokenKind.Prop && t.CombatantId is not null && PartySide(t) != PartySide(mover)))
			{
				if (fight.Combatants.FirstOrDefault(c => c.Id == other.CombatantId) is not { } reactor || reactor.ReactionUsed
					|| reactor.Conditions.Any(k => k is "incapacitated" or "paralyzed" or "petrified" or "stunned" or "unconscious")
					|| (reactor.Kind != CombatantKind.Character && reactor.MaxHp > 0 && reactor.Hp <= 0))
				{
					continue;
				}
				var before = MapHeight.Gap(TableCombat.Gap(map.GridType, from.X, from.Y, mover.Size, other.X, other.Y, other.Size), mover.Elevation, other.Elevation);
				var after = MapHeight.Gap(TableCombat.Gap(map.GridType, mover.X, mover.Y, mover.Size, other.X, other.Y, other.Size), mover.Elevation, other.Elevation);
				if (before <= 1 && after > 1)
				{
					reactor.OpportunityOn = mover.Id;
					reactor.OpportunityX = from.X;
					reactor.OpportunityY = from.Y;
					offered = true;
				}
			}
			if (offered)
			{
				Save(fight, fight.Combatants);
			}
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/turn — what a token does with its turn: an action
		//	(Dash, Disengage, Dodge, Help, Hide, Ready, Search, another), a bonus action, the weapon taken in hand (the
		//	first change of the turn is the free interaction, a second one takes the action), an attack of opportunity let go
		[HttpPost("{mapId:guid}/tokens/{tokenId:guid}/turn")]
		public async Task<IActionResult> TakeTurnAction(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] TurnActionDto dto, [FromQuery] LanguageCode? lang)
		{
			var italian = lang != LanguageCode.En;
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			if (!runs && !await ControlsAsync(token))
			{
				return Forbid();
			}
			var fight = await FightAsync(map, track: true);
			if (fight?.Combatants.FirstOrDefault(c => c.Id == token.CombatantId) is not { } who)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Non è in combattimento.", "Not in a fight."));
			}
			var kind = dto.Kind.Trim().ToLowerInvariant();
			if (kind == "reset")
			{
				//	A master gives a creature its turn back (an action marked by mistake)
				if (!runs)
				{
					return Forbid();
				}
				EncounterRules.StartTurn(who);
			}
			else if (kind == "pass")
			{
				who.OpportunityOn = null;
			}
			else if (kind == "trigger")
			{
				//	The trigger of a readied action came: told by a master or by whoever controls it
				if (who.ReadyWhat is null)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Nessuna azione preparata.", "No readied action."));
				}
				who.ReadyFired = true;
			}
			else if (kind == "release")
			{
				//	The readied action let go: it takes the reaction (a readied attack spends it when it is made)
				if (who.ReadyWhat is null)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Nessuna azione preparata.", "No readied action."));
				}
				if (who.ReactionUsed && !runs)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "La reazione è già stata usata.", "The reaction was already used."));
				}
				if (dto.Wield != "attack")
				{
					who.ReactionUsed = true;
				}
				EncounterRules.ClearReady(who);
			}
			else if (kind == "delay")
			{
				//	A spell just cast that Slow (2014) holds back until the next turn of its caster
				var delayed = (dto.What ?? string.Empty).Trim();
				if (delayed.Length is 0 or > 60 || dto.SpellId is null || dto.Trigger is { Length: > 120 })
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: T(italian, "Incantesimo non valido.", "Invalid spell."));
				}
				who.DelayedWhat = delayed;
				who.DelayedSpellId = dto.SpellId;
				who.DelayedLevel = Math.Clamp(dto.Level ?? 0, 0, 9);
				who.DelayedMeta = string.IsNullOrWhiteSpace(dto.Trigger) ? null : dto.Trigger.Trim();
				who.DelayedRound = fight.Encounter.Round;
			}
			else if (kind == "complete")
			{
				//	The delayed spell takes the action of the turn after
				if (who.DelayedWhat is null)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Nessun incantesimo da completare.", "No spell to complete."));
				}
				if (!runs && (fight.Encounter.CurrentId != who.Id || !EncounterRules.DelayedDue(who, fight.Encounter.Round)))
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "L'incantesimo si completa nel tuo prossimo turno.", "The spell is completed on your next turn."));
				}
				if (!runs && who.ActionSpent is not null)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "L'azione di questo turno è già stata usata.", "The action of this turn was already used."));
				}
				who.ActionSpent = TableCombat.SpentOther;
				EncounterRules.ClearDelayed(who);
			}
			else if (kind == "waste")
			{
				EncounterRules.ClearDelayed(who);
			}
			else if (kind == "unready")
			{
				EncounterRules.ClearReady(who);
			}
			else if (kind == "ready")
			{
				//	An action readied on its own turn: the action now, the reaction when the trigger comes
				var trigger = (dto.Trigger ?? string.Empty).Trim();
				var what = (dto.What ?? string.Empty).Trim();
				if (trigger.Length is 0 or > 120 || what.Length is 0 or > 60)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: T(italian, "Scrivi l'innesco e cosa prepari.", "Write the trigger and what is readied."));
				}
				if (fight.Encounter.CurrentId != who.Id && !runs)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Non è il tuo turno.", "It is not your turn."));
				}
				if (who.ActionSpent is not null && !runs)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "L'azione di questo turno è già stata usata.", "The action of this turn was already used."));
				}
				who.ActionSpent = TableCombat.SpentOther;
				who.ReadyTrigger = trigger;
				who.ReadyWhat = what;
				who.ReadySpellId = dto.SpellId;
				who.ReadyLevel = Math.Clamp(dto.Level ?? 0, 0, 9);
				who.ReadyFired = false;
			}
			else if (kind == "cast" && dto.Wield is "action" or "bonus" or "reaction")
			{
				//	A spell: its part of the turn (a reaction at any time, the others on its own turn) and, for a character, the
				//	spells already cast this turn
				var part = dto.Wield;
				var level = Math.Clamp(dto.Level ?? 0, 0, 9);
				var mine = fight.Encounter.CurrentId == who.Id;
				if (part != "reaction" && !mine && !runs)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Non è il tuo turno.", "It is not your turn."));
				}
				string? refused = part switch
				{
					"action" when who.ActionSpent is not null => T(italian, "L'azione di questo turno è già stata usata.", "The action of this turn was already used."),
					"bonus" when who.BonusUsed => T(italian, "L'azione bonus di questo turno è già stata usata.", "The bonus action of this turn was already used."),
					"reaction" when who.ReactionUsed => T(italian, "La reazione è già stata usata.", "The reaction was already used."),
					_ => null
				};
				if (refused is null && part != "reaction" && who.CharacterId is { } characterId)
				{
					var edition = await _context.Characters.AsNoTracking().Where(c => c.Id == characterId).Select(c => c.Ruleset).FirstOrDefaultAsync();
					refused = EncounterRules.SpellRefused(who, part, level, edition == RulesetVersion.Dnd5e_2014) switch
					{
						"slot" => T(italian, "In questo turno è già stato lanciato un incantesimo di 1° livello o superiore: ora solo trucchetti.", "A spell of level 1 or higher was already cast this turn: only cantrips now."),
						"bonus" => T(italian, "Con un incantesimo lanciato come azione bonus, l'altro del turno può essere solo un trucchetto.", "With a spell cast as a bonus action, the other spell of the turn can only be a cantrip."),
						_ => null
					};
				}
				if (refused is not null && !runs)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: refused);
				}
				switch (part)
				{
					case "action":
						who.ActionSpent = TableCombat.SpentOther;
						break;
					case "bonus":
						who.BonusUsed = true;
						break;
					default:
						who.ReactionUsed = true;
						break;
				}
				if (part != "reaction")
				{
					EncounterRules.SpellCast(who, part, level);
				}
			}
			else
			{
				var mine = fight.Encounter.CurrentId == who.Id;
				if (!mine && !runs)
				{
					return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Non è il tuo turno.", "It is not your turn."));
				}
				switch (kind)
				{
					case "dash" or "disengage" or "dodge" or "help" or "hide" or "ready" or "search" or "other":
						if (who.ActionSpent is not null && !runs)
						{
							return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "L'azione di questo turno è già stata usata.", "The action of this turn was already used."));
						}
						who.ActionSpent = TableCombat.SpentOther;
						who.Dashed |= kind == "dash";
						who.Disengaged |= kind == "disengage";
						who.Dodging |= kind == "dodge";
						break;
					case "surge":
						//	Action Surge: one more action this turn
						who.ActionSpent = null;
						who.AttacksMade = 0;
						break;
					case "bonus":
						if (who.BonusUsed && !runs)
						{
							return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "L'azione bonus di questo turno è già stata usata.", "The bonus action of this turn was already used."));
						}
						who.BonusUsed = true;
						break;
					case "wield" when dto.Wield is "melee" or "ranged":
						if (who.Wield == dto.Wield)
						{
							break;
						}
						if (who.Interacted && !runs)
						{
							if (who.ActionSpent is not null)
							{
								return Problem(statusCode: StatusCodes.Status409Conflict, title: T(italian, "Hai già cambiato arma e l'azione è usata.", "The weapon was already changed and the action is used."));
							}
							who.ActionSpent = TableCombat.SpentOther;
						}
						who.Interacted = true;
						who.Wield = dto.Wield;
						break;
					default:
						return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown action.");
				}
			}
			Save(fight, fight.Combatants);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	DELETE: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}
		[HttpDelete("{mapId:guid}/tokens/{tokenId:guid}")]
		public async Task<IActionResult> DeleteToken(Guid campaignId, Guid mapId, Guid tokenId)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			var before = TokensBefore(map, role.Value);
			_context.CampaignTokens.Remove(token);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberTokensAsync(map, before);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// ===== Drawings, texts, notes, areas =====

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/shapes — everyone at the table draws for themselves (MapRules.IsPrivate);
		//	the areas of spells, and the masters' texts they share, are for the whole table
		[HttpPost("{mapId:guid}/shapes")]
		public async Task<ActionResult<MapShapeDto>> AddShape(Guid campaignId, Guid mapId, [FromBody] SaveShapeDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			var needed = dto.Kind switch
			{
				ShapeKind.Freehand => 4,
				ShapeKind.Text => 2,
				_ => 4
			};
			if (!Enum.IsDefined(dto.Kind) || dto.Points.Count < needed || dto.Points.Count > MapRules.MaxShapePoints || dto.Points.Count % 2 == 1
				|| dto.Points.Any(v => double.IsNaN(v) || double.IsInfinity(v) || v < -map.Width - map.Height || v > 2 * (map.Width + map.Height))
				|| (dto.Kind == ShapeKind.Text && (string.IsNullOrWhiteSpace(dto.Text) || dto.Text.Trim().Length > MapRules.MaxShapeText))
				|| (MapRules.IsArea(dto.Kind) && dto.Size is < 1 or > MapRules.MaxAreaSize)
				|| (dto.Color is { } color && !System.Text.RegularExpressions.Regex.IsMatch(color, "^#[0-9a-fA-F]{6}$")))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Kind, points, text, size or colour out of range.");
			}
			//	Locked by the masters: the players keep only what they draw for themselves
			if (!runs && map.PlayersLocked && !MapRules.IsPrivate(dto.Kind, false, dto.Shared))
			{
				return Forbid();
			}
			if (map.Shapes.Count >= MapRules.MaxShapes)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MapRules.MaxShapes} drawings per map.");
			}
			var before = ShapesBefore(map, role.Value);
			var colors = await CampaignAccess.EnsureColorsAsync(_context, campaignId);
			var shape = new CampaignMapShape
			{
				MapId = map.Id,
				OwnerId = UserId,
				Kind = dto.Kind,
				Points = dto.Points.Select(v => Math.Round(v, 1)).ToList(),
				Color = dto.Color ?? (runs ? PlayerColors.Master : colors.TryGetValue(UserId, out var mine) ? mine : PlayerColors.Master),
				//	A text, or the spell an area belongs to (Silence: the table knows who is inside it)
				Text = dto.Kind == ShapeKind.Text ? dto.Text!.Trim()
					: MapRules.IsArea(dto.Kind) && !string.IsNullOrWhiteSpace(dto.Text) ? dto.Text.Trim() is var spell && spell.Length > MapRules.MaxShapeText ? spell[..MapRules.MaxShapeText] : spell
					: null,
				Size = MapRules.IsArea(dto.Kind) ? dto.Size : 0,
				MasterOnly = MapRules.IsPrivate(dto.Kind, runs, dto.Shared)
			};
			_context.CampaignMapShapes.Add(shape);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberShapesAsync(map, before, shape);
			await _context.SaveChangesAsync();
			return Ok(ShapeDto(shape, runs));
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/shapes/{shapeId}/move — a text somewhere else: its author, or a master
		//	for a text the table sees
		[HttpPut("{mapId:guid}/shapes/{shapeId:guid}/move")]
		public async Task<ActionResult<MapShapeDto>> MoveShape(Guid campaignId, Guid mapId, Guid shapeId, [FromBody] MoveShapeDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var shape = map?.Shapes.FirstOrDefault(s => s.Id == shapeId);
			if (map is null || role is null || shape is null || !MapRules.Sees(shape.Kind, shape.MasterOnly, shape.OwnerId == UserId))
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			if (!MapRules.CanMoveShape(shape.Kind, shape.MasterOnly, shape.OwnerId == UserId, runs))
			{
				return Forbid();
			}
			if (dto.Points.Count != 2 || dto.Points.Any(v => double.IsNaN(v) || double.IsInfinity(v))
				|| dto.Points[0] < 0 || dto.Points[1] < 0 || dto.Points[0] > map.Width || dto.Points[1] > map.Height)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The text must stay on the map.");
			}
			var before = ShapesBefore(map, role.Value);
			shape.Points = dto.Points.Select(v => Math.Round(v, 1)).ToList();
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberShapesAsync(map, before);
			await _context.SaveChangesAsync();
			return Ok(ShapeDto(shape, runs));
		}

		//	DELETE: api/campaigns/{campaignId}/maps/{mapId}/shapes/{shapeId} — its author, or a master for what the table sees
		[HttpDelete("{mapId:guid}/shapes/{shapeId:guid}")]
		public async Task<IActionResult> DeleteShape(Guid campaignId, Guid mapId, Guid shapeId)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var shape = map?.Shapes.FirstOrDefault(s => s.Id == shapeId);
			if (map is null || role is null || shape is null || !MapRules.Sees(shape.Kind, shape.MasterOnly, shape.OwnerId == UserId))
			{
				return NotFound();
			}
			if (!MapRules.CanDeleteShape(shape.Kind, shape.MasterOnly, shape.OwnerId == UserId, CampaignRules.RunsTheTable(role.Value)))
			{
				return Forbid();
			}
			var before = ShapesBefore(map, role.Value);
			_context.CampaignMapShapes.Remove(shape);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberShapesAsync(map, before);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	DELETE: api/campaigns/{campaignId}/maps/{mapId}/shapes — clears the drawings, texts and areas: a player their own, a
		//	master also everything the table sees (never what the others keep for themselves)
		[HttpDelete("{mapId:guid}/shapes")]
		public async Task<IActionResult> ClearShapes(Guid campaignId, Guid mapId)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			var before = ShapesBefore(map, role.Value);
			var gone = map.Shapes.Where(s => MapRules.Sees(s.Kind, s.MasterOnly, s.OwnerId == UserId)
				&& MapRules.CanDeleteShape(s.Kind, s.MasterOnly, s.OwnerId == UserId, runs)).ToList();
			_context.CampaignMapShapes.RemoveRange(gone);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await RememberShapesAsync(map, before);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/shapes/erase — the drawings, texts and areas in a box that the
		//	account may remove (the same as one by one)
		[HttpPost("{mapId:guid}/shapes/erase")]
		public async Task<ActionResult<int>> EraseArea(Guid campaignId, Guid mapId, [FromBody] EraseAreaDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (new[] { dto.X, dto.Y, dto.Width, dto.Height }.Any(v => double.IsNaN(v) || double.IsInfinity(v)) || dto.Width <= 0 || dto.Height <= 0)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Draw a box on the map.");
			}
			var runs = CampaignRules.RunsTheTable(role.Value);
			var before = ShapesBefore(map, role.Value);
			var gone = map.Shapes.Where(s => MapRules.Sees(s.Kind, s.MasterOnly, s.OwnerId == UserId)
				&& MapRules.CanDeleteShape(s.Kind, s.MasterOnly, s.OwnerId == UserId, runs)
				&& MapRules.Touches(s.Points, dto.X, dto.Y, dto.Width, dto.Height)).ToList();
			if (gone.Count > 0)
			{
				_context.CampaignMapShapes.RemoveRange(gone);
				map.UpdatedAt = DateTimeOffset.UtcNow;
				await RememberShapesAsync(map, before);
				await _context.SaveChangesAsync();
			}
			return Ok(gone.Count);
		}

		// ===== Fog of war, pings, the view =====

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/fog — masters and co-masters
		[HttpPut("{mapId:guid}/fog")]
		public async Task<IActionResult> SaveFog(Guid campaignId, Guid mapId, [FromBody] SaveFogDto dto)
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
			if (!MapFog.Valid(dto.Fog))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Fog steps out of range.");
			}
			await RememberFogAsync(map, role.Value);
			map.FogEnabled = dto.Enabled;
			map.Fog = dto.Fog.Select(v => Math.Round(v, 1)).ToList();
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/terrain — the masters paint walls, difficult terrain and doors (or
		//	replace the whole terrain), and say whether the players' tokens go around them
		[HttpPut("{mapId:guid}/terrain")]
		public async Task<ActionResult<MapTerrainDto>> SaveTerrain(Guid campaignId, Guid mapId, [FromBody] SaveTerrainDto dto)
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
			if (!Enum.IsDefined(dto.Kind) || (dto.Replace ? !MapTerrain.Valid(dto.Cells)
				: dto.Cells.Count % 2 != 0 || dto.Cells.Count / 2 > MapTerrain.MaxCells || dto.Cells.Any(v => v is < -1 or >= 1000)))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Terrain cells out of range.");
			}
			await RememberTerrainAsync(map, role.Value);
			map.Terrain = dto.Replace ? MapTerrain.Write(MapTerrain.Read(dto.Cells)) : MapTerrain.Paint(map.Terrain, dto.Cells, dto.Kind);
			map.TerrainBlocks = dto.BlockPlayers;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(new MapTerrainDto(map.Terrain.ToList(), map.TerrainBlocks));
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/ping — anyone at the table points at something
		[HttpPost("{mapId:guid}/ping")]
		public async Task<IActionResult> Ping(Guid campaignId, Guid mapId, [FromBody] SendPingDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: false);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (dto.X < 0 || dto.Y < 0 || dto.X > map.Width || dto.Y > map.Height)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The point is outside the map.");
			}
			if (!Enum.IsDefined(dto.Kind))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown kind of ping.");
			}
			//	A player: not while the masters keep the pings for themselves, and one every few seconds
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				if (map.PlayersLocked)
				{
					return Forbid();
				}
				var now = DateTimeOffset.UtcNow;
				var key = $"{UserId}:{map.Id}";
				if (LastPings.TryGetValue(key, out var last) && now - last < MapRules.PingEvery)
				{
					return Problem(statusCode: StatusCodes.Status429TooManyRequests, title: "One ping every few seconds.");
				}
				LastPings[key] = now;
				if (LastPings.Count > 5000)
				{
					LastPings.Clear();
				}
			}
			var colors = await CampaignAccess.EnsureColorsAsync(_context, campaignId);
			map.PingX = Math.Round(dto.X, 1);
			map.PingY = Math.Round(dto.Y, 1);
			map.PingColor = CampaignRules.RunsTheTable(role.Value) ? PlayerColors.Master : colors.TryGetValue(UserId, out var mine) ? mine : PlayerColors.Master;
			map.PingKind = (int)dto.Kind;
			map.PingAngle = dto.Kind == PingKind.Move ? MapSignals.Angle(dto.Angle) : null;
			map.PingAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, DateTimeOffset> LastPings = new();

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/lock — the masters stop (or allow again) the players' areas and pings
		[HttpPut("{mapId:guid}/lock")]
		public async Task<IActionResult> LockPlayers(Guid campaignId, Guid mapId, [FromBody] PlayersLockDto dto)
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
			map.PlayersLocked = dto.Locked;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/focus — the masters bring every player's view to a point
		[HttpPost("{mapId:guid}/focus")]
		public async Task<IActionResult> Focus(Guid campaignId, Guid mapId, [FromBody] MapPointDto dto)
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
			if (dto.X < 0 || dto.Y < 0 || dto.X > map.Width || dto.Y > map.Height || dto.Zoom is < 0.1 or > 3)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The point is outside the map.");
			}
			map.FocusX = Math.Round(dto.X, 1);
			map.FocusY = Math.Round(dto.Y, 1);
			map.FocusZoom = Math.Round(dto.Zoom, 2);
			map.FocusAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// ===== Combat =====

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/combat — an encounter starts on the map: shown to the players, the
		//	initiative rolled for whoever has none, a token for every combatant without one (the characters' tokens are
		//	reused)
		[HttpPost("{mapId:guid}/combat")]
		public async Task<IActionResult> StartCombat(Guid campaignId, Guid mapId, [FromBody] StartCombatDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			var encounter = await _context.CampaignEncounters.FirstOrDefaultAsync(e => e.Id == dto.EncounterId && e.CampaignId == campaignId);
			if (encounter is null)
			{
				return NotFound();
			}
			var combatants = EncountersController.Read(encounter.Combatants);
			//	A fight never started opens on the initiative phase (everyone rolls or the master writes the values); one
			//	under way goes on, with the initiative rolled for whoever has none
			var rolling = encounter.Round <= 0;
			if (!rolling)
			{
				foreach (var c in combatants.Where(c => c.Initiative is null))
				{
					c.Initiative = RealmForge.Shared.Rules.DiceRandom.D20() + c.InitiativeBonus;
				}
			}
			var monsterIds = combatants.Where(c => c.MonsterId is not null).Select(c => c.MonsterId!.Value).Distinct().ToList();
			var sizes = await _context.Monsters.AsNoTracking().Where(m => monsterIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => new { m.Size, m.IsNpc });
			var colors = await CampaignAccess.EnsureColorsAsync(_context, campaignId);
			foreach (var c in combatants)
			{
				var token = map.Tokens.FirstOrDefault(t => t.CombatantId == c.Id)
					?? (c.CharacterId is { } characterId ? map.Tokens.FirstOrDefault(t => t.CharacterId == characterId) : null);
				//	The starting cell chosen in the encounter, when it is fought on this map and the cell is on it
				(int X, int Y)? placed = encounter.MapId == map.Id && c.X is { } px && c.Y is { } py ? (px, py) : null;
				if (token is not null)
				{
					token.CombatantId = c.Id;
					if (rolling && placed is { } at && MapGeometry.Inside(map.GridType, map.GridSize, map.GridOffsetX, map.GridOffsetY, at.X, at.Y, token.Size, map.Width, map.Height))
					{
						(token.X, token.Y) = at;
					}
					continue;
				}
				var info = c.MonsterId is { } monsterId && sizes.TryGetValue(monsterId, out var found) ? found : null;
				var size = info?.Size switch { CreatureSize.Large => 2, CreatureSize.Huge => 3, CreatureSize.Gargantuan => 4, _ => 1 };
				var (x, y) = placed is { } cell && MapGeometry.Inside(map.GridType, map.GridSize, map.GridOffsetX, map.GridOffsetY, cell.X, cell.Y, size, map.Width, map.Height)
					? cell
					: MapGeometry.FreeCell(map.GridType, map.GridSize, map.GridOffsetX, map.GridOffsetY, size, map.Width, map.Height,
						map.Tokens.Select(t => (t.X, t.Y, t.Size)));
				var owner = c.CharacterId is { } ownedId
					? await _context.Characters.AsNoTracking().Where(ch => ch.Id == ownedId).Select(ch => ch.OwnerId).FirstOrDefaultAsync()
					: null;
				//	Added to the context: a new token with its id already set would otherwise be taken for an existing one
				var added = new CampaignToken
				{
					MapId = map.Id,
					Label = c.Name.Length > 100 ? c.Name[..100] : c.Name,
					Kind = c.Kind switch
					{
						CombatantKind.Character => TokenKind.Character,
						CombatantKind.Monster => info?.IsNpc == true ? TokenKind.Npc : TokenKind.Monster,
						_ => TokenKind.Marker
					},
					CharacterId = c.CharacterId,
					MonsterId = c.MonsterId,
					CombatantId = c.Id,
					Color = c.Kind == CombatantKind.Character
						? owner is not null && colors.TryGetValue(owner, out var color) ? color : PlayerColors.Master
						: info?.IsNpc == true ? "#ab47bc" : c.Kind == CombatantKind.Monster ? "#dc3545" : "#9e9e9e",
					X = x,
					Y = y,
					Size = size,
					Hidden = c.Hidden
				};
				_context.CampaignTokens.Add(added);
				map.Tokens.Add(added);
			}
			//	A fight that starts from the initiative has no effects in rounds left from an earlier run
			if (rolling)
			{
				RoundTimers.Clear(combatants);
			}
			var order = EncounterRules.Order(combatants);
			encounter.Status = EncounterStatus.Running;
			encounter.Shown = true;
			encounter.Round = rolling ? 0 : encounter.Round;
			encounter.CurrentId = rolling ? null : encounter.CurrentId is { } current && combatants.Any(c => c.Id == current) ? current : order.FirstOrDefault()?.Id;
			encounter.Combatants = System.Text.Json.JsonSerializer.Serialize(combatants, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
			encounter.Version++;
			encounter.UpdatedAt = DateTimeOffset.UtcNow;
			map.EncounterId = encounter.Id;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await FightMusicAsync(map, encounter.Id);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/combat/quick — a fight with tokens on the map, without a prepared
		//	encounter: an encounter is made for it, the initiative of the monsters is rolled, the players roll their own
		[HttpPost("{mapId:guid}/combat/quick")]
		public async Task<IActionResult> QuickCombat(Guid campaignId, Guid mapId, [FromBody] QuickCombatDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			var chosen = map.Tokens.Where(t => dto.TokenIds.Contains(t.Id)).ToList();
			if (chosen.Count == 0 || await FightAsync(map) is not null)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Choose tokens of this map, with no fight already under way.");
			}
			var combatants = new List<EncounterCombatant>();
			foreach (var token in chosen)
			{
				combatants.Add(await CombatantOfAsync(token, roll: false));
			}
			var encounter = new CampaignEncounter
			{
				CampaignId = campaignId,
				Name = map.Name.Length > 100 ? map.Name[..100] : map.Name,
				Status = EncounterStatus.Running,
				Shown = true,
				Round = 0,
				CreatedById = UserId
			};
			encounter.Combatants = System.Text.Json.JsonSerializer.Serialize(combatants, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
			_context.CampaignEncounters.Add(encounter);
			map.EncounterId = encounter.Id;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await FightMusicAsync(map, encounter.Id);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/combat/tokens/{tokenId} — a token joins the fight
		[HttpPost("{mapId:guid}/combat/tokens/{tokenId:guid}")]
		public async Task<IActionResult> JoinFight(Guid campaignId, Guid mapId, Guid tokenId)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (await FightAsync(map, track: true) is not { } fight)
			{
				return NotFound();
			}
			if (token.CombatantId is { } existing && fight.Combatants.Any(c => c.Id == existing))
			{
				return NoContent();
			}
			var rolling = fight.Encounter.Round <= 0;
			var combatant = await CombatantOfAsync(token, roll: !rolling);
			fight.Combatants.Add(combatant);
			if (!rolling)
			{
				fight.Encounter.CurrentId ??= combatant.Id;
			}
			Save(fight, fight.Combatants);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	DELETE: api/campaigns/{campaignId}/maps/{mapId}/combat/tokens/{tokenId} — a token leaves the fight (it keeps its
		//	hit points and conditions)
		[HttpDelete("{mapId:guid}/combat/tokens/{tokenId:guid}")]
		public async Task<IActionResult> LeaveFight(Guid campaignId, Guid mapId, Guid tokenId, [FromQuery] LanguageCode? lang)
		{
			var italian = lang != LanguageCode.En;
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (await FightAsync(map, track: true) is { } fight && token.CombatantId is { } id && fight.Combatants.FirstOrDefault(c => c.Id == id) is { } combatant)
			{
				if (fight.Encounter.CurrentId == id)
				{
					var order = EncounterRules.Order(fight.Combatants);
					var next = order.SkipWhile(c => c.Id != id).Skip(1).FirstOrDefault() ?? order.FirstOrDefault(c => c.Id != id);
					fight.Encounter.CurrentId = next?.Id;
				}
				//	The effects it carries go with it (their conditions taken off); those tied to its turn go on by rounds
				EndTimers(map, fight, await TableCharactersAsync(map), RoundTimers.Leave(combatant, fight.Combatants), italian, replaced: true);
				fight.Combatants.Remove(combatant);
				KeepState(token, combatant);
				Save(fight, fight.Combatants);
			}
			token.CombatantId = null;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/combat/initiative — a master any combatant, a player their character
		[HttpPut("{mapId:guid}/combat/initiative")]
		public async Task<IActionResult> SetInitiative(Guid campaignId, Guid mapId, [FromBody] SetInitiativeDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (await FightAsync(map, track: true) is not { } fight || fight.Combatants.FirstOrDefault(c => c.Id == dto.CombatantId) is not { } combatant)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value) && !await OwnsAsync(combatant.CharacterId)
				&& !(map.Tokens.FirstOrDefault(t => t.CombatantId == combatant.Id) is { } token && await ControlsAsync(token)))
			{
				return Forbid();
			}
			combatant.Initiative = Math.Clamp(dto.Initiative, -10, 99);
			Save(fight, fight.Combatants);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	A combatant made from a token: a character (its initiative rolled by its player), a monster with its statblock
		//	and the token's hit points, any other token
		private async Task<EncounterCombatant> CombatantOfAsync(CampaignToken token, bool roll = true)
		{
			var monster = token.MonsterId is { } monsterId
				? await _context.Monsters.AsNoTracking().Where(m => m.Id == monsterId)
					.Select(m => new
					{
						m.ArmorClass,
						m.HitPoints,
						m.Dexterity,
						m.Xp,
						m.ChallengeRating,
						Legendary = m.Translations.Where(t => t.LegendaryActions != "").Select(t => t.LegendaryActions).FirstOrDefault()
					}).FirstOrDefaultAsync()
				: null;
			var combatant = new EncounterCombatant
			{
				Kind = token.CharacterId is not null ? CombatantKind.Character : monster is not null ? CombatantKind.Monster : CombatantKind.Other,
				CharacterId = token.CharacterId,
				MonsterId = token.CharacterId is null ? token.MonsterId : null,
				Name = token.Label,
				Hidden = token.Hidden,
				Conditions = token.CharacterId is null ? token.Conditions.ToList() : new()
			};
			if (monster is not null && token.CharacterId is null)
			{
				combatant.ArmorClass = monster.ArmorClass;
				combatant.MaxHp = token.MaxHp ?? monster.HitPoints;
				combatant.Hp = token.Hp ?? combatant.MaxHp;
				combatant.InitiativeBonus = (int)Math.Floor((monster.Dexterity - 10) / 2.0);
				combatant.Xp = monster.Xp;
				combatant.ChallengeRating = monster.ChallengeRating;
				combatant.LegendaryMax = LegendaryActions.PerRound(monster.Legendary);
			}
			else if (token.CharacterId is null)
			{
				combatant.MaxHp = token.MaxHp ?? 0;
				combatant.Hp = token.Hp ?? combatant.MaxHp;
			}
			if (roll && combatant.Kind != CombatantKind.Character)
			{
				combatant.Initiative = RealmForge.Shared.Rules.DiceRandom.D20() + combatant.InitiativeBonus;
			}
			token.CombatantId = combatant.Id;
			return combatant;
		}

		//	What a token keeps of its combatant when the fight is over for it
		internal static void KeepState(CampaignToken token, EncounterCombatant combatant)
		{
			if (combatant.Kind == CombatantKind.Character)
			{
				return;
			}
			if (combatant.MaxHp > 0)
			{
				token.MaxHp = combatant.MaxHp;
				token.Hp = combatant.Hp;
			}
			token.Conditions = combatant.Conditions.ToList();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/combat/begin — the initiative phase is over: whoever has not rolled
		//	gets a roll, and the first round starts from the top of the order
		[HttpPost("{mapId:guid}/combat/begin")]
		public async Task<IActionResult> BeginCombat(Guid campaignId, Guid mapId, [FromQuery] LanguageCode? lang)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (await FightAsync(map, track: true) is not { } fight)
			{
				return NotFound();
			}
			foreach (var c in fight.Combatants.Where(c => c.Initiative is null))
			{
				c.Initiative = RealmForge.Shared.Rules.DiceRandom.D20() + c.InitiativeBonus;
			}
			var fromRound = fight.Encounter.Round;
			fight.Encounter.Round = Math.Max(1, fight.Encounter.Round);
			fight.Encounter.CurrentId = EncounterRules.Order(fight.Combatants).FirstOrDefault()?.Id;
			foreach (var c in fight.Combatants)
			{
				EncounterRules.StartTurn(c);
				c.OpportunityOn = null;
			}
			//	The first turn starts: the effects tied to its start (cast before the fight) count it
			AdvanceTimers(map, fight, ActingOf(fight), await TableCharactersAsync(map), fromRound, null, lang != LanguageCode.En);
			Save(fight, fight.Combatants);
			map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/combat/next — the next turn (a new round after the last one); the
		//	monsters at 0 hit points are skipped
		[HttpPost("{mapId:guid}/combat/next")]
		public async Task<IActionResult> NextTurn(Guid campaignId, Guid mapId, [FromQuery] LanguageCode? lang)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (await FightAsync(map, track: true) is not { } fight)
			{
				return NotFound();
			}
			var order = ActingOf(fight);
			if (order.Count == 0)
			{
				return NoContent();
			}
			fight.Encounter.Round = Math.Max(1, fight.Encounter.Round);
			var (fromRound, fromId) = (fight.Encounter.Round, fight.Encounter.CurrentId);
			var index = order.FindIndex(c => c.Id == fight.Encounter.CurrentId);
			//	A spell held back by Slow and not completed in the turn that ends is wasted
			if (index >= 0)
			{
				EncounterRules.EndTurn(order[index], fromRound);
			}
			var next = index + 1;
			if (next >= order.Count)
			{
				next = 0;
				fight.Encounter.Round++;
			}
			fight.Encounter.CurrentId = order[next].Id;
			//	The effects in rounds tied to the turn that ends and to the one that starts go down; those at 0 end
			AdvanceTimers(map, fight, order, await TableCharactersAsync(map), fromRound, fromId, lang != LanguageCode.En);
			//	Its turn starts: the action, the bonus action and the reaction are there again; the attacks of opportunity
			//	not taken are gone
			EncounterRules.StartTurn(order[next]);
			foreach (var c in fight.Combatants)
			{
				c.OpportunityOn = null;
			}
			//	A creature that starts its turn in an aura
			if (map.Tokens.FirstOrDefault(t => t.CombatantId == order[next].Id) is { } starting)
			{
				await TouchAurasAsync(map, fight, starting, null);
			}
			map.UpdatedAt = DateTimeOffset.UtcNow;
			Save(fight, fight.Combatants);
			await _context.SaveChangesAsync();
			await NotifyTurnAsync(map, order[next]);
			return NoContent();
		}

		//	The player of the character whose turn starts is told on the devices that asked for it
		private async Task NotifyTurnAsync(CampaignMap map, EncounterCombatant combatant)
		{
			if (combatant.CharacterId is not { } characterId)
			{
				return;
			}
			var owner = await _context.Characters.AsNoTracking().Where(c => c.Id == characterId).Select(c => c.OwnerId).FirstOrDefaultAsync();
			if (owner is null || owner == UserId)
			{
				return;
			}
			HttpContext.RequestServices.GetRequiredService<RealmForge.Api.Push.PushNotifier>().Notify(new[] { owner }, RealmForge.Shared.Push.PushEvents.YourTurn,
				("Tocca a te!", "Your turn!"), ($"È il turno di {combatant.Name}.", $"It is {combatant.Name}'s turn."), $"campaigns/{map.CampaignId}/vtt", $"turn-{map.CampaignId}");
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/combat/previous — the turn goes back one (to the previous round
		//	from the first of the order)
		[HttpPost("{mapId:guid}/combat/previous")]
		public async Task<IActionResult> PreviousTurn(Guid campaignId, Guid mapId)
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
			if (await FightAsync(map, track: true) is not { } fight)
			{
				return NotFound();
			}
			var order = ActingOf(fight);
			if (order.Count == 0)
			{
				return NoContent();
			}
			var index = order.FindIndex(c => c.Id == fight.Encounter.CurrentId);
			var previous = index - 1;
			if (previous < 0)
			{
				if (fight.Encounter.Round <= 1)
				{
					return NoContent();
				}
				previous = order.Count - 1;
				fight.Encounter.Round--;
			}
			fight.Encounter.CurrentId = order[previous].Id;
			fight.Encounter.Version++;
			fight.Encounter.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/combat/health — whether the players see how hurt the enemies are
		[HttpPut("{mapId:guid}/combat/health")]
		public async Task<IActionResult> ShowCombatHealth(Guid campaignId, Guid mapId, [FromBody] CombatHealthDto dto)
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
			if (await FightAsync(map, track: true) is not { } fight)
			{
				return NotFound();
			}
			fight.Encounter.ShowHealth = dto.Show;
			fight.Encounter.Version++;
			fight.Encounter.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/maps/{mapId}/combat/end — the encounter is over; the tokens stay
		[HttpPost("{mapId:guid}/combat/end")]
		public async Task<IActionResult> EndCombat(Guid campaignId, Guid mapId, [FromQuery] LanguageCode? lang)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			if (map is null || role is null)
			{
				return NotFound();
			}
			if (!CampaignRules.RunsTheTable(role.Value))
			{
				return Forbid();
			}
			if (await FightAsync(map, track: true) is { } fight)
			{
				//	The effects in rounds end with the fight: their conditions off the creatures and the sheets
				ClearTimers(map, fight, await TableCharactersAsync(map), lang != LanguageCode.En);
				foreach (var token in map.Tokens.Where(t => t.CombatantId != null))
				{
					if (fight.Combatants.FirstOrDefault(c => c.Id == token.CombatantId) is { } combatant)
					{
						KeepState(token, combatant);
					}
					token.CombatantId = null;
				}
				fight.Encounter.Status = EncounterStatus.Finished;
				Save(fight, fight.Combatants);
			}
			map.EncounterId = null;
			map.UpdatedAt = DateTimeOffset.UtcNow;
			//	The music of the fight gives way to what played before it
			if (SoundsController.EndFight(await _context.Campaigns.FirstAsync(c => c.Id == campaignId)))
			{
				await SoundsController.WakeShownMapsAsync(_context, campaignId);
			}
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	A fight starts on the map: its music (of the encounter, else of the map) takes over on every screen
		private async Task FightMusicAsync(CampaignMap map, Guid encounterId)
		{
			if (await SoundsController.StartFightAsync(_context, await _context.Campaigns.FirstAsync(c => c.Id == map.CampaignId), map.Id, encounterId))
			{
				await SoundsController.WakeShownMapsAsync(_context, map.CampaignId);
			}
		}

		//	PUT: api/campaigns/{campaignId}/maps/{mapId}/tokens/{tokenId}/state — conditions and hit points of a token, written
		//	to its combatant in a fight (a character's live on its sheet)
		[HttpPut("{mapId:guid}/tokens/{tokenId:guid}/state")]
		public async Task<IActionResult> SetTokenState(Guid campaignId, Guid mapId, Guid tokenId, [FromBody] TokenStateDto dto)
		{
			var (map, role) = await LoadAsync(campaignId, mapId, withTokens: true);
			var token = map?.Tokens.FirstOrDefault(t => t.Id == tokenId);
			if (map is null || role is null || token is null)
			{
				return NotFound();
			}
			//	The masters; whoever controls the token its hit points (not its conditions)
			var runs = CampaignRules.RunsTheTable(role.Value);
			if (!runs && !await ControlsAsync(token))
			{
				return Forbid();
			}
			if (token.CharacterId is not null)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A character's conditions and hit points live on its sheet.");
			}
			var fight = await FightAsync(map, track: true);
			var combatant = token.CombatantId is { } cid ? fight?.Combatants.FirstOrDefault(c => c.Id == cid) : null;
			var conditions = runs
				? (dto.Conditions ?? new()).Where(k => EncounterRules.Conditions.Contains(k)).Distinct().ToList()
				: combatant?.Conditions ?? token.Conditions;
			if (dto.TempHp is { } temp)
			{
				token.TempHp = temp > 0 ? Math.Min(temp, 10_000) : null;
			}
			if (runs && dto.ShowHp is { } showHp)
			{
				token.ShowHp = showHp;
			}
			if (runs && dto.ArmorClass is { } armor)
			{
				token.ArmorClass = armor > 0 ? Math.Min(armor, 50) : null;
				if (combatant is not null && armor > 0)
				{
					combatant.ArmorClass = token.ArmorClass ?? armor;
				}
			}
			if (fight is not null && combatant is not null)
			{
				combatant.Conditions = conditions;
				if (dto.Hp is { } hp)
				{
					combatant.Hp = Math.Clamp(hp, 0, Math.Max(combatant.MaxHp, 0) + 1000);
				}
				if (dto.TempHp is { } fightTemp)
				{
					combatant.TempHp = Math.Clamp(fightTemp, 0, 10_000);
				}
				Save(fight, fight.Combatants);
			}
			else
			{
				token.Conditions = conditions;
				if (dto.MaxHp is { } newMax && newMax > 0)
				{
					token.MaxHp = Math.Min(newMax, 100_000);
					token.Hp = Math.Min(token.Hp ?? newMax, token.MaxHp.Value + 1000);
				}
				if (dto.Hp is { } tokenHp && token.MaxHp is { } tokenMax)
				{
					token.Hp = Math.Clamp(tokenHp, 0, tokenMax + 1000);
				}
			}
			token.UpdatedAt = map.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// ===== Helpers =====

		//	The map and the role of the account; a player only reaches the maps shown
		private async Task<(CampaignMap? Map, CampaignRole? Role)> LoadAsync(Guid campaignId, Guid mapId, bool withTokens)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return (null, null);
			}
			var query = _context.CampaignMaps.Where(m => m.Id == mapId && m.CampaignId == campaignId);
			if (withTokens)
			{
				query = query.Include(m => m.Tokens).Include(m => m.Shapes);
			}
			var map = await query.FirstOrDefaultAsync();
			if (map is null || (!CampaignRules.RunsTheTable(role) && !map.Shown))
			{
				return (null, null);
			}
			return (map, role);
		}

		//	The tokens as the account sees them, with their conditions (a character's from its sheet, a combatant's from the
		//	fight) and, in a fight, the hit points of the monsters (the masters) or how hurt they look (the players)
		private async Task<List<MapTokenDto>> TokensAsync(CampaignMap map, CampaignRole role, Fight? fight = null)
		{
			var runs = CampaignRules.RunsTheTable(role);
			undoLeft = runs ? await _context.CampaignMapEdits.CountAsync(e => e.MapId == map.Id && e.UserId == UserId) : 0;
			var campaignNow = await _context.Campaigns.AsNoTracking().Where(c => c.Id == map.CampaignId)
				.Select(c => new { c.SceneHandoutId, c.GameMinutes, c.CurtainAt, c.CurtainMapId, c.CurtainHandoutId, c.XCardAt, c.Weather }).FirstAsync();
			scene = campaignNow.SceneHandoutId;
			xcard = SafetyRules.Fresh(campaignNow.XCardAt, DateTimeOffset.UtcNow) ? campaignNow.XCardAt : null;
			weatherNow = WeatherRules.Read(campaignNow.Weather)?.Kind;
			gameMinutes = campaignNow.GameMinutes;
			reading = ReadingOf(map.CampaignId);
			//	The curtain of a new location, on every screen of the table while it is fresh: the map shown to the players
			//	(still shown) or the scene started (still on)
			curtain = null;
			if (TableDirection.Fresh(campaignNow.CurtainAt, DateTimeOffset.UtcNow))
			{
				if (campaignNow.CurtainMapId is { } curtainMap)
				{
					var location = curtainMap == map.Id ? new { map.Name, map.Subtitle, map.Shown }
						: await _context.CampaignMaps.AsNoTracking().Where(m => m.Id == curtainMap).Select(m => new { m.Name, m.Subtitle, m.Shown }).FirstOrDefaultAsync();
					curtain = location is { Shown: true } ? new MapCurtainDto(campaignNow.CurtainAt!.Value, location.Name, location.Subtitle, null) : null;
				}
				else if (campaignNow.CurtainHandoutId is { } curtainScene && curtainScene == scene)
				{
					curtain = new MapCurtainDto(campaignNow.CurtainAt!.Value, null, null, curtainScene);
				}
			}
			sound = await SoundsController.StateAsync(_context, map.CampaignId);
			shownHandout = await _context.CampaignHandouts.AsNoTracking()
				.Where(h => h.CampaignId == map.CampaignId && h.RevealedAt != null)
				.OrderByDescending(h => h.RevealedAt)
				.Select(h => new HandoutShownDto(h.Id, h.RevealedAt!.Value))
				.FirstOrDefaultAsync();
			var characterIds = map.Tokens.Where(t => t.CharacterId is not null).Select(t => t.CharacterId!.Value).Distinct().ToList();
			var characters = await _context.Characters.AsNoTracking()
				.Where(c => characterIds.Contains(c.Id)).Select(c => new { c.Id, c.OwnerId, c.Sheet, c.MaxHitPoints, c.Darkvision }).ToListAsync();
			//	The frame each player picked for their tokens (everyone at the table sees it)
			var ownerIds = characters.Select(c => c.OwnerId).Distinct().ToList();
			var frames = ownerIds.Count == 0 ? new Dictionary<string, string>()
				: await _context.UserTokenFrames.AsNoTracking().Where(f => ownerIds.Contains(f.UserId)).ToDictionaryAsync(f => f.UserId, f => f.Frame);
			var frameOf = characters.Where(c => frames.ContainsKey(c.OwnerId)).ToDictionary(c => c.Id, c => frames[c.OwnerId]);
			//	When each sheet and statblock last changed: the tables read again what changed
			var sheetIds = map.Tokens.Select(t => t.CharacterId ?? t.SheetCharacterId).OfType<Guid>().Distinct().ToList();
			var sheetStamps = await _context.Characters.AsNoTracking().Where(c => sheetIds.Contains(c.Id))
				.Select(c => new { c.Id, c.UpdatedAt }).ToDictionaryAsync(c => c.Id, c => c.UpdatedAt);
			//	The table screen counts the whole party's characters as its own
			var party = global::RealmForge.Api.Campaigns.TableScreen.Party;
			var mine = characters.Where(c => c.OwnerId == UserId || party?.Contains(c.OwnerId) == true).Select(c => c.Id).ToHashSet();
			var sheets = characters.ToDictionary(c => c.Id, c => (Sheet: CharactersController.ReadSheet(c.Sheet), Max: Math.Max(0, c.MaxHitPoints)));
			var sheetConditions = sheets.ToDictionary(s => s.Key, s => EncounterSheetSync.ConditionsOf(s.Value.Sheet));
			var monsterIds = map.Tokens.Where(t => t.MonsterId is not null).Select(t => t.MonsterId!.Value).Distinct().ToList();
			var creatures = await _context.Monsters.AsNoTracking().Where(m => monsterIds.Contains(m.Id))
				.Select(m => new { m.Id, m.Size, m.Type, m.UpdatedAt }).ToDictionaryAsync(m => m.Id);
			var links = runs ? await LinksOfAsync(map) : new();
			var listed = map.Tokens
				.Where(t => runs || !t.Hidden)
				.Where(t => runs || !map.FogEnabled || (t.CharacterId is { } own && mine.Contains(own)) || !UnderFog(map, t))
				.OrderBy(t => t.Kind).ThenBy(t => t.Label)
				.Select(t =>
				{
					var controls = (t.CharacterId is { } id && mine.Contains(id)) || t.ControlledBy.Contains(UserId) || (party is not null && t.ControlledBy.Any(party.Contains));
					var dto = ToDto(t, MapRules.CanMove(role, controls, map.Shown, t.Hidden) && (runs || t.Layer == TokenLayer.Tokens)) with { Controlled = controls };
					if (t.MonsterId is { } monsterId && creatures.TryGetValue(monsterId, out var creature))
					{
						dto = dto with { CreatureSize = creature.Size, CreatureType = creature.Type, SheetStamp = creature.UpdatedAt.ToUnixTimeMilliseconds() };
					}
					if (t.CharacterId is { } framed && frameOf.TryGetValue(framed, out var frame))
					{
						dto = dto with { Frame = frame };
					}
					if ((t.CharacterId ?? t.SheetCharacterId) is { } stampedSheet && sheetStamps.TryGetValue(stampedSheet, out var sheetStamp))
					{
						dto = dto with { SheetStamp = sheetStamp.ToUnixTimeMilliseconds() };
					}
					//	The masters and whoever controls it know its numbers (the others too when a master shows them); the
					//	others how hurt it looks
					var knows = runs || controls || t.ShowHp;
					if (knows)
					{
						dto = dto with { TempHp = t.TempHp };
					}
					if (runs || party is not null)
					{
						dto = dto with { ControlledBy = t.ControlledBy.ToList() };
					}
					var combatant = t.CombatantId is { } cid ? fight?.Combatants.FirstOrDefault(c => c.Id == cid) : null;
					var conditions = t.CharacterId is { } characterId && sheetConditions.TryGetValue(characterId, out var fromSheet) ? fromSheet
						: combatant is not null ? combatant.Conditions
						: t.Conditions;
					dto = dto with { Conditions = conditions.ToList() };
					if (t.CharacterId is { } sheetId && sheets.TryGetValue(sheetId, out var life) && life.Max > 0)
					{
						dto = dto with
						{
							SheetHp = EncounterSheetSync.CurrentHp(life.Sheet, life.Max),
							SheetMaxHp = life.Max,
							SheetTempHp = life.Sheet.TemporaryHitPoints > 0 ? life.Sheet.TemporaryHitPoints : null
						};
					}
					if (t.CharacterId is { } inspiredId && sheets.TryGetValue(inspiredId, out var inspired) && inspired.Sheet.Inspiration)
					{
						dto = dto with { Inspired = true, InspirationArmed = inspired.Sheet.InspirationArmed };
					}
					if (combatant is null && t.CharacterId is null && t.MaxHp is { } tokenMax && tokenMax > 0)
					{
						var tokenHp = t.Hp ?? tokenMax;
						dto = knows
							? dto with { Hp = tokenHp, MaxHp = tokenMax }
							: dto with { Health = EncounterRules.HiddenHealthOf(tokenHp, tokenMax) };
					}
					if (combatant is not null && combatant.Kind != CombatantKind.Character)
					{
						dto = knows
							? dto with { Hp = combatant.Hp, MaxHp = combatant.MaxHp, TempHp = combatant.TempHp > 0 ? combatant.TempHp : null }
							: dto with { Health = EncounterRules.HiddenHealthOf(combatant.Hp, combatant.MaxHp) };
					}
					var down = combatant is not null && combatant.Kind != CombatantKind.Character ? combatant.MaxHp > 0 && combatant.Hp <= 0
						: t.CharacterId is null && t.MaxHp is > 0 && (t.Hp ?? t.MaxHp) <= 0;
					dto = dto with { Gear = GearOf(t, runs, controls, down) };
					var carried = ReadGear(t.Gear);
					if (carried.Aura is { } aura)
					{
						dto = dto with { Aura = new TokenAuraDto(aura.Name, aura.Radius, aura.Color, aura.Enemies, aura.Ability, aura.Dc, aura.Damage, aura.DamageType, aura.Half) };
					}
					dto = dto with { SummonedBy = carried.SummonedBy, SummonedWith = carried.SummonedWith, MountedOn = carried.MountedOn };
					if (runs && t.PropType == PropType.Trap)
					{
						dto = dto with { Trap = carried.Trap ?? new TrapSetup() };
					}
					if (links.TryGetValue(t.Id, out var link))
					{
						dto = dto with { LinkTo = link.Id, LinkLabel = link.Label };
					}
					if (carried.Light is { } light)
					{
						dto = dto with { Light = new TokenLightDto(light.Name, light.Bright, light.Dim) };
					}
					if (TimersOf(map, fight, combatant, conditions) is { } timers)
					{
						dto = dto with { Timers = timers };
					}
					if (combatant is not null)
					{
						dto = dto with
						{
							ActionSpent = combatant.ActionSpent,
							ReactionUsed = combatant.ReactionUsed,
							Turn = new TokenTurnDto(combatant.BonusUsed, combatant.AttacksMade, combatant.Dashed, combatant.Disengaged, combatant.Dodging,
								combatant.Interacted, combatant.Wield, combatant.OpportunityOn, combatant.Moved,
								combatant.ReadyWhat is { } readied ? new TokenReadyDto(combatant.ReadyTrigger ?? string.Empty, readied, combatant.ReadySpellId, combatant.ReadyLevel, combatant.ReadyFired) : null,
								combatant.GrappledBy is { } holder ? map.Tokens.FirstOrDefault(k => k.CombatantId == holder)?.Id : null,
								combatant.DelayedWhat is { } held ? new TokenDelayedDto(held, combatant.DelayedSpellId, combatant.DelayedLevel, combatant.DelayedMeta, EncounterRules.DelayedDue(combatant, fight!.Encounter.Round)) : null)
						};
					}
					return dto;
				})
				.ToList();
			return await SeenAsync(map, runs, listed, characters.ToDictionary(c => c.Id, c => c.Darkvision));
		}

		// ----- The fight on a map -----

		///	<summary>The encounter under way on a map together with its combatants, loaded once for the fight endpoints.</summary>
		private sealed record Fight(CampaignEncounter Encounter, List<EncounterCombatant> Combatants);

		//	The encounter under way on the map, if any
		private async Task<Fight?> FightAsync(CampaignMap map, bool track = false)
		{
			if (map.EncounterId is not { } id)
			{
				return null;
			}
			var query = _context.CampaignEncounters.Where(e => e.Id == id && e.CampaignId == map.CampaignId);
			var encounter = track ? await query.FirstOrDefaultAsync() : await query.AsNoTracking().FirstOrDefaultAsync();
			return encounter is null || encounter.Status != EncounterStatus.Running ? null : new Fight(encounter, EncountersController.Read(encounter.Combatants));
		}

		private static DateTimeOffset Latest(CampaignMap map, Fight? fight) =>
			fight is not null && fight.Encounter.UpdatedAt > map.UpdatedAt ? fight.Encounter.UpdatedAt : map.UpdatedAt;

		private static MapCombatDto? CombatOf(CampaignMap map, Fight? fight, CampaignRole role)
		{
			if (fight is null)
			{
				return null;
			}
			var runs = CampaignRules.RunsTheTable(role);
			var order = EncounterRules.Order(fight.Combatants)
				.Where(c => runs || !c.Hidden)
				.Select(c => new MapCombatantDto(c.Id, c.Name, c.Kind, c.Initiative, map.Tokens.FirstOrDefault(t => t.CombatantId == c.Id)?.Id, c.Hidden, c.InitiativeBonus))
				.ToList();
			var current = fight.Encounter.CurrentId is { } id && order.Any(c => c.Id == id) ? fight.Encounter.CurrentId : null;
			return new MapCombatDto(fight.Encounter.Id, fight.Encounter.Name, fight.Encounter.Round, current, order, fight.Encounter.ShowHealth,
				EndedOf(map, fight, runs));
		}

		//	Who still takes turns: characters always, the others until they drop
		private static List<EncounterCombatant> ActingOf(Fight fight) =>
			EncounterRules.Order(fight.Combatants).Where(c => c.Kind == CombatantKind.Character || c.Hp > 0 || c.MaxHp == 0).ToList();

		private static void Save(Fight fight, List<EncounterCombatant> combatants)
		{
			fight.Encounter.Combatants = System.Text.Json.JsonSerializer.Serialize(combatants, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
			fight.Encounter.Version++;
			fight.Encounter.UpdatedAt = DateTimeOffset.UtcNow;
		}

		private async Task WaitForChangeAsync(Guid campaignId, Guid mapId, DateTimeOffset since, CancellationToken aborted)
		{
			var until = DateTimeOffset.UtcNow.AddSeconds(20);
			try
			{
				while (DateTimeOffset.UtcNow < until)
				{
					var stamp = await _context.CampaignMaps.AsNoTracking()
						.Where(m => m.Id == mapId && m.CampaignId == campaignId)
						.Select(m => new { m.UpdatedAt, m.EncounterId })
						.FirstOrDefaultAsync(aborted);
					if (stamp is null)
					{
						return;
					}
					var latest = stamp.UpdatedAt;
					if (stamp.EncounterId is { } encounterId)
					{
						var fought = await _context.CampaignEncounters.AsNoTracking().Where(e => e.Id == encounterId).Select(e => (DateTimeOffset?)e.UpdatedAt).FirstOrDefaultAsync(aborted);
						if (fought is { } at && at > latest)
						{
							latest = at;
						}
					}
					//	The database keeps microseconds
					if (latest.UtcTicks / 10 != since.UtcTicks / 10)
					{
						return;
					}
					//	Woken at once by a save on this server; a look every half second finds what another server saved
					if (_signals is not null)
					{
						await _signals.WaitAsync(TimeSpan.FromMilliseconds(500), aborted);
					}
					else
					{
						await Task.Delay(400, aborted);
					}
				}
			}
			catch (OperationCanceledException)
			{
				//	The table was closed
			}
		}

		//	Whether the account moves this token besides being a master: its character, or assigned by a master
		private async Task<bool> ControlsAsync(CampaignToken token) =>
			token.ControlledBy.Contains(UserId) || await OwnsAsync(token.CharacterId);

		private async Task<bool> OwnsAsync(Guid? characterId) =>
			characterId is { } id && await _context.Characters.AnyAsync(c => c.Id == id && c.OwnerId == UserId);

		private static MapTokenDto ToDto(CampaignToken t, bool canMove) =>
			new(t.Id, t.Label, t.Color, t.Kind, t.CharacterId, t.MonsterId, t.X, t.Y, t.Size, t.Hidden, canMove, null, t.Layer, t.CombatantId,
				PropType: t.PropType, PropState: t.PropState, PlayersInteract: t.PlayersInteract, ImageId: t.ImageId,
				SheetCharacterId: t.SheetCharacterId, ShowHp: t.ShowHp, ArmorClass: t.ArmorClass, Elevation: t.Elevation, Movement: t.Movement);

		private static bool UnderFog(CampaignMap map, CampaignToken t)
		{
			var (x, y) = MapGeometry.Center(map.GridType, map.GridSize, map.GridOffsetX, map.GridOffsetY, t.X, t.Y, t.Size);
			return MapFog.Covered(map.Fog, x, y);
		}

		private MapTableDto TableOf(CampaignMap map, CampaignRole role) => new(
			map.FogEnabled,
			map.FogEnabled || CampaignRules.RunsTheTable(role) ? map.Fog : new List<double>(),
			map.PingAt is { } pingAt ? new MapPingDto(map.PingX ?? 0, map.PingY ?? 0, map.PingColor ?? PlayerColors.Master, pingAt,
				Enum.IsDefined((PingKind)map.PingKind) ? (PingKind)map.PingKind : PingKind.Look, map.PingAngle) : null,
			map.FocusAt is { } focusAt ? new MapFocusDto(map.FocusX ?? 0, map.FocusY ?? 0, map.FocusZoom ?? 1, focusAt) : null,
			map.PlayersLocked,
			map.StrikeAt is { } strikeAt && map.StrikeTokenId is { } struck ? new MapStrikeDto(struck, map.StrikeKind, map.StrikeDamage, strikeAt, map.StrikeType) : null,
			SavesOf(map, CampaignRules.RunsTheTable(role)),
			map.Lighting,
			map.DynamicVision,
			vision,
			undoLeft,
			shownHandout,
			scene,
			gameMinutes,
			sound,
			map.HighGround,
			map.InspirationAt is { } inspiredAt && map.InspirationKind != 0
				? new MapInspirationDto(map.InspirationFromTokenId, map.InspirationToTokenId, (RealmForge.Shared.Characters.InspirationMove)map.InspirationKind, inspiredAt)
				: null,
			EmotesOf(map, CampaignRules.RunsTheTable(role)),
			curtain,
			TrapOf(map, CampaignRules.RunsTheTable(role)),
			xcard,
			weatherNow,
			reading);

		//	The saving throws waiting: all of them for the masters; for the players those of a caster they see, without the
		//	targets hidden from them
		private static List<MapSaveCallDto> SavesOf(CampaignMap map, bool runs)
		{
			var hidden = map.Tokens.Where(t => t.Hidden).Select(t => t.Id).ToHashSet();
			return ReadSaves(map.SaveCalls)
				.Where(c => runs || !c.CasterHidden)
				.Select(c => new MapSaveCallDto(c.Id, c.CasterTokenId, c.Caster, c.Spell, c.Ability, c.Dc, c.Damage, c.DamageType, c.Half, c.At,
					c.Targets.Where(t => runs || !hidden.Contains(t.TokenId))
						.Select(t => new MapSaveTargetDto(t.TokenId, t.Label, t.Careful, t.Disadvantage, t.Roll, t.Saved, t.Dealt)).ToList(), c.Condition))
				.Where(c => c.Targets.Count > 0)
				.ToList();
		}

		//	Everyone sees their own drawings and what is for the whole table (MapRules.Sees)
		private List<MapShapeDto> ShapesOf(CampaignMap map, CampaignRole role)
		{
			var runs = CampaignRules.RunsTheTable(role);
			return map.Shapes
				.Where(s => MapRules.Sees(s.Kind, s.MasterOnly, s.OwnerId == UserId))
				.OrderBy(s => s.CreatedAt)
				.Select(s => ShapeDto(s, runs))
				.ToList();
		}

		private MapShapeDto ShapeDto(CampaignMapShape s, bool runs)
		{
			var mine = s.OwnerId == UserId;
			return new MapShapeDto(s.Id, s.Kind, s.Points, s.Color, s.Text, s.Size, s.MasterOnly || s.Kind == ShapeKind.Freehand,
				MapRules.CanDeleteShape(s.Kind, s.MasterOnly, mine, runs), MapRules.CanMoveShape(s.Kind, s.MasterOnly, mine, runs));
		}

		private static bool OnMap(CampaignMap map, int x, int y, int size) =>
			MapGeometry.Inside(map.GridType, map.GridSize, map.GridOffsetX, map.GridOffsetY, x, y, size, map.Width, map.Height);

		private static string? Validate(SaveMapDto dto, bool requireImage)
		{
			if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Trim().Length > 120)
			{
				return "A name of at most 120 characters is required.";
			}
			if (requireImage && string.IsNullOrEmpty(dto.Image))
			{
				return "The map needs a picture.";
			}
			if (dto.Image is { } image && (image.Length > MapRules.MaxImageLength
				|| !(image.StartsWith("data:image/jpeg;base64,", StringComparison.Ordinal) || image.StartsWith("data:image/png;base64,", StringComparison.Ordinal)
					|| image.StartsWith("data:image/webp;base64,", StringComparison.Ordinal))))
			{
				return "The picture must be a JPEG, PNG or WebP image of at most 3 MB.";
			}
			if (dto.Width is < 1 or > MapRules.MaxImageSide || dto.Height is < 1 or > MapRules.MaxImageSide)
			{
				return "Picture size out of range.";
			}
			if (!Enum.IsDefined(dto.GridType) || dto.GridSize is < MapRules.MinGrid or > MapRules.MaxGrid || dto.GridOffsetX < 0 || dto.GridOffsetY < 0
				|| dto.GridOffsetX >= dto.GridSize || dto.GridOffsetY >= dto.GridSize)
			{
				return "Grid out of range.";
			}
			return null;
		}

		//	The walls, doors and lights of a map file on the new map; the problem when they do not fit it
		private static string? ApplyImport(CampaignMap map, ImportedMapDto import)
		{
			if (!MapTerrain.Valid(import.Terrain) || import.Doors is null || import.Lights is null
				|| import.Doors.Count > UniversalVtt.MaxDoors || import.Lights.Count > UniversalVtt.MaxLights
				|| import.Doors.Any(d => !OnMap(map, d.Col, d.Row, 1)) || import.Lights.Any(l => !OnMap(map, l.Col, l.Row, 1)
					|| l.Bright is < 0 or > TokenLight.MaxFeet || l.Dim is < 0 or > TokenLight.MaxFeet))
			{
				return "The walls, doors or lights do not fit the map.";
			}
			string Name(string? name, string fallback) => string.IsNullOrWhiteSpace(name) ? fallback : name.Trim() is { Length: > 100 } text ? text[..100] : name.Trim();
			map.Terrain = import.Terrain.ToList();
			foreach (var door in import.Doors)
			{
				map.Tokens.Add(new CampaignToken
				{
					Label = Name(import.DoorName, "Door"), Kind = TokenKind.Prop, PropType = PropType.Door, PropState = door.Open ? PropState.Open : PropState.Closed,
					X = door.Col, Y = door.Row, Color = "#8d6e63", PlayersInteract = true
				});
			}
			foreach (var light in import.Lights)
			{
				var token = new CampaignToken { Label = Name(import.LightName, "Light"), Kind = TokenKind.Marker, X = light.Col, Y = light.Row, Hidden = true, Color = "#f2c14e" };
				WriteGear(token, new TokenGear { Light = new TokenLight { Name = token.Label.Length > 60 ? token.Label[..60] : token.Label, Bright = light.Bright, Dim = light.Dim } });
				map.Tokens.Add(token);
			}
			if (import.Lights.Count > 0)
			{
				map.Lighting = MapLighting.Dark;
				map.DynamicVision = true;
			}
			return null;
		}

		private static void Apply(CampaignMap map, SaveMapDto dto)
		{
			map.Name = dto.Name.Trim();
			if (dto.Subtitle is not null)
			{
				map.Subtitle = TableDirection.CleanSubtitle(dto.Subtitle);
			}
			if (dto.Image is { } image)
			{
				map.Image = image;
			}
			map.Width = dto.Width;
			map.Height = dto.Height;
			map.GridType = dto.GridType;
			map.GridSize = dto.GridSize;
			map.GridOffsetX = dto.GridOffsetX;
			map.GridOffsetY = dto.GridOffsetY;
			map.Shown = dto.Shown;
			map.UpdatedAt = DateTimeOffset.UtcNow;
		}

		private async Task<string?> ValidateTokenAsync(Guid campaignId, CampaignMap map, SaveTokenDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Label) || dto.Label.Trim().Length > 100)
			{
				return "A label of at most 100 characters is required.";
			}
			if (!Enum.IsDefined(dto.Kind) || !Enum.IsDefined(dto.Layer) || dto.Size is < 1 or > MapRules.MaxTokenSize || !OnMap(map, dto.X, dto.Y, dto.Size))
			{
				return "Unknown kind, size out of range or outside the map.";
			}
			if (dto.Color is { } color && !System.Text.RegularExpressions.Regex.IsMatch(color, "^#[0-9a-fA-F]{6}$"))
			{
				return "The colour must be #rrggbb.";
			}
			if (dto.ImageId is { } imageId && !await _context.UserImages.AnyAsync(i => i.Id == imageId))
			{
				return "Unknown image.";
			}
			if (dto.Kind == TokenKind.Prop && (dto.PropType is not { } propType || !Enum.IsDefined(propType) || !PropRules.Valid(propType, dto.PropState)))
			{
				return "An object needs a kind and one of its states.";
			}
			if (dto.ControlledBy.Count > 0)
			{
				var members = await _context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == campaignId).Select(m => m.UserId).ToListAsync();
				if (dto.ControlledBy.Any(id => !members.Contains(id)))
				{
					return "Tokens can be assigned only to members of the campaign.";
				}
			}
			if (dto.CharacterId is { } characterId
				&& !await _context.CampaignCharacters.AnyAsync(cc => cc.CampaignId == campaignId && cc.CharacterId == characterId))
			{
				return "The character is not at this table.";
			}
			if (dto.SheetCharacterId is { } sheetId
				&& !await _context.CampaignCharacters.AnyAsync(cc => cc.CampaignId == campaignId && cc.CharacterId == sheetId))
			{
				return "The character is not at this table.";
			}
			return null;
		}

		//	A character's token takes the colour of its owner at this table
		private async Task ApplyAsync(Guid campaignId, CampaignToken token, SaveTokenDto dto)
		{
			token.Label = dto.Label.Trim();
			token.Kind = dto.Kind;
			token.CharacterId = dto.CharacterId;
			token.MonsterId = dto.MonsterId;
			token.SheetCharacterId = dto.CharacterId is null ? dto.SheetCharacterId : null;
			token.X = dto.X;
			token.Y = dto.Y;
			token.Size = dto.Size;
			token.Hidden = dto.Hidden;
			token.Layer = dto.Layer;
			token.ControlledBy = dto.ControlledBy.Distinct().Take(MapRules.MaxControllers).ToList();
			token.ImageId = dto.ImageId;
			token.PropType = dto.Kind == TokenKind.Prop ? dto.PropType : null;
			token.PropState = dto.Kind == TokenKind.Prop ? dto.PropState : PropState.Closed;
			token.PlayersInteract = dto.Kind == TokenKind.Prop && dto.PlayersInteract;
			token.MaxHp = dto.MaxHp is { } max && max > 0 ? Math.Min(max, 100_000) : null;
			token.Hp = token.MaxHp is null ? null : Math.Clamp(dto.Hp ?? token.MaxHp.Value, 0, token.MaxHp.Value + 1000);
			token.UpdatedAt = DateTimeOffset.UtcNow;
			token.Color = dto.Color ?? PlayerColors.Master;
			if (dto.CharacterId is { } characterId && dto.Color is null)
			{
				var owner = await _context.Characters.AsNoTracking().Where(c => c.Id == characterId).Select(c => c.OwnerId).FirstOrDefaultAsync();
				var colors = await CampaignAccess.EnsureColorsAsync(_context, campaignId);
				token.Color = owner is not null && colors.TryGetValue(owner, out var color) ? color : PlayerColors.Master;
			}
		}
	}
}
