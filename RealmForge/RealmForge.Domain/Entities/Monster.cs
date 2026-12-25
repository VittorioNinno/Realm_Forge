using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A monster's statblock. The numbers the encounters use (armor class, hit points, challenge, experience, abilities)
	///	are structured; the lines and the entries of the statblock are text in <see cref="MonsterTranslation"/>.
	///	A Homebrew monster made from another one ("Crea variante") keeps the original in VariantOfId.
	///	</summary>
	public class Monster : GameEntity
	{
		//	A 256 px JPEG is about 40 KB as a data URL
		public const int MaxPortraitLength = 200000;

		//	The last change of the statblock: the tables with its tokens read it again
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	The size
		public CreatureSize Size { get; set; } = CreatureSize.Medium;

		//	The creature type
		public CreatureType Type { get; set; } = CreatureType.Humanoid;

		//	The armour class
		public int ArmorClass { get; set; }

		//	The average hit points
		public int HitPoints { get; set; }

		//	"19d12 + 133"
		public string HitDice { get; set; } = string.Empty;

		//	Walking speed in feet
		public int Speed { get; set; }

		//	Strength score
		public int Strength { get; set; } = 10;

		//	Dexterity score
		public int Dexterity { get; set; } = 10;

		//	Constitution score
		public int Constitution { get; set; } = 10;

		//	Intelligence score
		public int Intelligence { get; set; } = 10;

		//	Wisdom score
		public int Wisdom { get; set; } = 10;

		//	Charisma score
		public int Charisma { get; set; } = 10;

		//	0, 0.125, 0.25, 0.5, 1…30
		public decimal ChallengeRating { get; set; }

		//	The experience points of the challenge rating
		public int Xp { get; set; }

		//	The proficiency bonus
		public int ProficiencyBonus { get; set; } = 2;

		//	The passive Perception
		public int PassivePerception { get; set; } = 10;

		//	A nonplayer character (guard, mage, noble…): on the NPC page instead of the monsters
		public bool IsNpc { get; set; }

		//	NPC sheet: what the character does at the table, and its portrait (a square JPEG as a data URL), both optional
		public NpcArchetype? Archetype { get; set; }

		//	How it feels about the party
		public NpcAttitude? Attitude { get; set; }

		//	Base DC of the social checks against the NPC (Insight, Persuasion, Intimidation)
		public int? SocialDc { get; set; }

		//	The portrait, a square JPEG as a data URL
		public string? Portrait { get; set; }

		//	The monster this one is a variant of, when it is one
		public Guid? VariantOfId { get; set; }

		//	That monster (navigation)
		public Monster? VariantOf { get; set; }

		//	Its translations (navigation)
		public ICollection<MonsterTranslation> Translations { get; set; } = new List<MonsterTranslation>();
	}

	///	<summary>
	///	Texts of a statblock in one language (unique per monster and language), see MonsterTextDto.
	///	</summary>
	public class MonsterTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The monster it belongs to
		public Guid MonsterId { get; set; }

		//	The monster it belongs to (navigation)
		public Monster Monster { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	Another name it is known by, searched as well
		public string? Alias { get; set; }

		//	The line under the name ("Drago Enorme, caotico malvagio")
		public string Subtitle { get; set; } = string.Empty;

		//	The armour class line
		public string ArmorClass { get; set; } = string.Empty;

		//	The speed line
		public string Speed { get; set; } = string.Empty;

		//	The saving throws line
		public string SavingThrows { get; set; } = string.Empty;

		//	The skills line
		public string Skills { get; set; } = string.Empty;

		//	The damage vulnerabilities line
		public string DamageVulnerabilities { get; set; } = string.Empty;

		//	The damage resistances line
		public string DamageResistances { get; set; } = string.Empty;

		//	The damage immunities line
		public string DamageImmunities { get; set; } = string.Empty;

		//	The condition immunities line
		public string ConditionImmunities { get; set; } = string.Empty;

		//	The senses line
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

		//	Description and lore (Markdown)
		public string Description { get; set; } = string.Empty;

		//	NPC sheet: role ("Locandiere"), ancestry ("Nano delle colline"), personality and secrets (Markdown; the
		//	secrets are read only by who can edit the character)
		public string Role { get; set; } = string.Empty;

		//	The ancestry
		public string Ancestry { get; set; } = string.Empty;

		//	The personality (Markdown)
		public string Personality { get; set; } = string.Empty;

		//	The secrets (Markdown)
		public string Secrets { get; set; } = string.Empty;

		//	NPC dossier, short lines: where the party meets it, its faction, what it visibly wears, its coins
		public string Location { get; set; } = string.Empty;

		//	Its faction
		public string Faction { get; set; } = string.Empty;

		//	The equipment others can see
		public string Equipment { get; set; } = string.Empty;

		//	The coins it carries
		public string Coins { get; set; } = string.Empty;

		//	NPC dossier (Markdown): appearance, pockets and key items, how to gain advantage, its goal, its reaction to
		//	threats, combat tactics
		public string Appearance { get; set; } = string.Empty;

		//	What it keeps in its pockets (Markdown)
		public string Gear { get; set; } = string.Empty;

		//	What can be used to sway it (Markdown)
		public string Leverage { get; set; } = string.Empty;

		//	What it wants (Markdown)
		public string Goal { get; set; } = string.Empty;

		//	How it reacts to threats (Markdown)
		public string Reaction { get; set; } = string.Empty;

		//	How it fights (Markdown)
		public string Tactics { get; set; } = string.Empty;
	}
}
