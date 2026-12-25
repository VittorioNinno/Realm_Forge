using RealmForge.Shared.Characters;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	The shops of a campaign the reader sees (a player: the open ones) and the characters they can buy for, with
	///	their purse.
	///	</summary>
	public record CampaignShopsDto(List<CampaignShopDto> Shops, List<ShopBuyerDto> Buyers);

	///	<summary>
	///	A shop: Name and Description in the reader's language (the other one when it has only that); the masters get
	///	both languages too.
	///	</summary>
	public record CampaignShopDto(
		Guid Id,
		string Name,
		string Description,
		int PricePercent,
		bool Open,
		List<ShopItemDto> Items,
		string? NameIt = null,
		string? NameEn = null,
		string? DescriptionIt = null,
		string? DescriptionEn = null,
		Guid? FactionId = null,
		string? Faction = null,
		int? EffectivePercent = null,
		Guid? NpcId = null,
		string? Npc = null);

	///	<summary>
	///	An item on sale: ListPrice of one piece before the shop's multiplier (the master's own when CustomPrice, else
	///	StandardPrice), Price what a piece costs in the shop after the multiplier and its Discount (copper pieces);
	///	Stock null: as many as wanted. Kind: equipment, magic-item or free.
	///	</summary>
	public record ShopItemDto(Guid Id, string Kind, Guid? EntryId, string Name, int ListPrice, int Price, int? Stock, ItemRarity? Rarity = null,
		int StandardPrice = 0, bool CustomPrice = false, int Discount = 0);

	///	<summary>A character that can buy at a shop, with the coins in its purse.</summary>
	public record ShopBuyerDto(Guid CharacterId, string Name, CoinPurse Coins);

	///	<summary>A procedural shop or tavern of a kind; Seed: the same seed, the same shop (tests).</summary>
	public class GenerateShopDto
	{
		//	The kind of shop or tavern
		public RealmForge.Shared.Campaigns.ShopKind Kind { get; set; } = RealmForge.Shared.Campaigns.ShopKind.General;

		//	The seed of the random choices; null for a new one each time
		public int? Seed { get; set; }
	}

	///	<summary>
	///	A shop as it is created or changed: names and descriptions in both languages, price multiplier and the other settings.
	///	</summary>
	public class SaveCampaignShopDto
	{
		//	The Italian name
		public string NameIt { get; set; } = string.Empty;

		//	The English name
		public string NameEn { get; set; } = string.Empty;

		//	The Italian description
		public string DescriptionIt { get; set; } = string.Empty;

		//	The English description
		public string DescriptionEn { get; set; } = string.Empty;

		//	The price multiplier, as a percentage of the list price
		public int PricePercent { get; set; } = 100;

		//	Whether the players see the shop
		public bool Open { get; set; }
		//	The faction the shop belongs to: its standing moves the prices
		public Guid? FactionId { get; set; }
		//	The merchant: an NPC shared with the campaign
		public Guid? NpcId { get; set; }
	}

	///	<summary>
	///	An item put on sale: equipment or a magic item of the compendium, or a free entry (Name and PriceInCopper). A
	///	null price takes the list price (of a magic item: the usual one of its rarity).
	///	</summary>
	public class SaveShopItemDto
	{
		//	The equipment on sale
		public Guid? EquipmentId { get; set; }

		//	The magic item on sale
		public Guid? MagicItemId { get; set; }

		//	The name of a free entry
		public string? Name { get; set; }

		//	The price of one piece in copper; null for the list price
		public int? PriceInCopper { get; set; }

		//	How many are left; null for no limit
		public int? Stock { get; set; }
		//	On an update: a discount on this item (0 to 90%); Reset: back to the standard price, no discount
		public int? Discount { get; set; }

		//	Whether the item goes back to the standard price, with no discount
		public bool Reset { get; set; }
	}

	///	<summary>A purchase at a shop: the character that pays and how many.</summary>
	public class BuyShopItemDto
	{
		//	The character that pays
		public Guid CharacterId { get; set; }

		//	How many pieces
		public int Quantity { get; set; } = 1;
	}

	///	<summary>
	///	A purchase made: what, how many, the copper paid and the purse left; StockLeft null: no limit
	///	</summary>
	public record ShopPurchaseDto(string Item, int Quantity, int Paid, CoinPurse Coins, int? StockLeft);
}
