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

	public class SaveCampaignSessionDto
	{
		public string Title { get; set; } = string.Empty;
		public DateTimeOffset? ScheduledAt { get; set; }
		public CampaignSessionStatus Status { get; set; } = CampaignSessionStatus.Planned;
		public string Plan { get; set; } = string.Empty;
		public string Recap { get; set; } = string.Empty;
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
		bool FinishingBlow = false);

	///	<summary>
	///	A new roll. With Expression and no Dice the server rolls it (the shared roller of the campaign page); a roll made on
	///	a character sheet sends its dice, modifier and total, with the character it was made for.
	///	</summary>
	public class NewCampaignRollDto
	{
		public string? Label { get; set; }
		public string? Expression { get; set; }
		public Guid? CharacterId { get; set; }
		public List<RollDieDto>? Dice { get; set; }
		public int Modifier { get; set; }
		public int? Total { get; set; }
		public string? Note { get; set; }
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
		public string Image { get; set; } = string.Empty;
		public string Thumb { get; set; } = string.Empty;
		public int Width { get; set; }
		public int Height { get; set; }
		public string? Caption { get; set; }
		public string? MapName { get; set; }
	}

	public class SaveSnapshotCaptionDto
	{
		public string? Caption { get; set; }
	}
}
