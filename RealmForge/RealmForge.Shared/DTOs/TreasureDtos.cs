using RealmForge.Shared.Characters;

namespace RealmForge.Shared.DTOs
{
	///	<summary>A gem or a work of art of a treasure rolled: its name, its value and whether it is a gem.</summary>
	public record HoardValuableDto(string Name, int ValueInCopper, bool Gem);

	///	<summary>A magic item of a treasure rolled, picked from the compendium for its rarity.</summary>
	public record HoardMagicDto(Guid MagicItemId, string Name, ItemRarity Rarity);

	///	<summary>A treasure rolled for the masters to look at before it goes into the chest.</summary>
	public record TreasureHoardDto(CoinPurse Coins, List<HoardValuableDto> Valuables, List<HoardMagicDto> MagicItems);

	///	<summary>What treasure to roll: the challenge band of the creatures and whether it is a whole hoard.</summary>
	public class RollTreasureDto
	{
		//	The challenge band of the creatures that guard it
		public TreasureBand Band { get; set; } = TreasureBand.Low;

		//	A whole hoard (true) or the pocket money of a creature
		public bool Hoard { get; set; } = true;
	}

	///	<summary>
	///	The party's chest: the coins not shared out, the items (unidentified ones as the players see them) and the
	///	characters at the table who can receive them (CanTake: the reader can give to them).
	///	</summary>
	//	Revision: moves on at every change of the chest (the readers wait for it, see ?after=)
	public record CampaignTreasureDto(CoinPurse Coins, List<TreasureItemDto> Items, List<TreasureCharacterDto> Characters, long Revision = 0);

	///	<summary>
	///	Name: what the table calls it (the real name once identified, see LootCards); Appearance: what it looks like;
	///	TrueName and Secret (the master's own words about it): for the masters only; Details: the back of its card, only for who may know it
	///	</summary>
	public record TreasureItemDto(Guid Id, string Kind, Guid? EntryId, string Name, string Appearance, bool Identified, int Quantity, int? ValueInCopper,
		string? TrueName = null, decimal? WeightInPounds = null, TreasureDetailsDto? Details = null, string? Secret = null);

	///	<summary>
	///	What an item really is: rarity, subtitle and rules text, the effects and charges of a magic item
	///	</summary>
	public record TreasureDetailsDto(ItemRarity? Rarity, bool RequiresAttunement, string Subtitle, string Description, List<MagicEffect> Effects,
		int Charges, ItemRecharge Recharge, string? RechargeDice, string? HealDice, List<string> Spells);

	///	<summary>
	///	A character the treasure can go to: whether it is active at the table and whether the reader can take for it.
	///	</summary>
	public record TreasureCharacterDto(Guid Id, string Name, bool Active, bool CanTake);

	///	<summary>
	///	An item of the treasure chest as it is added or changed: the compendium entry or a name, its look and whether it is identified.
	///	</summary>
	public class SaveTreasureItemDto
	{
		//	The equipment of the compendium
		public Guid? EquipmentId { get; set; }

		//	The magic item of the compendium
		public Guid? MagicItemId { get; set; }

		//	The name of a free item
		public string? Name { get; set; }

		//	How the item looks to the players while not identified
		public string? Appearance { get; set; }

		//	Whether the players know what the item is
		public bool Identified { get; set; } = true;

		//	How many
		public int Quantity { get; set; } = 1;

		//	The value of one piece in copper
		public int? ValueInCopper { get; set; }

		//	Null: the weight of the compendium entry, when it has one
		public decimal? WeightInPounds { get; set; }

		//	What only an identified item tells (a free item has no compendium text of its own)
		public string? Description { get; set; }
	}

	///	<summary>
	///	The card of an item as the masters write it: its look, its weight and the secret of a free item
	///	</summary>
	public class SaveTreasureLookDto
	{
		//	The look of the item
		public string? Appearance { get; set; }

		//	Its weight in pounds
		public decimal? WeightInPounds { get; set; }

		//	The secret of a free item, what it really is
		public string? Description { get; set; }
	}

	///	<summary>The character an item of the chest goes to, and how many.</summary>
	public class GiveTreasureDto
	{
		//	The character
		public Guid CharacterId { get; set; }

		//	How many
		public int Quantity { get; set; } = 1;
	}

	///	<summary>What a character carries and can put in the chest: its items and its coins.</summary>
	public record TreasureBagDto(List<TreasureBagItemDto> Items, CoinPurse Coins);

	///	<summary>An item a character carries: the inventory entry, its name, how many, and whether it is worn or held.</summary>
	public record TreasureBagItemDto(Guid Id, string Name, int Quantity, bool Equipped);

	///	<summary>What a character puts in the chest: an item of its inventory, coins of its purse, or both.</summary>
	public class DepositTreasureDto
	{
		//	The character
		public Guid CharacterId { get; set; }

		//	The entry of its inventory
		public Guid? ItemId { get; set; }

		//	How many of it
		public int Quantity { get; set; } = 1;

		//	The coins
		public CoinPurse? Coins { get; set; }
	}

	///	<summary>
	///	An item of the chest put on a token of a map (a chest, a creature that carries it)
	///	</summary>
	public class PlaceTreasureDto
	{
		//	The map
		public Guid MapId { get; set; }

		//	The token that gets the item
		public Guid TokenId { get; set; }

		//	How many
		public int Quantity { get; set; } = 1;
	}

	///	<summary>
	///	The coins shared out among these characters (none: every active character at the table)
	///	</summary>
	public class SplitTreasureDto
	{
		//	The characters that share the coins
		public List<Guid>? CharacterIds { get; set; }
	}

	///	<summary>The result of sharing out the coins: what each character got, what was left over, and who shared.</summary>
	public record TreasureSplitDto(CoinPurse Each, CoinPurse Left, List<string> Characters);
}
