using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Characters;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	Puts an item into a character's inventory as the sheet expects it: on the entry of the same equipment (or of the
	///	same free item) when there is one; a magic item with its rules read from the compendium.
	///	</summary>
	public static class InventoryStow
	{
		//	The most items an inventory holds
		public const int MaxInventory = 300;

		private static readonly JsonSerializerOptions MechanicsJson = new(JsonSerializerDefaults.Web);

		///	<summary>
		///	Puts an item in an inventory (adding to the same entry when it stacks); false when the inventory is
		///	full.
		///	</summary>
		public static async Task<bool> StowAsync(RealmForgeDbContext context, CharacterSheetState sheet, Guid? equipmentId, Guid? magicItemId, string name, int quantity,
			string? notes = null, Guid? unidentifiedId = null, string? lore = null)
		{
			//	An unidentified item never joins another entry: it would take its identity, or give it away. One with a
			//	secret joins only the entry that tells the same
			InventoryItem? existing = unidentifiedId is not null ? null
				: equipmentId is { } id
					? sheet.Inventory.FirstOrDefault(i => i.EquipmentId == id && i.Magic is null && i.UnidentifiedId is null && i.Lore == lore)
					: magicItemId is null
						? sheet.Inventory.FirstOrDefault(i => i.EquipmentId is null && i.Magic is null && i.UnidentifiedId is null && i.Lore == lore && i.Name == name)
						: null;
			if (existing is not null)
			{
				existing.Quantity += quantity;
				return true;
			}
			if (sheet.Inventory.Count >= MaxInventory)
			{
				return false;
			}
			var entry = new InventoryItem { EquipmentId = equipmentId, Name = equipmentId is null ? name : null, Quantity = quantity, Notes = notes, UnidentifiedId = unidentifiedId, Lore = lore };
			if (magicItemId is { } magicId)
			{
				entry.Magic = await MagicAsync(context, magicId);
			}
			sheet.Inventory.Add(entry);
			return true;
		}

		///	<summary>The rules of a magic item as an inventory entry carries them.</summary>
		public static async Task<MagicItemProperties> MagicAsync(RealmForgeDbContext context, Guid magicItemId)
		{
			if (await context.MagicItems.AsNoTracking().FirstOrDefaultAsync(m => m.Id == magicItemId) is not { } magic)
			{
				return new MagicItemProperties();
			}
			var properties = ReadMechanics(magic.Mechanics) ?? new MagicItemProperties();
			properties.Rarity = magic.Rarity ?? properties.Rarity;
			properties.RequiresAttunement = magic.RequiresAttunement;
			return properties;
		}

		///	<summary>The magic properties of an item from their JSON; null when missing or not valid.</summary>
		public static MagicItemProperties? ReadMechanics(string? json)
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				return null;
			}
			try
			{
				return JsonSerializer.Deserialize<MagicItemProperties>(json, MechanicsJson);
			}
			catch (JsonException)
			{
				return null;
			}
		}
	}
}
