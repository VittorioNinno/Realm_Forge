using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	Texts of a statblock in one language. The lines (armor class, speed, saving throws, senses…) are text because
	///	each language writes them its own way (metres or feet, "armatura naturale"); traits, actions, bonus actions,
	///	reactions and legendary actions are Markdown (one paragraph per entry, "***Name.*** text").
	///	</summary>
	public class MonsterTextDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name of the monster
		public string Name { get; set; } = string.Empty;

		//	Another name it is known by, searched as well
		public string? Alias { get; set; }

		//	"Drago Enorme, caotico malvagio"
		public string Subtitle { get; set; } = string.Empty;

		//	The armour class line, with what gives it ("15 (natural armour)")
		public string ArmorClass { get; set; } = string.Empty;

		//	The speed line, with every kind of movement
		public string Speed { get; set; } = string.Empty;

		//	The saving throw bonuses line
		public string SavingThrows { get; set; } = string.Empty;

		//	The skill bonuses line
		public string Skills { get; set; } = string.Empty;

		//	The damage vulnerabilities line
		public string DamageVulnerabilities { get; set; } = string.Empty;

		//	The damage resistances line
		public string DamageResistances { get; set; } = string.Empty;

		//	The damage immunities line
		public string DamageImmunities { get; set; } = string.Empty;

		//	The condition immunities line
		public string ConditionImmunities { get; set; } = string.Empty;

		//	The senses line, with the passive Perception
		public string Senses { get; set; } = string.Empty;

		//	The languages line
		public string Languages { get; set; } = string.Empty;

		//	Traits (Markdown)
		public string Traits { get; set; } = string.Empty;

		//	Actions (Markdown)
		public string Actions { get; set; } = string.Empty;

		//	Bonus actions (Markdown)
		public string BonusActions { get; set; } = string.Empty;

		//	Reactions (Markdown)
		public string Reactions { get; set; } = string.Empty;

		//	Legendary actions (Markdown)
		public string LegendaryActions { get; set; } = string.Empty;

		//	Description and lore (Markdown), shown under the statblock
		public string Description { get; set; } = string.Empty;

		//	NPC sheet: role ("Locandiere"), ancestry ("Nano delle colline"), personality (Markdown) and secrets (Markdown,
		//	empty for who cannot edit the character)
		public string Role { get; set; } = string.Empty;

		//	The ancestry, as text
		public string Ancestry { get; set; } = string.Empty;

		//	The personality (Markdown)
		public string Personality { get; set; } = string.Empty;

		//	The secrets (Markdown), empty for who cannot edit the character
		public string Secrets { get; set; } = string.Empty;

		//	NPC dossier, short lines: place, faction, visible equipment, coins
		public string Location { get; set; } = string.Empty;

		//	The faction the NPC belongs to
		public string Faction { get; set; } = string.Empty;

		//	The equipment others can see
		public string Equipment { get; set; } = string.Empty;

		//	The coins carried
		public string Coins { get; set; } = string.Empty;

		//	NPC dossier (Markdown): appearance, pockets, leverage, goal, reaction to threats, tactics
		public string Appearance { get; set; } = string.Empty;

		//	What the NPC keeps in its pockets (Markdown)
		public string Gear { get; set; } = string.Empty;

		//	What can be used to sway the NPC (Markdown)
		public string Leverage { get; set; } = string.Empty;

		//	What the NPC wants (Markdown)
		public string Goal { get; set; } = string.Empty;

		//	How the NPC reacts to threats (Markdown)
		public string Reaction { get; set; } = string.Empty;

		//	How the NPC fights (Markdown)
		public string Tactics { get; set; } = string.Empty;
	}

	///	<summary>
	///	Monster in the localized list.
	///	</summary>
	public record MonsterResponseDto(
		Guid Id,
		string Name,
		string? Alias,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		CreatureSize Size,
		CreatureType Type,
		string Subtitle,
		int ArmorClass,
		int HitPoints,
		string HitDice,
		decimal ChallengeRating,
		int Xp,
		int Dexterity,
		Guid? VariantOfId,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public,
		bool IsNpc = false,

		//	NPC card: archetype, portrait (data URL), role, ancestry, the start of the personality, whether the account
		//	wrote it, and the first campaign of the account it is shared with
		NpcArchetype? Archetype = null,
		string? Portrait = null,
		string Role = "",
		string Ancestry = "",
		string Personality = "",
		bool IsMine = false,
		Guid? CampaignId = null,
		string? CampaignName = null,
		NpcAttitude? Attitude = null,
		string Location = "",

		//	The statblock it is made from (a monster, or the NPC it was copied from)
		string? VariantOfName = null
	);

	///	<summary>
	///	Statblock in one language. Abilities: Strength, Dexterity, Constitution, Intelligence, Wisdom, Charisma.
	///	VariantOfId is the monster this one was made from ("Crea variante").
	///	</summary>
	public record MonsterDetailDto(
		Guid Id,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		CreatureSize Size,
		CreatureType Type,
		int ArmorClass,
		int HitPoints,
		string HitDice,
		int Speed,
		List<int> Abilities,
		decimal ChallengeRating,
		int Xp,
		int ProficiencyBonus,
		int PassivePerception,
		Guid? VariantOfId,
		string? VariantOfName,
		MonsterTextDto Text,
		bool CanEdit = false,
		ContentSource? Source = null,
		ContentVisibility Visibility = ContentVisibility.Public,
		string? AuthorName = null,

		//	A nonplayer character (the NPC page), with its archetype and portrait
		bool IsNpc = false,
		NpcArchetype? Archetype = null,
		string? Portrait = null,
		bool IsMine = false,

		//	The campaigns of the account the character is shared with
		List<NpcCampaignDto>? Campaigns = null,
		NpcAttitude? Attitude = null,
		int? SocialDc = null,

		//	The original is a Homebrew NPC (its sheet is on the NPC page) rather than a monster
		bool VariantOfIsNpc = false
	);

	///	<summary>
	///	A campaign an NPC is shared with (the link on its sheet).
	///	</summary>
	public record NpcCampaignDto(Guid Id, string Name);

	///	<summary>
	///	Homebrew monster on create and update (a variant of another monster carries its id in VariantOfId).
	///	</summary>
	public class SaveMonsterDto
	{
		//	The edition the statblock follows
		public RulesetVersion Ruleset { get; set; } = RulesetVersion.Dnd5e_2014;

		//	Who can see the monster
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The size
		public CreatureSize Size { get; set; } = CreatureSize.Medium;

		//	The creature type
		public CreatureType Type { get; set; } = CreatureType.Humanoid;

		//	The armour class
		public int ArmorClass { get; set; } = 10;

		//	The average hit points
		public int HitPoints { get; set; } = 1;

		//	The hit dice formula ("8d10+16")
		public string HitDice { get; set; } = string.Empty;

		//	Walking speed in feet (the text line says it in each language)
		public int Speed { get; set; } = 30;

		//	The six ability scores, Strength to Charisma
		public List<int> Abilities { get; set; } = new() { 10, 10, 10, 10, 10, 10 };

		//	The challenge rating (0.125, 0.25, 0.5 or a whole number)
		public decimal ChallengeRating { get; set; }

		//	The experience points of the challenge rating
		public int Xp { get; set; }

		//	The proficiency bonus
		public int ProficiencyBonus { get; set; } = 2;

		//	The passive Perception
		public int PassivePerception { get; set; } = 10;

		//	The monster this one is a variant of, when it is one
		public Guid? VariantOfId { get; set; }

		//	A nonplayer character: listed on the NPC page
		public bool IsNpc { get; set; }

		//	What the NPC is for at the table (ally, merchant, contact or threat), the filter of the NPC page
		public NpcArchetype? Archetype { get; set; }

		//	How the NPC feels about the party
		public NpcAttitude? Attitude { get; set; }

		//	The DC of social checks against the NPC; null to derive it
		public int? SocialDc { get; set; }

		//	Square JPEG as a data URL ("data:image/jpeg;base64,…"), null for none
		public string? Portrait { get; set; }

		//	The texts of the statblock, one per language
		public List<MonsterTextDto> Translations { get; set; } = new();
	}
}
