using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A session of the campaign: number, title, date, status, the plan (what the players should know beforehand), the
	///	recap and, for masters and co-masters only, their notes (null for the players).
	///	</summary>
	public record CampaignSessionDto(
		Guid Id,
		int Number,
		string Title,
		DateTimeOffset? ScheduledAt,
		CampaignSessionStatus Status,
		string Plan,
		string Recap,
		string? MasterNotes,
		string UpdatedBy,
		DateTimeOffset UpdatedAt,
		bool CanEdit);

	///	<summary>The Discord channel told about the sessions, as the masters see it: the address itself is never sent back.</summary>
	public record DiscordChannelDto(bool Connected, LanguageCode Language);

	///	<summary>The webhook of the Discord channel to tell about the sessions (null keeps the one saved) and the language of its messages.</summary>
	public class SaveDiscordChannelDto
	{
		//	The address of the webhook
		public string? Url { get; set; }

		//	The language of the messages
		public LanguageCode Language { get; set; } = LanguageCode.It;
	}

	///	<summary>A session as it is created or changed: title, date, status, plan and recap.</summary>
	public class SaveCampaignSessionDto
	{
		//	The title
		public string Title { get; set; } = string.Empty;

		//	When the session is planned; null when not yet set
		public DateTimeOffset? ScheduledAt { get; set; }

		//	Planned, played or cancelled
		public CampaignSessionStatus Status { get; set; } = CampaignSessionStatus.Planned;

		//	What the players should know beforehand (Markdown)
		public string Plan { get; set; } = string.Empty;

		//	What happened (Markdown)
		public string Recap { get; set; } = string.Empty;

		//	The notes of the masters (Markdown), never shown to the players
		public string MasterNotes { get; set; } = string.Empty;
	}

	///	<summary>
	///	A draft recap of a session for its masters, written from what happened at the table between From and To (the rolls
	///	everyone saw, the fights, the treasure, the journal): Markdown to review and add to the recap.
	///	</summary>
	public record SessionSummaryDto(string Markdown, DateTimeOffset From, DateTimeOffset To, int Rolls, int Encounters);

	///	<summary>
	///	A die of a shared roll (Dropped: left out by advantage, disadvantage or keep).
	///	</summary>
	public record RollDieDto(int Sides, int Value, bool Dropped = false);

	///	<summary>
	///	A roll in the dice log of the campaign: the name it is shown with (the character it was made for, "Master" for
	///	a master rolling as such, the nickname of a player without a character) in the colour of the person who rolled,
	///	what for, the dice and the total. Name and colour are kept as they were at the time of the roll. Hidden rolls are
	///	seen only by the masters and by whoever rolled them.
	///	</summary>
	public record CampaignRollDto(
		Guid Id,
		string Roller,
		string Color,
		bool IsCharacter,
		string Label,
		string Expression,
		List<RollDieDto> Dice,
		int Modifier,
		int Total,
		string? Note,
		bool Hidden,
		bool IsMine,
		DateTimeOffset CreatedAt,
		bool Removed = false,

		//	Made by a master or co-master of the table (the "Master" filter)
		bool ByMaster = false,

		//	A roll on a random table: the note is its result, rolling again rolls the table again
		Guid? TableId = null,

		//	Made with the advantage of an Inspiration token, which it spent
		bool Inspired = false,

		//	The damage the hit dealt (attacks and spells the table resolved), and whether it was the finishing blow: the hit that took the target to 0 hit points
		int? Damage = null,
		bool FinishingBlow = false,

		//	The coin tossed for the risk of a magic item: everyone sees it in place of the die
		CoinFace? Coin = null);

	///	<summary>A risk the master rolls in secret for a character: the server rolls it, only the masters read it.</summary>
	public class NewSecretRiskDto
	{
		//	What the risk is of ("Augury · Risk")
		public string? Label { get; set; }

		//	The character that takes it
		public Guid CharacterId { get; set; }

		//	The chance out of 100, and what the master reads when it comes true and when it does not
		public int Chance { get; set; }
		public string? Broken { get; set; }
		public string? Calm { get; set; }
	}

	///	<summary>
	///	A new roll. With Expression and no Dice the server rolls it (the shared roller of the campaign page); a roll made on
	///	a character sheet sends its dice, modifier and total, with the character it was made for.
	///	</summary>
	public class NewCampaignRollDto
	{
		//	What the roll is for ("Stealth", "Longsword")
		public string? Label { get; set; }

		//	The dice to roll, when the server rolls them ("2d20kh1+5")
		public string? Expression { get; set; }

		//	The character the roll was made for
		public Guid? CharacterId { get; set; }

		//	The dice already rolled, when the sheet rolled them
		public List<RollDieDto>? Dice { get; set; }

		//	The coin that shows the roll, for the risk of a magic item
		public CoinFace? Coin { get; set; }

		//	The modifier added to the dice
		public int Modifier { get; set; }

		//	The total, when the sheet rolled it
		public int? Total { get; set; }

		//	A short note shown with the roll
		public string? Note { get; set; }

		//	Whether only the masters and whoever rolled it see it (a roll behind the screen)
		public bool Hidden { get; set; }
	}
}

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A snapshot of the map kept with a session (no picture: the thumbnail and the file are fetched by id). Caption may be
	///	empty. CanEdit: the caption can be changed and the snapshot removed by whoever asks.
	///	</summary>
	public record SessionSnapshotDto(
		Guid Id,
		Guid SessionId,
		string Caption,
		string MapName,
		int Width,
		int Height,
		string Author,
		DateTimeOffset CreatedAt,
		bool Mine,
		bool CanEdit);

	///	<summary>
	///	A new snapshot: the picture and its thumbnail as WebP or JPEG data URLs, already reduced by the browser.
	///	</summary>
	public class NewSessionSnapshotDto
	{
		//	The picture, as a data URL
		public string Image { get; set; } = string.Empty;

		//	The thumbnail, as a data URL
		public string Thumb { get; set; } = string.Empty;

		//	The width of the picture in pixels
		public int Width { get; set; }

		//	The height of the picture in pixels
		public int Height { get; set; }

		//	The caption
		public string? Caption { get; set; }

		//	The name of the map it was taken of
		public string? MapName { get; set; }
	}

	///	<summary>The caption of a snapshot of the table.</summary>
	public class SaveSnapshotCaptionDto
	{
		//	The new caption; null or empty to clear it
		public string? Caption { get; set; }
	}
}
