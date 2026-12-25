using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Controllers;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>
///	An item given from the party's chest before it is identified: the inventory keeps only a key to what it is, and
///	identifying it from the sheet turns the entry into the real item.
///	</summary>
public class UnidentifiedItemsTests
{
	private const string Player = "player";
	private const string Outsider = "outsider";
	private const string TrueName = "Wand of Fireballs";
	private const string Secret = "It once belonged to the archmage.";
	private const string Look = "A stick that smells of smoke";

	// ===== Rules =====

	///	<summary>Checks that Reveal a magic item takes its name and rules.</summary>
	[Fact]
	public void Reveal_AMagicItem_TakesItsNameAndRules()
	{
		var entry = new InventoryItem { Name = Look, Notes = Look, Quantity = 2, UnidentifiedId = Guid.NewGuid() };
		var magic = new MagicItemProperties { Rarity = ItemRarity.Rare, Charges = 7 };

		LootCards.Reveal(entry, null, TrueName, magic, Secret);

		Assert.Null(entry.UnidentifiedId);
		Assert.Equal(TrueName, entry.Name);
		Assert.Same(magic, entry.Magic);
		Assert.Equal(Secret, entry.Lore);
		Assert.Equal(2, entry.Quantity);
		Assert.Equal(Look, entry.Notes);
	}

	///	<summary>Checks that Reveal equipment is named by the compendium.</summary>
	[Fact]
	public void Reveal_Equipment_IsNamedByTheCompendium()
	{
		var id = Guid.NewGuid();
		var entry = new InventoryItem { Name = "Old blade", UnidentifiedId = Guid.NewGuid() };

		LootCards.Reveal(entry, id, "Longsword", null, string.Empty);

		Assert.Equal(id, entry.EquipmentId);
		Assert.Null(entry.Name);
		Assert.Null(entry.Magic);
		Assert.Null(entry.Lore);
	}

	///	<summary>Checks that Stow an unidentified item never joins another entry.</summary>
	[Fact]
	public async Task Stow_AnUnidentifiedItem_NeverJoinsAnotherEntry()
	{
		var sheet = new CharacterSheetState { Inventory = { new InventoryItem { Name = Look } } };

		//	A free item reads nothing from the compendium
		await InventoryStow.StowAsync(null!, sheet, null, null, Look, 1, unidentifiedId: Guid.NewGuid());
		await InventoryStow.StowAsync(null!, sheet, null, null, Look, 1, unidentifiedId: Guid.NewGuid());
		await InventoryStow.StowAsync(null!, sheet, null, null, Look, 1);

		Assert.Equal(3, sheet.Inventory.Count);
		Assert.Equal(2, sheet.Inventory[0].Quantity);
		Assert.All(sheet.Inventory.Skip(1), i => Assert.Equal(1, i.Quantity));
	}

	///	<summary>Checks that Stow an item with a secret joins only the entry that tells the same.</summary>
	[Fact]
	public async Task Stow_AnItemWithASecret_JoinsOnlyTheEntryThatTellsTheSame()
	{
		var sheet = new CharacterSheetState { Inventory = { new InventoryItem { Name = TrueName } } };

		await InventoryStow.StowAsync(null!, sheet, null, null, TrueName, 1, lore: Secret);
		await InventoryStow.StowAsync(null!, sheet, null, null, TrueName, 2, lore: Secret);
		await InventoryStow.StowAsync(null!, sheet, null, null, TrueName, 1);

		Assert.Equal(new[] { (2, (string?)null), (3, Secret) }, sheet.Inventory.Select(i => (i.Quantity, i.Lore)));
	}

	// ===== From the chest to the sheet =====

	///	<summary>Checks that Give identified the secret goes with the item.</summary>
	[Fact]
	public async Task Give_Identified_TheSecretGoesWithTheItem()
	{
		using var table = await Table.CreateAsync();
		await table.IdentifyInTheChestAsync();

		await table.GiveAsync();

		var entry = Assert.Single((await table.SheetAsync()).Inventory);
		Assert.Equal(Secret, entry.Lore);
		Assert.Null(entry.UnidentifiedId);
		Assert.Equal(7, entry.Magic!.Charges);
	}

	///	<summary>Checks that Give unidentified the sheet holds nothing real.</summary>
	[Fact]
	public async Task Give_Unidentified_TheSheetHoldsNothingReal()
	{
		using var table = await Table.CreateAsync();

		await table.GiveAsync();

		var stored = await table.SheetJsonAsync();
		foreach (var secret in new[] { TrueName, Secret, "1d6+1", table.MagicItemId.ToString(), nameof(MagicItemProperties.Charges) })
		{
			Assert.DoesNotContain(secret, stored, StringComparison.OrdinalIgnoreCase);
		}
		var entry = Assert.Single((await table.SheetAsync()).Inventory);
		Assert.Equal(Look, entry.Name);
		Assert.NotNull(entry.UnidentifiedId);
		Assert.Null(entry.Magic);
	}

	///	<summary>Checks that Identify from the sheet gives the real item with its magic.</summary>
	[Fact]
	public async Task Identify_FromTheSheet_GivesTheRealItemWithItsMagic()
	{
		using var table = await Table.CreateAsync();
		await table.GiveAsync();
		var before = await table.SheetAsync();

		var answer = await table.IdentifyAsync(Player, before.Inventory[0].Id);

		var vitals = Assert.IsType<SheetVitalsDto>(Assert.IsType<OkObjectResult>(answer.Result).Value);
		var sheet = await table.SheetAsync();
		var entry = Assert.Single(sheet.Inventory);
		Assert.Equal(before.Inventory[0].Id, entry.Id);
		Assert.Equal(TrueName, entry.Name);
		Assert.Equal(Secret, entry.Lore);
		Assert.Null(entry.UnidentifiedId);
		Assert.Equal(ItemRarity.Rare, entry.Magic!.Rarity);
		Assert.True(entry.Magic.RequiresAttunement);
		Assert.Equal(7, entry.Magic.Charges);
		//	An open copy of the sheet takes the server's inventory
		Assert.Equal(before.StoreStamp + 1, sheet.StoreStamp);
		Assert.Equal(sheet.StoreStamp, vitals.StoreStamp);
	}

	///	<summary>Checks that Identify by who does not keep the sheet is not found.</summary>
	[Fact]
	public async Task Identify_ByWhoDoesNotKeepTheSheet_IsNotFound()
	{
		using var table = await Table.CreateAsync();
		await table.GiveAsync();
		var entry = (await table.SheetAsync()).Inventory[0];

		var answer = await table.IdentifyAsync(Outsider, entry.Id);

		Assert.IsType<NotFoundResult>(answer.Result);
		Assert.DoesNotContain(TrueName, await table.SheetJsonAsync());
	}

	///	<summary>Checks that Identify away from the table it came from is forbidden.</summary>
	[Fact]
	public async Task Identify_AwayFromTheTableItCameFrom_IsForbidden()
	{
		using var table = await Table.CreateAsync();
		await table.GiveAsync();
		var entry = (await table.SheetAsync()).Inventory[0];
		await table.LeaveAsync();

		var answer = await table.IdentifyAsync(Player, entry.Id);

		Assert.IsType<ForbidResult>(answer.Result);
		Assert.DoesNotContain(TrueName, await table.SheetJsonAsync());
	}

	///	<summary>
	///	A table with a player, their character and an unidentified wand in the chest
	///	</summary>
	private sealed class Table : IDisposable
	{
		private readonly SqliteConnection _connection = new("DataSource=:memory:;Foreign Keys=False");
		private Guid _campaignId;
		private Guid _characterId;
		private Guid _lootId;

		//	The magic item in the chest
		public Guid MagicItemId { get; private set; }

		///	<summary>
		///	Creates the table: the database, the campaign, the player, the character and the wand in the chest.
		///	</summary>
		public static async Task<Table> CreateAsync()
		{
			var table = new Table();
			table._connection.Open();
			using var context = table.Context();
			await context.Database.EnsureCreatedAsync();

			var magic = new MagicItem
			{
				Rarity = ItemRarity.Rare,
				RequiresAttunement = true,
				Mechanics = """{"charges":7,"recharge":1,"rechargeDice":"1d6+1"}""",
				Translations = { new MagicItemTranslation { Language = LanguageCode.En, Name = TrueName } }
			};
			var campaign = new Campaign { Name = "Table" };
			var character = new Character { OwnerId = Player, Name = "Hero" };
			var loot = new CampaignLoot
			{
				CampaignId = campaign.Id,
				MagicItemId = magic.Id,
				Appearance = Look,
				Description = Secret,
				Identified = false
			};
			context.AddRange(magic, campaign, character, loot,
				new CampaignMember { CampaignId = campaign.Id, UserId = Player, Role = CampaignRole.Player },
				new CampaignCharacter { CampaignId = campaign.Id, CharacterId = character.Id });
			await context.SaveChangesAsync();

			table._campaignId = campaign.Id;
			table._characterId = character.Id;
			table._lootId = loot.Id;
			table.MagicItemId = magic.Id;
			return table;
		}

		///	<summary>Gives the wand to the character.</summary>
		public async Task GiveAsync()
		{
			using var context = Context();
			var chest = new TreasureController(context, null!) { ControllerContext = As(Player) };
			var answer = await chest.Give(_campaignId, _lootId, new GiveTreasureDto { CharacterId = _characterId }, LanguageCode.En);
			Assert.IsType<NoContentResult>(answer);
		}

		///	<summary>Identifies an inventory entry of the character on behalf of an account.</summary>
		public async Task<ActionResult<SheetVitalsDto>> IdentifyAsync(string user, Guid entryId)
		{
			using var context = Context();
			var characters = new CharactersController(context, null!, null!) { ControllerContext = As(user) };
			return await characters.IdentifyItem(_characterId, entryId, LanguageCode.En);
		}

		///	<summary>Identifies the wand in the chest.</summary>
		public async Task IdentifyInTheChestAsync()
		{
			using var context = Context();
			await context.CampaignLoot.ExecuteUpdateAsync(s => s.SetProperty(l => l.Identified, true));
		}

		///	<summary>Takes the player out of the campaign.</summary>
		public async Task LeaveAsync()
		{
			using var context = Context();
			await context.CampaignMembers.ExecuteDeleteAsync();
		}

		///	<summary>The sheet of the character as stored, JSON.</summary>
		public async Task<string> SheetJsonAsync()
		{
			using var context = Context();
			return (await context.Characters.AsNoTracking().SingleAsync(c => c.Id == _characterId)).Sheet;
		}

		///	<summary>The sheet of the character as stored.</summary>
		public async Task<CharacterSheetState> SheetAsync() => CharactersController.ReadSheet(await SheetJsonAsync());

		///	<summary>Closes the database.</summary>
		public void Dispose() => _connection.Dispose();

		private RealmForgeDbContext Context() => new(new DbContextOptionsBuilder<RealmForgeDbContext>().UseSqlite(_connection).Options);

		private static ControllerContext As(string user) => new()
		{
			HttpContext = new DefaultHttpContext
			{
				User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, user) }, "test"))
			}
		};
	}
}
