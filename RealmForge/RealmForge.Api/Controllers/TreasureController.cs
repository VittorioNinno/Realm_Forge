using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Security;
using RealmForge.Domain.Common;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The party's chest after a fight: the masters put coins, gems and items in it (magic ones can stay unidentified:
	///	the players see only what they look like until someone identifies them); the coins are shared out among the
	///	characters at the table, the change in smaller coins, and the items given to a character go to its inventory.
	///	The items are Loot Cards (LootCards decides what a reader gets); who has the chest open long-polls it
	///	(?after=revision), so an identification turns their card over at once.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/treasure")]
	[Authorize]
	public class TreasureController : ControllerBase
	{
		//	The most items in the party's chest
		public const int MaxItems = 200;

		//	The most coins of each type in the chest
		public const int MaxCoins = 10_000_000;

		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		private readonly RealmForgeDbContext _context;
		private readonly ShareService _shares;
		private readonly Realtime.TableSignals? _signals;

		///	<summary>A controller on the database and the shares, with the signals that wake the open tables.</summary>
		public TreasureController(RealmForgeDbContext context, ShareService shares, Realtime.TableSignals? signals = null)
		{
			_context = context;
			_shares = shares;
			_signals = signals;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/campaigns/{campaignId}/treasure?lang=2 — with after (a revision), the answer waits up to 20 seconds
		//	for a change
		[HttpGet]
		public async Task<ActionResult<CampaignTreasureDto>> Get(Guid campaignId, [FromQuery] LanguageCode lang = LanguageCode.It, [FromQuery] long? after = null)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (after is { } since)
			{
				await WaitForChangeAsync(campaignId, since, HttpContext.RequestAborted);
				//	The wait can be long: the reader's place at the table is read again
				if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } still)
				{
					return NotFound();
				}
				role = still;
			}
			var runs = CampaignRules.RunsTheTable(role);
			//	The revision before the items: a change in between is seen again at the next wait
			var chest = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => new { c.TreasureCoins, c.TreasureRevision }).FirstAsync();
			var items = await _context.CampaignLoot.AsNoTracking().Where(l => l.CampaignId == campaignId).OrderBy(l => l.CreatedAt).ToListAsync();
			var cards = await CardsAsync(items, runs, lang);
			var characters = await (from cc in _context.CampaignCharacters.AsNoTracking()
									join c in _context.Characters.AsNoTracking() on cc.CharacterId equals c.Id
									where cc.CampaignId == campaignId
									orderby c.Name
									select new TreasureCharacterDto(c.Id, c.Name, !cc.Inactive, runs || c.OwnerId == UserId)).ToListAsync();
			return Ok(new CampaignTreasureDto(ReadCoins(chest.TreasureCoins), cards, characters, chest.TreasureRevision));
		}

		//	PUT: api/campaigns/{campaignId}/treasure/coins — the masters set the coins of the chest
		[HttpPut("coins")]
		public async Task<IActionResult> SetCoins(Guid campaignId, [FromBody] CoinPurse coins)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			if (new[] { coins.Cp, coins.Sp, coins.Ep, coins.Gp, coins.Pp }.Any(v => v is < 0 or > MaxCoins))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Coins from 0 to {MaxCoins}.");
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			campaign.TreasureCoins = JsonSerializer.Serialize(coins, Json);
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/treasure/split — the coins shared out among the characters given (none: the
		//	active ones at the table); what does not divide stays in the chest
		[HttpPost("split")]
		public async Task<ActionResult<TreasureSplitDto>> Split(Guid campaignId, [FromBody] SplitTreasureDto dto)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			var rows = await _context.CampaignCharacters.Where(cc => cc.CampaignId == campaignId).ToListAsync();
			var chosen = dto.CharacterIds is { Count: > 0 } ids ? rows.Where(r => ids.Contains(r.CharacterId)).ToList() : rows.Where(r => !r.Inactive).ToList();
			if (chosen.Count == 0)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "No character to share the coins with.");
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var pool = ReadCoins(campaign.TreasureCoins);
			var (each, left) = TreasureRules.Split(pool, chosen.Count);
			var characterIds = chosen.Select(r => r.CharacterId).ToList();
			var characters = await _context.Characters.Where(c => characterIds.Contains(c.Id)).OrderBy(c => c.Name).ToListAsync();
			foreach (var character in characters)
			{
				var sheet = CharactersController.ReadSheet(character.Sheet);
				TreasureRules.Add(sheet.Coins, each);
				Stored(character, sheet);
			}
			campaign.TreasureCoins = JsonSerializer.Serialize(left, Json);
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return Ok(new TreasureSplitDto(each, left, characters.Select(c => c.Name).ToList()));
		}

		///	<summary>
		///	Rolls a treasure for a challenge band: the coins, the gems and works of art, and a magic item from the compendium
		///	for each rarity rolled (of the campaign's edition, among those the master may see). Nothing goes into the chest yet.
		///	</summary>
		[HttpPost("roll")]
		public async Task<ActionResult<TreasureHoardDto>> Roll(Guid campaignId, [FromBody] RollTreasureDto dto, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			if (!Enum.IsDefined(dto.Band))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "An unknown challenge band.");
			}
			var roll = TreasureHoards.Roll(dto.Band, dto.Hoard, Random.Shared);
			var italian = lang == LanguageCode.It;
			var magic = new List<HoardMagicDto>();
			if (roll.MagicItems.Count > 0)
			{
				var ruleset = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.Ruleset).FirstAsync();
				var rarities = roll.MagicItems.Distinct().ToList();
				var shared = await _shares.SharedWithAsync(User);
				var pool = await ContentAccess.ListedFor(_context.MagicItems.AsNoTracking().Include(m => m.Translations), User, shared)
					.Where(m => m.Rarity != null && rarities.Contains(m.Rarity.Value))
					.ToListAsync();
				foreach (var rarity in roll.MagicItems)
				{
					//	The items of the campaign's edition first; any edition when it has none of that rarity
					var all = pool.Where(m => m.Rarity == rarity).ToList();
					var same = all.Where(m => ruleset == null || m.Ruleset == ruleset).ToList();
					var choices = same.Count > 0 ? same : all;
					if (choices.Count > 0)
					{
						var picked = choices[Random.Shared.Next(choices.Count)];
						magic.Add(new HoardMagicDto(picked.Id, Pick(picked.Translations, lang)?.Name ?? string.Empty, rarity));
					}
				}
			}
			return Ok(new TreasureHoardDto(roll.Coins,
				roll.Valuables.Select(v => new HoardValuableDto(TreasureHoards.NameOf(v, italian), v.ValueInCopper, v.Gem)).ToList(), magic));
		}

		///	<summary>
		///	Puts a treasure rolled into the chest: its coins with the others, each gem or work of art as an item with its value,
		///	and the magic items unidentified, so that the party finds out what they are.
		///	</summary>
		[HttpPost("hoard")]
		public async Task<IActionResult> AddHoard(Guid campaignId, [FromBody] TreasureHoardDto dto)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			var coins = dto.Coins ?? new CoinPurse();
			var valuables = dto.Valuables ?? new();
			var magicIds = (dto.MagicItems ?? new()).Select(m => m.MagicItemId).ToList();
			if (new[] { coins.Cp, coins.Sp, coins.Ep, coins.Gp, coins.Pp }.Any(v => v is < 0 or > MaxCoins)
				|| valuables.Any(v => string.IsNullOrWhiteSpace(v.Name) || v.Name.Trim().Length > 120 || v.ValueInCopper is < 0 or > ShopsController.MaxPrice))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Coins, gems and works of art out of range.");
			}
			if (await _context.CampaignLoot.CountAsync(l => l.CampaignId == campaignId) + valuables.Count + magicIds.Count > MaxItems)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MaxItems} items in the chest.");
			}
			var shared = await _shares.SharedWithAsync(User);
			var wanted = magicIds.Distinct().ToList();
			var known = await ContentAccess.ListedFor(_context.MagicItems.AsNoTracking(), User, shared)
				.Where(m => wanted.Contains(m.Id)).Select(m => new { m.Id, m.Rarity }).ToDictionaryAsync(m => m.Id, m => m.Rarity);
			if (wanted.Any(id => !known.ContainsKey(id)))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown magic item.");
			}
			var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
			var chest = ReadCoins(campaign.TreasureCoins);
			TreasureRules.Add(chest, coins);
			chest.Cp = Math.Min(chest.Cp, MaxCoins);
			chest.Sp = Math.Min(chest.Sp, MaxCoins);
			chest.Ep = Math.Min(chest.Ep, MaxCoins);
			chest.Gp = Math.Min(chest.Gp, MaxCoins);
			chest.Pp = Math.Min(chest.Pp, MaxCoins);
			campaign.TreasureCoins = JsonSerializer.Serialize(chest, Json);
			foreach (var valuable in valuables)
			{
				_context.CampaignLoot.Add(new CampaignLoot { CampaignId = campaignId, Name = valuable.Name.Trim(), ValueInCopper = valuable.ValueInCopper, Identified = true });
			}
			foreach (var id in magicIds)
			{
				_context.CampaignLoot.Add(new CampaignLoot
				{
					CampaignId = campaignId, MagicItemId = id, Identified = false,
					ValueInCopper = ShopsController.RarityPrice(known[id]) * 100
				});
			}
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/treasure/items — an item put in the chest
		[HttpPost("items")]
		public async Task<ActionResult<TreasureItemDto>> AddItem(Guid campaignId, [FromBody] SaveTreasureItemDto dto, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			if (await _context.CampaignLoot.CountAsync(l => l.CampaignId == campaignId) >= MaxItems)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MaxItems} items in the chest.");
			}
			var item = new CampaignLoot { CampaignId = campaignId };
			var shared = await _shares.SharedWithAsync(User);
			if (dto.EquipmentId is { } equipmentId)
			{
				var equipment = await ContentAccess.ListedFor(_context.Equipment.AsNoTracking().Include(e => e.Translations), User, shared).FirstOrDefaultAsync(e => e.Id == equipmentId);
				if (equipment is null)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown equipment.");
				}
				item.EquipmentId = equipment.Id;
				item.ValueInCopper = dto.ValueInCopper ?? equipment.CostInCopper;
			}
			else if (dto.MagicItemId is { } magicId)
			{
				var magic = await ContentAccess.ListedFor(_context.MagicItems.AsNoTracking().Include(m => m.Translations), User, shared).FirstOrDefaultAsync(m => m.Id == magicId);
				if (magic is null)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Unknown magic item.");
				}
				item.MagicItemId = magic.Id;
				item.ValueInCopper = dto.ValueInCopper ?? ShopsController.RarityPrice(magic.Rarity) * 100;
			}
			else if (string.IsNullOrWhiteSpace(dto.Name))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A free item needs a name.");
			}
			else
			{
				item.ValueInCopper = dto.ValueInCopper;
			}
			if (Apply(item, dto) is { } error)
			{
				return error;
			}
			_context.CampaignLoot.Add(item);
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return Ok((await CardsAsync(new[] { item }, true, lang))[0]);
		}

		//	PUT: api/campaigns/{campaignId}/treasure/items/{id} — its name, look, quantity, value, identified
		[HttpPut("items/{id:guid}")]
		public async Task<IActionResult> UpdateItem(Guid campaignId, Guid id, [FromBody] SaveTreasureItemDto dto)
		{
			var (item, error) = await MastersItemAsync(campaignId, id);
			if (item is null)
			{
				return error!;
			}
			if (item.EquipmentId is null && item.MagicItemId is null && string.IsNullOrWhiteSpace(dto.Name))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A free item needs a name.");
			}
			item.ValueInCopper = dto.ValueInCopper;
			if (Apply(item, dto) is { } invalid)
			{
				return invalid;
			}
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	PUT: api/campaigns/{campaignId}/treasure/items/{id}/look — the card as the masters write it: what it looks like,
		//	its weight and the secret told once identified
		[HttpPut("items/{id:guid}/look")]
		public async Task<IActionResult> UpdateLook(Guid campaignId, Guid id, [FromBody] SaveTreasureLookDto dto)
		{
			var (item, error) = await MastersItemAsync(campaignId, id);
			if (item is null)
			{
				return error!;
			}
			if (ApplyLook(item, dto.Appearance, dto.WeightInPounds, dto.Description) is { } invalid)
			{
				return invalid;
			}
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	DELETE: api/campaigns/{campaignId}/treasure/items/{id}
		[HttpDelete("items/{id:guid}")]
		public async Task<IActionResult> DeleteItem(Guid campaignId, Guid id)
		{
			var (item, error) = await MastersItemAsync(campaignId, id);
			if (item is null)
			{
				return error!;
			}
			_context.CampaignLoot.Remove(item);
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/treasure/items/{id}/identify — anyone at the table (an Identify cast, a short
		//	rest spent studying it)
		[HttpPost("items/{id:guid}/identify")]
		public async Task<IActionResult> Identify(Guid campaignId, Guid id)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is null)
			{
				return NotFound();
			}
			var item = await _context.CampaignLoot.FirstOrDefaultAsync(l => l.Id == id && l.CampaignId == campaignId);
			if (item is null)
			{
				return NotFound();
			}
			item.Identified = true;
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/treasure/items/{id}/give?lang=2 — to a character at the table (a player: one of
		//	their own), into its inventory
		[HttpPost("items/{id:guid}/give")]
		public async Task<IActionResult> Give(Guid campaignId, Guid id, [FromBody] GiveTreasureDto dto, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role);
			var item = await _context.CampaignLoot.FirstOrDefaultAsync(l => l.Id == id && l.CampaignId == campaignId);
			if (item is null)
			{
				return NotFound();
			}
			var character = await _context.Characters.FirstOrDefaultAsync(c => c.Id == dto.CharacterId
				&& _context.CampaignCharacters.Any(cc => cc.CampaignId == campaignId && cc.CharacterId == c.Id));
			if (character is null || !LootCards.CanReceive(runs, character.OwnerId == UserId))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not a character of yours at this table.");
			}
			if (!LootCards.CanTake(dto.Quantity, item.Quantity))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not that many in the chest.");
			}
			var sheet = CharactersController.ReadSheet(character.Sheet);
			//	A magic item somebody put here comes back as it was
			if (Carried(item, dto.Quantity) is { } same)
			{
				if (sheet.Inventory.Count >= InventoryStow.MaxInventory)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {InventoryStow.MaxInventory} entries in the inventory.");
				}
				sheet.Inventory.Add(same);
				Stored(character, sheet);
				await TakenAsync(item, dto.Quantity);
				return NoContent();
			}
			//	Not identified yet: a free entry with what it looks like; what it really is stays on the server
			var facts = Facts(item, await NamesAsync(new[] { item }, lang));
			var stowed = await InventoryStow.StowAsync(_context, sheet, item.Identified ? item.EquipmentId : null, item.Identified ? item.MagicItemId : null,
				LootCards.CarriedName(facts, Unknown(lang)), dto.Quantity, item.Appearance.Length > 0 ? item.Appearance : null, Remember(item), Told(item));
			if (!stowed)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {InventoryStow.MaxInventory} entries in the inventory.");
			}
			Stored(character, sheet);
			item.Quantity -= dto.Quantity;
			if (item.Quantity == 0)
			{
				_context.CampaignLoot.Remove(item);
			}
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	POST: api/campaigns/{campaignId}/treasure/items/{id}/place?lang=2 — the masters, from the table: the item goes on a
		//	token of a map of the campaign (a chest, a creature that carries it, a corpse), for whoever opens or loots it;
		//	it keeps what it is (magic, unidentified) and goes into the inventory as it was when someone takes it
		[HttpPost("items/{id:guid}/place")]
		public async Task<IActionResult> Place(Guid campaignId, Guid id, [FromBody] PlaceTreasureDto dto, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			var (item, error) = await MastersItemAsync(campaignId, id);
			if (item is null)
			{
				return error!;
			}
			var token = await _context.CampaignTokens.Include(t => t.Map)
				.FirstOrDefaultAsync(t => t.Id == dto.TokenId && t.MapId == dto.MapId && t.Map.CampaignId == campaignId);
			if (token is null)
			{
				return NotFound();
			}
			if (token.CharacterId is not null || (token.Kind == TokenKind.Prop && token.PropType != PropType.Chest && token.PropType != PropType.Item))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A character takes it from the chest; a door or a lever holds nothing.");
			}
			if (!LootCards.CanTake(dto.Quantity, item.Quantity))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not that many in the chest.");
			}
			var gear = MapsController.ReadGear(token.Gear);
			if (gear.Items.Count >= TokenGear.MaxItems)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {TokenGear.MaxItems} things on a token.");
			}

			//	The inventory entry it will be (as a gift from the chest would make it)
			var shown = LootCards.CarriedName(Facts(item, await NamesAsync(new[] { item }, lang)), Unknown(lang));
			var look = item.Appearance.Length > 0 ? item.Appearance : null;
			var scratch = new CharacterSheetState();
			await InventoryStow.StowAsync(_context, scratch, item.Identified ? item.EquipmentId : null, item.Identified ? item.MagicItemId : null, shown, dto.Quantity, look,
				Remember(item), Told(item));
			var entry = Carried(item, dto.Quantity) ?? scratch.Inventory[0];
			gear.Items.Add(new TokenItem
			{
				Name = shown,
				Quantity = dto.Quantity,
				EquipmentId = item.Identified ? item.EquipmentId : null,
				Entry = JsonSerializer.Serialize(entry, CharactersController.Json)
			});
			MapsController.WriteGear(token, gear);
			token.UpdatedAt = token.Map.UpdatedAt = DateTimeOffset.UtcNow;
			item.Quantity -= dto.Quantity;
			if (item.Quantity == 0)
			{
				_context.CampaignLoot.Remove(item);
			}
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		//	GET: api/campaigns/{campaignId}/treasure/bag/{characterId}?lang=2 — what a character can put in the chest
		[HttpGet("bag/{characterId:guid}")]
		public async Task<ActionResult<TreasureBagDto>> Bag(Guid campaignId, Guid characterId, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (await GiverAsync(campaignId, characterId) is not { } character)
			{
				return NotFound();
			}
			var sheet = CharactersController.ReadSheet(character.Sheet);
			var names = await EntryNamesAsync(sheet.Inventory, lang);
			return Ok(new TreasureBagDto(sheet.Inventory.Where(i => i.Quantity > 0)
				.Select(i => new TreasureBagItemDto(i.Id, names[i.Id], i.Quantity, i.Equipped)).OrderBy(i => i.Name, StringComparer.CurrentCultureIgnoreCase).ToList(), sheet.Coins));
		}

		//	POST: api/campaigns/{campaignId}/treasure/deposit?lang=2 — a character (a player: one of their own) puts an item or
		//	coins in the chest
		[HttpPost("deposit")]
		public async Task<IActionResult> Deposit(Guid campaignId, [FromBody] DepositTreasureDto dto, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (await GiverAsync(campaignId, dto.CharacterId) is not { } character)
			{
				return NotFound();
			}
			var sheet = CharactersController.ReadSheet(character.Sheet);
			if (dto.ItemId is null && dto.Coins is null)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Nothing to put in the chest.");
			}
			if (dto.Coins is { } coins)
			{
				var campaign = await _context.Campaigns.FirstAsync(c => c.Id == campaignId);
				var pool = ReadCoins(campaign.TreasureCoins);
				if (!TreasureRules.Take(sheet.Coins, coins))
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not that many coins in the purse.");
				}
				TreasureRules.Add(pool, coins);
				if (new[] { pool.Cp, pool.Sp, pool.Ep, pool.Gp, pool.Pp }.Any(v => v > MaxCoins))
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The chest is full of coins.");
				}
				campaign.TreasureCoins = JsonSerializer.Serialize(pool, Json);
			}
			if (dto.ItemId is { } itemId)
			{
				var entry = sheet.Inventory.FirstOrDefault(i => i.Id == itemId);
				if (entry is null || !LootCards.CanTake(dto.Quantity, entry.Quantity))
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not that many in the inventory.");
				}
				if (await _context.CampaignLoot.CountAsync(l => l.CampaignId == campaignId) >= MaxItems)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MaxItems} items in the chest.");
				}
				var item = await LootOfAsync(campaignId, entry, dto.Quantity, lang);
				if (item is null)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: "An item of another campaign, not identified yet.");
				}
				//	The same ordinary item already in the chest: one card
				var twin = item.Entry is null && item.Identified && item.Description.Length == 0
					? (await _context.CampaignLoot.Where(l => l.CampaignId == campaignId && l.Identified && l.Entry == null && l.EquipmentId == item.EquipmentId && l.MagicItemId == null
						&& l.Name == item.Name && l.Appearance == "" && l.Description == "").ToListAsync()).FirstOrDefault(l => l.Quantity + dto.Quantity <= 9999)
					: null;
				if (twin is not null)
				{
					twin.Quantity += dto.Quantity;
				}
				else
				{
					_context.CampaignLoot.Add(item);
				}
				entry.Quantity -= dto.Quantity;
				if (entry.Quantity == 0)
				{
					sheet.Inventory.Remove(entry);
				}
			}
			Stored(character, sheet);
			await _context.SaveChangesAsync();
			await ChangedAsync(campaignId);
			return NoContent();
		}

		// ----- Helpers -----

		//	The character at this table the reader can give and take for
		private async Task<Character?> GiverAsync(Guid campaignId, Guid characterId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return null;
			}
			var character = await _context.Characters.FirstOrDefaultAsync(c => c.Id == characterId
				&& _context.CampaignCharacters.Any(cc => cc.CampaignId == campaignId && cc.CharacterId == c.Id));
			return character is not null && LootCards.CanReceive(CampaignRules.RunsTheTable(role), character.OwnerId == UserId) ? character : null;
		}

		//	The names of inventory entries in the language asked: a compendium item its own, unless the player gave it another
		private async Task<Dictionary<Guid, string>> EntryNamesAsync(IEnumerable<InventoryItem> entries, LanguageCode lang)
		{
			var list = entries.ToList();
			var ids = list.Where(i => i.EquipmentId is not null).Select(i => i.EquipmentId!.Value).Distinct().ToList();
			var names = ids.Count == 0 ? new() : await _context.Equipment.AsNoTracking().Include(e => e.Translations)
				.Where(e => ids.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => Pick(e.Translations, lang)?.Name);
			return list.DistinctBy(i => i.Id).ToDictionary(i => i.Id, i => !string.IsNullOrWhiteSpace(i.Name) ? i.Name!
				: i.EquipmentId is { } e && names.GetValueOrDefault(e) is { Length: > 0 } name ? name : Unknown(lang));
		}

		//	An inventory entry as an item of the chest; null for one another campaign has still to identify
		private async Task<CampaignLoot?> LootOfAsync(Guid campaignId, InventoryItem entry, int quantity, LanguageCode lang)
		{
			if (entry.UnidentifiedId is { } key)
			{
				var kept = await _context.CampaignUnidentifiedItems.AsNoTracking().FirstOrDefaultAsync(u => u.Id == key && u.CampaignId == campaignId);
				return kept is null ? null : new CampaignLoot
				{
					CampaignId = campaignId, EquipmentId = kept.EquipmentId, MagicItemId = kept.MagicItemId, Name = kept.Name, Description = kept.Secret,
					Appearance = entry.Notes is { Length: > 0 } look ? Cut(look, 1000) : Cut(entry.Name ?? string.Empty, 1000), Identified = false, Quantity = quantity
				};
			}
			var name = Cut((await EntryNamesAsync([entry], lang))[entry.Id], 120);
			if (entry.Magic is null)
			{
				return new CampaignLoot
				{
					CampaignId = campaignId, EquipmentId = entry.EquipmentId, Name = entry.EquipmentId is null || !string.IsNullOrWhiteSpace(entry.Name) ? name : string.Empty,
					Description = Cut(entry.Lore ?? string.Empty, LootCards.MaxDescription), Quantity = quantity
				};
			}
			//	Magic: a card of its own, with the weight of what it is made of
			var weight = entry.EquipmentId is { } made ? await _context.Equipment.AsNoTracking().Where(e => e.Id == made).Select(e => e.WeightInPounds).FirstOrDefaultAsync() : null;
			var copy = JsonSerializer.Deserialize<InventoryItem>(JsonSerializer.Serialize(entry, CharactersController.Json), CharactersController.Json)!;
			(copy.Quantity, copy.Equipped, copy.Attuned) = (1, false, false);
			return new CampaignLoot
			{
				CampaignId = campaignId, Name = name, WeightInPounds = weight, Quantity = quantity, Entry = JsonSerializer.Serialize(copy, CharactersController.Json),
				Description = Cut(entry.Lore ?? entry.Notes ?? string.Empty, LootCards.MaxDescription)
			};
		}

		private static string Cut(string text, int max) => text.Length > max ? text[..max] : text;

		//	The inventory entry of a magic item somebody put in the chest, new to whoever takes it; null for the others, and
		//	when the masters made a mystery of it since
		private static InventoryItem? Carried(CampaignLoot item, int quantity)
		{
			if (item.Entry is null || !item.Identified)
			{
				return null;
			}
			try
			{
				if (JsonSerializer.Deserialize<InventoryItem>(item.Entry, CharactersController.Json) is not { } entry)
				{
					return null;
				}
				(entry.Id, entry.Quantity, entry.Equipped, entry.Attuned) = (Guid.NewGuid(), quantity, false, false);
				return entry;
			}
			catch (JsonException)
			{
				return null;
			}
		}

		private async Task TakenAsync(CampaignLoot item, int quantity)
		{
			item.Quantity -= quantity;
			if (item.Quantity == 0)
			{
				_context.CampaignLoot.Remove(item);
			}
			await _context.SaveChangesAsync();
			await ChangedAsync(item.CampaignId);
		}

		//	The chest changed: the revision moves on and whoever waits for it looks again
		private async Task ChangedAsync(Guid campaignId)
		{
			await _context.Campaigns.Where(c => c.Id == campaignId)
				.ExecuteUpdateAsync(s => s.SetProperty(c => c.TreasureRevision, c => c.TreasureRevision + 1));
			_signals?.Pulse();
		}

		private async Task WaitForChangeAsync(Guid campaignId, long since, CancellationToken aborted)
		{
			var until = DateTimeOffset.UtcNow.AddSeconds(20);
			try
			{
				while (DateTimeOffset.UtcNow < until)
				{
					var now = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.TreasureRevision).FirstOrDefaultAsync(aborted);
					if (now != since)
					{
						return;
					}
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
				//	The reader left the chest
			}
		}

		//	The secret goes with an identified item; an unidentified one tells it when identified
		private static string? Told(CampaignLoot item) => item.Identified && item.Description.Length > 0 ? item.Description : null;

		//	The identity of an item leaving the chest unidentified, saved with the change that takes it out; null once
		//	identified (the entry is the item itself)
		private Guid? Remember(CampaignLoot item)
		{
			if (item.Identified)
			{
				return null;
			}
			var kept = new CampaignUnidentifiedItem
			{
				CampaignId = item.CampaignId,
				EquipmentId = item.EquipmentId,
				MagicItemId = item.MagicItemId,
				Name = item.Name,
				Secret = item.Description
			};
			_context.CampaignUnidentifiedItems.Add(kept);
			return kept.Id;
		}

		private static string Unknown(LanguageCode lang) => lang == LanguageCode.En ? "Unknown item" : "Oggetto sconosciuto";

		//	A sheet changed here: written back, its stamp moved (an open copy of the sheet takes the server's inventory)
		private void Stored(Character character, CharacterSheetState sheet)
		{
			sheet.StoreStamp++;
			character.Sheet = JsonSerializer.Serialize(sheet, CharactersController.Json);
			character.UpdatedAt = DateTimeOffset.UtcNow;
			character.UpdatedById = UserId;
		}

		private static CoinPurse ReadCoins(string? json)
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				return new CoinPurse();
			}
			try
			{
				return JsonSerializer.Deserialize<CoinPurse>(json, Json) ?? new CoinPurse();
			}
			catch (JsonException)
			{
				return new CoinPurse();
			}
		}

		private ActionResult? Apply(CampaignLoot item, SaveTreasureItemDto dto)
		{
			var name = (dto.Name ?? string.Empty).Trim();
			var appearance = (dto.Appearance ?? string.Empty).Trim();
			if (name.Length > 120 || appearance.Length > 1000 || dto.Quantity is < 1 or > 9999 || item.ValueInCopper is < 0 or > ShopsController.MaxPrice)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A name up to 120 characters, a look up to 1000, a quantity from 1 to 9999.");
			}
			if (ApplyLook(item, dto.Appearance, dto.WeightInPounds, dto.Description) is { } invalid)
			{
				return invalid;
			}
			item.Name = name;
			item.Identified = dto.Identified;
			item.Quantity = dto.Quantity;
			return null;
		}

		private ActionResult? ApplyLook(CampaignLoot item, string? appearance, decimal? weight, string? description)
		{
			appearance = (appearance ?? string.Empty).Trim();
			description = (description ?? string.Empty).Trim();
			if (appearance.Length > 1000 || description.Length > LootCards.MaxDescription || weight is < 0 or > LootCards.MaxWeight)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"A look up to 1000 characters, a description up to {LootCards.MaxDescription}, a weight from 0 to {LootCards.MaxWeight}.");
			}
			item.Appearance = appearance;
			item.WeightInPounds = weight;
			item.Description = description;
			return null;
		}

		private static LootFacts Facts(CampaignLoot i, Dictionary<Guid, string> names, decimal? entryWeight = null) =>
			new(i.Id, i.EquipmentId, i.MagicItemId, i.Name, names.GetValueOrDefault(i.Id) ?? i.Name, i.Appearance, i.Identified, i.Quantity,
				i.ValueInCopper, i.WeightInPounds ?? entryWeight, i.Description);

		//	The items as cards: the compendium is read for the back only where the reader may see it
		private async Task<List<TreasureItemDto>> CardsAsync(IEnumerable<CampaignLoot> items, bool runs, LanguageCode lang)
		{
			var list = items.ToList();
			var names = await NamesAsync(list, lang);
			var equipmentIds = list.Where(i => i.EquipmentId != null).Select(i => i.EquipmentId!.Value).Distinct().ToList();
			var weights = equipmentIds.Count == 0 ? new() : await _context.Equipment.AsNoTracking()
				.Where(e => equipmentIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.WeightInPounds);
			var known = list.Where(i => LootCards.SeesBack(i.Identified, runs)).ToList();
			var details = await DetailsAsync(known, lang);
			return list.Select(i => LootCards.See(
				Facts(i, names, i.EquipmentId is { } e ? weights.GetValueOrDefault(e) : null),
				details.GetValueOrDefault(i.Id), runs)).ToList();
		}

		private async Task<Dictionary<Guid, TreasureDetailsDto>> DetailsAsync(List<CampaignLoot> items, LanguageCode lang)
		{
			var equipmentIds = items.Where(i => i.EquipmentId != null).Select(i => i.EquipmentId!.Value).Distinct().ToList();
			var magicIds = items.Where(i => i.MagicItemId != null).Select(i => i.MagicItemId!.Value).Distinct().ToList();
			var equipment = equipmentIds.Count == 0 ? new() : await _context.Equipment.AsNoTracking().Include(e => e.Translations)
				.Where(e => equipmentIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id);
			var magic = magicIds.Count == 0 ? new() : await _context.MagicItems.AsNoTracking()
				.Include(m => m.Translations).Include(m => m.Parent!).ThenInclude(m => m.Translations)
				.Where(m => magicIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id);
			var details = new Dictionary<Guid, TreasureDetailsDto>();
			foreach (var item in items)
			{
				if (item.MagicItemId is { } magicId && magic.TryGetValue(magicId, out var found))
				{
					//	A variant has no text of its own: the one of its item
					var text = Pick(found.Translations, lang);
					var parent = found.Parent is null ? null : Pick(found.Parent.Translations, lang);
					var rules = InventoryStow.ReadMechanics(found.Mechanics);
					details[item.Id] = new TreasureDetailsDto(found.Rarity, found.RequiresAttunement,
						Text(text?.Subtitle, parent?.Subtitle),
						Join(Text(text?.Description, parent?.Description), item.Description),
						rules?.Effects ?? new(), rules?.Charges ?? 0, rules?.Recharge ?? ItemRecharge.None, rules?.RechargeDice, rules?.HealDice,
						rules?.Spells.Where(s => !string.IsNullOrWhiteSpace(s.Name)).Select(s => s.Name!).ToList() ?? new());
				}
				else
				{
					var text = item.EquipmentId is { } e && equipment.TryGetValue(e, out var entry) ? Pick(entry.Translations, lang)?.Description : null;
					details[item.Id] = new TreasureDetailsDto(null, false, string.Empty, Join(text, item.Description), new(), 0, ItemRecharge.None, null, null, new());
				}
			}
			return details;

			static string Text(string? own, string? parents) => string.IsNullOrWhiteSpace(own) ? parents ?? string.Empty : own;
			static string Join(string? entry, string secret) => string.Join("\n\n", new[] { entry, secret }.Where(t => !string.IsNullOrWhiteSpace(t)));
		}

		//	The names of the compendium items in the language asked
		private async Task<Dictionary<Guid, string>> NamesAsync(IEnumerable<CampaignLoot> items, LanguageCode lang)
		{
			var list = items.ToList();
			var equipmentIds = list.Where(i => i.EquipmentId != null).Select(i => i.EquipmentId!.Value).Distinct().ToList();
			var magicIds = list.Where(i => i.MagicItemId != null).Select(i => i.MagicItemId!.Value).Distinct().ToList();
			var equipment = equipmentIds.Count == 0 ? new() : await _context.Equipment.AsNoTracking().Include(e => e.Translations)
				.Where(e => equipmentIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => Pick(e.Translations, lang)?.Name);
			var magic = magicIds.Count == 0 ? new() : await _context.MagicItems.AsNoTracking().Include(m => m.Translations)
				.Where(m => magicIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => Pick(m.Translations, lang)?.Name);
			var names = new Dictionary<Guid, string>();
			foreach (var item in list)
			{
				var name = item.EquipmentId is { } e ? equipment.GetValueOrDefault(e) : item.MagicItemId is { } m ? magic.GetValueOrDefault(m) : null;
				if (!string.IsNullOrEmpty(name))
				{
					names[item.Id] = name;
				}
			}
			return names;
		}

		private static T? Pick<T>(IEnumerable<T> translations, LanguageCode lang) where T : ITranslation =>
			translations.FirstOrDefault(t => t.Language == lang) ?? translations.FirstOrDefault();

		private async Task<ActionResult?> MasterAsync(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			return CampaignRules.RunsTheTable(role) ? null : Forbid();
		}

		private async Task<(CampaignLoot? Item, ActionResult? Error)> MastersItemAsync(Guid campaignId, Guid id)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return (null, denied);
			}
			var item = await _context.CampaignLoot.FirstOrDefaultAsync(l => l.Id == id && l.CampaignId == campaignId);
			return item is null ? (null, NotFound()) : (item, null);
		}
	}
}
