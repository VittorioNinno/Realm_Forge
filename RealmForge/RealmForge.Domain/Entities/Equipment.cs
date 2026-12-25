using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	An item of the equipment chapter: weapon, armor, tool, gear, pack, mount or vehicle. Cost, weight and the weapon,
	///	armor and tool statistics are structured (used by the filters and, later, by the character sheet); names and
	///	descriptions are localized in <see cref="EquipmentTranslation"/>.
	///	</summary>
	public class Equipment : GameEntity
	{
		//	The category of the item
		public EquipmentCategory Category { get; set; }

		//	Price in copper pieces (1 gp = 100 cp); null when the price varies or is not listed
		public int? CostInCopper { get; set; }

		//	Weight in pounds as in the English rules (the client shows kilograms, 1 lb = 0.5 kg as in the Italian books); null = negligible
		public decimal? WeightInPounds { get; set; }

		//	Number of pieces sold together (20 arrows, 1,000 ball bearings)
		public int Quantity { get; set; } = 1;

		//	Weapons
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
		//	Range in feet of ranged and thrown weapons (normal / long)
		public int? NormalRange { get; set; }

		//	The long range
		public int? LongRange { get; set; }

		//	The mastery property (2024)
		public WeaponMastery? Mastery { get; set; }

		//	Armor: base AC (or the bonus of a shield), whether Dexterity is added and its cap (null = no cap)
		public ArmorCategory? ArmorCategory { get; set; }

		//	The base armour class, or the bonus of a shield
		public int? ArmorClass { get; set; }

		//	Whether the Dexterity modifier adds to it
		public bool ArmorAddsDexterity { get; set; }

		//	The highest Dexterity bonus it allows; null for no limit
		public int? ArmorMaxDexterityBonus { get; set; }

		//	The Strength score needed to wear it without losing speed
		public int? StrengthRequirement { get; set; }

		//	Whether it gives disadvantage on Stealth
		public bool StealthDisadvantage { get; set; }

		//	Tools: kind and (2024 rules) the ability used with them
		public ToolCategory? ToolCategory { get; set; }

		//	The ability its checks use (2024)
		public AbilityScore? ToolAbility { get; set; }

		//	Spellcasting focus kind
		public FocusType? FocusType { get; set; }

		//	Mounts: speed in feet and carrying capacity in pounds; ships: speed in miles per hour
		public int? SpeedInFeet { get; set; }

		//	The speed of a ship in miles per hour
		public decimal? SpeedInMilesPerHour { get; set; }

		//	How much a mount carries, in pounds
		public int? CarryingCapacityInPounds { get; set; }

		//	Its translations (navigation)
		public ICollection<EquipmentTranslation> Translations { get; set; } = new List<EquipmentTranslation>();
	}

	///	<summary>
	///	Texts of an item in one language (unique per item and language). Description is Markdown.
	///	</summary>
	public class EquipmentTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The equipment it belongs to
		public Guid EquipmentId { get; set; }

		//	The equipment it belongs to (navigation)
		public Equipment Equipment { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}
}
