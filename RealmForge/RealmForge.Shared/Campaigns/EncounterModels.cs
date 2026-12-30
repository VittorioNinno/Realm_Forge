using RealmForge.Shared.Characters;

namespace RealmForge.Shared.Campaigns;

///	<summary>The life of an encounter: prepared by the masters, under way with its initiative order, or over.</summary>
public enum EncounterStatus
{
	//	Being prepared: only masters and co-masters see it
	Planned = 1,

	//	Under way: the initiative order runs
	Running = 2,

	Finished = 3
}

///	<summary>What a combatant of an encounter is: a monster with a statblock, a character, or anything else on the field.</summary>
public enum CombatantKind
{
	Monster = 1,
	Character = 2,

	//	Anything else on the field (an NPC without a statblock, a trap, a lair)
	Other = 3
}

///	<summary>
///	How a monster looks to the players, instead of its hit points.
///	</summary>
public enum CombatantHealth
{
	Unharmed = 1,
	Wounded = 2,

	//	Half of its hit points or less
	Bloodied = 3,

	Down = 4
}

///	<summary>
///	One participant of an encounter. Monsters keep a copy of the numbers of their statblock (they stay as they were
///	when added, even if the statblock is edited later); MonsterId opens the statblock. Characters point to their sheet.
///	</summary>
public class EncounterCombatant
{
	//	The id of the combatant within the encounter
	public Guid Id { get; set; } = Guid.NewGuid();

	//	What the combatant is
	public CombatantKind Kind { get; set; } = CombatantKind.Monster;

	//	The statblock of a monster
	public Guid? MonsterId { get; set; }

	//	The sheet of a character
	public Guid? CharacterId { get; set; }

	//	The name shown in the initiative order
	public string Name { get; set; } = string.Empty;

	//	Null until rolled or typed
	public int? Initiative { get; set; }

	//	The bonus added to the initiative roll, and the first tie-breaker
	public int InitiativeBonus { get; set; }

	//	The armour class
	public int ArmorClass { get; set; }

	//	The maximum hit points
	public int MaxHp { get; set; }

	//	The current hit points
	public int Hp { get; set; }

	//	The temporary hit points, lost before the others
	public int TempHp { get; set; }

	//	Experience the monster is worth (0 for characters and others)
	public int Xp { get; set; }

	//	The challenge rating of a monster
	public decimal? ChallengeRating { get; set; }

	//	Keys of EncounterRules.Conditions
	public List<string> Conditions { get; set; } = new();

	//	A short note of the master
	public string? Note { get; set; }

	//	Not shown to the players (an ambush, a hidden foe)
	public bool Hidden { get; set; }

	//	Only in the players' view, instead of the hit points
	public CombatantHealth? Health { get; set; }

	//	Characters: the values of the sheet the encounter was read with. A save changes on the sheet only what differs
	//	from them (hit points as a difference, so a heal made on the sheet meanwhile is kept)
	public int? SheetHp { get; set; }

	//	The temporary hit points of the sheet at that time
	public int? SheetTempHp { get; set; }

	//	The conditions of the sheet at that time
	public List<string>? SheetConditions { get; set; }

	//	What it spent of its turn at the table: its action (TableCombat.SpentAttack, SpentOther) and its reaction;
	//	given back when its turn starts
	public string? ActionSpent { get; set; }

	//	Whether its reaction is spent
	public bool ReactionUsed { get; set; }

	//	The rest of the turn: the bonus action, the attacks of the Attack action, Dash / Disengage / Dodge taken, the free
	//	object interaction (drawing a weapon), the weapon in hand (melee or ranged), an attack of opportunity offered
	//	on a token that just left its reach
	public bool BonusUsed { get; set; }

	//	The attacks made with the Attack action
	public int AttacksMade { get; set; }

	//	Whether it took the Dash action
	public bool Dashed { get; set; }

	//	Whether it took the Disengage action
	public bool Disengaged { get; set; }

	//	Whether it took the Dodge action
	public bool Dodging { get; set; }

	//	Whether it used its free object interaction
	public bool Interacted { get; set; }

	//	The weapon in hand: "melee" or "ranged"
	public string? Wield { get; set; }

	//	The token it may make an attack of opportunity on
	public Guid? OpportunityOn { get; set; }

	//	Where that token started its move: the attack of opportunity is made there, and a token it drops goes back there
	public int? OpportunityX { get; set; }

	//	The row of that starting cell
	public int? OpportunityY { get; set; }

	//	The cells it moved in its turn (its speed left)
	public int Moved { get; set; }

	//	The spells of its turn: one of level 1+ cast, one cast as a bonus action, one of level 1+ cast with the action
	public bool SlotSpell { get; set; }

	//	Whether it cast a spell as a bonus action
	public bool BonusSpell { get; set; }

	//	Whether it cast a spell of level 1+ with its action
	public bool ActionSlotSpell { get; set; }

	//	A readied action: what sets it off, what it is (an attack, a spell already cast with its slot, something else),
	//	and whether the trigger came (the reaction then lets it go). Gone at the start of its next turn
	public string? ReadyTrigger { get; set; }

	//	What the readied action is: an attack, a spell or something else
	public string? ReadyWhat { get; set; }

	//	The spell readied, already cast with its slot
	public Guid? ReadySpellId { get; set; }

	//	The slot level of the spell readied
	public int ReadyLevel { get; set; }

	//	Whether the trigger came
	public bool ReadyFired { get; set; }

	//	A spell delayed by Slow (2014), its slot already spent: its name, the spell, the slot level, the Metamagic used and
	//	the round it was cast in. The action of its next turn completes it, or it is wasted
	public string? DelayedWhat { get; set; }

	//	The spell delayed
	public Guid? DelayedSpellId { get; set; }

	//	Its slot level
	public int DelayedLevel { get; set; }

	//	The Metamagic it was cast with, comma separated
	public string? DelayedMeta { get; set; }

	//	The round it was cast in
	public int DelayedRound { get; set; }

	//	The combatant holding it in a grapple: it moves with it, and is let go when that one is incapacitated or apart
	public Guid? GrappledBy { get; set; }

	//	The short effects it carries, counted in rounds (see RoundTimers)
	public List<RoundTimer> Timers { get; set; } = new();

	//	The legendary actions it can take in a round (0: none; see LegendaryActions)
	public int LegendaryMax { get; set; }

	//	The legendary actions spent since its turn started
	public int LegendarySpent { get; set; }

	//	Whether it is fought in its lair: its lair actions come at initiative 20
	public bool InLair { get; set; }

	//	The round its lair last acted
	public int LairRound { get; set; }

	//	The cell it starts the fight on, on the encounter's map (null: the first free one)
	public int? X { get; set; }

	//	The row of that cell
	public int? Y { get; set; }
}

///	<summary>
///	Who may run the encounters of a campaign, limits and the conditions a combatant can carry.
///	</summary>
public static class EncounterRules
{
	//	The most encounters a campaign keeps
	public const int MaxEncounters = 200;

	//	The most combatants an encounter holds
	public const int MaxCombatants = 60;

	//	The longest name of an encounter or a combatant
	public const int MaxNameLength = 100;

	//	The longest notes of an encounter
	public const int MaxNotesLength = 8000;

	//	The longest note of a combatant
	public const int MaxNoteLength = 300;

	//	The keys of the conditions a combatant can carry, those of the rules plus exhaustion and concentration
	public static readonly IReadOnlyList<string> Conditions = new[]
	{
		"blinded", "charmed", "deafened", "frightened", "grappled", "incapacitated", "invisible", "paralyzed",
		"petrified", "poisoned", "prone", "restrained", "stunned", "unconscious", "exhaustion", "concentrating"
	};

	//	Conditions a character carries on its sheet in another form (the exhaustion level, the spell of concentration)
	public const string Exhaustion = "exhaustion";

	//	The key of concentration
	public const string Concentrating = "concentrating";

	//	Masters and co-masters prepare and run the encounters
	public static bool CanManage(CampaignRole role) => CampaignRules.RunsTheTable(role);

	//	The players see the encounters under way that a master showed them
	public static bool CanSee(CampaignRole role, EncounterStatus status, bool shown) =>
		CanManage(role) || (shown && status == EncounterStatus.Running);

	///	<summary>
	///	A turn starts: the action, the bonus action, the reaction, the attacks, the interaction and the legendary actions
	///	are there again.
	///	</summary>
	public static void StartTurn(EncounterCombatant c)
	{
		c.ActionSpent = null;
		c.ReactionUsed = false;
		c.BonusUsed = false;
		c.AttacksMade = 0;
		c.Dashed = false;
		c.Disengaged = false;
		c.Dodging = false;
		c.Interacted = false;
		c.Moved = 0;
		c.SlotSpell = false;
		c.BonusSpell = false;
		c.ActionSlotSpell = false;
		c.LegendarySpent = 0;
		ClearReady(c);
	}

	//	The conditions that make a creature let go of what it grapples
	public static readonly IReadOnlySet<string> Incapacitating = new HashSet<string> { "incapacitated", "paralyzed", "petrified", "stunned", "unconscious" };

	///	<summary>Clears the readied action of a combatant.</summary>
	public static void ClearReady(EncounterCombatant c)
	{
		c.ReadyTrigger = null;
		c.ReadyWhat = null;
		c.ReadySpellId = null;
		c.ReadyLevel = 0;
		c.ReadyFired = false;
	}

	///	<summary>Clears the delayed spell of a combatant, completed or wasted.</summary>
	public static void ClearDelayed(EncounterCombatant c)
	{
		c.DelayedWhat = null;
		c.DelayedSpellId = null;
		c.DelayedLevel = 0;
		c.DelayedMeta = null;
		c.DelayedRound = 0;
	}

	///	<summary>Whether the delayed spell can be completed: on a turn after the round it was cast in.</summary>
	public static bool DelayedDue(EncounterCombatant c, int round) => c.DelayedWhat is not null && round > c.DelayedRound;

	///	<summary>A turn ends: the delayed spell that had to be completed in it is wasted. Whether one was.</summary>
	public static bool EndTurn(EncounterCombatant c, int round)
	{
		if (!DelayedDue(c, round))
		{
			return false;
		}
		ClearDelayed(c);
		return true;
	}

	///	<summary>
	///	Whether a spell may be cast now, by the part of the turn it takes and its level: 2024, one spell of level 1+ in a
	///	turn; 2014, a spell cast as a bonus action leaves only cantrips for the action (and the other way round). Null
	///	when it may, else why not (a key: "slot", "bonus").
	///	</summary>
	public static string? SpellRefused(EncounterCombatant c, string part, int level, bool edition2014)
	{
		if (!edition2014)
		{
			return level > 0 && c.SlotSpell ? "slot" : null;
		}
		if (part == "bonus" && c.ActionSlotSpell)
		{
			return "bonus";
		}
		if (part == "action" && level > 0 && c.BonusSpell)
		{
			return "bonus";
		}
		return null;
	}

	///	<summary>Marks a spell cast in the turn.</summary>
	public static void SpellCast(EncounterCombatant c, string part, int level)
	{
		c.SlotSpell |= level > 0;
		c.BonusSpell |= part == "bonus";
		c.ActionSlotSpell |= part == "action" && level > 0;
	}

	///	<summary>
	///	The health the players see of a creature whose hit points are hidden: unharmed until it is hit, then only wounded
	///	(never how badly), down at 0.
	///	</summary>
	public static CombatantHealth HiddenHealthOf(int hp, int maxHp) =>
		hp <= 0 && maxHp > 0 ? CombatantHealth.Down
		: maxHp <= 0 || hp >= maxHp ? CombatantHealth.Unharmed
		: CombatantHealth.Wounded;

	///	<summary>
	///	The health the players see of a creature from its hit points: unharmed, wounded, bloodied at half or less,
	///	down at 0.
	///	</summary>
	public static CombatantHealth HealthOf(int hp, int maxHp) =>
		hp <= 0 ? CombatantHealth.Down
		: maxHp <= 0 || hp >= maxHp ? CombatantHealth.Unharmed
		: hp * 2 <= maxHp ? CombatantHealth.Bloodied
		: CombatantHealth.Wounded;

	///	<summary>
	///	Initiative order: highest first, ties to the higher bonus; combatants without initiative go last.
	///	</summary>
	public static List<EncounterCombatant> Order(IEnumerable<EncounterCombatant> combatants) =>
		combatants
			.OrderByDescending(c => c.Initiative.HasValue)
			.ThenByDescending(c => c.Initiative ?? 0)
			.ThenByDescending(c => c.InitiativeBonus)
			.ThenBy(c => c.Kind == CombatantKind.Character ? 0 : 1)
			.ThenBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
}

///	<summary>
///	The link between a character on the field and its sheet: the encounter shows the hit points and the conditions
///	of the sheet, and what a master changes in the encounter goes back to the sheet.
///	</summary>
public static class EncounterSheetSync
{
	//	The conditions of the sheet as the encounter names them (exhaustion and concentration included)
	public static List<string> ConditionsOf(CharacterSheetState sheet)
	{
		var list = sheet.Conditions.Where(k => EncounterRules.Conditions.Contains(k)).ToList();
		if (sheet.Exhaustion > 0)
		{
			list.Add(EncounterRules.Exhaustion);
		}
		if (sheet.Concentration is not null)
		{
			list.Add(EncounterRules.Concentrating);
		}
		return list.Distinct().ToList();
	}

	///	<summary>The current hit points of a sheet (the maximum when not set), within 0 and the maximum.</summary>
	public static int CurrentHp(CharacterSheetState sheet, int maxHp) => Math.Clamp(sheet.CurrentHitPoints ?? maxHp, 0, Math.Max(0, maxHp));

	///	<summary>
	///	The combatant shows the sheet: hit points, maximum, temporary hit points, armor class and conditions, and
	///	remembers them as the values it was read with.
	///	</summary>
	public static void Show(EncounterCombatant c, CharacterSheetState sheet, int maxHp, int armorClass)
	{
		c.MaxHp = maxHp;
		c.Hp = CurrentHp(sheet, maxHp);
		c.TempHp = sheet.TemporaryHitPoints;
		c.ArmorClass = armorClass;
		c.Conditions = ConditionsOf(sheet);
		c.SheetHp = c.Hp;
		c.SheetTempHp = c.TempHp;
		c.SheetConditions = c.Conditions.ToList();
	}

	///	<summary>
	///	Applies to the sheet what the master changed in the encounter (compared with the values it was read with):
	///	hit points as a difference, temporary hit points as they are, conditions added and removed. True when the
	///	sheet changed; its stamp goes up so an older copy of the sheet does not undo it.
	///	</summary>
	public static bool Apply(CharacterSheetState sheet, int maxHp, EncounterCombatant c)
	{
		if (c.SheetHp is not { } baseHp)
		{
			return false;
		}
		var changed = false;
		if (c.Hp != baseHp)
		{
			var hp = Math.Clamp(CurrentHp(sheet, maxHp) + c.Hp - baseHp, 0, Math.Max(0, maxHp));
			sheet.CurrentHitPoints = hp >= maxHp ? null : hp;
			if (hp == 0)
			{
				sheet.Concentration = null;
				Characters.CharacterVitals.Fall(sheet);
			}
			else
			{
				//	Back above 0: awake, the death saves start over
				Characters.CharacterVitals.Wake(sheet);
			}
			changed = true;
		}
		if (c.SheetTempHp is { } baseTemp && c.TempHp != baseTemp)
		{
			sheet.TemporaryHitPoints = Math.Clamp(c.TempHp, 0, 9999);
			changed = true;
		}
		var before = c.SheetConditions ?? new List<string>();
		foreach (var key in c.Conditions.Except(before).ToList())
		{
			if (key == EncounterRules.Exhaustion)
			{
				sheet.Exhaustion = Math.Max(1, sheet.Exhaustion);
			}
			else if (key != EncounterRules.Concentrating && !sheet.Conditions.Contains(key))
			{
				sheet.Conditions.Add(key);
			}
			changed = true;
		}
		foreach (var key in before.Except(c.Conditions).ToList())
		{
			if (key == EncounterRules.Exhaustion)
			{
				sheet.Exhaustion = 0;
			}
			else if (key == EncounterRules.Concentrating)
			{
				sheet.Concentration = null;
			}
			else
			{
				sheet.Conditions.Remove(key);
			}
			changed = true;
		}
		if (changed)
		{
			sheet.VitalsStamp++;
		}
		return changed;
	}
}
