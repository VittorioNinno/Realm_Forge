using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A card of the investigation board as the reader sees it. Title is the current name of what it stands for (an NPC,
	///	a handout, a note) in the reader's language; Missing: that is gone (shown to the masters only, to take it off).
	///	</summary>
	public record BoardCardDto(Guid Id, BoardCardKind Kind, Guid? RefId, string Title, string Body, int X, int Y, bool Hidden,
		bool CanEdit, bool Missing, string Author);

	public record BoardStringDto(Guid Id, Guid FromCardId, Guid ToCardId, string Label, BoardStringColor Color, bool Hidden, bool CanEdit);

	//	Something of the campaign a card may stand for, as the reader may pick it
	public record BoardChoiceDto(BoardCardKind Kind, Guid Id, string Name);

	///	<summary>
	///	The investigation board of a campaign as the reader sees it: the cards and strings, what may be pinned, and the
	///	revision of the board (the long poll waits for a different one).
	///	</summary>
	public record CampaignBoardDto(long Revision, List<BoardCardDto> Cards, List<BoardStringDto> Strings, List<BoardChoiceDto> Choices, bool RunsTheTable);

	public class SaveBoardCardDto
	{
		public BoardCardKind Kind { get; set; } = BoardCardKind.Clue;
		public Guid? RefId { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Body { get; set; } = string.Empty;
		public int X { get; set; }
		public int Y { get; set; }
		public bool Hidden { get; set; }
	}

	public class MoveBoardCardDto
	{
		public int X { get; set; }
		public int Y { get; set; }
	}

	public class SaveBoardStringDto
	{
		public Guid FromCardId { get; set; }
		public Guid ToCardId { get; set; }
		public string Label { get; set; } = string.Empty;
		public BoardStringColor Color { get; set; } = BoardStringColor.Red;
		public bool Hidden { get; set; }
	}

	//	The answer to a change: the board's revision after it, and the card or string made
	public record BoardChangeDto(long Revision, Guid? Id);
}
