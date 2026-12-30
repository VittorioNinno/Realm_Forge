using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>
///	Every rules choice of a character, stored as one JSON document: origin, ability scores, the classes and each level
///	taken (hit points, increases, feats), proficiencies, languages, spells and the starting equipment. Names are never
///	stored: they come from the compendium in the reader's language. Ability arrays are in the order Strength, Dexterity,
///	Constitution, Intelligence, Wisdom, Charisma.
///	</summary>
public sealed class CharacterBuild
{
	//	The alignment chosen
	public Alignment Alignment { get; set; } = Alignment.Neutral;

	//	The size chosen among those the species allows
	public CreatureSize Size { get; set; } = CreatureSize.Medium;

	//	How the base ability scores were generated: standard array, point buy, rolled or manual
	public AbilityMethod AbilityMethod { get; set; } = AbilityMethod.StandardArray;

	//	The six base scores before any increase
	public List<int> BaseScores { get; set; } = new();

	//	Origin increases: from the background (2024) or the free part of the race (2014, e.g. the half-elf's two +1)
	public AbilityBonusMode BonusMode { get; set; } = AbilityBonusMode.TwoAndOne;

	//	The abilities that take the origin increases, in the order of BonusMode
	public List<AbilityScore> BonusChoices { get; set; } = new();

	//	Species / race: skills of its traits, the feat of the 2024 human and 2014 variant human, the high elf cantrip
	public List<Skill> SpeciesSkills { get; set; } = new();

	//	The feat granted by the species (2024 human, 2014 variant human)
	public Guid? SpeciesFeatId { get; set; }

	//	The choices made for that feat
	public FeatChoice SpeciesFeat { get; set; } = new();

	//	The cantrips granted by the species (the high elf's)
	public List<Guid> SpeciesCantrips { get; set; } = new();

	//	Draconic ancestry (dragonborn) or giant ancestry (2024 goliath); the ability of the 2024 lineage / legacy spells
	public string? SpeciesOption { get; set; }

	//	The spellcasting ability of the spells granted by the 2024 lineage or legacy
	public AbilityScore? SpeciesSpellAbility { get; set; }

	//	Choices of the background's origin feat (2024), e.g. the spells of Magic Initiate
	public FeatChoice OriginFeat { get; set; } = new();

	//	The languages known besides those the origin grants by itself
	public List<string> Languages { get; set; } = new();

	//	Tools picked for the background's tool proficiency ("One kind of Gaming Set of your choice"), compendium ids
	public List<Guid> BackgroundTools { get; set; } = new();

	//	Tools chosen with a Homebrew species (a musical instrument of your choice)
	public List<Guid> SpeciesTools { get; set; } = new();

	//	First entry: the starting class. Levels[0] is character level 1
	public List<CharacterClassBuild> Classes { get; set; } = new();

	//	The character levels in order, one entry per level
	public List<CharacterLevelBuild> Levels { get; set; } = new();

	//	Homebrew rule modules chosen for this character (the campaign's modules apply on their own) and the base scores
	//	of the abilities they add, by key (Fortuna: "luck")
	public List<Guid> ModuleIds { get; set; } = new();

	//	The base scores of the abilities added by rule modules, by key
	public Dictionary<string, int> ExtraScores { get; set; } = new();

	//	Starting equipment (only when the character is created): "A"/"B" for the background, the kit letter or one
	//	letter per line for the class ("" for fixed lines), and the specific items picked for "any simple weapon"
	public string? BackgroundEquipment { get; set; }

	//	The letters chosen for the class equipment, one per row ("" for the fixed rows)
	public List<string> ClassEquipment { get; set; } = new();

	//	The items picked for the generic lines of the starting equipment
	public List<EquipmentPick> EquipmentPicks { get; set; } = new();

	//	The starting items the player wears and holds (compendium ids), within one armour, one shield and two hands;
	//	null: the armour, a shield and what fits in the hands (EquipmentRules)
	public List<Guid>? EquippedItems { get; set; }
}

///	<summary>
///	Choices made in one class.
///	</summary>
public sealed class CharacterClassBuild
{
	//	The class
	public Guid ClassId { get; set; }

	//	The subclass, once chosen
	public Guid? SubclassId { get; set; }

	//	Starting class: the class skills; other classes: the skill of the multiclass proficiencies (bard, ranger, rogue)
	public List<Skill> Skills { get; set; } = new();

	//	The skills with expertise granted by this class
	public List<Skill> Expertise { get; set; } = new();

	//	The cantrips known from this class
	public List<Guid> Cantrips { get; set; } = new();

	//	The spells known or prepared from this class
	public List<Guid> Spells { get; set; } = new();

	//	Wizard: the spellbook (level 1+ spells known; Spells are the ones prepared from it) and the spells copied
	//	into it from scrolls or other books, which do not count against the two free spells per level
	public List<Guid> Spellbook { get; set; } = new();

	//	Spells copied into the spellbook from scrolls or other books
	public List<Guid> SpellbookCopied { get; set; } = new();

	//	2014: key of the Fighting Style option; 2024: a Fighting Style feat or the paladin's / ranger's alternative
	public string? FightingStyle { get; set; }

	//	The 2024 Fighting Style feat chosen, when it is a feat
	public Guid? FightingStyleFeatId { get; set; }

	//	The cantrips of a fighting style that grants them (2024 Druidic or Blessed Warrior)
	public List<Guid> StyleCantrips { get; set; } = new();

	//	2024 cleric Divine Order / druid Primal Order
	public string? Order { get; set; }

	//	Choices of the subclass: skills (Lore, Knowledge, Nature, Battle Master, Fey Wanderer), a cantrip of another
	//	list (2014 Nature Domain) and the land of the Circle of the Land
	public List<Skill> SubclassSkills { get; set; } = new();

	//	The cantrips of another class list granted by the subclass
	public List<Guid> SubclassCantrips { get; set; } = new();

	//	The subclass option chosen, such as the land of the Circle of the Land
	public string? SubclassOption { get; set; }

	//	The weapons the class masters (2024 Weapon Mastery)
	public List<Guid> WeaponMasteries { get; set; } = new();

	//	Starting class: tools picked for its tool proficiency ("Three Musical Instruments of your choice")
	public List<Guid> Tools { get; set; } = new();
	//	Warlock: the Eldritch Invocations known (keys of ContextClass.Invocations; a repeatable one may appear twice)
	public List<string> Invocations { get; set; } = new();
}

///	<summary>
///	One character level: the class it was taken in, the hit die roll (null = fixed value; level 1 always takes the
///	maximum) and, at the levels that grant it, the Ability Score Improvement or the feat chosen.
///	</summary>
public sealed class CharacterLevelBuild
{
	//	The class this level was taken in
	public Guid ClassId { get; set; }

	//	The hit die rolled; null for the fixed value
	public int? HitPointRoll { get; set; }

	//	2014 plain Ability Score Improvement: two entries (the same ability twice for +2); ExtraIncreases are the keys of
	//	the abilities added by rule modules and count among the two
	public List<AbilityScore> Increases { get; set; } = new();

	//	The keys of the abilities added by rule modules that take the increase
	public List<string> ExtraIncreases { get; set; } = new();

	//	The feat chosen at this level instead of the increase
	public Guid? FeatId { get; set; }

	//	The choices made for that feat
	public FeatChoice Feat { get; set; } = new();
}

///	<summary>
///	Choices of a feat: the abilities it increases (+1 each; the 2024 Ability Score Improvement takes two entries),
///	skills and expertise it grants (Skill Expert), the spells of Magic Initiate, the languages of Linguist.
///	</summary>
public sealed class FeatChoice
{
	//	The abilities the feat increases, +1 each
	public List<AbilityScore> Increases { get; set; } = new();

	//	Ability Score Improvement (2024): increases of abilities added by rule modules, among the two
	public List<string> ExtraIncreases { get; set; } = new();

	//	The skills the feat grants
	public List<Skill> Skills { get; set; } = new();

	//	The skills the feat gives expertise in
	public List<Skill> Expertise { get; set; } = new();

	//	The spell list the feat draws from (Magic Initiate)
	public SpellcastingClass? SpellList { get; set; }

	//	The spellcasting ability of the feat's spells
	public AbilityScore? SpellcastingAbility { get; set; }

	//	The cantrips the feat grants
	public List<Guid> Cantrips { get; set; } = new();

	//	The spells the feat grants
	public List<Guid> Spells { get; set; } = new();

	//	The languages the feat grants (Linguist)
	public List<string> Languages { get; set; } = new();
}

///	<summary>
///	Item picked for a generic line of starting equipment ("any martial melee weapon"). Slot: "class/0/1/2" or
///	"background/0/0/1" (row or kit, option, item).
///	</summary>
public sealed class EquipmentPick
{
	//	Where the pick belongs: class or background, row or kit, option, item
	public string Slot { get; set; } = string.Empty;

	//	The compendium items picked
	public List<Guid> Items { get; set; } = new();
}

///	<summary>
///	Everything that changes at the table: hit points, resources, conditions, inventory, coins, notes. Saved as the
///	player uses the sheet, without touching the rules choices.
///	</summary>
public sealed class CharacterSheetState
{
	//	Null: at the maximum
	public int? CurrentHitPoints { get; set; }

	//	Temporary hit points, spent before the others
	public int TemporaryHitPoints { get; set; }

	//	The beast a druid has turned into; null in its own shape
	public WildShapeForm? WildShape { get; set; }

	//	Bonus or malus to the maximum hit points set by hand
	public int MaxHitPointsAdjustment { get; set; }

	//	Bonus or malus to the armour class set by hand
	public int ArmorClassAdjustment { get; set; }

	//	Bonus or malus to the speed in feet set by hand
	public int SpeedAdjustment { get; set; }

	//	Bonus or malus to the initiative set by hand
	public int InitiativeAdjustment { get; set; }

	//	Hit dice spent, by die size ("8" → 2)
	public Dictionary<int, int> HitDiceSpent { get; set; } = new();

	//	Death saving throws succeeded
	public int DeathSaveSuccesses { get; set; }

	//	Death saving throws failed
	public int DeathSaveFailures { get; set; }

	//	The keys of the conditions the character has
	public List<string> Conditions { get; set; } = new();

	//	The level of exhaustion
	public int Exhaustion { get; set; }

	//	Whether the character has Heroic Inspiration
	public bool Inspiration { get; set; }

	//	The Inspiration token lit up at the table: the next d20 test is made with advantage and spends it (InspirationRules)
	public bool InspirationArmed { get; set; }

	//	Spell the character is concentrating on (ends on its own at 0 hit points)
	public Guid? Concentration { get; set; }

	//	Raised each time a master changes hit points or conditions from an encounter: a sheet saved from an older
	//	stamp keeps the values of the encounter (see SheetVitals)
	public int VitalsStamp { get; set; }

	//	Raised each time the inventory or the purse change on the server (a purchase in a shop, the rations of a journey,
	//	loot): a sheet saved from an older stamp keeps the server's inventory and purse
	public int StoreStamp { get; set; }

	//	Spells and effects that last on the clock of a campaign (8 hours of Mage Armor): they end when a master moves the
	//	time of the campaign past them
	public List<TimedEffect> TimedEffects { get; set; } = new();

	//	Ammunition shot since the last time it was picked up (half of it can be recovered after the fight)
	public List<SpentAmmunition> SpentAmmunition { get; set; } = new();

	//	Spent spell slots per spell level (index 0 = level 1) and spent Pact Magic slots
	public List<int> SpentSlots { get; set; } = new();

	//	Pact Magic slots spent
	public int SpentPactSlots { get; set; }

	//	The items carried
	public List<InventoryItem> Inventory { get; set; } = new();

	//	How many times the items whose risk grows were used (ItemRiskRules)
	public Dictionary<string, int> RiskUses { get; set; } = new();

	//	The chest hidden with Secret Chest, whose spell can end by itself after 60 days
	public HiddenChest? Chest { get; set; }

	//	The coins carried
	public CoinPurse Coins { get; set; } = new();

	//	The use counters the player tracks by hand
	public List<ResourceCounter> Resources { get; set; } = new();

	//	Uses spent of the class resources the sheet computes on its own (key of CharacterResources → spent)
	public Dictionary<string, int> ResourceUses { get; set; } = new();

	//	Changes of spells the rules allow right now (after a long rest, after a level), and the class levels the
	//	sheet has already seen, to notice a level up
	public List<SpellChangeGrant> SpellChanges { get; set; } = new();

	//	The level of each class the sheet last saw, by class key
	public Dictionary<string, int> ClassLevelsSeen { get; set; } = new();

	//	The experience points earned
	public int Experience { get; set; }

	//	How the character gains levels: experience points or story milestones decided by the game master
	public AdvancementType Advancement { get; set; } = AdvancementType.Experience;

	//	Identity card of the sheet: portrait (a small data URL made in the browser) and personal details
	public string? Portrait { get; set; }

	//	Where the portrait sits in its square frame, as CSS background-position percentages (null: centred)
	public int? PortraitX { get; set; }

	//	Vertical position of the portrait in its frame, as a percentage
	public int? PortraitY { get; set; }

	//	The character's age, as the player writes it
	public string? Age { get; set; }

	//	The character's gender
	public string? Gender { get; set; }

	//	The character's faith or deity
	public string? Faith { get; set; }

	//	The character's height
	public string? Height { get; set; }

	//	The character's weight
	public string? Weight { get; set; }

	//	Personality traits
	public string? Traits { get; set; }

	//	Ideals
	public string? Ideals { get; set; }

	//	Bonds
	public string? Bonds { get; set; }

	//	Flaws
	public string? Flaws { get; set; }

	//	The look of the character
	public string? Appearance { get; set; }

	//	The story of the character
	public string? Backstory { get; set; }

	//	The trinket chosen or rolled on creation (it is also in the inventory)
	public string? Trinket { get; set; }

	//	Allies and organisations
	public string? Allies { get; set; }

	//	Free notes of the player
	public string? Notes { get; set; }

	//	Proficiencies from features the sheet does not automate (subclass skills, tools…)
	public List<Skill> ExtraSkills { get; set; } = new();

	//	Skills with expertise from features the sheet does not automate
	public List<Skill> ExtraExpertise { get; set; } = new();

	//	Saving throw proficiencies from features the sheet does not automate
	public List<AbilityScore> ExtraSaves { get; set; } = new();

	//	Other proficiencies, as free text
	public string? OtherProficiencies { get; set; }

	//	Notes on features, as free text
	public string? FeatureNotes { get; set; }

	//	Weapons in hand: the ranged ones (true) or the melee ones and the shield; the others are carried ready, swapped with
	//	a bonus action (EquipmentRules)
	public bool RangedReady { get; set; }

	//	The roll buttons the player made (RollMacros)
	public List<RollMacro> Macros { get; set; } = new();

	//	What the character does between adventures (DowntimeRules)
	public List<DowntimeProject> Downtime { get; set; } = new();
}

///	<summary>
///	An item in a character's inventory: a compendium entry or a free entry, with quantity, equipped and attuned state,
///	notes, the magic properties written on the sheet, and the item it really is while still unidentified.
///	</summary>
public sealed class InventoryItem
{
	//	The id of this inventory entry
	public Guid Id { get; set; } = Guid.NewGuid();

	//	Compendium item (its name follows the reader's language) or a free entry with its own name
	public Guid? EquipmentId { get; set; }

	//	The name of a free entry; null for a compendium item
	public string? Name { get; set; }

	//	How many
	public int Quantity { get; set; } = 1;

	//	Whether it is worn or held
	public bool Equipped { get; set; }

	//	Whether the character is attuned to it
	public bool Attuned { get; set; }

	//	Notes of the player on the item
	public string? Notes { get; set; }

	//	Magic properties (a +1 sword, a Ring of Protection, a potion…): null for an ordinary item
	public MagicItemProperties? Magic { get; set; }

	//	An item not identified yet: the key of what it really is, which stays on the server until someone identifies it
	public Guid? UnidentifiedId { get; set; }

	//	What identifying it told
	public string? Lore { get; set; }
}

///	<summary>The rarity of a magic item.</summary>
public enum ItemRarity
{
	Common = 1,
	Uncommon = 2,
	Rare = 3,
	VeryRare = 4,
	Legendary = 5,
	Artifact = 6
}

///	<summary>
///	When the charges of an item come back: never, with the long rest (the "at dawn" of the texts) or with any rest.
///	</summary>
public enum ItemRecharge
{
	None = 0,

	//	"At dawn" in the item texts: the sheet recharges it with the long rest
	LongRest = 1,
	ShortRest = 2
}

///	<summary>
///	What an effect of a magic item changes on the sheet (armor class, attack and damage, saves, checks, a set ability score…).
///	</summary>
public enum MagicEffectKind
{
	ArmorClass = 1,
	UnarmoredArmorClass = 2,
	AttackAndDamage = 3,
	SavingThrows = 4,
	AbilityChecks = 5,
	SetAbilityScore = 6,
	AbilityScoreBonus = 7,
	Speed = 8,
	SpellAttack = 9,
	SpellSaveDc = 10,
	MaxHitPoints = 11,
	Initiative = 12,
	Resistance = 13
}

///	<summary>
///	One rule effect of a magic item, applied by the calculator while the item works (worn or wielded, and attuned
///	when it needs attunement).
///	</summary>
public sealed class MagicEffect
{
	//	What the effect changes
	public MagicEffectKind Kind { get; set; }

	//	The amount of the change (a bonus, or the score set)
	public int Value { get; set; }

	//	The ability it applies to, when it applies to one
	public AbilityScore? Ability { get; set; }

	//	The damage type, for a resistance or an extra damage
	public DamageType? DamageType { get; set; }
}

///	<summary>
///	The rules of a magic item the sheet applies by itself: rarity, attunement, effects, charges and how they recharge,
///	spells it casts and healing.
///	</summary>
public sealed class MagicItemProperties
{
	//	The rarity of the item
	public ItemRarity Rarity { get; set; } = ItemRarity.Uncommon;

	//	Whether the item works only while attuned
	public bool RequiresAttunement { get; set; }

	//	The effects applied while the item works
	public List<MagicEffect> Effects { get; set; } = new();

	//	Charges (wands, staffs): spent ones and how they come back ("1d6+1" regained, or all when empty)
	public int Charges { get; set; }

	//	Charges spent
	public int ChargesUsed { get; set; }

	//	When the charges come back
	public ItemRecharge Recharge { get; set; }

	//	The dice of the charges regained; null when all come back
	public string? RechargeDice { get; set; }

	//	Consumable that restores hit points (potions of healing): "2d4+2"
	public string? HealDice { get; set; }

	//	Template it was made from (MagicItemCatalog), to show its rules text in RealmForge's own words
	public string? Template { get; set; }

	//	Spells cast from the item (Wand of Fireballs, Staff of Healing…), listed on the sheet while it works
	public List<MagicItemSpell> Spells { get; set; } = new();

	//	What can go wrong when it is used or recharged; null on an item taken before the risks were known (the sheet reads
	//	them from the compendium)
	public List<ItemRisk>? Risks { get; set; }
}

///	<summary>
///	A spell cast from a magic item: the spell (by id, or by the key of a Base spell so it fits either edition), the
///	charges it takes (0: no charge), the level it is cast at and the save DC of the item (null: the caster's own).
///	</summary>
public sealed class MagicItemSpell
{
	//	The spell, by id
	public Guid? SpellId { get; set; }

	//	The key of a Base spell, so that it is found in either edition
	public string? SpellKey { get; set; }

	//	Shown when the spell is not in the character's edition
	public string? Name { get; set; }

	//	Charges it takes; 0 for none
	public int Charges { get; set; }

	//	The level it is cast at; null for the spell's own
	public int? Level { get; set; }

	//	The save DC of the item; null for the caster's own
	public int? SaveDc { get; set; }
}

///	<summary>
///	An effect on the clock of a campaign: it lasts until the game minute Until of that campaign.
///	</summary>
public sealed class TimedEffect
{
	//	The id of the effect
	public Guid Id { get; set; } = Guid.NewGuid();

	//	Its name, as shown on the sheet
	public string Name { get; set; } = string.Empty;

	//	The spell it comes from, when it is one
	public Guid? SpellId { get; set; }

	//	The campaign whose clock it runs on
	public Guid CampaignId { get; set; }

	//	The game minute of the campaign it ends at
	public long Until { get; set; }
}

///	<summary>
///	Pieces of one ammunition shot since the last recovery: the compendium item, or a free entry by its name.
///	</summary>
public sealed class SpentAmmunition
{
	//	The compendium item shot
	public Guid? EquipmentId { get; set; }

	//	The name of a free entry
	public string? Name { get; set; }

	//	How many pieces were shot
	public int Count { get; set; }
}

///	<summary>The coins of a character or of a treasure, one count per coin type.</summary>
public sealed class CoinPurse
{
	//	Copper pieces
	public int Cp { get; set; }

	//	Silver pieces
	public int Sp { get; set; }

	//	Electrum pieces
	public int Ep { get; set; }

	//	Gold pieces
	public int Gp { get; set; }

	//	Platinum pieces
	public int Pp { get; set; }
}

///	<summary>
///	A use counter the player tracks (Rage, Ki/Focus points, Channel Divinity…), reset by a short or a long rest.
///	</summary>
public sealed class ResourceCounter
{
	//	The id of the counter
	public Guid Id { get; set; } = Guid.NewGuid();

	//	The name shown on the sheet
	public string Name { get; set; } = string.Empty;

	//	The uses available
	public int Maximum { get; set; } = 1;

	//	The uses spent
	public int Used { get; set; }

	//	Whether a short rest resets it as well as a long one
	public bool ShortRest { get; set; }
}

///	<summary>What a spell change allows: changing any prepared spell, or replacing a number of spells or cantrips.</summary>
public enum SpellChangeKind
{
	//	Any prepared spell can change (long rest of clerics, druids, wizards; 2014 paladins)
	All = 1,

	//	This many spells can be replaced with others
	Spell = 2,
	Cantrip = 3
}

///	<summary>
///	A spell change the character still has to use: the class it belongs to, its kind, how many are left and whether it came from
///	a long rest.
///	</summary>
public sealed class SpellChangeGrant
{
	//	The class whose spells can change
	public Guid ClassId { get; set; }

	//	What can change
	public SpellChangeKind Kind { get; set; }

	//	How many changes are left
	public int Remaining { get; set; } = 1;

	//	Whether it was granted by a long rest instead of a new level
	public bool FromLongRest { get; set; }
}

///	<summary>How the campaign levels characters up: by experience points or by milestones.</summary>
public enum AdvancementType
{
	Experience = 0,
	Milestone = 1
}

///	<summary>The five coin types, from copper to platinum.</summary>
public enum CoinType
{
	Cp = 1,
	Sp = 2,
	Ep = 3,
	Gp = 4,
	Pp = 5
}
