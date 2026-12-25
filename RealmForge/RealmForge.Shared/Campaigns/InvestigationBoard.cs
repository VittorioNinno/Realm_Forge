namespace RealmForge.Shared.Campaigns;

///	<summary>
///	What a card of the investigation board stands for: a free clue, an NPC shared with the campaign, a handout, a place
///	written by hand or a page of the campaign's notes
///	</summary>
public enum BoardCardKind
{
	Clue = 0,
	Npc = 1,
	Handout = 2,
	Location = 3,
	Note = 4
}

///	<summary>
///	The colours a string between two cards may take (a fixed set: the board never takes a colour from the request)
///	</summary>
public enum BoardStringColor
{
	Red = 0,
	Orange = 1,
	Yellow = 2,
	Green = 3,
	Blue = 4,
	Purple = 5
}

///	<summary>
///	Who looks at the board and what of the campaign they may see: whether they run the table, and the NPCs, handouts and
///	notes open to them (a player: the NPCs approved for the campaign, the revealed handouts, the journal pages).
///	</summary>
public sealed record BoardSight(
	bool Runs,
	string UserId,
	IReadOnlySet<Guid> Npcs,
	IReadOnlySet<Guid> Handouts,
	IReadOnlySet<Guid> Notes);

///	<summary>
///	A card as the rules need it: what it stands for, whether the masters keep it to themselves and who pinned it
///	</summary>
public sealed record BoardCardFacts(Guid Id, BoardCardKind Kind, Guid? RefId, bool Hidden, string CreatedById);

///	<summary>
///	A string as the rules need it: its ends, whether it is secret and who tied it
///	</summary>
public sealed record BoardStringFacts(Guid Id, Guid FromCardId, Guid ToCardId, bool Hidden, string CreatedById);

///	<summary>
///	The rules of the investigation board of a campaign: a shared corkboard where the masters and the players pin cards
///	(NPCs, revealed handouts, places, clues, notes), drag them around and tie them with coloured, labelled strings. A
///	player never sees a card the masters keep hidden, nor one that stands for something they may not see (a handout not
///	revealed, an NPC not approved for the campaign, a note for the masters); a string shows only when both its cards do.
///	</summary>
public static class InvestigationBoard
{
	//	The size of the board, in its own units (pixels at 100% zoom), and of a card on it
	public const int Width = 2400;

	//	The height of the board
	public const int Height = 1600;

	//	The width of a card
	public const int CardWidth = 176;

	//	The height of a card
	public const int CardHeight = 96;

	//	The most cards a board holds
	public const int MaxCards = 150;

	//	The most strings a board holds
	public const int MaxStrings = 300;

	//	The longest title of a card
	public const int MaxTitle = 80;

	//	The longest text of a card
	public const int MaxBody = 500;

	//	The longest label of a string
	public const int MaxLabel = 40;

	//	The kinds that stand for something of the campaign (and need its id); the others are written by hand
	public static bool HasReference(BoardCardKind kind) => kind is BoardCardKind.Npc or BoardCardKind.Handout or BoardCardKind.Note;

	//	A position on the board: a card stays whole inside it
	public static (int X, int Y) Clamp(double x, double y)
	{
		static int Fit(double value, int most) => double.IsFinite(value) ? (int)Math.Round(Math.Clamp(value, 0, most)) : 0;
		return (Fit(x, Width - CardWidth), Fit(y, Height - CardHeight));
	}

	//	Where a new card lands: the first place, row by row from the top left corner, that no card covers even in part
	//	(the top left corner when the board is crowded)
	public static (int X, int Y) FreeSpot(IEnumerable<(int X, int Y)> taken)
	{
		const int Gap = 24;
		var cards = taken.ToList();
		for (var y = Gap; y + CardHeight <= Height; y += CardHeight + Gap)
		{
			for (var x = Gap; x + CardWidth <= Width; x += CardWidth + Gap)
			{
				if (cards.All(c => Math.Abs(c.X - x) >= CardWidth + Gap / 2 || Math.Abs(c.Y - y) >= CardHeight + Gap / 2))
				{
					return (x, y);
				}
			}
		}
		return (Gap, Gap);
	}

	//	The centre of a card at a position: where its strings are tied
	public static (int X, int Y) Centre(int x, int y) => (x + CardWidth / 2, y + CardHeight / 2);

	//	Whether whoever looks may see a card: the masters see every card; a player neither the hidden ones nor those
	//	standing for something kept from them
	public static bool CanSee(BoardCardFacts card, BoardSight sight)
	{
		if (sight.Runs)
		{
			return true;
		}
		if (card.Hidden)
		{
			return false;
		}
		return card.Kind switch
		{
			BoardCardKind.Npc => card.RefId is { } npc && sight.Npcs.Contains(npc),
			BoardCardKind.Handout => card.RefId is { } handout && sight.Handouts.Contains(handout),
			BoardCardKind.Note => card.RefId is { } note && sight.Notes.Contains(note),
			_ => true
		};
	}

	//	Whether a string shows: both its cards in sight, and (for a player) not one the masters keep secret
	public static bool CanSee(BoardStringFacts thread, IReadOnlySet<Guid> visibleCards, BoardSight sight) =>
		(sight.Runs || !thread.Hidden) && visibleCards.Contains(thread.FromCardId) && visibleCards.Contains(thread.ToCardId);

	//	Who changes the words of a card or a string, or takes it off the board: the masters, and whoever pinned or tied it
	//	(a player never one the masters hid). Moving a card is open to anyone who sees it: the board is the group's.
	public static bool CanEdit(string createdById, bool hidden, BoardSight sight) =>
		sight.Runs || (!hidden && createdById == sight.UserId);

	//	The cards and strings a reader sees, in the order given
	public static (List<BoardCardFacts> Cards, List<BoardStringFacts> Strings) Visible(
		IEnumerable<BoardCardFacts> cards, IEnumerable<BoardStringFacts> strings, BoardSight sight)
	{
		var shown = cards.Where(c => CanSee(c, sight)).ToList();
		var ids = shown.Select(c => c.Id).ToHashSet();
		return (shown, strings.Where(s => CanSee(s, ids, sight)).ToList());
	}

	//	Why a new card cannot be pinned (null: it can): a kind the board does not know, a missing or unseen reference, a
	//	handwritten card without a title, texts too long, a hidden card from a player
	public static string? ValidateCard(BoardCardKind kind, Guid? refId, string? title, string? body, bool hidden, BoardSight sight)
	{
		if (!Enum.IsDefined(kind))
		{
			return "kind";
		}
		if (HasReference(kind))
		{
			var open = kind switch
			{
				BoardCardKind.Npc => sight.Npcs,
				BoardCardKind.Handout => sight.Handouts,
				_ => sight.Notes
			};
			if (refId is not { } id || !open.Contains(id))
			{
				return "reference";
			}
		}
		else if (string.IsNullOrWhiteSpace(title))
		{
			return "title";
		}
		var words = ValidateTexts(title, body);
		if (words is not null)
		{
			return words;
		}
		return hidden && !sight.Runs ? "hidden" : null;
	}

	//	Why the words of a card cannot be kept (null: they can)
	public static string? ValidateTexts(string? title, string? body) =>
		(title ?? string.Empty).Trim().Length > MaxTitle ? "title" : (body ?? string.Empty).Trim().Length > MaxBody ? "body" : null;

	//	Why a string cannot be tied (null: it can): the same card twice, a card not on the board for the reader, a colour
	//	not of the set, a label too long, a secret string from a player, two cards already tied
	public static string? ValidateString(Guid from, Guid to, string? label, BoardStringColor color, bool hidden,
		IReadOnlySet<Guid> visibleCards, IEnumerable<(Guid From, Guid To)> tied, BoardSight sight)
	{
		if (from == to || !visibleCards.Contains(from) || !visibleCards.Contains(to))
		{
			return "ends";
		}
		if (!Enum.IsDefined(color))
		{
			return "color";
		}
		if ((label ?? string.Empty).Trim().Length > MaxLabel)
		{
			return "label";
		}
		if (hidden && !sight.Runs)
		{
			return "hidden";
		}
		return tied.Any(t => (t.From == from && t.To == to) || (t.From == to && t.To == from)) ? "tied" : null;
	}

	//	A text trimmed and cut to its length
	public static string Cut(string? text, int most)
	{
		var trimmed = (text ?? string.Empty).Trim();
		return trimmed.Length > most ? trimmed[..most] : trimmed;
	}
}
