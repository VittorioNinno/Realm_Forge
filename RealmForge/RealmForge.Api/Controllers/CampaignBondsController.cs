using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The bonds of a campaign's people (characters, factions, NPCs by name): the map of the party's relationships. The
	///	masters and co-masters keep every bond and may make one secret (seen by them only); a player ties their own
	///	characters to others and changes the bonds they wrote.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/bonds")]
	[Authorize]
	public class CampaignBondsController : ControllerBase
	{
		//	The most bonds a campaign keeps
		public const int MaxBonds = 200;
		private static readonly string[] Kinds = ["character", "faction", "npc"];

		private readonly RealmForgeDbContext _context;

		public CampaignBondsController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		///	<summary>The bonds the user may see, and the people that can be tied.</summary>
		[HttpGet]
		public async Task<ActionResult<CampaignBondsDto>> Get(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role);
			var (characters, factions) = await PeopleAsync(campaignId, runs);
			var bonds = await _context.CampaignBonds.AsNoTracking()
				.Where(b => b.CampaignId == campaignId && (runs || !b.Secret)).OrderBy(b => b.CreatedAt).ToListAsync();
			var mine = characters.Where(c => c.OwnerId == UserId).Select(c => c.Id).ToHashSet();
			var names = characters.ToDictionary(c => c.Id, c => c.Name);
			foreach (var f in factions)
			{
				names[f.Id] = f.Name;
			}
			BondEndDto End(string kind, Guid? id, string name) => new(kind, id, id is { } i && names.TryGetValue(i, out var now) ? now : name);
			var people = characters.Select(c => new BondEndDto("character", c.Id, c.Name))
				.Concat(factions.Select(f => new BondEndDto("faction", f.Id, f.Name)))
				.ToList();
			return Ok(new CampaignBondsDto(
				bonds.Select(b => new BondDto(b.Id, End(b.FromKind, b.FromId, b.FromName), End(b.ToKind, b.ToId, b.ToName), b.Kind, b.Note, b.Secret,
					runs || (b.CreatedById == UserId && !b.Secret))).ToList(),
				people, mine.ToList(), runs));
		}

		///	<summary>Adds a bond.</summary>
		[HttpPost]
		public async Task<ActionResult> Add(Guid campaignId, [FromBody] SaveBondDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (await _context.CampaignBonds.CountAsync(b => b.CampaignId == campaignId) >= MaxBonds)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MaxBonds} bonds per campaign.", detail: "limit");
			}
			var bond = new CampaignBond { CampaignId = campaignId, CreatedById = UserId };
			if (await ApplyAsync(bond, dto, campaignId, CampaignRules.RunsTheTable(role)) is { } error)
			{
				return error;
			}
			_context.CampaignBonds.Add(bond);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>Changes a bond.</summary>
		[HttpPut("{id:guid}")]
		public async Task<ActionResult> Update(Guid campaignId, Guid id, [FromBody] SaveBondDto dto)
		{
			var (bond, runs, error) = await EditableAsync(campaignId, id);
			if (bond is null)
			{
				return error!;
			}
			if (await ApplyAsync(bond, dto, campaignId, runs) is { } invalid)
			{
				return invalid;
			}
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>Deletes a bond.</summary>
		[HttpDelete("{id:guid}")]
		public async Task<ActionResult> Delete(Guid campaignId, Guid id)
		{
			var (bond, _, error) = await EditableAsync(campaignId, id);
			if (bond is null)
			{
				return error!;
			}
			_context.CampaignBonds.Remove(bond);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		//	The characters of the campaign (with their owner) and its factions (the shown ones for the players)
		private async Task<(List<(Guid Id, string Name, string OwnerId)> Characters, List<(Guid Id, string Name)> Factions)> PeopleAsync(Guid campaignId, bool runs)
		{
			var characters = (await _context.CampaignCharacters.AsNoTracking().Where(cc => cc.CampaignId == campaignId)
				.Join(_context.Characters, cc => cc.CharacterId, c => c.Id, (cc, c) => new { c.Id, c.Name, c.OwnerId })
				.ToListAsync()).Select(c => (c.Id, c.Name, c.OwnerId)).OrderBy(c => c.Name).ToList();
			var factions = (await _context.CampaignFactions.AsNoTracking().Where(f => f.CampaignId == campaignId && (runs || f.Shown))
				.Select(f => new { f.Id, f.Name }).ToListAsync()).Select(f => (f.Id, f.Name)).OrderBy(f => f.Name).ToList();
			return (characters, factions);
		}

		private async Task<ActionResult?> ApplyAsync(CampaignBond bond, SaveBondDto dto, Guid campaignId, bool runs)
		{
			var (characters, factions) = await PeopleAsync(campaignId, runs);
			(string Kind, Guid? Id, string Name)? Resolve(BondEndDto? end)
			{
				if (end is null || !Kinds.Contains(end.Kind))
				{
					return null;
				}
				switch (end.Kind)
				{
					case "character":
						var c = characters.FirstOrDefault(x => x.Id == end.Id);
						return c.Id == Guid.Empty ? null : ("character", c.Id, Cut(c.Name));
					case "faction":
						var f = factions.FirstOrDefault(x => x.Id == end.Id);
						return f.Id == Guid.Empty ? null : ("faction", f.Id, Cut(f.Name));
					default:
						var name = (end.Name ?? string.Empty).Trim();
						return name.Length is 0 or > 80 ? null : ("npc", null, name);
				}
			}
			var from = Resolve(dto.From);
			var to = Resolve(dto.To);
			var note = (dto.Note ?? string.Empty).Trim();
			if (from is not { } a || to is not { } b || (a.Kind == b.Kind && a.Id == b.Id && string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase))
				|| !Enum.IsDefined(dto.Kind) || note.Length > 300)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Two different people of the campaign, a kind and a note up to 300 characters.", detail: "invalid");
			}
			//	A player ties their own characters only, and never in secret
			if (!runs && (a.Kind != "character" || characters.First(c => c.Id == a.Id).OwnerId != UserId || dto.Secret))
			{
				return Forbid();
			}
			(bond.FromKind, bond.FromId, bond.FromName) = a;
			(bond.ToKind, bond.ToId, bond.ToName) = b;
			bond.Kind = dto.Kind;
			bond.Note = note;
			bond.Secret = runs && dto.Secret;
			return null;
		}

		private async Task<(CampaignBond? Bond, bool Runs, ActionResult? Error)> EditableAsync(Guid campaignId, Guid id)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return (null, false, NotFound());
			}
			var runs = CampaignRules.RunsTheTable(role);
			var bond = await _context.CampaignBonds.FirstOrDefaultAsync(b => b.Id == id && b.CampaignId == campaignId);
			if (bond is null || (!runs && bond.Secret))
			{
				return (null, runs, NotFound());
			}
			return runs || bond.CreatedById == UserId ? (bond, runs, null) : (null, runs, Forbid());
		}

		private static string Cut(string name) => name.Length > 80 ? name[..80] : name;
	}
}
