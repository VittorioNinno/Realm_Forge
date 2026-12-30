using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A map in the list of the campaign (without its picture).
	///	</summary>
	public record CampaignMapSummaryDto(Guid Id, string Name, bool Shown, int Width, int Height, DateTimeOffset UpdatedAt);

	///	<summary>
	///	A token as the table sees it: CanMove when the account can drag it; Portrait for a character with one.
	///	</summary>
	public record MapTokenDto(
		Guid Id,
		string Label,
		string Color,
		TokenKind Kind,
		Guid? CharacterId,
		Guid? MonsterId,
		int X,
		int Y,
		int Size,
		bool Hidden,
		bool CanMove,
		string? Portrait = null,
		TokenLayer Layer = TokenLayer.Tokens,
		Guid? CombatantId = null,
		List<string>? Conditions = null,

		//	Hit points of a monster in the fight, for the masters; its health, for the players
		int? Hp = null,
		int? MaxHp = null,
		CombatantHealth? Health = null,

		//	The players a master lets move it (sent to the masters only)
		List<string>? ControlledBy = null,
		PropType? PropType = null,
		PropState PropState = PropState.Closed,
		bool PlayersInteract = false,
		Guid? ImageId = null,

		//	Temporary hit points (to the masters and to whoever controls the token)
		int? TempHp = null,

		//	The account controls it (its character, or given by a master): hit points, ring and sheet are theirs too
		bool Controlled = false,

		//	A copy of a character (an NPC using its sheet); hit points the players may see; the armour class set at the
		//	table; what kind of creature a monster is (for the players' pop-up)
		Guid? SheetCharacterId = null,
		bool ShowHp = false,
		int? ArmorClass = null,
		CreatureSize? CreatureSize = null,
		CreatureType? CreatureType = null,

		//	What it carries (see TokenGearDto), and what was spent of its turn in the fight (attack, other, reaction)
		TokenGearDto? Gear = null,
		string? ActionSpent = null,
		bool ReactionUsed = false,

		//	A character's hit points from its sheet now (everyone at the table sees them), so a hit shows on every screen
		int? SheetHp = null,
		int? SheetMaxHp = null,
		int? SheetTempHp = null,
		TokenTurnDto? Turn = null,

		//	An aura that moves with it; the token that called it (a familiar, a summon); the token it rides
		TokenAuraDto? Aura = null,
		Guid? SummonedBy = null,
		Guid? MountedOn = null,

		//	The spell or the item it was called with
		string? SummonedWith = null,

		//	The light it carries; its darkvision in feet (set by hand, else from its sheet or statblock; to the masters and
		//	whoever controls it)
		TokenLightDto? Light = null,
		int? Darkvision = null,

		//	Stairs or a portal: where it leads (to the masters: the token, its map and its name)
		Guid? LinkTo = null,
		string? LinkLabel = null,

		//	When its sheet or statblock last changed (Unix milliseconds): a table that sees it change reads the sheet again
		long? SheetStamp = null,

		//	Its height in feet and how it moves (flying, climbing, swimming, burrowing)
		int Elevation = 0,
		TokenMovement Movement = TokenMovement.Walk,

		//	A character's Inspiration token from its sheet (everyone at the table sees it), and whether it is lit up for
		//	the next d20 test
		bool Inspired = false,
		bool InspirationArmed = false,

		//	The short effects it carries in a fight, counted in rounds (everyone who sees the token sees them)
		List<TokenTimerDto>? Timers = null,

		//	A trap: what it does when sprung (to the masters only)
		TrapSetup? Trap = null,

		//	The frame its player picked for their tokens (a TokenFrames key), seen by everyone at the table
		string? Frame = null);

	///	<summary>
	///	A short effect on a token in a fight (see RoundTimers): its name (a spell or a feature; for a condition its key in
	///	Condition), the rounds left of the rounds it started with, the token whose turn moves it and when.
	///	</summary>
	public record TokenTimerDto(Guid Id, string Name, string? Condition, int Rounds, int Total, Guid? AnchorTokenId, string AnchorName,
		RealmForge.Shared.Campaigns.RoundTick Tick, bool Concentration, Guid? SpellId = null);

	///	<summary>
	///	A short effect that ended at the last step of the initiative, for the notice on every table: on which token, and
	///	whether it took off a condition.
	///	</summary>
	public record MapTimerEndDto(Guid Id, string Name, string? Condition, Guid? TokenId, string Carrier);

	///	<summary>
	///	A short effect started on a token in a fight: a condition (its key) or a named effect (a spell, a feature), for a
	///	number of rounds (1 minute = 10), tied to the turn of the token itself or of another one (the caster; null:
	///	the token itself). Tick: when the counter goes down (default: at the end of the turn for a condition tied to its
	///	target, at the start for the rest).
	///	</summary>
	public class StartTimerDto
	{
		//	A named effect (a spell, a feature); null when the timer is a condition
		public string? Name { get; set; }

		//	The key of the condition the timer puts on the token and takes off at the end
		public string? Condition { get; set; }

		//	The spell the effect comes from, when it is one
		public Guid? SpellId { get; set; }

		//	Whether the effect lasts while its caster keeps concentration
		public bool Concentration { get; set; }

		//	How many rounds it lasts (1 minute = 10 rounds)
		public int Rounds { get; set; }

		//	The token whose turn the counter follows (the caster); null for the token itself
		public Guid? AnchorTokenId { get; set; }

		//	When the counter goes down; null for the default of the kind of timer
		public RealmForge.Shared.Campaigns.RoundTick? Tick { get; set; }
	}

	///	<summary>
	///	The stairs and portals of the campaign, for the masters to link them
	///	</summary>
	public record MapLinkDto(Guid TokenId, Guid MapId, string MapName, string Label, PropType Type);

	///	<summary>
	///	Where stairs or a portal lead (null: nowhere), and whether the other end leads back
	///	</summary>
	public class SaveLinkDto
	{
		//	The stairs or portal it leads to; null leads nowhere
		public Guid? TargetId { get; set; }

		//	Whether the other end is linked back to this one
		public bool BothWays { get; set; } = true;
	}

	///	<summary>
	///	A creature next to stairs or a portal goes through
	///	</summary>
	public class TravelDto
	{
		//	The creature that goes through
		public Guid TokenId { get; set; }
	}

	///	<summary>
	///	Where it arrived; the map shown to the players changed with it (the last character left the one shown)
	///	</summary>
	public record TravelResultDto(Guid MapId, string MapName, int X, int Y, bool Displayed);

	///	<summary>A light a token carries: its name and its bright and dim radius in feet.</summary>
	public record TokenLightDto(string Name, int Bright, int Dim);

	///	<summary>
	///	The light and the darkvision set on a token, in feet: null leaves it as it is; a light of 0 and 0 is put out, a
	///	darkvision of -1 goes back to the sheet's (or the statblock's)
	///	</summary>
	public class SaveTokenVisionDto
	{
		//	The name of the light (a torch, a spell)
		public string Name { get; set; } = string.Empty;

		//	Radius of bright light in feet
		public int? Bright { get; set; }

		//	Radius of dim light beyond the bright one, in feet
		public int? Dim { get; set; }

		//	Darkvision in feet; -1 goes back to the sheet's or the statblock's
		public int? Darkvision { get; set; }
	}

	///	<summary>
	///	The light of a map and whether the players see only what their creatures see
	///	</summary>
	public class SaveLightingDto
	{
		//	How lit the map is
		public MapLighting Lighting { get; set; }

		//	Whether each player sees only what their creatures see
		public bool DynamicVision { get; set; }
	}

	///	<summary>
	///	What the account's creatures see (the masters: what the characters see together), as columns and rows in pairs:
	///	the cells in bright light, those in dim light or seen through darkvision; to the players also the cells of the
	///	closed doors the table does not show them, so that their screen works out the sight again after a move as the
	///	server does.
	///	</summary>
	public record MapVisionDto(List<int> Bright, List<int> Dim, List<int>? Blocking = null);

	///	<summary>A cell of the map chosen for something.</summary>
	public class CellDto
	{
		//	Column and row
		public int X { get; set; }
		public int Y { get; set; }
	}

	///	<summary>
	///	What a token calls: a monster of the compendium, or a creature or a thing of a spell with a name and numbers of its
	///	own; one for each cell chosen (without cells, one next to it), controlled by the same players. In a fight the
	///	creatures act right after the one that called them, or roll their own initiative, together
	///	</summary>
	public class SummonDto
	{
		//	The monster of the compendium that is called; null for something only the spell describes
		public Guid? MonsterId { get; set; }

		//	Where they appear, the corner cell of each; empty for one in the first free cell next to the caller
		public List<CellDto> Places { get; set; } = new();

		//	Without a monster: how many cells wide it is, its armor class and hit points, whether it is a thing (it takes no
		//	turn and cannot be hurt)
		public int Size { get; set; } = 1;
		public int? ArmorClass { get; set; }
		public int? HitPoints { get; set; }
		public bool Thing { get; set; }

		//	The spell or the item that called it: letting go of the spell sends it away
		public string? With { get; set; }

		//	The name shown on its token; null for the monster's own
		public string? Label { get; set; }

		//	Whether it acts right after the caller instead of rolling its own initiative
		public bool ShareTurn { get; set; } = true;
	}

	///	<summary>The token a creature mounts.</summary>
	public class MountDto
	{
		//	The token of the creature ridden
		public Guid MountId { get; set; }
	}

	///	<summary>
	///	The fight on a map: the encounter, the round, whose turn it is and the initiative order (what the players see of it).
	///	</summary>
	public record MapCombatDto(Guid EncounterId, string Name, int Round, Guid? CurrentId, List<MapCombatantDto> Order, bool ShowHealth = false,
		List<MapTimerEndDto>? Ended = null);

	///	<summary>
	///	A combatant of the fight on a map: its name, kind, initiative and token, whether the players see it, and its initiative bonus.
	///	</summary>
	public record MapCombatantDto(Guid Id, string Name, CombatantKind Kind, int? Initiative, Guid? TokenId, bool Hidden, int InitiativeBonus = 0);

	///	<summary>Whether the players see how hurt the enemies are during the fight.</summary>
	public class CombatHealthDto
	{
		//	Whether the players see the health of the enemies
		public bool Show { get; set; }
	}

	///	<summary>
	///	A box of the map (pixels of the picture): what is erased in it
	///	</summary>
	public class EraseAreaDto
	{
		//	Left edge of the box, in pixels of the picture
		public double X { get; set; }

		//	Top edge of the box, in pixels of the picture
		public double Y { get; set; }

		//	Width of the box, in pixels of the picture
		public double Width { get; set; }

		//	Height of the box, in pixels of the picture
		public double Height { get; set; }
	}

	///	<summary>The prepared encounter a fight on the map starts from.</summary>
	public class StartCombatDto
	{
		//	The prepared encounter of the campaign
		public Guid EncounterId { get; set; }
	}

	///	<summary>The tokens of a quick fight, started on the map without a prepared encounter.</summary>
	public class QuickCombatDto
	{
		//	The tokens that take part in the fight
		public List<Guid> TokenIds { get; set; } = new();
	}

	///	<summary>The initiative of a combatant, set by hand.</summary>
	public class SetInitiativeDto
	{
		//	The combatant whose initiative is set
		public Guid CombatantId { get; set; }

		//	The initiative value
		public int Initiative { get; set; }
	}

	///	<summary>
	///	The state of a token as it is changed: conditions, hit points, temporary hit points and the other values of its body.
	///	</summary>
	public class TokenStateDto
	{
		//	The keys of the conditions the token has
		public List<string> Conditions { get; set; } = new();

		//	The current hit points; null leaves them as they are
		public int? Hp { get; set; }

		//	The temporary hit points; null leaves them as they are
		public int? TempHp { get; set; }

		//	A new maximum (a token outside a fight)
		public int? MaxHp { get; set; }

		//	Masters only: the hit points shown to the players; the armour class (0 or less: the statblock's again)
		public bool? ShowHp { get; set; }

		//	The armour class shown for a creature
		public int? ArmorClass { get; set; }
	}

	///	<summary>
	///	An attack from a token at another token: the attack as the attacker's sheet or statblock has it (bonus, damage,
	///	how far it reaches in cells), the advantage or disadvantage chosen by hand, a condition the hit imposes. The
	///	server rolls it against the target's armour class (which the players do not see) and applies the damage.
	///	</summary>
	public class MapAttackDto
	{
		//	The token that attacks
		public Guid AttackerId { get; set; }

		//	The token attacked
		public Guid TargetId { get; set; }

		//	The name of the attack (a weapon, a statblock action)
		public string Name { get; set; } = string.Empty;

		//	The bonus to hit
		public int Bonus { get; set; }

		//	The damage dice and modifier, e.g. "1d8+3"
		public string? Damage { get; set; }

		//	The damage type, as the rules name it
		public string? DamageType { get; set; }

		//	How far the attack reaches in cells, for a melee attack
		public int Reach { get; set; } = 1;

		//	Normal range in feet, for a ranged attack (0: melee)
		public int Range { get; set; }

		//	Long range in feet, with disadvantage beyond the normal one
		public int LongRange { get; set; }

		//	1 for advantage, -1 for disadvantage, 0 for a plain roll
		public int Mode { get; set; }

		//	The key of the condition a hit imposes, when it has one
		public string? Condition { get; set; }

		//	A character's attacks with one Attack action (Extra Attack); null: not counted
		public int? ActionAttacks { get; set; }

		//	A spell attack: no weapon is drawn for it
		public bool Spell { get; set; }

		//	Seeking Spell: the d20 of a spell attack that missed rolled again (the turn is not spent twice)
		public bool Reroll { get; set; }

		//	The preview waived by the master or the attacker: the cover of the target (half or three-quarters; total cover
		//	still stops the attack) and the disadvantage of the long range
		public bool IgnoreCover { get; set; }

		//	Whether the disadvantage of the long range is waived
		public bool IgnoreLongRange { get; set; }
	}

	///	<summary>
	///	What a token did with its turn: an action (dash, disengage, dodge, help, hide, ready, search, other), a bonus action
	///	(bonus), the weapon taken in hand (wield: melee or ranged), an attack of opportunity let go (pass).
	///	</summary>
	public class TurnActionDto
	{
		//	What was done: dash, disengage, dodge, help, hide, ready, search, other, bonus, wield, pass, cast, or delay and
		//	complete (a spell held back by Slow)
		public string Kind { get; set; } = string.Empty;

		//	The weapon in hand ("melee", "ranged"); for a spell cast, the part of the turn it takes ("action", "bonus", "reaction")
		public string? Wield { get; set; }

		//	A spell cast: its level (0 a cantrip)
		public int? Level { get; set; }

		//	A readied action: its trigger, what it is, the spell readied (a delayed spell: its Metamagic, its name, the spell)
		public string? Trigger { get; set; }

		//	What the readied action is
		public string? What { get; set; }

		//	The spell readied, when it is one
		public Guid? SpellId { get; set; }
	}

	///	<summary>The turn of a token in a fight, as the table shows it.</summary>
	public record TokenTurnDto(bool BonusUsed, int AttacksMade, bool Dashed, bool Disengaged, bool Dodging, bool Interacted, string? Wield, Guid? OpportunityOn, int Moved = 0,
		TokenReadyDto? Ready = null, Guid? GrappledBy = null, TokenDelayedDto? Delayed = null);

	///	<summary>
	///	A grapple, a shove (pushed away or knocked prone), an escape from a grapple, a grapple let go: the bonuses come from
	///	the sheets (Athletics, Acrobatics, the saves); with a DC (the 2024 rules) the other side rolls against it, without
	///	one the two sides roll a contest (2014)
	///	</summary>
	public class GrappleDto
	{
		//	The token grappled, shoved, escaped from or let go
		public Guid TargetId { get; set; }

		//	The move: grapple, push, prone, escape or release
		public string Kind { get; set; } = string.Empty;

		//	The bonus of the one who acts
		public int ActorBonus { get; set; }

		//	The bonus of the other side
		public int OtherBonus { get; set; }

		//	The DC the other side rolls against (2024 rules); null for a contest (2014 rules)
		public int? Dc { get; set; }

		//	A character's attacks with one Attack action, since a grapple takes the place of one of them
		public int? ActionAttacks { get; set; }
	}

	///	<summary>
	///	A readied action, as the table shows it: its trigger, what it is, the spell readied, whether the trigger came
	///	</summary>
	public record TokenReadyDto(string Trigger, string What, Guid? SpellId, int Level, bool Fired);

	///	<summary>
	///	A spell delayed by Slow (2014): what it is, its slot level, the Metamagic used, whether this is the turn that can
	///	complete it
	///	</summary>
	public record TokenDelayedDto(string What, Guid? SpellId, int Level, string? Meta, bool Due);

	///	<summary>
	///	How an attack went: the d20 (and the one left out), the total, hit or miss, critical, the damage dealt and what
	///	the roll log shows of it. ArmorClass only for the masters.
	///	</summary>
	public record MapAttackResultDto(bool Hit, bool Critical, List<RollDieDto> Dice, int Bonus, int Total, int? Damage, List<RollDieDto> DamageDice,
		string Text, int? ArmorClass = null);

	///	<summary>
	///	What a token carries, as the table sees it: the loot of a creature (to the masters; to everyone once it is
	///	down), the item lying on a dropped-item token, the statblock attacks it lost.
	///	</summary>
	public record TokenItemDto(int Index, string Name, int Quantity, Guid? EquipmentId = null);

	///	<summary>What a token carries: its items, its coins, and the weapons it has been disarmed of.</summary>
	public record TokenGearDto(List<TokenItemDto> Items, int Coins, List<string> Disarmed);

	///	<summary>
	///	An aura around a token, as the table draws it
	///	</summary>
	public record TokenAuraDto(string Name, int Radius, string Color, bool Enemies, int Ability, int Dc, string? Damage, string? DamageType, bool Half);

	///	<summary>
	///	An aura set on a token (a radius of 0 takes it away)
	///	</summary>
	public class SaveAuraDto
	{
		//	The name of the aura (a spell, a feature)
		public string Name { get; set; } = string.Empty;

		//	The radius in feet; 0 takes the aura away
		public int Radius { get; set; }

		//	The colour it is drawn in
		public string? Color { get; set; }

		//	Whether it affects only the enemies of the token
		public bool Enemies { get; set; } = true;

		//	The ability of the save it calls for (0 to 5, Strength to Charisma)
		public int Ability { get; set; }

		//	The DC of the save
		public int Dc { get; set; }

		//	The damage dice of a creature in it, when it deals damage
		public string? Damage { get; set; }

		//	The damage type
		public string? DamageType { get; set; }

		//	Whether a success halves the damage
		public bool Half { get; set; }
	}

	///	<summary>
	///	A weapon dropped by a token: the inventory entry of a character, or the attack of a statblock
	///	</summary>
	public class DropItemDto
	{
		//	The inventory entry of a character's weapon
		public Guid? InventoryId { get; set; }

		//	The statblock attack of a creature's weapon
		public string? Attack { get; set; }

		//	The name the token on the ground shows (the item in the language of who dropped it)
		public string? Name { get; set; }
	}

	///	<summary>
	///	An item taken by a token (an item on the ground, a beaten creature's loot): the index of the item, or -1 for the coins
	///	</summary>
	public class TakeItemDto
	{
		//	The token that takes the item
		public Guid ByTokenId { get; set; }

		//	The index of the item in what is carried, or -1 for the coins
		public int Index { get; set; }

		//	Taken in hand (equipped; a creature's own weapon gives its attack back), else into the pack
		public bool Equip { get; set; }
	}

	///	<summary>
	///	The masters fill a creature's loot
	///	</summary>
	public class SaveLootDto
	{
		//	The items of the loot
		public List<LootEntryDto> Items { get; set; } = new();

		//	The coins of the loot
		public int Coins { get; set; }
	}

	///	<summary>An item of the loot a master fills for a creature: its name, quantity and compendium entry.</summary>
	public class LootEntryDto
	{
		//	The name of the item
		public string Name { get; set; } = string.Empty;

		//	How many
		public int Quantity { get; set; } = 1;

		//	The compendium entry it comes from, when there is one
		public Guid? EquipmentId { get; set; }
	}

	///	<summary>Whether the masters freeze the players' tokens and drawings on the map.</summary>
	public class PlayersLockDto
	{
		//	Whether the players' tokens and drawings are frozen
		public bool Locked { get; set; }
	}

	///	<summary>
	///	Something drawn on a map (see CampaignMapShape). Private: only its author sees it; CanDelete: the author, or a master
	///	for what the whole table sees; CanMove: a text its author (or a master, when shared) drags somewhere else.
	///	</summary>
	public record MapShapeDto(Guid Id, ShapeKind Kind, List<double> Points, string Color, string? Text, int Size, bool Private, bool CanDelete,
		bool CanMove = false);

	///	<summary>A drawing as it is placed on the map: its kind, points, colour, text, size and who sees it.</summary>
	public class SaveShapeDto
	{
		//	What is drawn
		public ShapeKind Kind { get; set; } = ShapeKind.Freehand;

		//	The points of the drawing, as x and y pairs in pixels of the picture
		public List<double> Points { get; set; } = new();

		//	The colour of the stroke or text; null for the author's colour
		public string? Color { get; set; }

		//	The text, for a text drawing
		public string? Text { get; set; }

		//	The size of a stroke or a text, or the length of a spell area in cells
		public int Size { get; set; }

		//	A master's text for the whole table (the players' texts and every stroke stay with their author)
		public bool Shared { get; set; }
	}

	///	<summary>The new points of a drawing moved on the map.</summary>
	public class MoveShapeDto
	{
		//	The new points, as x and y pairs in pixels of the picture
		public List<double> Points { get; set; } = new();
	}

	///	<summary>
	///	A map with its picture, its grid and its tokens (the hidden ones only for the masters).
	///	</summary>
	public record CampaignMapDto(
		Guid Id,
		string Name,
		string Image,
		int Width,
		int Height,
		int GridSize,
		int GridOffsetX,
		int GridOffsetY,
		bool Shown,
		bool CanEdit,
		DateTimeOffset UpdatedAt,
		List<MapTokenDto> Tokens,
		GridType GridType = GridType.Square,
		List<MapShapeDto>? Shapes = null,
		MapTableDto? Table = null,
		MapCombatDto? Combat = null,
		MapTerrainDto? Terrain = null,

		//	The atmospheric line under its name on the curtain raised when it is shown
		string? Subtitle = null);

	///	<summary>
	///	What the table polls every few seconds: the grid and the tokens, without the picture.
	///	</summary>
	public record MapStateDto(Guid Id, string Name, int GridSize, int GridOffsetX, int GridOffsetY, bool Shown, DateTimeOffset UpdatedAt, List<MapTokenDto> Tokens,
		GridType GridType = GridType.Square, List<MapShapeDto>? Shapes = null, MapTableDto? Table = null,
		MapCombatDto? Combat = null, MapTerrainDto? Terrain = null);

	///	<summary>
	///	The terrain of a map (see MapTerrain): the cells that are not plain floor (column, row, kind) and whether the players'
	///	tokens go around the walls and the closed doors.
	///	</summary>
	public record MapTerrainDto(List<int> Cells, bool BlockPlayers);

	///	<summary>
	///	Cells painted with a kind of terrain (pairs of column and row; Walkable clears them), or the whole terrain replaced
	///	(Replace: Cells as groups of three), and the rule for the players.
	///	</summary>
	public class SaveTerrainDto
	{
		//	The cells painted, as column and row pairs (groups of three with the kind when Replace is set)
		public List<int> Cells { get; set; } = new();

		//	The kind of terrain painted
		public TerrainKind Kind { get; set; }

		//	Whether the whole terrain of the map is replaced
		public bool Replace { get; set; }

		//	Whether the players' tokens must go around walls and closed doors
		public bool BlockPlayers { get; set; } = true;
	}

	///	<summary>
	///	The fog of war (see MapFog), the last ping and the last view the masters brought the table to.
	///	</summary>
	public record MapTableDto(bool FogEnabled, List<double> Fog, MapPingDto? Ping, MapFocusDto? Focus, bool PlayersLocked = false, MapStrikeDto? Strike = null,
		List<MapSaveCallDto>? Saves = null, MapLighting Lighting = MapLighting.Bright, bool DynamicVision = false, MapVisionDto? Vision = null,
		int Undo = 0, HandoutShownDto? Handout = null, Guid? Scene = null, long? Clock = null, MapSoundDto? Sound = null,

		//	The optional rule of the high ground is on for this map
		bool HighGround = false,

		//	The last move of an Inspiration token, for its effect on every screen
		MapInspirationDto? Inspiration = null,

		//	The emotes shown over the tokens these few seconds (none over a token hidden from the account)
		List<MapEmoteDto>? Emotes = null,

		//	The curtain over a new location (see TableDirection), while it is to be raised
		MapCurtainDto? Curtain = null,

		//	The last trap sprung (see MapTrapSprungDto), while it is news
		MapTrapSprungDto? Trap = null,

		//	When the X-card was touched (see SafetyRules), while it is to be shown
		DateTimeOffset? XCard = null,

		//	The weather of the day, drawn over the table on the screens that keep it on
		WeatherKind? Weather = null,

		//	The text read aloud to the whole table now
		MapReadingDto? Reading = null);

	//	An emote over a token: an alarm, a doubt, sleep or a few words (Text), sent at At
	///	<summary>
	///	The curtain raised on every screen when the masters show a new map or start a scene: the name of the location
	///	and its atmospheric line (for a scene, the screens take its title from its handout).
	///	</summary>
	public record MapCurtainDto(DateTimeOffset At, string? Title, string? Subtitle, Guid? HandoutId);

	///	<summary>An emote shown over a token: its kind, its text for a text emote, and when it was sent.</summary>
	public record MapEmoteDto(Guid TokenId, RealmForge.Shared.Campaigns.EmoteKind Kind, string? Text, DateTimeOffset At);

	///	<summary>
	///	An emote sent over a token by whoever moves it (Text only for EmoteKind.Text)
	///	</summary>
	public class SendEmoteDto
	{
		//	The kind of emote
		public RealmForge.Shared.Campaigns.EmoteKind Kind { get; set; }

		//	The text, for a text emote
		public string? Text { get; set; }
	}

	///	<summary>
	///	A ping: the point, what it says and, for a "go there" ping, the way in degrees (0 = right, 90 = down)
	///	</summary>
	public class SendPingDto
	{
		//	The point of the ping, horizontally, in pixels of the picture
		public double X { get; set; }

		//	The point of the ping, vertically, in pixels of the picture
		public double Y { get; set; }

		//	What the ping says
		public RealmForge.Shared.Campaigns.PingKind Kind { get; set; }

		//	The way in degrees, for a "go there" ping
		public double? Angle { get; set; }
	}

	///	<summary>
	///	A spell's saving throws waiting at the table (the targets the account sees), with their outcome
	///	</summary>
	public record MapSaveCallDto(Guid Id, Guid CasterTokenId, string Caster, string Spell, int Ability, int Dc, int? Damage, string? DamageType, bool Half,
		DateTimeOffset At, List<MapSaveTargetDto> Targets, string? Condition = null);

	///	<summary>
	///	A target of a saving throw called from the map: its label, what changes its roll, the die rolled, the result and the
	///	damage taken.
	///	</summary>
	public record MapSaveTargetDto(Guid TokenId, string Label, bool Careful, bool Disadvantage, int? Roll, bool? Saved, int? Dealt);

	///	<summary>
	///	A spell cast at the table that forces saves: the damage is rolled here once for every target
	///	</summary>
	public class CallSavesDto
	{
		//	The token of the caster
		public Guid CasterId { get; set; }

		//	The name of the spell
		public string Spell { get; set; } = string.Empty;

		//	The spell of the compendium, when it is one
		public Guid? SpellId { get; set; }

		//	The ability of the save (0 to 5, Strength to Charisma)
		public int Ability { get; set; }

		//	The DC of the save
		public int Dc { get; set; }

		//	The damage dice, rolled once for every target
		public string? Damage { get; set; }

		//	The damage type
		public string? DamageType { get; set; }

		//	Whether a success halves the damage
		public bool Half { get; set; }

		//	The tokens that must save
		public List<Guid> TargetIds { get; set; } = new();

		//	Metamagic and the like: the targets that succeed by themselves, the one with disadvantage, the damage dice
		//	rolled again (Empowered Spell: the lowest ones)
		public List<Guid> Careful { get; set; } = new();

		//	Heightened Spell: the target that saves with disadvantage
		public Guid? Heightened { get; set; }

		//	Empowered Spell: how many damage dice are rolled again
		public int Empowered { get; set; }
	}

	///	<summary>
	///	A target's save: rolled here with its bonus, or (a master) told as made or failed
	///	</summary>
	public class ResolveSaveDto
	{
		//	The save bonus of the target, used when the server rolls
		public int Bonus { get; set; }

		//	A master's result told by hand; null rolls the save
		public bool? Saved { get; set; }
	}

	///	<summary>
	///	The last attack on the map, for its effect on every screen: the target, missed (0), hit (1) or critical (2), the
	///	damage dealt.
	///	</summary>
	public record MapStrikeDto(Guid TokenId, int Kind, int? Damage, DateTimeOffset At, string? DamageType = null);

	///	<summary>
	///	The last move of an Inspiration token on the map, for its effect on every screen: the token it left (given,
	///	taken, spent) and the one it reached (given, granted).
	///	</summary>
	public record MapInspirationDto(Guid? FromTokenId, Guid? ToTokenId, RealmForge.Shared.Characters.InspirationMove Kind, DateTimeOffset At);

	///	<summary>
	///	What is done with a character's Inspiration token at the table: lit up or put down by its owner, given by its
	///	owner to another character's token (ToTokenId), given or taken by a master.
	///	</summary>
	public class InspirationActionDto
	{
		//	What is done with the token
		public RealmForge.Shared.Characters.InspirationAction Action { get; set; }

		//	The character token it is given to, for a gift
		public Guid? ToTokenId { get; set; }
	}

	///	<summary>
	///	A monster of a group, and how many (MonsterGroups.MaxCount at most)
	///	</summary>
	public class MonsterGroupEntryDto
	{
		//	The monster of the compendium
		public Guid MonsterId { get; set; }

		//	How many of it
		public int Count { get; set; } = 1;
	}

	///	<summary>
	///	A group of monsters kept ready for the table: its entries with the names of the monsters (in the language asked)
	///	</summary>
	public record MonsterGroupDto(Guid Id, string Name, List<MonsterGroupEntryDto> Entries, List<string> Names);

	///	<summary>A group of monsters saved by a master: its name and the monsters with their numbers.</summary>
	public class SaveMonsterGroupDto
	{
		//	The name of the group
		public string Name { get; set; } = string.Empty;

		//	The monsters of the group with their numbers
		public List<MonsterGroupEntryDto> Entries { get; set; } = new();
	}

	///	<summary>
	///	Monsters placed on a map in one go, around a point of the picture (the middle of the master's view), hidden or not
	///	</summary>
	public class PlaceMonstersDto
	{
		//	The monsters to place with their numbers
		public List<MonsterGroupEntryDto> Entries { get; set; } = new();

		//	The point they are placed around, horizontally, in pixels of the picture
		public double X { get; set; }

		//	The point they are placed around, vertically, in pixels of the picture
		public double Y { get; set; }

		//	Whether they are placed hidden from the players
		public bool Hidden { get; set; }
	}

	///	<summary>
	///	A master's edit taken back: what it was about (MapUndoKinds) and how many are left to take back
	///	</summary>
	public record MapUndoDto(string Kind, int Left);

	///	<summary>A ping on the map: where, in whose colour, when, of what kind, and the direction for an arrow ping.</summary>
	public record MapPingDto(double X, double Y, string Color, DateTimeOffset At, RealmForge.Shared.Campaigns.PingKind Kind = RealmForge.Shared.Campaigns.PingKind.Look, double? Angle = null);

	///	<summary>The view a master brings everyone to: the point, the zoom and when it was asked.</summary>
	public record MapFocusDto(double X, double Y, double Zoom, DateTimeOffset At);

	///	<summary>The fog of war of a map: switched on or off, and the areas revealed.</summary>
	public class SaveFogDto
	{
		//	Whether the fog of war is on
		public bool Enabled { get; set; }

		//	The fog steps, in groups of five numbers (see MapFog), applied in order on a map all covered
		public List<double> Fog { get; set; } = new();
	}

	///	<summary>A point of the map picture with a zoom, used to bring the table's view there.</summary>
	public class MapPointDto
	{
		//	Horizontal position, in pixels of the picture
		public double X { get; set; }

		//	Vertical position, in pixels of the picture
		public double Y { get; set; }

		//	The zoom of the view
		public double Zoom { get; set; } = 1;
	}

	///	<summary>
	///	A new map, or its changes (Image null keeps the picture).
	///	</summary>
	public class SaveMapDto
	{
		//	The name of the map
		public string Name { get; set; } = string.Empty;

		//	The picture as a data URL; null keeps the current one
		public string? Image { get; set; }

		//	Width of the picture in pixels
		public int Width { get; set; }

		//	Height of the picture in pixels
		public int Height { get; set; }

		//	Square or hexagonal grid
		public GridType GridType { get; set; } = GridType.Square;

		//	Size of a cell in pixels
		public int GridSize { get; set; } = 70;

		//	Horizontal shift of the grid, in pixels
		public int GridOffsetX { get; set; }

		//	Vertical shift of the grid, in pixels
		public int GridOffsetY { get; set; }

		//	Whether the map is the one shown to the players
		public bool Shown { get; set; }

		//	The atmospheric line of the curtain (null: kept as it is; empty: none)
		public string? Subtitle { get; set; }

		//	The walls, doors and lights of a map file, when the map is created from one
		public ImportedMapDto? Import { get; set; }
	}

	///	<summary>What a new map made from a Universal VTT file starts with, besides its picture.</summary>
	public class ImportedMapDto
	{
		//	The terrain cells (MapTerrain)
		public List<int> Terrain { get; set; } = new();

		//	The doors
		public List<ImportedDoor> Doors { get; set; } = new();

		//	The name of a door, in the language of the master
		public string DoorName { get; set; } = "Door";

		//	The lights, each on a marker only the masters see; with any, the map is dark and each player sees what their creatures see
		public List<ImportedLight> Lights { get; set; } = new();

		//	The name of a light
		public string LightName { get; set; } = "Light";
	}

	///	<summary>
	///	A new token, or its changes.
	///	</summary>
	public class SaveTokenDto
	{
		//	The name shown under the token
		public string Label { get; set; } = string.Empty;

		//	The colour of its ring; null for the default
		public string? Color { get; set; }

		//	What the token stands for
		public TokenKind Kind { get; set; } = TokenKind.Marker;

		//	The character it stands for, when it is one
		public Guid? CharacterId { get; set; }

		//	The monster or NPC it stands for, when it is one
		public Guid? MonsterId { get; set; }

		//	The character whose sheet numbers a copy of its token uses, as a nonplayer character of its own
		public Guid? SheetCharacterId { get; set; }

		//	Horizontal position of its top-left cell, in pixels of the picture
		public int X { get; set; }

		//	Vertical position of its top-left cell, in pixels of the picture
		public int Y { get; set; }

		//	How many cells wide it is
		public int Size { get; set; } = 1;

		//	Whether the players do not see it
		public bool Hidden { get; set; }

		//	The layer it is drawn on
		public TokenLayer Layer { get; set; } = TokenLayer.Tokens;

		//	The players (user ids) a master lets move the token, besides the owner of its character
		public List<string> ControlledBy { get; set; } = new();

		//	Current hit points, for a token without a sheet
		public int? Hp { get; set; }

		//	Maximum hit points, for a token without a sheet
		public int? MaxHp { get; set; }

		//	The type of object, for a prop token
		public PropType? PropType { get; set; }

		//	The state of the object, for a prop token
		public PropState PropState { get; set; } = PropState.Closed;

		//	Whether the players may open, close or use the object
		public bool PlayersInteract { get; set; }

		//	The picture of the account shown on the token
		public Guid? ImageId { get; set; }
	}

	///	<summary>The new position of a token, in pixels of the map picture.</summary>
	public class MoveTokenDto
	{
		//	New horizontal position, in pixels of the picture
		public int X { get; set; }

		//	New vertical position, in pixels of the picture
		public int Y { get; set; }
	}

	///	<summary>
	///	Where a token ended its move: where it was going, or the first cell of a trap that stopped it (Sprung: a trap
	///	sprang on the way).
	///	</summary>
	public record MoveTokenResultDto(int X, int Y, bool Sprung);

	///	<summary>
	///	The last trap sprung on the map, for the notice: to the masters with what they need to run it (its notes, the DC
	///	to find it, whether a save waits); to the players only once it is revealed.
	///	</summary>
	public record MapTrapSprungDto(Guid TrapId, string Trap, Guid TokenId, string Token, DateTimeOffset At, bool Revealed,
		string? Notes = null, int? SpotDc = null, TrapSpot SpotSkill = TrapSpot.Perception, bool Save = false);

	///	<summary>
	///	A token's height and way of moving; Hard: it lacks the speed for it (climbing or swimming at half speed)
	///	</summary>
	public class TokenHeightDto
	{
		//	Height above the ground in feet
		public int Elevation { get; set; }

		//	How it moves: walking, flying, climbing, swimming or burrowing
		public TokenMovement Movement { get; set; } = TokenMovement.Walk;

		//	Whether it lacks the speed for it and moves at half speed
		public bool Hard { get; set; }
	}

	///	<summary>Whether the optional high ground rule is on for the map.</summary>
	public class HighGroundDto
	{
		//	Whether the high ground rule is on
		public bool On { get; set; }
	}
}
