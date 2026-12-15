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
		RealmForge.Shared.Campaigns.RoundTick Tick, bool Concentration);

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
		public string? Name { get; set; }
		public string? Condition { get; set; }
		public Guid? SpellId { get; set; }
		public bool Concentration { get; set; }
		public int Rounds { get; set; }
		public Guid? AnchorTokenId { get; set; }
		public RealmForge.Shared.Campaigns.RoundTick? Tick { get; set; }
	}

	//	The stairs and portals of the campaign, for the masters to link them
	public record MapLinkDto(Guid TokenId, Guid MapId, string MapName, string Label, PropType Type);

	//	Where stairs or a portal lead (null: nowhere), and whether the other end leads back
	public class SaveLinkDto
	{
		public Guid? TargetId { get; set; }
		public bool BothWays { get; set; } = true;
	}

	//	A creature next to stairs or a portal goes through
	public class TravelDto
	{
		public Guid TokenId { get; set; }
	}

	//	Where it arrived; the map shown to the players changed with it (the last character left the one shown)
	public record TravelResultDto(Guid MapId, string MapName, int X, int Y, bool Displayed);

	public record TokenLightDto(string Name, int Bright, int Dim);

	//	The light and the darkvision set on a token, in feet: null leaves it as it is; a light of 0 and 0 is put out, a
	//	darkvision of -1 goes back to the sheet's (or the statblock's)
	public class SaveTokenVisionDto
	{
		public string Name { get; set; } = string.Empty;
		public int? Bright { get; set; }
		public int? Dim { get; set; }
		public int? Darkvision { get; set; }
	}

	//	The light of a map and whether the players see only what their creatures see
	public class SaveLightingDto
	{
		public MapLighting Lighting { get; set; }
		public bool DynamicVision { get; set; }
	}

	///	<summary>
	///	What the account's creatures see (the masters: what the characters see together), as columns and rows in pairs:
	///	the cells in bright light, those in dim light or seen through darkvision; to the players also the cells of the
	///	closed doors the table does not show them, so that their screen works out the sight again after a move as the
	///	server does.
	///	</summary>
	public record MapVisionDto(List<int> Bright, List<int> Dim, List<int>? Blocking = null);

	//	A creature called by a token: a monster of the compendium next to it, controlled by the same players; in a fight it
	//	acts right after the one that called it (or rolls its own initiative)
	public class SummonDto
	{
		public Guid MonsterId { get; set; }
		public string? Label { get; set; }
		public bool ShareTurn { get; set; } = true;
	}

	public class MountDto
	{
		public Guid MountId { get; set; }
	}

	///	<summary>
	///	The fight on a map: the encounter, the round, whose turn it is and the initiative order (what the players see of it).
	///	</summary>
	public record MapCombatDto(Guid EncounterId, string Name, int Round, Guid? CurrentId, List<MapCombatantDto> Order, bool ShowHealth = false,
		List<MapTimerEndDto>? Ended = null);

	public record MapCombatantDto(Guid Id, string Name, CombatantKind Kind, int? Initiative, Guid? TokenId, bool Hidden, int InitiativeBonus = 0);

	public class CombatHealthDto
	{
		public bool Show { get; set; }
	}

	//	A box of the map (pixels of the picture): what is erased in it
	public class EraseAreaDto
	{
		public double X { get; set; }
		public double Y { get; set; }
		public double Width { get; set; }
		public double Height { get; set; }
	}

	public class StartCombatDto
	{
		public Guid EncounterId { get; set; }
	}

	public class QuickCombatDto
	{
		public List<Guid> TokenIds { get; set; } = new();
	}

	public class SetInitiativeDto
	{
		public Guid CombatantId { get; set; }
		public int Initiative { get; set; }
	}

	public class TokenStateDto
	{
		public List<string> Conditions { get; set; } = new();
		public int? Hp { get; set; }
		public int? TempHp { get; set; }

		//	A new maximum (a token outside a fight)
		public int? MaxHp { get; set; }

		//	Masters only: the hit points shown to the players; the armour class (0 or less: the statblock's again)
		public bool? ShowHp { get; set; }
		public int? ArmorClass { get; set; }
	}

	///	<summary>
	///	An attack from a token at another token: the attack as the attacker's sheet or statblock has it (bonus, damage,
	///	how far it reaches in cells), the advantage or disadvantage chosen by hand, a condition the hit imposes. The
	///	server rolls it against the target's armour class (which the players do not see) and applies the damage.
	///	</summary>
	public class MapAttackDto
	{
		public Guid AttackerId { get; set; }
		public Guid TargetId { get; set; }
		public string Name { get; set; } = string.Empty;
		public int Bonus { get; set; }
		public string? Damage { get; set; }
		public string? DamageType { get; set; }
		public int Reach { get; set; } = 1;
		public int Range { get; set; }
		public int LongRange { get; set; }
		public int Mode { get; set; }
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
		public bool IgnoreLongRange { get; set; }
	}

	///	<summary>
	///	What a token did with its turn: an action (dash, disengage, dodge, help, hide, ready, search, other), a bonus action
	///	(bonus), the weapon taken in hand (wield: melee or ranged), an attack of opportunity let go (pass).
	///	</summary>
	public class TurnActionDto
	{
		public string Kind { get; set; } = string.Empty;

		//	The weapon in hand ("melee", "ranged"); for a spell cast, the part of the turn it takes ("action", "bonus", "reaction")
		public string? Wield { get; set; }

		//	A spell cast: its level (0 a cantrip)
		public int? Level { get; set; }

		//	A readied action: its trigger, what it is, the spell readied
		public string? Trigger { get; set; }
		public string? What { get; set; }
		public Guid? SpellId { get; set; }
	}

	///	<summary>The turn of a token in a fight, as the table shows it.</summary>
	public record TokenTurnDto(bool BonusUsed, int AttacksMade, bool Dashed, bool Disengaged, bool Dodging, bool Interacted, string? Wield, Guid? OpportunityOn, int Moved = 0,
		TokenReadyDto? Ready = null, Guid? GrappledBy = null);

	//	A grapple, a shove (pushed away or knocked prone), an escape from a grapple, a grapple let go: the bonuses come from
	//	the sheets (Athletics, Acrobatics, the saves); with a DC (the 2024 rules) the other side rolls against it, without
	//	one the two sides roll a contest (2014)
	public class GrappleDto
	{
		public Guid TargetId { get; set; }
		public string Kind { get; set; } = string.Empty;
		public int ActorBonus { get; set; }
		public int OtherBonus { get; set; }
		public int? Dc { get; set; }
		public int? ActionAttacks { get; set; }
	}

	//	A readied action, as the table shows it: its trigger, what it is, the spell readied, whether the trigger came
	public record TokenReadyDto(string Trigger, string What, Guid? SpellId, int Level, bool Fired);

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

	public record TokenGearDto(List<TokenItemDto> Items, int Coins, List<string> Disarmed);

	//	An aura around a token, as the table draws it
	public record TokenAuraDto(string Name, int Radius, string Color, bool Enemies, int Ability, int Dc, string? Damage, string? DamageType, bool Half);

	//	An aura set on a token (a radius of 0 takes it away)
	public class SaveAuraDto
	{
		public string Name { get; set; } = string.Empty;
		public int Radius { get; set; }
		public string? Color { get; set; }
		public bool Enemies { get; set; } = true;
		public int Ability { get; set; }
		public int Dc { get; set; }
		public string? Damage { get; set; }
		public string? DamageType { get; set; }
		public bool Half { get; set; }
	}

	//	A weapon dropped by a token: the inventory entry of a character, or the attack of a statblock
	public class DropItemDto
	{
		public Guid? InventoryId { get; set; }
		public string? Attack { get; set; }

		//	The name the token on the ground shows (the item in the language of who dropped it)
		public string? Name { get; set; }
	}

	//	An item taken by a token (an item on the ground, a beaten creature's loot): the index of the item, or -1 for the coins
	public class TakeItemDto
	{
		public Guid ByTokenId { get; set; }
		public int Index { get; set; }

		//	Taken in hand (equipped; a creature's own weapon gives its attack back), else into the pack
		public bool Equip { get; set; }
	}

	//	The masters fill a creature's loot
	public class SaveLootDto
	{
		public List<LootEntryDto> Items { get; set; } = new();
		public int Coins { get; set; }
	}

	public class LootEntryDto
	{
		public string Name { get; set; } = string.Empty;
		public int Quantity { get; set; } = 1;
		public Guid? EquipmentId { get; set; }
	}

	public class PlayersLockDto
	{
		public bool Locked { get; set; }
	}

	///	<summary>
	///	Something drawn on a map (see CampaignMapShape). Private: only its author sees it; CanDelete: the author, or a master
	///	for what the whole table sees; CanMove: a text its author (or a master, when shared) drags somewhere else.
	///	</summary>
	public record MapShapeDto(Guid Id, ShapeKind Kind, List<double> Points, string Color, string? Text, int Size, bool Private, bool CanDelete,
		bool CanMove = false);

	public class SaveShapeDto
	{
		public ShapeKind Kind { get; set; } = ShapeKind.Freehand;
		public List<double> Points { get; set; } = new();
		public string? Color { get; set; }
		public string? Text { get; set; }
		public int Size { get; set; }

		//	A master's text for the whole table (the players' texts and every stroke stay with their author)
		public bool Shared { get; set; }
	}

	public class MoveShapeDto
	{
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
		public List<int> Cells { get; set; } = new();
		public TerrainKind Kind { get; set; }
		public bool Replace { get; set; }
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
		MapTrapSprungDto? Trap = null);

	//	An emote over a token: an alarm, a doubt, sleep or a few words (Text), sent at At
	///	<summary>
	///	The curtain raised on every screen when the masters show a new map or start a scene: the name of the location
	///	and its atmospheric line (for a scene, the screens take its title from its handout).
	///	</summary>
	public record MapCurtainDto(DateTimeOffset At, string? Title, string? Subtitle, Guid? HandoutId);

	public record MapEmoteDto(Guid TokenId, RealmForge.Shared.Campaigns.EmoteKind Kind, string? Text, DateTimeOffset At);

	//	An emote sent over a token by whoever moves it (Text only for EmoteKind.Text)
	public class SendEmoteDto
	{
		public RealmForge.Shared.Campaigns.EmoteKind Kind { get; set; }
		public string? Text { get; set; }
	}

	//	A ping: the point, what it says and, for a "go there" ping, the way in degrees (0 = right, 90 = down)
	public class SendPingDto
	{
		public double X { get; set; }
		public double Y { get; set; }
		public RealmForge.Shared.Campaigns.PingKind Kind { get; set; }
		public double? Angle { get; set; }
	}

	//	A spell's saving throws waiting at the table (the targets the account sees), with their outcome
	public record MapSaveCallDto(Guid Id, Guid CasterTokenId, string Caster, string Spell, int Ability, int Dc, int? Damage, string? DamageType, bool Half,
		DateTimeOffset At, List<MapSaveTargetDto> Targets, string? Condition = null);

	public record MapSaveTargetDto(Guid TokenId, string Label, bool Careful, bool Disadvantage, int? Roll, bool? Saved, int? Dealt);

	//	A spell cast at the table that forces saves: the damage is rolled here once for every target
	public class CallSavesDto
	{
		public Guid CasterId { get; set; }
		public string Spell { get; set; } = string.Empty;
		public int Ability { get; set; }
		public int Dc { get; set; }
		public string? Damage { get; set; }
		public string? DamageType { get; set; }
		public bool Half { get; set; }
		public List<Guid> TargetIds { get; set; } = new();

		//	Metamagic and the like: the targets that succeed by themselves, the one with disadvantage, the damage dice
		//	rolled again (Empowered Spell: the lowest ones)
		public List<Guid> Careful { get; set; } = new();
		public Guid? Heightened { get; set; }
		public int Empowered { get; set; }
	}

	//	A target's save: rolled here with its bonus, or (a master) told as made or failed
	public class ResolveSaveDto
	{
		public int Bonus { get; set; }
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
		public RealmForge.Shared.Characters.InspirationAction Action { get; set; }
		public Guid? ToTokenId { get; set; }
	}

	//	A monster of a group, and how many (MonsterGroups.MaxCount at most)
	public class MonsterGroupEntryDto
	{
		public Guid MonsterId { get; set; }
		public int Count { get; set; } = 1;
	}

	//	A group of monsters kept ready for the table: its entries with the names of the monsters (in the language asked)
	public record MonsterGroupDto(Guid Id, string Name, List<MonsterGroupEntryDto> Entries, List<string> Names);

	public class SaveMonsterGroupDto
	{
		public string Name { get; set; } = string.Empty;
		public List<MonsterGroupEntryDto> Entries { get; set; } = new();
	}

	//	Monsters placed on a map in one go, around a point of the picture (the middle of the master's view), hidden or not
	public class PlaceMonstersDto
	{
		public List<MonsterGroupEntryDto> Entries { get; set; } = new();
		public double X { get; set; }
		public double Y { get; set; }
		public bool Hidden { get; set; }
	}

	//	A master's edit taken back: what it was about (MapUndoKinds) and how many are left to take back
	public record MapUndoDto(string Kind, int Left);

	public record MapPingDto(double X, double Y, string Color, DateTimeOffset At, RealmForge.Shared.Campaigns.PingKind Kind = RealmForge.Shared.Campaigns.PingKind.Look, double? Angle = null);

	public record MapFocusDto(double X, double Y, double Zoom, DateTimeOffset At);

	public class SaveFogDto
	{
		public bool Enabled { get; set; }
		public List<double> Fog { get; set; } = new();
	}

	public class MapPointDto
	{
		public double X { get; set; }
		public double Y { get; set; }
		public double Zoom { get; set; } = 1;
	}

	///	<summary>
	///	A new map, or its changes (Image null keeps the picture).
	///	</summary>
	public class SaveMapDto
	{
		public string Name { get; set; } = string.Empty;
		public string? Image { get; set; }
		public int Width { get; set; }
		public int Height { get; set; }
		public GridType GridType { get; set; } = GridType.Square;
		public int GridSize { get; set; } = 70;
		public int GridOffsetX { get; set; }
		public int GridOffsetY { get; set; }
		public bool Shown { get; set; }

		//	The atmospheric line of the curtain (null: kept as it is; empty: none)
		public string? Subtitle { get; set; }
	}

	///	<summary>
	///	A new token, or its changes.
	///	</summary>
	public class SaveTokenDto
	{
		public string Label { get; set; } = string.Empty;
		public string? Color { get; set; }
		public TokenKind Kind { get; set; } = TokenKind.Marker;
		public Guid? CharacterId { get; set; }
		public Guid? MonsterId { get; set; }
		public Guid? SheetCharacterId { get; set; }
		public int X { get; set; }
		public int Y { get; set; }
		public int Size { get; set; } = 1;
		public bool Hidden { get; set; }
		public TokenLayer Layer { get; set; } = TokenLayer.Tokens;
		public List<string> ControlledBy { get; set; } = new();
		public int? Hp { get; set; }
		public int? MaxHp { get; set; }
		public PropType? PropType { get; set; }
		public PropState PropState { get; set; } = PropState.Closed;
		public bool PlayersInteract { get; set; }
		public Guid? ImageId { get; set; }
	}

	public class MoveTokenDto
	{
		public int X { get; set; }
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

	//	A token's height and way of moving; Hard: it lacks the speed for it (climbing or swimming at half speed)
	public class TokenHeightDto
	{
		public int Elevation { get; set; }
		public TokenMovement Movement { get; set; } = TokenMovement.Walk;
		public bool Hard { get; set; }
	}

	public class HighGroundDto
	{
		public bool On { get; set; }
	}
}
