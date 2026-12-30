using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A character as the wizard sends it: header (name, edition, origin) and every rules choice. The sheet state is
	///	only read on creation (personality and details written in the wizard); afterwards it has its own endpoint.
	///	</summary>
	public class SaveCharacterDto
	{
		//	The character's name
		public string Name { get; set; } = string.Empty;

		//	The edition
		public RulesetVersion Ruleset { get; set; } = RulesetVersion.Dnd5e_2024;

		//	The species
		public Guid SpeciesId { get; set; }

		//	The subspecies, when the species has them
		public Guid? SubspeciesId { get; set; }

		//	The background
		public Guid BackgroundId { get; set; }

		//	Language of the names of the free starting items (the rules never depend on it)
		public LanguageCode Language { get; set; } = LanguageCode.It;

		//	Every rules choice
		public CharacterBuild Build { get; set; } = new();

		//	The sheet state, read only on creation
		public CharacterSheetState? Sheet { get; set; }

		//	Advancement type chosen in the wizard: applied to the sheet when creating and when editing
		public AdvancementType? Advancement { get; set; }

		//	A character imported from another site: it keeps the inventory and coins of its sheet instead of the starting
		//	equipment (creation only)
		public bool KeepInventory { get; set; }
	}

	///	<summary>
	///	A character in the list of the owner ("Mago 3 / Guerriero 2").
	///	</summary>
	public record CharacterSummaryDto(
		Guid Id,
		string Name,
		RulesetVersion Ruleset,
		int Level,
		string SpeciesName,
		string ClassLine,
		string BackgroundName,
		int MaxHitPoints,
		int CurrentHitPoints,
		int ArmorClass,
		DateTimeOffset UpdatedAt)
	{
		//	The portrait (a small square JPEG) and its framing, for the cards of the lists
		public string? Portrait { get; init; }

		//	Horizontal position of the portrait in its frame, as a percentage
		public int? PortraitX { get; init; }

		//	Vertical position of the portrait in its frame, as a percentage
		public int? PortraitY { get; init; }

		//	The background, linked from the card
		public Guid BackgroundId { get; init; }

		//	The campaigns the character sits in (filled in the owner's list)
		public List<CharacterCampaignRefDto> Campaigns { get; init; } = new();
	}

	///	<summary>A campaign a character takes part in: its id and name.</summary>
	public record CharacterCampaignRefDto(Guid Id, string Name);

	///	<summary>
	///	A whole character: the client computes the sheet with <see cref="CharacterCalculator"/> and the context of
	///	its edition, in the reader's language.
	///	</summary>
	public record CharacterDto(
		Guid Id,
		string Name,
		RulesetVersion Ruleset,
		Guid SpeciesId,
		Guid? SubspeciesId,
		Guid BackgroundId,
		CharacterBuild Build,
		CharacterSheetState Sheet,
		int MaxHitPoints,
		int ArmorClass,
		DateTimeOffset CreatedAt,
		DateTimeOffset UpdatedAt,

		//	Opened by someone the owner shared it with: the sheet is shown but nothing is saved
		bool ReadOnly = false,

		//	Opened by a master or co-master of one of its campaigns: the sheet saves, OwnerName says whose it is
		bool IsOwner = true,
		string? OwnerName = null,

		//	Nickname of whoever saved it last, when it is someone else than the reader
		string? LastEditedBy = null,

		//	Campaigns the character takes part in (for its owner and the masters who opened it)
		List<Guid>? Campaigns = null,

		//	Rule modules the campaigns of the character make active for it (shared with the table and approved)
		List<Guid>? CampaignModuleIds = null,

		//	The clock of the campaign the character plays in last (its game minute): the effects of the spells cast
		//	from the sheet last on it
		Guid? ClockCampaignId = null,
		long? GameMinutes = null);

	///	<summary>
	///	What a character save returns: the derived values computed by the API, the time of the save, and the vitals changed by
	///	an encounter meanwhile.
	///	</summary>
	public record CharacterSavedDto(Guid Id, int MaxHitPoints, int ArmorClass, DateTimeOffset UpdatedAt, SheetVitalsDto? Vitals = null);

	///	<summary>
	///	What an encounter shares with the sheet: hit points, temporary hit points, conditions, exhaustion, concentration
	///	and death saves, with the stamp of the last change made from an encounter.
	///	</summary>
	public record SheetVitalsDto(int VitalsStamp, int? CurrentHitPoints, int TemporaryHitPoints, List<string> Conditions, int Exhaustion,
		Guid? Concentration, int DeathSaveSuccesses, int DeathSaveFailures, int MaxHitPoints, DateTimeOffset UpdatedAt, string? UpdatedBy = null)
	{
		//	The effects on the clock of the campaigns (ended by a master moving the time)
		public List<TimedEffect>? Effects { get; init; }

		//	The castings and the uses whose risk grows, and the hidden chest
		public Dictionary<string, int>? RiskUses { get; init; }
		public HiddenChest? Chest { get; init; }

		//	The inventory and the purse as the server keeps them (a purchase, the rations of a journey, loot)
		public int StoreStamp { get; init; }

		//	The items carried
		public List<InventoryItem>? Inventory { get; init; }

		//	The coins carried
		public CoinPurse? Coins { get; init; }

		//	The ammunition shot since the last recovery
		public List<SpentAmmunition>? SpentAmmunition { get; init; }

		//	The Inspiration token: given, taken, lit up or spent at the table
		public bool Inspiration { get; init; }

		//	Whether the token is lit up for the next d20 test
		public bool InspirationArmed { get; init; }

		///	<summary>The vitals of a sheet, with its maximum hit points and who changed them last.</summary>
		public static SheetVitalsDto From(CharacterSheetState s, int maxHitPoints, DateTimeOffset updatedAt, string? updatedBy = null) =>
			new(s.VitalsStamp, s.CurrentHitPoints, s.TemporaryHitPoints, s.Conditions.ToList(), s.Exhaustion, s.Concentration,
				s.DeathSaveSuccesses, s.DeathSaveFailures, maxHitPoints, updatedAt, updatedBy)
			{
				Effects = s.TimedEffects.ToList(),
				RiskUses = new Dictionary<string, int>(s.RiskUses),
				Chest = s.Chest,
				StoreStamp = s.StoreStamp,
				Inventory = s.Inventory.ToList(),
				Coins = s.Coins,
				SpentAmmunition = s.SpentAmmunition.ToList(),
				Inspiration = s.Inspiration,
				InspirationArmed = s.InspirationArmed
			};

		//	The inventory, the purse and the ammunition to pick up, as the server keeps them
		public void ApplyStoreTo(CharacterSheetState s)
		{
			s.StoreStamp = StoreStamp;
			if (Inventory is not null)
			{
				s.Inventory = Inventory.ToList();
			}
			if (Coins is not null)
			{
				s.Coins = Coins;
			}
			if (SpentAmmunition is not null)
			{
				s.SpentAmmunition = SpentAmmunition.ToList();
			}
		}

		///	<summary>Writes these vitals onto a sheet state.</summary>
		public void ApplyTo(CharacterSheetState s)
		{
			s.VitalsStamp = VitalsStamp;
			s.CurrentHitPoints = CurrentHitPoints;
			s.TemporaryHitPoints = TemporaryHitPoints;
			s.Conditions = Conditions.ToList();
			s.Exhaustion = Exhaustion;
			s.Concentration = Concentration;
			s.DeathSaveSuccesses = DeathSaveSuccesses;
			s.DeathSaveFailures = DeathSaveFailures;
			s.Inspiration = Inspiration;
			s.InspirationArmed = Inspiration && InspirationArmed;
			if (Effects is not null)
			{
				s.TimedEffects = Effects.ToList();
			}
			if (RiskUses is not null)
			{
				s.RiskUses = new Dictionary<string, int>(RiskUses);
				s.Chest = Chest;
			}
		}
	}
}

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A character as a file to keep or to move to another RealmForge: its choices (the build) and its play state (the
	///	sheet), with the format and the version of the file. The species, background, classes and the rest are named by
	///	their ids: Base content has the same ids on every RealmForge, Homebrew must be there too (exported with it).
	///	</summary>
	public class CharacterExportDto
	{
		//	The name of the format, written in every file
		public const string FormatName = "realmforge.character";

		//	The version of the format this code writes
		public const int CurrentVersion = 1;

		//	The name of the format of the file
		public string Format { get; set; } = FormatName;

		//	The version of the format of the file
		public int Version { get; set; } = CurrentVersion;

		//	When the file was written
		public DateTimeOffset ExportedAt { get; set; } = DateTimeOffset.UtcNow;

		//	The character's name
		public string Name { get; set; } = string.Empty;

		//	The edition
		public RulesetVersion Ruleset { get; set; }

		//	The species
		public Guid SpeciesId { get; set; }

		//	The subspecies
		public Guid? SubspeciesId { get; set; }

		//	The background
		public Guid BackgroundId { get; set; }

		//	Every rules choice
		public CharacterBuild Build { get; set; } = new();

		//	The play state
		public CharacterSheetState Sheet { get; set; } = new();
	}
}

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	Homebrew as a file to keep or to move to another RealmForge: entries (a spell, a class with its features and
	///	subclasses, a monster…), each as the rows of its tables. Imported, each becomes a new private entry of the account.
	///	</summary>
	public class HomebrewExportDto
	{
		//	The name of the format, written in every file
		public const string FormatName = "realmforge.homebrew";

		//	The version of the format this code writes
		public const int CurrentVersion = 1;

		//	The name of the format of the file
		public string Format { get; set; } = FormatName;

		//	The version of the format of the file
		public int Version { get; set; } = CurrentVersion;

		//	When the file was written
		public DateTimeOffset ExportedAt { get; set; } = DateTimeOffset.UtcNow;

		//	The entries of the file
		public List<HomebrewExportItemDto> Items { get; set; } = new();
	}

	///	<summary>One entry of a Homebrew file: its kind, its name and the rows of its tables as JSON.</summary>
	public class HomebrewExportItemDto
	{
		//	The kind of the entry ("spell", "class", "monster"…)
		public string Kind { get; set; } = string.Empty;

		//	The name of the entry, shown before importing
		public string Name { get; set; } = string.Empty;

		//	The rows of its tables, as JSON
		public List<System.Text.Json.JsonElement> Rows { get; set; } = new();
	}

	///	<summary>
	///	What to put in a file: entries by kind and id
	///	</summary>
	public class HomebrewExportRequestDto
	{
		//	The entries, by kind and id
		public List<HomebrewRefDto> Entries { get; set; } = new();
	}

	///	<summary>A Homebrew entry named by its kind and id.</summary>
	public record HomebrewRefDto(string Kind, Guid Id);

	///	<summary>
	///	The entry another was cloned from: "Basato su Palla di Fuoco"
	///	</summary>
	public record ContentOriginDto(string Kind, Guid Id, string Name, string Link, bool IsBase);

	///	<summary>
	///	An entry of the account's Homebrew: where it opens, its edition and visibility, the languages it is written in
	///	</summary>
	public record MyHomebrewDto(string Kind, Guid Id, string Name, string Link, RulesetVersion Ruleset, ContentVisibility Visibility, List<LanguageCode> Languages);

	///	<summary>
	///	An entry imported (its link to open it), or one that could not be (what it needs and is missing here)
	///	Updated: an entry the account had, updated in place from the file (import with update)
	///	Unchanged: updated from a file that holds what the entry already has (a preview says so before anything is saved)
	///	</summary>
	public record HomebrewImportedDto(string Kind, string Name, Guid? Id, string? Link, string? Missing, bool Updated = false, bool Unchanged = false);
}
