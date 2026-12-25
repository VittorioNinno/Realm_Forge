using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A player character. The columns hold what lists and links need (owner, name, edition, level, origin, starting
	///	class and the derived values shown in the list); every rules choice is in <see cref="Build"/> and the play state
	///	(hit points, resources, inventory, notes) in <see cref="Sheet"/>, both JSON documents
	///	(RealmForge.Shared.Characters). Private to its owner, readable by the accounts it is shared with, and editable
	///	by the masters and co-masters of the campaigns it takes part in.
	///	</summary>
	public class Character
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	Identity user id of the owner
		public string OwnerId { get; set; } = string.Empty;

		//	The character's name
		public string Name { get; set; } = string.Empty;

		//	The edition
		public RulesetVersion Ruleset { get; set; } = RulesetVersion.Dnd5e_2024;

		//	The character level
		public int Level { get; set; } = 1;

		//	The species it belongs to
		public Guid SpeciesId { get; set; }

		//	The species it belongs to (navigation)
		public Species Species { get; set; } = null!;

		//	The subspecies, when there is one
		public Guid? SubspeciesId { get; set; }

		//	The subspecies (navigation)
		public Subspecies? Subspecies { get; set; }

		//	The background it belongs to
		public Guid BackgroundId { get; set; }

		//	The background it belongs to (navigation)
		public Background Background { get; set; } = null!;

		//	Starting class (level 1)
		public Guid ClassId { get; set; }

		//	The class it belongs to (navigation)
		public CharacterClass Class { get; set; } = null!;

		//	CharacterBuild and CharacterSheetState as JSON (jsonb)
		public string Build { get; set; } = "{}";

		//	The play state (CharacterSheetState as JSON)
		public string Sheet { get; set; } = "{}";

		//	Derived values, computed by the API when the character is saved
		public int MaxHitPoints { get; set; }

		//	The armour class
		public int ArmorClass { get; set; }

		//	The damage types it resists and is immune to, kept from the last save of the sheet (DamageDefenses.Write): the
		//	table applies them to the damage it takes
		public string? Defenses { get; set; }

		//	Its darkvision in feet, kept from the last save of the sheet: what it sees in the dark at the table
		public int Darkvision { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Who saved it last: the owner, or a master of one of its campaigns (shown on the sheet); null before campaigns
		public string? UpdatedById { get; set; }

		//	The hero the guide of the tutorial campaign puts at its table for a while: out of the account's lists and
		//	counts, gone when the guide leaves the table
		public bool IsTutorialDemo { get; set; }
	}
}
