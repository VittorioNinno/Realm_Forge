using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns;

///	<summary>Everything the server knows of an item of the party's chest, before deciding what a reader may see.</summary>
public sealed record LootFacts(Guid Id, Guid? EquipmentId, Guid? MagicItemId, string Name, string TrueName, string Appearance, bool Identified,
	int Quantity, int? ValueInCopper, decimal? WeightInPounds, string Secret = "");

///	<summary>
///	The Loot Cards of the party's chest. The front is what anyone sees (a look and a weight), the back is what the item
///	is. While it is unidentified the players get the front only: the real properties never leave the server for them.
///	</summary>
public static class LootCards
{
	//	The kind of an item of the compendium equipment
	public const string EquipmentKind = "equipment";

	//	The kind of a magic item of the compendium
	public const string MagicItemKind = "magic-item";

	//	The kind of a free item written by the masters
	public const string FreeKind = "free";

	//	An unidentified item does not even tell whether it is magic
	public const string UnknownKind = "unknown";

	//	The longest secret of a free item
	public const int MaxDescription = 4000;

	//	The heaviest item, in pounds
	public const decimal MaxWeight = 100_000;

	///	<summary>The masters know every item; the players only the identified ones.</summary>
	public static bool SeesBack(bool identified, bool runs) => identified || runs;

	///	<summary>
	///	The name the table may use. Unidentified: the alias the masters gave to a compendium item; a free item has no
	///	alias (its name is what it really is), so none.
	///	</summary>
	public static string PublicName(LootFacts item) =>
		item.Identified ? item.TrueName
		: item.EquipmentId is null && item.MagicItemId is null ? string.Empty
		: item.Name;

	///	<summary>
	///	The name of the entry that goes into an inventory or on a token: the public one, else (unidentified) the look,
	///	else the generic name given.
	///	</summary>
	public static string CarriedName(LootFacts item, string unknown)
	{
		var name = PublicName(item);
		if (name.Length == 0)
		{
			name = item.Appearance.Length > 0 ? item.Appearance : unknown;
		}
		return name.Length > 100 ? name[..100] : name;
	}

	///	<summary>The item as a reader gets it; details is the back of the card, dropped for who may not see it.</summary>
	public static TreasureItemDto See(LootFacts item, TreasureDetailsDto? details, bool runs)
	{
		var back = SeesBack(item.Identified, runs);
		var kind = !back ? UnknownKind
			: item.EquipmentId is not null ? EquipmentKind
			: item.MagicItemId is not null ? MagicItemKind
			: FreeKind;
		return new TreasureItemDto(
			item.Id,
			kind,
			back ? item.EquipmentId ?? item.MagicItemId : null,
			PublicName(item),
			item.Appearance,
			item.Identified,
			item.Quantity,
			back ? item.ValueInCopper : null,
			runs ? item.TrueName : null,
			item.WeightInPounds,
			back ? details : null,
			runs ? item.Secret : null);
	}

	///	<summary>
	///	An identified inventory entry becomes the real item: compendium equipment (named by the compendium), a magic item
	///	with its rules, or a free item with its real name; what only the identification tells goes in Lore.
	///	</summary>
	public static void Reveal(InventoryItem entry, Guid? equipmentId, string trueName, MagicItemProperties? magic, string secret)
	{
		entry.UnidentifiedId = null;
		entry.EquipmentId = equipmentId;
		entry.Name = equipmentId is null ? trueName : null;
		entry.Magic = magic;
		entry.Equipped = false;
		entry.Attuned = false;
		entry.Lore = secret.Length > 0 ? secret : null;
	}

	///	<summary>A master hands items to any character at the table, a player to their own.</summary>
	public static bool CanReceive(bool runs, bool ownsCharacter) => runs || ownsCharacter;

	///	<summary>Only what is in the chest can be taken out of it.</summary>
	public static bool CanTake(int quantity, int available) => quantity >= 1 && quantity <= available;
}
