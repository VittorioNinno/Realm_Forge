using RealmForge.Shared.Characters;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	The party's chest: the coins not shared out, the items (unidentified ones as the players see them) and the
	///	characters at the table who can receive them (CanTake: the reader can give to them).
	///	</summary>
	//	Revision: moves on at every change of the chest (the readers wait for it, see ?after=)
	public record CampaignTreasureDto(CoinPurse Coins, List<TreasureItemDto> Items, List<TreasureCharacterDto> Characters, long Revision = 0);

	//	Name: what the table calls it (the real name once identified, see LootCards); Appearance: what it looks like;
	//	TrueName and Secret (the master's own words about it): for the masters only; Details: the back of its card, only for who may know it
	public record TreasureItemDto(Guid Id, string Kind, Guid? EntryId, string Name, string Appearance, bool Identified, int Quantity, int? ValueInCopper,
		string? TrueName = null, decimal? WeightInPounds = null, TreasureDetailsDto? Details = null, string? Secret = null);

	//	What an item really is: rarity, subtitle and rules text, the effects and charges of a magic item
	public record TreasureDetailsDto(ItemRarity? Rarity, bool RequiresAttunement, string Subtitle, string Description, List<MagicEffect> Effects,
		int Charges, ItemRecharge Recharge, string? RechargeDice, string? HealDice, List<string> Spells);

	public record TreasureCharacterDto(Guid Id, string Name, bool Active, bool CanTake);

	public class SaveTreasureItemDto
	{
		public Guid? EquipmentId { get; set; }
		public Guid? MagicItemId { get; set; }
		public string? Name { get; set; }
		public string? Appearance { get; set; }
		public bool Identified { get; set; } = true;
		public int Quantity { get; set; } = 1;
		public int? ValueInCopper { get; set; }

		//	Null: the weight of the compendium entry, when it has one
		public decimal? WeightInPounds { get; set; }

		//	What only an identified item tells (a free item has no compendium text of its own)
		public string? Description { get; set; }
	}

	//	The card of an item as the masters write it: its look, its weight and the secret of a free item
	public class SaveTreasureLookDto
	{
		public string? Appearance { get; set; }
		public decimal? WeightInPounds { get; set; }
		public string? Description { get; set; }
	}

	public class GiveTreasureDto
	{
		public Guid CharacterId { get; set; }
		public int Quantity { get; set; } = 1;
	}

	//	An item of the chest put on a token of a map (a chest, a creature that carries it)
	public class PlaceTreasureDto
	{
		public Guid MapId { get; set; }
		public Guid TokenId { get; set; }
		public int Quantity { get; set; } = 1;
	}

	//	The coins shared out among these characters (none: every active character at the table)
	public class SplitTreasureDto
	{
		public List<Guid>? CharacterIds { get; set; }
	}

	public record TreasureSplitDto(CoinPurse Each, CoinPurse Left, List<string> Characters);
}
