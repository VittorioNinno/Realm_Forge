using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	Structured data of an item (cost, weight, weapon, armor, tool, focus and mount statistics), shared by the list,
	///	the detail and the Homebrew editor. Fields that do not apply to the item's category are null.
	///	</summary>
	public class EquipmentStatsDto
	{
		//	The category of the item
		public EquipmentCategory Category { get; set; } = EquipmentCategory.AdventuringGear;

		//	The cost in copper pieces
		public int? CostInCopper { get; set; }

		//	The weight in pounds
		public decimal? WeightInPounds { get; set; }

		//	How many come in one purchase (20 arrows)
		public int Quantity { get; set; } = 1;

		//	Simple or martial
		public WeaponCategory? WeaponCategory { get; set; }

		//	Melee or ranged
		public WeaponRange? WeaponRange { get; set; }

		//	The damage dice
		public string? DamageDice { get; set; }

		//	The damage type
		public DamageType? DamageType { get; set; }

		//	The damage dice with two hands, for a versatile weapon
		public string? VersatileDamageDice { get; set; }

		//	The weapon properties
		public List<WeaponProperty> WeaponProperties { get; set; } = new();

		//	The normal range in feet
		public int? NormalRange { get; set; }

		//	The long range in feet
		public int? LongRange { get; set; }

		//	The mastery property (2024)
		public WeaponMastery? Mastery { get; set; }

		//	Light, medium, heavy or shield
		public ArmorCategory? ArmorCategory { get; set; }

		//	The base armour class, or the bonus of a shield
		public int? ArmorClass { get; set; }

		//	Whether the Dexterity modifier adds to the armour class
		public bool ArmorAddsDexterity { get; set; }

		//	The highest Dexterity bonus it allows; null for no limit
		public int? ArmorMaxDexterityBonus { get; set; }

		//	The Strength score needed to wear it without losing speed
		public int? StrengthRequirement { get; set; }

		//	Whether it gives disadvantage on Stealth
		public bool StealthDisadvantage { get; set; }

		//	The kind of tool
		public ToolCategory? ToolCategory { get; set; }

		//	The ability its checks use (2024)
		public AbilityScore? ToolAbility { get; set; }

		//	The kind of spellcasting focus
		public FocusType? FocusType { get; set; }

		//	The speed of a mount or vehicle in feet
		public int? SpeedInFeet { get; set; }

		//	The speed of a vehicle in miles per hour
		public decimal? SpeedInMilesPerHour { get; set; }

		//	How much a mount carries, in pounds
		public int? CarryingCapacityInPounds { get; set; }
	}

	///	<summary>
	///	Item in the localized list (cards).
	///	</summary>
	public record EquipmentResponseDto(
		Guid Id,
		string Name,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		EquipmentStatsDto Stats,
		string ShortDescription,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Item detail in one language.
	///	</summary>
	public record EquipmentDetailResponseDto(
		Guid Id,
		string Name,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		EquipmentStatsDto Stats,
		string Description,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public
	);

	///	<summary>
	///	Homebrew item sent on create or update, with one translation per language.
	///	</summary>
	public class SaveEquipmentDto
	{
		//	Ignored on create; must match the route on update
		public Guid Id { get; set; }

		//	The edition of the item
		public RulesetVersion Ruleset { get; set; }

		//	The structured data
		public EquipmentStatsDto Stats { get; set; } = new();

		//	Who can see the item
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The texts of the item, one per language
		public List<EquipmentTranslationDto> Translations { get; set; } = new();
	}

	///	<summary>
	///	Texts of a Homebrew item in one language.
	///	</summary>
	public class EquipmentTranslationDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}
}
