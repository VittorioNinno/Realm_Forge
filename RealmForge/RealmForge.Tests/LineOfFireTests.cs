using RealmForge.Shared.Campaigns;
using Xunit;

namespace RealmForge.Tests
{
	///	<summary>
	///	Tests of the line of fire: the cells a line crosses on square and hexagonal grids, the range band, the height between two
	///	tokens and cover.
	///	</summary>
	public class LineOfFireTests
	{
		private const int Grid = 70;
		private static readonly IReadOnlyDictionary<(int Col, int Row), TerrainKind> Open = new Dictionary<(int Col, int Row), TerrainKind>();
		private static readonly IReadOnlySet<(int Col, int Row)> NoDoors = new HashSet<(int Col, int Row)>();
		//	A longbow, in cells: 30/120 feet
		private static readonly AttackReach Longbow = new(0, 6, 24);

		private static (double X, double Y) Mid(int col, int row) => MapGeometry.Center(GridType.Square, Grid, 0, 0, col, row);

		private static ShotPreview Shot((int Col, int Row) from, (int Col, int Row) to, IReadOnlyDictionary<(int Col, int Row), TerrainKind>? terrain = null,
			IEnumerable<(int Col, int Row, int Size)>? creatures = null, AttackReach? reach = null, int fromElevation = 0, int toElevation = 0, IReadOnlySet<(int, int)>? doors = null) =>
			LineOfFire.Preview(GridType.Square, Grid, 0, 0, terrain ?? Open, doors ?? NoDoors, (from.Col, from.Row, 1, fromElevation), (to.Col, to.Row, 1, toElevation),
				reach ?? Longbow, creatures);

		// ===== The cells crossed =====

		///	<summary>Checks that Crossed a straight row is every cell of it.</summary>
		[Fact]
		public void Crossed_AStraightRowIsEveryCellOfIt()
		{
			Assert.Equal(new[] { (0, 2), (1, 2), (2, 2), (3, 2), (4, 2) }, LineOfFire.Crossed(GridType.Square, Grid, 0, 0, Mid(0, 2), Mid(4, 2)));
		}

		///	<summary>Checks that Crossed an exact diagonal goes through the corners only.</summary>
		[Fact]
		public void Crossed_AnExactDiagonalGoesThroughTheCornersOnly()
		{
			//	Centre to centre along the diagonal: the cells beside each corner are not crossed
			Assert.Equal(new[] { (0, 0), (1, 1), (2, 2), (3, 3) }, LineOfFire.Crossed(GridType.Square, Grid, 0, 0, Mid(0, 0), Mid(3, 3)));
		}

		///	<summary>Checks that Crossed a shallow slope steps into the row below once.</summary>
		[Fact]
		public void Crossed_AShallowSlopeStepsIntoTheRowBelowOnce()
		{
			//	From (0,0) to (4,1): the line crosses row 0 into row 1 halfway, at x = 2.5 cells
			var cells = LineOfFire.Crossed(GridType.Square, Grid, 0, 0, Mid(0, 0), Mid(4, 1));
			Assert.Equal(new[] { (0, 0), (1, 0), (2, 0), (2, 1), (3, 1), (4, 1) }, cells);
		}

		///	<summary>Checks that Crossed works backwards and with an offset grid.</summary>
		[Fact]
		public void Crossed_WorksBackwardsAndWithAnOffsetGrid()
		{
			var forwards = LineOfFire.Crossed(GridType.Square, Grid, 0, 0, Mid(0, 0), Mid(4, 1));
			var backwards = LineOfFire.Crossed(GridType.Square, Grid, 0, 0, Mid(4, 1), Mid(0, 0));
			Assert.Equal(forwards.AsEnumerable().Reverse(), backwards);
			var a = MapGeometry.Center(GridType.Square, Grid, 13, 29, 1, 1);
			var b = MapGeometry.Center(GridType.Square, Grid, 13, 29, 1, 4);
			Assert.Equal(new[] { (1, 1), (1, 2), (1, 3), (1, 4) }, LineOfFire.Crossed(GridType.Square, Grid, 13, 29, a, b));
		}

		///	<summary>Checks that Crossed on hexagons goes from one cell to the other.</summary>
		[Fact]
		public void Crossed_OnHexagonsGoesFromOneCellToTheOther()
		{
			var a = MapGeometry.Center(GridType.HexRows, Grid, 0, 0, 0, 0);
			var b = MapGeometry.Center(GridType.HexRows, Grid, 0, 0, 5, 0);
			var cells = LineOfFire.Crossed(GridType.HexRows, Grid, 0, 0, a, b);
			Assert.Equal((0, 0), cells[0]);
			Assert.Equal((5, 0), cells[^1]);
			Assert.Equal(6, cells.Count);
		}

		// ===== The range =====

		///	<summary>Checks that Preview tells the band of the range.</summary>
		[Theory]
		[InlineData(6, true, false)]   // within the normal range (30 ft)
		[InlineData(7, true, true)]    // past it: long range, disadvantage
		[InlineData(24, true, true)]   // the end of the long range (120 ft)
		[InlineData(25, false, false)] // out of range
		public void Preview_TellsTheBandOfTheRange(int cells, bool can, bool far)
		{
			var shot = Shot((0, 0), (cells, 0));
			Assert.Equal(cells, shot.Gap);
			Assert.Equal(can, shot.Can);
			Assert.Equal(far, shot.Far);
		}

		///	<summary>Checks that Preview counts the height between the two.</summary>
		[Fact]
		public void Preview_CountsTheHeightBetweenTheTwo()
		{
			//	Six cells away on the ground (normal range), but 40 ft above: eight cells, long range
			var shot = Shot((0, 0), (6, 0), fromElevation: 40);
			Assert.Equal(8, shot.Gap);
			Assert.True(shot.Far);
			Assert.True(shot.LongDisadvantage(ignoreLongRange: false));
			Assert.False(shot.LongDisadvantage(ignoreLongRange: true));
		}

		// ===== The cover =====

		///	<summary>Checks that Preview no cover in the open.</summary>
		[Fact]
		public void Preview_NoCoverInTheOpen()
		{
			var shot = Shot((0, 0), (5, 0));
			Assert.Equal(0, shot.Cover);
			Assert.Equal(0, shot.ArmorBonus(ignoreCover: false));
		}

		///	<summary>Checks that Preview a low wall is half cover and an arrow slit three quarters.</summary>
		[Fact]
		public void Preview_ALowWallIsHalfCoverAndAnArrowSlitThreeQuarters()
		{
			var low = new Dictionary<(int Col, int Row), TerrainKind> { [(2, 0)] = TerrainKind.HalfCover };
			Assert.Equal(2, Shot((0, 0), (5, 0), low).ArmorBonus(false));
			var slit = new Dictionary<(int Col, int Row), TerrainKind> { [(2, 0)] = TerrainKind.HalfCover, [(3, 0)] = TerrainKind.ThreeQuarterCover };
			var shot = Shot((0, 0), (5, 0), slit);
			Assert.Equal(5, shot.Cover);
			Assert.Equal(5, shot.ArmorBonus(false));
			Assert.Equal(0, shot.ArmorBonus(ignoreCover: true));
		}

		///	<summary>Checks that Preview a wall or a closed door is total cover that cannot be waived.</summary>
		[Fact]
		public void Preview_AWallOrAClosedDoorIsTotalCoverThatCannotBeWaived()
		{
			var wall = new Dictionary<(int Col, int Row), TerrainKind> { [(3, 0)] = TerrainKind.Wall };
			var shot = Shot((0, 0), (5, 0), wall);
			Assert.True(shot.Blocked);
			Assert.Equal(0, shot.ArmorBonus(ignoreCover: true));
			Assert.True(Shot((0, 0), (5, 0), doors: new HashSet<(int, int)> { (1, 0) }).Blocked);
		}

		///	<summary>Checks that Preview cover beside the line does not count.</summary>
		[Fact]
		public void Preview_CoverBesideTheLineDoesNotCount()
		{
			var beside = new Dictionary<(int Col, int Row), TerrainKind> { [(2, 1)] = TerrainKind.Wall, [(3, 1)] = TerrainKind.ThreeQuarterCover };
			Assert.Equal(0, Shot((0, 0), (5, 0), beside).Cover);
			//	A wall touching the diagonal only at a corner lets the shot through
			var corner = new Dictionary<(int Col, int Row), TerrainKind> { [(1, 0)] = TerrainKind.Wall, [(0, 1)] = TerrainKind.Wall };
			Assert.False(Shot((0, 0), (3, 3), corner).Blocked);
		}

		///	<summary>Checks that Preview the cells of the two tokens do not cover them.</summary>
		[Fact]
		public void Preview_TheCellsOfTheTwoTokensDoNotCoverThem()
		{
			var under = new Dictionary<(int Col, int Row), TerrainKind> { [(0, 0)] = TerrainKind.HalfCover, [(5, 0)] = TerrainKind.ThreeQuarterCover };
			Assert.Equal(0, Shot((0, 0), (5, 0), under).Cover);
		}

		///	<summary>Checks that Preview a creature in the way is half cover.</summary>
		[Fact]
		public void Preview_ACreatureInTheWayIsHalfCover()
		{
			var shot = Shot((0, 0), (5, 0), creatures: new[] { (3, 0, 1) });
			Assert.Equal(2, shot.Cover);
			Assert.True(shot.ByCreature);
			//	A creature off the line gives none; a large one whose space the line crosses does
			Assert.Equal(0, Shot((0, 0), (5, 0), creatures: new[] { (3, 2, 1) }).Cover);
			Assert.Equal(2, Shot((0, 0), (5, 0), creatures: new[] { (2, -1, 2) }).Cover);
		}

		///	<summary>Checks that Preview the terrain wins over a creature.</summary>
		[Fact]
		public void Preview_TheTerrainWinsOverACreature()
		{
			var slit = new Dictionary<(int Col, int Row), TerrainKind> { [(2, 0)] = TerrainKind.ThreeQuarterCover };
			var shot = Shot((0, 0), (5, 0), slit, creatures: new[] { (3, 0, 1) });
			Assert.Equal(5, shot.Cover);
			Assert.False(shot.ByCreature);
		}

		///	<summary>Checks that Preview a large attacker shoots from its middle.</summary>
		[Fact]
		public void Preview_ALargeAttackerShootsFromItsMiddle()
		{
			//	A 2x2 attacker at (0,0): its middle is the corner of its four cells; a low wall in its own space does not count
			var terrain = new Dictionary<(int Col, int Row), TerrainKind> { [(1, 1)] = TerrainKind.HalfCover, [(3, 1)] = TerrainKind.HalfCover };
			var shot = LineOfFire.Preview(GridType.Square, Grid, 0, 0, terrain, NoDoors, (0, 0, 2, 0), (5, 1, 1, 0), Longbow);
			Assert.Equal(2, shot.Cover);
			Assert.Equal(4, shot.Gap);
		}
	}
}
