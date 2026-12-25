using RealmForge.Shared.Campaigns;
using Xunit;

namespace RealmForge.Tests
{
	///	<summary>
	///	Tests of the investigation board: what the players do not see, who edits what, and the checks on a card before it is saved.
	///	</summary>
	public class InvestigationBoardTests
	{
		private static readonly Guid SharedNpc = Guid.NewGuid();
		private static readonly Guid SecretNpc = Guid.NewGuid();
		private static readonly Guid Revealed = Guid.NewGuid();
		private static readonly Guid Unrevealed = Guid.NewGuid();
		private static readonly Guid Journal = Guid.NewGuid();
		private static readonly Guid MastersNote = Guid.NewGuid();

		//	A master sees everything of the campaign; a player the approved NPC, the revealed handout and the journal page
		private static BoardSight Master() => new(true, "master",
			new HashSet<Guid> { SharedNpc, SecretNpc }, new HashSet<Guid> { Revealed, Unrevealed }, new HashSet<Guid> { Journal, MastersNote });

		private static BoardSight Player(string id = "player") => new(false, id,
			new HashSet<Guid> { SharedNpc }, new HashSet<Guid> { Revealed }, new HashSet<Guid> { Journal });

		private static BoardCardFacts Card(BoardCardKind kind, Guid? refId = null, bool hidden = false, string by = "master") =>
			new(Guid.NewGuid(), kind, refId, hidden, by);

		///	<summary>Checks that Player does not see an unrevealed handout.</summary>
		[Fact]
		public void Player_DoesNotSeeAnUnrevealedHandout()
		{
			var card = Card(BoardCardKind.Handout, Unrevealed);
			Assert.False(InvestigationBoard.CanSee(card, Player()));
			Assert.True(InvestigationBoard.CanSee(card, Master()));
			Assert.True(InvestigationBoard.CanSee(Card(BoardCardKind.Handout, Revealed), Player()));
		}

		///	<summary>Checks that Player does not see master only npcs notes or hidden cards.</summary>
		[Fact]
		public void Player_DoesNotSeeMasterOnlyNpcsNotesOrHiddenCards()
		{
			var player = Player();
			Assert.False(InvestigationBoard.CanSee(Card(BoardCardKind.Npc, SecretNpc), player));
			Assert.True(InvestigationBoard.CanSee(Card(BoardCardKind.Npc, SharedNpc), player));
			Assert.False(InvestigationBoard.CanSee(Card(BoardCardKind.Note, MastersNote), player));
			Assert.True(InvestigationBoard.CanSee(Card(BoardCardKind.Note, Journal), player));
			//	Hidden by the masters: whatever it is, even a handwritten clue
			Assert.False(InvestigationBoard.CanSee(Card(BoardCardKind.Clue, hidden: true), player));
			Assert.False(InvestigationBoard.CanSee(Card(BoardCardKind.Npc, SharedNpc, hidden: true), player));
			Assert.True(InvestigationBoard.CanSee(Card(BoardCardKind.Location), player));
		}

		///	<summary>Checks that Player does not see a card without its reference.</summary>
		[Fact]
		public void Player_DoesNotSeeACardWithoutItsReference()
		{
			Assert.False(InvestigationBoard.CanSee(Card(BoardCardKind.Handout), Player()));
			Assert.False(InvestigationBoard.CanSee(Card(BoardCardKind.Npc, Guid.NewGuid()), Player()));
		}

		///	<summary>Checks that Visible drops the strings of cards kept from the player.</summary>
		[Fact]
		public void Visible_DropsTheStringsOfCardsKeptFromThePlayer()
		{
			var clue = Card(BoardCardKind.Clue);
			var npc = Card(BoardCardKind.Npc, SharedNpc);
			var secret = Card(BoardCardKind.Handout, Unrevealed);
			var strings = new[]
			{
				new BoardStringFacts(Guid.NewGuid(), clue.Id, npc.Id, false, "master"),
				new BoardStringFacts(Guid.NewGuid(), clue.Id, secret.Id, false, "master"),
				new BoardStringFacts(Guid.NewGuid(), npc.Id, clue.Id, true, "master")
			};

			var (cards, threads) = InvestigationBoard.Visible(new[] { clue, npc, secret }, strings, Player());
			Assert.Equal(new[] { clue.Id, npc.Id }, cards.Select(c => c.Id));
			Assert.Equal(strings[0].Id, Assert.Single(threads).Id);

			var (all, allThreads) = InvestigationBoard.Visible(new[] { clue, npc, secret }, strings, Master());
			Assert.Equal(3, all.Count);
			Assert.Equal(3, allThreads.Count);
		}

		///	<summary>Checks that CanEdit masters anything players their own.</summary>
		[Fact]
		public void CanEdit_MastersAnythingPlayersTheirOwn()
		{
			Assert.True(InvestigationBoard.CanEdit("someone", false, Master()));
			Assert.True(InvestigationBoard.CanEdit("someone", true, Master()));
			Assert.True(InvestigationBoard.CanEdit("player", false, Player()));
			Assert.False(InvestigationBoard.CanEdit("other", false, Player()));
			Assert.False(InvestigationBoard.CanEdit("player", true, Player()));
		}

		///	<summary>Checks that ValidateCard references must be open to who pins.</summary>
		[Fact]
		public void ValidateCard_ReferencesMustBeOpenToWhoPins()
		{
			Assert.Equal("reference", InvestigationBoard.ValidateCard(BoardCardKind.Handout, Unrevealed, null, null, false, Player()));
			Assert.Equal("reference", InvestigationBoard.ValidateCard(BoardCardKind.Npc, SecretNpc, null, null, false, Player()));
			Assert.Equal("reference", InvestigationBoard.ValidateCard(BoardCardKind.Note, null, "x", null, false, Player()));
			Assert.Null(InvestigationBoard.ValidateCard(BoardCardKind.Handout, Revealed, null, null, false, Player()));
			Assert.Null(InvestigationBoard.ValidateCard(BoardCardKind.Handout, Unrevealed, null, null, true, Master()));
		}

		///	<summary>Checks that ValidateCard handwritten cards need a title within limits.</summary>
		[Fact]
		public void ValidateCard_HandwrittenCardsNeedATitleWithinLimits()
		{
			Assert.Equal("title", InvestigationBoard.ValidateCard(BoardCardKind.Clue, null, "  ", null, false, Player()));
			Assert.Equal("title", InvestigationBoard.ValidateCard(BoardCardKind.Location, null, new string('a', InvestigationBoard.MaxTitle + 1), null, false, Player()));
			Assert.Equal("body", InvestigationBoard.ValidateCard(BoardCardKind.Clue, null, "Boot prints", new string('a', InvestigationBoard.MaxBody + 1), false, Player()));
			Assert.Equal("kind", InvestigationBoard.ValidateCard((BoardCardKind)99, null, "x", null, false, Master()));
			Assert.Null(InvestigationBoard.ValidateCard(BoardCardKind.Location, null, "The old mill", "Smoke at night", false, Player()));
		}

		///	<summary>Checks that ValidateCard only masters hide cards.</summary>
		[Fact]
		public void ValidateCard_OnlyMastersHideCards()
		{
			Assert.Equal("hidden", InvestigationBoard.ValidateCard(BoardCardKind.Clue, null, "x", null, true, Player()));
			Assert.Null(InvestigationBoard.ValidateCard(BoardCardKind.Clue, null, "x", null, true, Master()));
		}

		///	<summary>Checks that ValidateString two visible cards once with a short label.</summary>
		[Fact]
		public void ValidateString_TwoVisibleCardsOnceWithAShortLabel()
		{
			var a = Guid.NewGuid();
			var b = Guid.NewGuid();
			var c = Guid.NewGuid();
			var visible = new HashSet<Guid> { a, b };
			var none = Array.Empty<(Guid, Guid)>();
			var player = Player();

			Assert.Null(InvestigationBoard.ValidateString(a, b, "sospetto", BoardStringColor.Red, false, visible, none, player));
			Assert.Equal("ends", InvestigationBoard.ValidateString(a, a, "x", BoardStringColor.Red, false, visible, none, player));
			Assert.Equal("ends", InvestigationBoard.ValidateString(a, c, "x", BoardStringColor.Red, false, visible, none, player));
			Assert.Equal("color", InvestigationBoard.ValidateString(a, b, "x", (BoardStringColor)42, false, visible, none, player));
			Assert.Equal("label", InvestigationBoard.ValidateString(a, b, new string('x', InvestigationBoard.MaxLabel + 1), BoardStringColor.Blue, false, visible, none, player));
			Assert.Equal("hidden", InvestigationBoard.ValidateString(a, b, "x", BoardStringColor.Blue, true, visible, none, player));
			Assert.Null(InvestigationBoard.ValidateString(a, b, "x", BoardStringColor.Blue, true, visible, none, Master()));
			//	Tied already, either way round
			Assert.Equal("tied", InvestigationBoard.ValidateString(a, b, "x", BoardStringColor.Green, false, visible, new[] { (b, a) }, player));
		}

		///	<summary>Checks that Clamp keeps the whole card on the board.</summary>
		[Fact]
		public void Clamp_KeepsTheWholeCardOnTheBoard()
		{
			Assert.Equal((0, 0), InvestigationBoard.Clamp(-50, -10));
			Assert.Equal((InvestigationBoard.Width - InvestigationBoard.CardWidth, InvestigationBoard.Height - InvestigationBoard.CardHeight),
				InvestigationBoard.Clamp(99_999, 99_999));
			Assert.Equal((120, 341), InvestigationBoard.Clamp(120.2, 340.6));
			Assert.Equal((0, 0), InvestigationBoard.Clamp(double.NaN, double.PositiveInfinity));
		}

		///	<summary>Checks that FreeSpot lands where no card is.</summary>
		[Fact]
		public void FreeSpot_LandsWhereNoCardIs()
		{
			Assert.Equal((24, 24), InvestigationBoard.FreeSpot(Array.Empty<(int, int)>()));
			//	A card near the first place pushes the new one to the next free place of the row
			var next = InvestigationBoard.FreeSpot(new[] { (40, 40) });
			Assert.Equal(24, next.Y);
			Assert.True(next.X >= 40 + InvestigationBoard.CardWidth);
			//	A whole first row taken: the second row
			var row = Enumerable.Range(0, 20).Select(i => (24 + i * (InvestigationBoard.CardWidth + 24), 24)).ToList();
			Assert.Equal((24, 24 + InvestigationBoard.CardHeight + 24), InvestigationBoard.FreeSpot(row));
		}

		///	<summary>Checks that Centre is the middle of the card.</summary>
		[Fact]
		public void Centre_IsTheMiddleOfTheCard()
		{
			Assert.Equal((10 + InvestigationBoard.CardWidth / 2, 20 + InvestigationBoard.CardHeight / 2), InvestigationBoard.Centre(10, 20));
		}

		///	<summary>Checks that Cut trims and shortens.</summary>
		[Fact]
		public void Cut_TrimsAndShortens()
		{
			Assert.Equal("abc", InvestigationBoard.Cut("  abc  ", 10));
			Assert.Equal("ab", InvestigationBoard.Cut("abcdef", 2));
			Assert.Equal(string.Empty, InvestigationBoard.Cut(null, 5));
		}
	}
}
