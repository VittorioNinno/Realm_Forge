using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A campaign: the people playing it (with their role), the characters taking part, the Homebrew shared with the table
	///	and the pending invitations. Ruleset, when set, is the edition of its characters.
	///	</summary>
	public class Campaign
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The name of the campaign
		public string Name { get; set; } = string.Empty;

		//	Markdown: the premise, the house rules, the next session…
		public string Description { get; set; } = string.Empty;

		//	The edition of its characters; null for any
		public RulesetVersion? Ruleset { get; set; }

		//	Code of the invite link (anyone with the link joins as a player); null when the link is disabled
		public string? InviteCode { get; set; }

		//	The account that created it
		public string CreatedById { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	The virtual tabletop opened by a master or co-master for a session: the players are told and the campaign page
		//	shows the way in. Closed by hand, or on its own after CampaignRules.TableIdleHours
		//	with nothing happening at the table
		public DateTimeOffset? TableOpenedAt { get; set; }

		//	The account that opened the table
		public string? TableOpenedById { get; set; }

		//	Theater of the mind: the handout shown to the whole table in place of the map (null: the map)
		public Guid? SceneHandoutId { get; set; }

		//	The time inside the game, in minutes from the start of day 1 (GameClock): the masters move it on
		public long GameMinutes { get; set; } = 8 * 60;

		//	The soundboard: the track the table plays (from when) and the last effect played (when)
		public Guid? SoundTrackId { get; set; }

		//	When the track started playing
		public DateTimeOffset? SoundTrackAt { get; set; }

		//	Moves on at every change of the party's chest: who has it open waits for it
		public long TreasureRevision { get; set; }

		//	The last effect played
		public Guid? SoundCueId { get; set; }

		//	The party's chest: the coins not shared out yet (JSON of a CoinPurse)
		public string? TreasureCoins { get; set; }

		//	When the last effect played
		public DateTimeOffset? SoundCueAt { get; set; }
		//	The ambience loops of the sound scene playing (ids of CampaignSound, comma separated) and the scene itself;
		//	they start with the track (SoundTrackAt)
		public string? SoundLayers { get; set; }

		//	The sound scene playing
		public Guid? SoundSceneId { get; set; }
		//	What played before the music of a fight took over (JSON of a SoundBeforeFight), to come back to when it ends
		public string? SoundBeforeFight { get; set; }

		//	The curtain raised on every screen over a new location: when, and the map shown or the scene (handout) started
		public DateTimeOffset? CurtainAt { get; set; }

		//	The map shown when the curtain rose
		public Guid? CurtainMapId { get; set; }

		//	The scene (handout) started when the curtain rose
		public Guid? CurtainHandoutId { get; set; }

		//	The tutorial campaign of an account: made for it alone from the same model as everyone's (nobody else joins),
		//	hidden from its list once the account is done with it
		public bool IsTutorial { get; set; }

		//	Whether the tutorial is hidden from the account's list
		public bool TutorialHidden { get; set; }

		//	The investigation board: bumped at every change of its cards and strings, what the long poll of the board waits on
		public long BoardRevision { get; set; }

		//	The lines and veils of the table (JSON, see SafetyRules), added without a name
		public string? SafetyTools { get; set; }

		//	When someone last touched the X-card at the table, without a name
		public DateTimeOffset? XCardAt { get; set; }

		//	The weather of the day (JSON, see WeatherRules); null when the masters have not set one
		public string? Weather { get; set; }

		//	The hall of the fallen heroes (JSON, see FallenHeroes)
		public string? FallenHeroes { get; set; }

		//	The webhook of the Discord channel told about the sessions (only the masters set it, nobody reads it back)
		public string? DiscordWebhook { get; set; }

		//	The scenes the masters prepared (JSON, see CampaignScenes)
		public string? Scenes { get; set; }

		//	The language of the messages on Discord
		public LanguageCode DiscordLanguage { get; set; } = LanguageCode.It;

		//	Its members (navigation)
		public ICollection<CampaignMember> Members { get; set; } = new List<CampaignMember>();

		//	Its invites (navigation)
		public ICollection<CampaignInvite> Invites { get; set; } = new List<CampaignInvite>();

		//	Its characters (navigation)
		public ICollection<CampaignCharacter> Characters { get; set; } = new List<CampaignCharacter>();

		//	Its contents (navigation)
		public ICollection<CampaignContent> Contents { get; set; } = new List<CampaignContent>();

		//	Its notes (navigation)
		public ICollection<CampaignNote> Notes { get; set; } = new List<CampaignNote>();

		//	Its encounters (navigation)
		public ICollection<CampaignEncounter> Encounters { get; set; } = new List<CampaignEncounter>();

		//	Its sessions (navigation)
		public ICollection<CampaignSession> Sessions { get; set; } = new List<CampaignSession>();

		//	Its rolls (navigation)
		public ICollection<CampaignRoll> Rolls { get; set; } = new List<CampaignRoll>();

		//	Its maps (navigation)
		public ICollection<CampaignMap> Maps { get; set; } = new List<CampaignMap>();
	}

	///	<summary>
	///	A map of the virtual tabletop: the picture (a JPEG as a data URL, its size in pixels) with a square grid (cell size
	///	and offset in pixels of the picture), and the tokens on it. Shown makes it visible to the players.
	///	</summary>
	public class CampaignMap
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The name of the map
		public string Name { get; set; } = string.Empty;
		//	The atmospheric line under its name on the curtain raised when it is shown (see TableDirection)
		public string? Subtitle { get; set; }

		//	The picture, as a JPEG data URL
		public string Image { get; set; } = string.Empty;

		//	Who made it (empty for the maps made before this was kept, and for the copies, which are nobody's work)
		public string CreatedById { get; set; } = string.Empty;

		//	The width of the picture in pixels
		public int Width { get; set; }

		//	The height of the picture in pixels
		public int Height { get; set; }

		//	The kind of grid: squares or hexagons
		public GridType GridType { get; set; } = GridType.Square;

		//	The size of a cell in pixels of the picture
		public int GridSize { get; set; } = 70;

		//	How far the grid is moved right, in pixels
		public int GridOffsetX { get; set; }

		//	How far the grid is moved down, in pixels
		public int GridOffsetY { get; set; }

		//	Whether the players see the map
		public bool Shown { get; set; }

		//	Fog of war: what the players do not see yet. Fog: groups of 5 numbers (MapFog), applied in order on a map all
		//	covered
		public bool FogEnabled { get; set; }

		//	The light where nobody carries one, and whether each player sees only what their creatures see (the lights,
		//	the darkvision, the walls in the way; see MapVision)
		public MapLighting Lighting { get; set; }

		//	Whether each player sees only what their creatures see
		public bool DynamicVision { get; set; }

		//	The masters stopped the players' areas and pings (the drawings each one keeps for themselves stay)
		public bool PlayersLocked { get; set; }

		//	The encounter being fought on this map: its initiative order runs over the tokens
		public Guid? EncounterId { get; set; }

		//	The steps of the fog of war
		public List<double> Fog { get; set; } = new();

		//	The terrain (MapTerrain): groups of column, row and kind for the cells that are not plain floor; whether the
		//	players' tokens go around walls and closed doors
		public List<int> Terrain { get; set; } = new();

		//	Whether the players' tokens go around walls and closed doors
		public bool TerrainBlocks { get; set; } = true;

		//	Optional rule: an attacker 10 feet or more above its target has advantage
		public bool HighGround { get; set; }

		//	The last ping (a point the table should look at) and the last view the masters brought everyone to
		public double? PingX { get; set; }

		//	The row of the ping, in pixels of the picture
		public double? PingY { get; set; }

		//	The colour of whoever pinged
		public string? PingColor { get; set; }

		//	When the ping was made
		public DateTimeOffset? PingAt { get; set; }

		//	What the last ping says (PingKind), and for a "go there" ping the way to go in degrees
		public int PingKind { get; set; }

		//	The way of a "go there" ping, in degrees
		public double? PingAngle { get; set; }

		//	The emotes shown over the tokens these few seconds (JSON of MapEmote, see MapSignals.Keep)
		public string? Emotes { get; set; }

		//	The last trap sprung on the map (the masters are told; the players too once it is revealed): when, which trap
		//	(a prop of type Trap) and the creature that sprang it
		public DateTimeOffset? TrapAt { get; set; }

		//	The trap sprung
		public Guid? TrapTokenId { get; set; }

		//	The creature that sprang it
		public Guid? TrapVictimId { get; set; }

		//	The last attack, for its effect on every screen: the target, missed / hit / critical (0, 1, 2), the damage
		public Guid? StrikeTokenId { get; set; }

		//	Missed, hit or critical (0, 1, 2)
		public int StrikeKind { get; set; }

		//	The damage of the last attack
		public int? StrikeDamage { get; set; }

		//	Its damage type in English ("fire"), for the colour of the effect
		public string? StrikeType { get; set; }

		//	The saving throws a spell asks for, waiting for their rolls (JSON of MapSaveCall)
		public string? SaveCalls { get; set; }

		//	When the last attack happened
		public DateTimeOffset? StrikeAt { get; set; }

		//	The last move of an Inspiration token, for its effect on every screen: the tokens it left and reached (none
		//	when a master gives or takes it, or when it is spent) and what happened (InspirationMove)
		public Guid? InspirationFromTokenId { get; set; }

		//	The token the Inspiration reached
		public Guid? InspirationToTokenId { get; set; }

		//	What happened to it (InspirationMove)
		public int InspirationKind { get; set; }

		//	When it moved
		public DateTimeOffset? InspirationAt { get; set; }

		//	The column of the view the masters brought everyone to, in pixels of the picture
		public double? FocusX { get; set; }

		//	The row of that view
		public double? FocusY { get; set; }

		//	The zoom of that view
		public double? FocusZoom { get; set; }

		//	When the masters brought everyone to it
		public DateTimeOffset? FocusAt { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Changes with the map and with every token, so that the tables refresh what moved
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Its tokens (navigation)
		public ICollection<CampaignToken> Tokens { get; set; } = new List<CampaignToken>();

		//	Its shapes (navigation)
		public ICollection<CampaignMapShape> Shapes { get; set; } = new List<CampaignMapShape>();
	}

	///	<summary>
	///	Something drawn on a map: a stroke, a text, the area of a spell. Points in pixels of the picture; Size is the length
	///	of an area in cells. MasterOnly marks what only its author sees (see MapRules.Sees): every stroke, the players'
	///	texts and the masters' texts not shared with the table.
	///	</summary>
	public class CampaignMapShape
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The map it belongs to
		public Guid MapId { get; set; }

		//	The map it belongs to (navigation)
		public CampaignMap Map { get; set; } = null!;

		//	The account that drew it
		public string OwnerId { get; set; } = string.Empty;

		//	What it is: a stroke, a text or the area of a spell
		public ShapeKind Kind { get; set; } = ShapeKind.Freehand;

		//	Its points, as x and y pairs in pixels of the picture
		public List<double> Points { get; set; } = new();

		//	Its colour (CSS)
		public string Color { get; set; } = PlayerColors.Master;

		//	The text of a text
		public string? Text { get; set; }

		//	The size of an area, in cells
		public int Size { get; set; }

		//	Whether only its author sees it
		public bool MasterOnly { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A handout of a campaign: a letter, a clue, a picture or a map that is not tactical, prepared by the masters and
	///	revealed to the players during a session (a pop-up at the table). Written in Italian and English: each player
	///	reads it in their language (the other one when it has only that).
	///	</summary>
	public class CampaignHandout
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The account that wrote it
		public string AuthorId { get; set; } = string.Empty;

		//	The Italian title
		public string TitleIt { get; set; } = string.Empty;

		//	The English title
		public string TitleEn { get; set; } = string.Empty;

		//	The Italian text (Markdown)
		public string BodyIt { get; set; } = string.Empty;

		//	The English text (Markdown)
		public string BodyEn { get; set; } = string.Empty;

		//	The image, when there is one
		public Guid? ImageId { get; set; }

		//	When it was shown to the players (null: still hidden)
		public DateTimeOffset? RevealedAt { get; set; }

		//	A riddle or a cipher to solve: the answers accepted ("|" between them), the door (a prop token) it opens, and
		//	who solved it and when
		public string? PuzzleAnswer { get; set; }

		//	The door the right answer opens
		public Guid? PuzzleDoorId { get; set; }

		//	When the riddle was solved
		public DateTimeOffset? SolvedAt { get; set; }

		//	Who solved it
		public string? SolvedBy { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A progress clock (4, 6, 8 or 12 segments): a threat or a goal that fills by hand or every few hours of game time
	///	(TickHours); the players see it when Shown.
	///	</summary>
	public class CampaignProgressClock
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The name of the clock
		public string Name { get; set; } = string.Empty;

		//	How many segments it has
		public int Segments { get; set; } = 6;

		//	How many are filled
		public int Filled { get; set; }

		//	Whether the players see it
		public bool Shown { get; set; }

		//	Its colour (CSS)
		public string Color { get; set; } = "#ff8c00";

		//	Every how many game hours it ticks by itself; null for never
		public int? TickHours { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A quest of the campaign: what the party was asked, by whom, for what reward, its objectives (JSON, see QuestRules) and
	///	where it stands; the players see it when Shown, never the masters' note.
	///	</summary>
	public class CampaignQuest
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The title
		public string Title { get; set; } = string.Empty;

		//	The summary (Markdown)
		public string Summary { get; set; } = string.Empty;

		//	Who gave the quest
		public string Giver { get; set; } = string.Empty;

		//	The promised reward
		public string Reward { get; set; } = string.Empty;

		//	Where it stands
		public QuestStatus Status { get; set; } = QuestStatus.Active;

		//	Whether the players see it
		public bool Shown { get; set; } = true;

		//	The objectives (JSON)
		public string Objectives { get; set; } = "[]";

		//	The note only the masters read
		public string? Secret { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A faction or a city of the campaign and the party's standing with it, from hostile (-3) to allied (+3).
	///	</summary>
	public class CampaignFaction
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The name of the faction
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	The party's standing, from hostile (-3) to allied (+3)
		public int Standing { get; set; }

		//	Whether the players see it
		public bool Shown { get; set; } = true;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A bond between two of the campaign's people: a character, a faction or an NPC written by name (Kind character,
	///	faction or npc; Id for the first two, the name kept for all). The masters keep every bond, a player the ones of
	///	their characters; secret bonds are for the masters' eyes only.
	///	</summary>
	public class CampaignBond
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	What the bond starts from: character, faction or npc
		public string FromKind { get; set; } = "character";

		//	The character or faction it starts from
		public Guid? FromId { get; set; }

		//	The name of where it starts
		public string FromName { get; set; } = string.Empty;

		//	What the bond goes to: character, faction or npc
		public string ToKind { get; set; } = "npc";

		//	The character or faction it goes to
		public Guid? ToId { get; set; }

		//	The name of where it goes
		public string ToName { get; set; } = string.Empty;

		//	What ties them
		public BondKind Kind { get; set; } = BondKind.Ally;

		//	A note on the bond
		public string Note { get; set; } = string.Empty;

		//	Whether only the masters see it
		public bool Secret { get; set; }

		//	The account that created it
		public string CreatedById { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A card pinned on the investigation board of a campaign (InvestigationBoard): a clue or a place written by hand, or
	///	an NPC, a handout or a note of the campaign (RefId; Title keeps its name at the time, for when it is gone). Hidden:
	///	for the masters' eyes only. X and Y: its top left corner on the board.
	///	</summary>
	public class CampaignBoardCard
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	What the card stands for
		public BoardCardKind Kind { get; set; } = BoardCardKind.Clue;

		//	The NPC, handout or note it stands for
		public Guid? RefId { get; set; }

		//	The title, the name of what it stands for at the time
		public string Title { get; set; } = string.Empty;

		//	The text of the card
		public string Body { get; set; } = string.Empty;

		//	The left edge on the board
		public int X { get; set; }

		//	The top edge on the board
		public int Y { get; set; }

		//	Whether only the masters see it
		public bool Hidden { get; set; }

		//	The account that created it
		public string CreatedById { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A coloured, labelled string between two cards of the investigation board ("ally", "suspect", "crime scene"…);
	///	Hidden: for the masters' eyes only. It goes with either of its cards.
	///	</summary>
	public class CampaignBoardString
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The card the string starts from
		public Guid FromCardId { get; set; }

		//	The card it goes to
		public Guid ToCardId { get; set; }

		//	The label written on it
		public string Label { get; set; } = string.Empty;

		//	Its colour
		public BoardStringColor Color { get; set; } = BoardStringColor.Red;

		//	Whether only the masters see it
		public bool Hidden { get; set; }

		//	The account that created it
		public string CreatedById { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	An item in the party's chest: from the compendium (equipment, a magic item) or free. Until it is identified the
	///	players see only its Appearance (and the name the masters gave it); it goes to a character's inventory when given.
	///	</summary>
	public class CampaignLoot
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The equipment, when there is one
		public Guid? EquipmentId { get; set; }

		//	The magic item, when there is one
		public Guid? MagicItemId { get; set; }

		//	The name the masters gave it
		public string Name { get; set; } = string.Empty;

		//	How it looks to the players while not identified
		public string Appearance { get; set; } = string.Empty;

		//	Whether the players know what it is
		public bool Identified { get; set; } = true;

		//	How many
		public int Quantity { get; set; } = 1;

		//	The value of one piece in copper
		public int? ValueInCopper { get; set; }

		//	Set by the masters; null: the weight of the compendium entry
		public decimal? WeightInPounds { get; set; }

		//	The masters' secret, told to the players once identified
		public string Description { get; set; } = string.Empty;

		//	A magic item a character put here, as its inventory had it (JSON of an InventoryItem): whoever takes it gets it
		//	back with its properties and the charges left
		public string? Entry { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	What an item that left the party's chest unidentified really is. The inventory entry (or the entry on a token) keeps
	///	only its Id; this stays on the server until someone identifies it. Kept afterwards too: a dropped or imported copy
	///	of the entry may point to it. No foreign key to the campaign, so a campaign restored from the bin still has them.
	///	</summary>
	public class CampaignUnidentifiedItem
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The equipment, when there is one
		public Guid? EquipmentId { get; set; }

		//	The magic item, when there is one
		public Guid? MagicItemId { get; set; }

		//	The real name of a free item (a compendium item takes it from the compendium)
		public string Name { get; set; } = string.Empty;

		//	The masters' secret, told to the players once identified
		public string Secret { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A sound scene: a track, up to four ambience loops played over it and an effect at the start, all with one click;
	///	tied to a map, it starts when the master shows that map to the players.
	///	</summary>
	public class CampaignSoundScene
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The name of the scene
		public string Name { get; set; } = string.Empty;

		//	The music track
		public Guid? TrackId { get; set; }
		//	Ids of CampaignSound, comma separated
		public string Layers { get; set; } = string.Empty;

		//	The effect played at the start
		public Guid? CueId { get; set; }

		//	The map, when there is one
		public Guid? MapId { get; set; }
		//	What it is for (the ambience of its map, or the music of a fight on its map or of its encounter)
		public SoundSceneUse Use { get; set; }

		//	The encounter, when there is one
		public Guid? EncounterId { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	An audio file a master uploaded for the soundboard of a campaign (mp3, ogg, m4a, wav), kept in the database
	///	within limits (see SoundsController); the sound that plays it has the link "rf-file:{Id}".
	///	</summary>
	public class CampaignSoundFile
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The content type of the audio
		public string ContentType { get; set; } = string.Empty;

		//	The size in bytes
		public int Size { get; set; }

		//	The bytes of the file
		public byte[] Data { get; set; } = Array.Empty<byte>();

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A sound of the campaign soundboard: its name, its link (a web address, or rf-file:{Id} for an uploaded file),
	///	whether it is a one-shot effect or an ambience loop, and its volume.
	///	</summary>
	public class CampaignSound
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The name of the sound
		public string Name { get; set; } = string.Empty;

		//	The link of the audio: a web address, or rf-file:{Id}
		public string Url { get; set; } = string.Empty;

		//	Whether it is a one-shot effect rather than a loop
		public bool Effect { get; set; }

		//	The volume, 0 to 100
		public int Volume { get; set; } = 80;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A shop of a campaign (a merchant, a blacksmith, a temple): the masters stock it with items of the compendium or
	///	their own and a price multiplier (PricePercent: 100 = list price); the players buy while it is open, the coins
	///	come off their character's purse and the item goes to their inventory.
	///	</summary>
	public class CampaignShop
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The account that wrote it
		public string AuthorId { get; set; } = string.Empty;

		//	The Italian name
		public string NameIt { get; set; } = string.Empty;

		//	The English name
		public string NameEn { get; set; } = string.Empty;

		//	The Italian description
		public string DescriptionIt { get; set; } = string.Empty;

		//	The English description
		public string DescriptionEn { get; set; } = string.Empty;

		//	The price multiplier, as a percentage of the list price
		public int PricePercent { get; set; } = 100;

		//	The faction it belongs to: its standing with the party moves the prices
		public Guid? FactionId { get; set; }

		//	The merchant who keeps it: an NPC shared with the campaign
		public Guid? NpcId { get; set; }

		//	Open: the players see it and buy (closed: behind the screen)
		public bool Open { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Its items (navigation)
		public ICollection<CampaignShopItem> Items { get; set; } = new List<CampaignShopItem>();
	}

	///	<summary>
	///	An item on sale: equipment or a magic item of the compendium (its name follows the reader's language), or a free
	///	entry with its own Name. PriceInCopper is the list price of one piece (before the shop's multiplier); Stock null:
	///	as many as wanted.
	///	</summary>
	public class CampaignShopItem
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The shop it belongs to
		public Guid ShopId { get; set; }

		//	The shop it belongs to (navigation)
		public CampaignShop Shop { get; set; } = null!;

		//	The equipment, when there is one
		public Guid? EquipmentId { get; set; }

		//	The magic item, when there is one
		public Guid? MagicItemId { get; set; }

		//	The name of a free entry
		public string Name { get; set; } = string.Empty;

		//	The standard list price of one piece in copper
		public int PriceInCopper { get; set; }

		//	The master's own list price for this shop, over the standard one (PriceInCopper); null: the standard
		public int? CustomPrice { get; set; }

		//	A discount on this item alone, in percent (0 to 90), after the shop's multiplier
		public int Discount { get; set; }

		//	How many are left; null for no limit
		public int? Stock { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A group of monsters the masters keep ready for the table (a goblin patrol: four goblins and their boss): placed on a
	///	map in one go. Entries: JSON of MonsterGroupEntry (the monster and how many).
	///	</summary>
	public class CampaignMonsterGroup
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The name of the group
		public string Name { get; set; } = string.Empty;

		//	The monsters of the group and how many (JSON of MonsterGroupEntry)
		public string Entries { get; set; } = "[]";

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	One step a master can take back on a map (MapUndo): what the tokens, the drawings, the terrain or the fog were
	///	before an edit of theirs, as JSON; the last ones of each master on each map are kept.
	///	</summary>
	public class CampaignMapEdit
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The map it belongs to
		public Guid MapId { get; set; }

		//	The master who made the edit
		public string UserId { get; set; } = string.Empty;

		//	What the edit was about (MapUndoKinds)
		public string Kind { get; set; } = string.Empty;

		//	What it was before, as JSON
		public string Payload { get; set; } = "{}";

		//	When the edit was made
		public DateTimeOffset At { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A token on a map, on a cell of the grid (X, Y from the top left), Size cells wide: a character of the table (its
	///	owner can move it), a monster, an NPC or a marker. Hidden tokens are seen by the masters only.
	///	</summary>
	public class CampaignToken
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The map it belongs to
		public Guid MapId { get; set; }

		//	The map it belongs to (navigation)
		public CampaignMap Map { get; set; } = null!;

		//	The name shown on the token
		public string Label { get; set; } = string.Empty;

		//	Its colour (CSS)
		public string Color { get; set; } = PlayerColors.Master;

		//	What it stands for
		public TokenKind Kind { get; set; } = TokenKind.Marker;

		//	The character, when there is one
		public Guid? CharacterId { get; set; }

		//	The monster, when there is one
		public Guid? MonsterId { get; set; }

		//	A copy of a character's token: a nonplayer character of its own (hit points, conditions) that uses the
		//	numbers of that character's sheet
		public Guid? SheetCharacterId { get; set; }

		//	The masters let the players see its hit points; the armour class a master set at the table (over the statblock)
		public bool ShowHp { get; set; }

		//	The armour class a master set at the table
		public int? ArmorClass { get; set; }

		//	The column of its top left cell
		public int X { get; set; }

		//	The row of its top left cell
		public int Y { get; set; }

		//	How many cells wide it is
		public int Size { get; set; } = 1;

		//	Whether only the masters see it
		public bool Hidden { get; set; }

		//	Height in feet (above the ground; below it burrowing or underwater) and how it moves: flying, climbing…
		public int Elevation { get; set; }

		//	How it moves
		public TokenMovement Movement { get; set; } = TokenMovement.Walk;

		//	Props under the other tokens (a chest, a cart)
		public TokenLayer Layer { get; set; } = TokenLayer.Tokens;

		//	The combatant of the map's encounter this token is; the conditions of a token outside any fight
		public Guid? CombatantId { get; set; }

		//	The conditions of a token outside any fight
		public List<string> Conditions { get; set; } = new();

		//	The players (user ids) a master lets move this token, besides the owner of its character
		public List<string> ControlledBy { get; set; } = new();

		//	Hit points of a token outside a fight (a monster placed by hand); in a fight its combatant's count
		public int? Hp { get; set; }

		//	The maximum hit points of a token outside a fight
		public int? MaxHp { get; set; }

		//	Temporary hit points of a token (outside a fight, or of a monster in it: its combatant keeps them too)
		public int? TempHp { get; set; }

		//	An object (Kind Prop): what it is, how it is, whether the players open and close it themselves
		public PropType? PropType { get; set; }

		//	The picture of the token, from an account's images (UserImage); a character shows its portrait
		public Guid? ImageId { get; set; }

		//	The state of an object (open, closed, locked…)
		public PropState PropState { get; set; } = PropState.Closed;

		//	Whether the players open and close it themselves
		public bool PlayersInteract { get; set; }

		//	Put on the map by the guide of the tutorial campaign for a while (its hero and an ally), taken away with it
		public bool IsTutorialDemo { get; set; }

		//	What it carries (JSON of TokenGear): a creature's loot, the item lying on a dropped-item token, the statblock
		//	attacks it lost with its weapon
		public string Gear { get; set; } = "{}";

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A session of the campaign, numbered in order: its date, status, the plan the players read beforehand, the recap
	///	afterwards and the notes of the masters (never sent to the players).
	///	</summary>
	public class CampaignSession
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The number of the session, in order
		public int Number { get; set; }

		//	The title
		public string Title { get; set; } = string.Empty;

		//	When it is planned
		public DateTimeOffset? ScheduledAt { get; set; }

		//	Planned, played or cancelled
		public CampaignSessionStatus Status { get; set; } = CampaignSessionStatus.Planned;

		//	Markdown
		public string Plan { get; set; } = string.Empty;

		//	What happened (Markdown)
		public string Recap { get; set; } = string.Empty;

		//	The notes of the masters (Markdown), never sent to the players
		public string MasterNotes { get; set; } = string.Empty;

		//	The account that last changed it
		public string UpdatedById { get; set; } = string.Empty;

		//	The reminders already sent for its date (SessionReminders)
		public SessionReminders Reminded { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A highlight of a session: a picture of the map as the table saw it (a WebP or JPEG data URL, already reduced by the
	///	browser) with a small thumbnail for lists, and an optional caption. Kept with the session and told again in the
	///	recap of the next one. Lists never load Image: it is served by its own endpoint.
	///	</summary>
	public class CampaignSessionSnapshot
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The session it belongs to
		public Guid SessionId { get; set; }

		//	The session it belongs to (navigation)
		public CampaignSession Session { get; set; } = null!;

		//	The account that wrote it
		public string AuthorId { get; set; } = string.Empty;

		//	The caption
		public string Caption { get; set; } = string.Empty;

		//	The name of the map it was taken of
		public string MapName { get; set; } = string.Empty;

		//	The picture, as a data URL
		public string Image { get; set; } = string.Empty;

		//	The thumbnail, as a data URL
		public string Thumb { get; set; } = string.Empty;

		//	The width of the picture in pixels
		public int Width { get; set; }

		//	The height of the picture in pixels
		public int Height { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A roll of the shared dice log: made on the campaign page (rolled by the server) or on a character sheet. Dice is
	///	the JSON of the dice (sides, value, dropped). Only the last SessionRules.MaxRolls of a campaign are kept.
	///	</summary>
	public class CampaignRoll
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The account that rolled
		public string UserId { get; set; } = string.Empty;

		//	The character, when there is one
		public Guid? CharacterId { get; set; }

		//	The name of the character at the time
		public string? CharacterName { get; set; }

		//	Name and colour shown for the roll, kept as they were when it was made (they survive the account)
		public string Roller { get; set; } = string.Empty;

		//	The colour shown for the roll
		public string Color { get; set; } = PlayerColors.Master;

		//	What the roll is for
		public string Label { get; set; } = string.Empty;

		//	The dice rolled, as written
		public string Expression { get; set; } = string.Empty;

		//	The dice and their results (JSON of the dice: sides, value, dropped)
		public string Dice { get; set; } = "[]";

		//	The modifier added to the dice
		public int Modifier { get; set; }

		//	The total
		public int Total { get; set; }

		//	A short note shown with the roll
		public string? Note { get; set; }

		//	Whether it was rolled behind the screen
		public bool Hidden { get; set; }

		//	Made with the advantage of an Inspiration token, which it spent
		public bool Inspired { get; set; }

		//	The damage a hit of this roll dealt to its target (after the target's defenses), and whether that hit took the target to 0 hit points
		public int? Damage { get; set; }

		//	Whether that hit took the target to 0 hit points
		public bool FinishingBlow { get; set; }

		//	The coin that shows this roll instead of its die (a CoinFace): the risk of a magic item; null for any other roll
		public int? Coin { get; set; }

		//	A roll on a random table: the result is the note (no reference: the table may go, the roll stays)
		public Guid? RandomTableId { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	An encounter prepared (and then run) by the masters and co-masters: the combatants with initiative, hit points and
	///	conditions (JSON of EncounterCombatant), the characters it is balanced for, round and turn. Shown makes an
	///	encounter under way visible to the players.
	///	</summary>
	public class CampaignEncounter
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The name of the encounter
		public string Name { get; set; } = string.Empty;

		//	The notes of the masters (Markdown)
		public string Notes { get; set; } = string.Empty;

		//	Planned, under way or over
		public EncounterStatus Status { get; set; } = EncounterStatus.Planned;

		//	The round, 0 before the first
		public int Round { get; set; }
		//	The combatant whose turn it is
		public Guid? CurrentId { get; set; }

		//	Whether the players see it
		public bool Shown { get; set; }

		//	The players see how hurt the enemies are in the initiative bar of the table (a master's choice; off at first)
		public bool ShowHealth { get; set; }

		//	JSON array of EncounterCombatant
		public string Combatants { get; set; } = "[]";

		//	The map it is fought on: the combatants' starting cells are on it
		public Guid? MapId { get; set; }

		//	The characters it is balanced for
		public List<Guid> PartyIds { get; set; } = new();

		//	Grows at every save, so that an older copy cannot overwrite a newer one
		public int Version { get; set; } = 1;

		//	The account that created it
		public string CreatedById { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	An account playing the campaign, with its role (unique per campaign and account).
	///	</summary>
	public class CampaignMember
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The account
		public string UserId { get; set; } = string.Empty;

		//	Its role
		public CampaignRole Role { get; set; } = CampaignRole.Player;

		//	When it joined
		public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Colour of the person's rolls (PlayerColors.Palette); a master is shown in orange whatever this says
		public string? Color { get; set; }
	}

	///	<summary>
	///	An invitation to an account, with the role it will have; it becomes a member when the person accepts.
	///	</summary>
	public class CampaignInvite
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The account invited
		public string UserId { get; set; } = string.Empty;

		//	The role it will have
		public CampaignRole Role { get; set; } = CampaignRole.Player;

		//	The account that invited it
		public string InvitedById { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A file of the Obsidian vault of a campaign, uploaded by its masters for their own notes: a note (Markdown, its text)
	///	or a picture the notes show (its bytes). Path is the file's place in the vault ("NPC/Strahd.md").
	///	</summary>
	public class CampaignVaultFile
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The place of the file in the vault ("NPC/Strahd.md")
		public string Path { get; set; } = string.Empty;

		//	Whether it is a note rather than a picture
		public bool IsNote { get; set; }

		//	The text of a note
		public string? Text { get; set; }

		//	The bytes of a picture
		public byte[]? Data { get; set; }

		//	The content type of a picture
		public string ContentType { get; set; } = string.Empty;

		//	The size in bytes
		public int Size { get; set; }

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A link a master gives to another device (a TV, a tablet at the table) to show the table screen without signing in.
	///	Only the hash of its key is kept; it works until revoked, or until the table is closed.
	///	</summary>
	public class TableScreenLink
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The SHA-256 of the key, in hex
		public string KeyHash { get; set; } = string.Empty;

		//	The account that created it
		public string CreatedById { get; set; } = string.Empty;

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>A character taking part in a campaign: who added it and when, and whether it is active at the table.</summary>
	public class CampaignCharacter
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The character it belongs to
		public Guid CharacterId { get; set; }

		//	The character it belongs to (navigation)
		public Character Character { get; set; } = null!;

		//	The account that brought it
		public string AddedById { get; set; } = string.Empty;

		//	When it was brought
		public DateTimeOffset AddedAt { get; set; } = DateTimeOffset.UtcNow;

		//	An inactive character stays at the table but sits out: it is not counted in the party of new encounters
		public bool Inactive { get; set; }
	}

	///	<summary>
	///	A note of the campaign: private (its author only), for the masters, or a page of the shared journal.
	///	</summary>
	public class CampaignNote
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	Who reads the note: its author, the masters, or the whole table
		public CampaignNoteKind Kind { get; set; } = CampaignNoteKind.Journal;

		//	The account that wrote it
		public string AuthorId { get; set; } = string.Empty;

		//	The title
		public string Title { get; set; } = string.Empty;

		//	Markdown
		public string Body { get; set; } = string.Empty;

		//	The masters' secrets of a journal page (Markdown): only who runs the table reads and writes them
		public string? Secret { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A Homebrew entry shared with the campaign (any kind: species, class, feat, spell…). Once approved, every member
	///	sees it in the compendium and in character creation, as if it were shared with them.
	///	</summary>
	public class CampaignContent
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The Homebrew entry
		public Guid EntityId { get; set; }

		//	The account that shared it
		public string SharedById { get; set; } = string.Empty;

		//	Pending or approved
		public CampaignContentStatus Status { get; set; } = CampaignContentStatus.Pending;

		//	The master or co-master who reviewed it
		public string? ReviewedById { get; set; }

		//	Switched on with a collection of Homebrew (switched off with it as a block)
		public Guid? CollectionId { get; set; }

		//	Chosen by a master for a collection: in the characters of the campaign this entry takes the place of the Base
		//	entry of the same kind, edition and name (in the choices of the wizard and in the links)
		public bool ReplacesBase { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
