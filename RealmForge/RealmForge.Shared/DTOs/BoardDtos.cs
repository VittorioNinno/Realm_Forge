using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A card of the investigation board as the reader sees it. Title is the current name of what it stands for (an NPC,
	///	a handout, a note) in the reader's language; Missing: that is gone (shown to the masters only, to take it off).
	///	</summary>
	public record BoardCardDto(Guid Id, BoardCardKind Kind, Guid? RefId, string Title, string Body, int X, int Y, bool Hidden,
		bool CanEdit, bool Missing, string Author);

	///	<summary>
	///	A string of the investigation board between two cards: its label, colour, whether only the masters see it, and whether the
	///	reader can change it.
	///	</summary>
	public record BoardStringDto(Guid Id, Guid FromCardId, Guid ToCardId, string Label, BoardStringColor Color, bool Hidden, bool CanEdit);

	///	<summary>
	///	Something of the campaign a card may stand for, as the reader may pick it
	///	</summary>
	public record BoardChoiceDto(BoardCardKind Kind, Guid Id, string Name);

	///	<summary>
	///	The investigation board of a campaign as the reader sees it: the cards and strings, what may be pinned, and the
	///	revision of the board (the long poll waits for a different one).
	///	</summary>
	public record CampaignBoardDto(long Revision, List<BoardCardDto> Cards, List<BoardStringDto> Strings, List<BoardChoiceDto> Choices, bool RunsTheTable);

	///	<summary>
	///	A card of the investigation board as it is created or changed: what it stands for, its texts and its position.
	///	</summary>
	public class SaveBoardCardDto
	{
		//	What the card stands for: a clue, an NPC, a handout, a place or a note
		public BoardCardKind Kind { get; set; } = BoardCardKind.Clue;

		//	The id of what it stands for; null for a clue written on the card
		public Guid? RefId { get; set; }

		//	The title of a clue
		public string Title { get; set; } = string.Empty;

		//	The text of the card
		public string Body { get; set; } = string.Empty;

		//	The left edge on the board
		public int X { get; set; }

		//	The top edge on the board
		public int Y { get; set; }

		//	Whether only the masters see it
		public bool Hidden { get; set; }
	}

	///	<summary>The new position of a card dragged on the board.</summary>
	public class MoveBoardCardDto
	{
		//	The new left edge
		public int X { get; set; }

		//	The new top edge
		public int Y { get; set; }
	}

	///	<summary>
	///	A string between two cards as it is created or changed: its ends, label, colour and whether it is hidden from the players.
	///	</summary>
	public class SaveBoardStringDto
	{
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
	}

	///	<summary>
	///	The answer to a change: the board's revision after it, and the card or string made
	///	</summary>
	public record BoardChangeDto(long Revision, Guid? Id);
}
