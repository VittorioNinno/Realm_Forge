using RealmForge.Shared.Campaigns;
using Xunit;

namespace RealmForge.Tests
{
	///	<summary>Tests of the traps: the area of a trap, and which cell of a movement springs it for creatures of every size.</summary>
	public class MapTrapsTests
	{
		private static TrapZone Zone(int col, int row, int size = 1, bool stops = true, GridType type = GridType.Square) =>
			new(Guid.NewGuid(), MapTraps.Area(type, col, row, size), stops);

		//	A straight way along a row, from the cell after the start to the end
		private static List<(int Col, int Row)> Row(int fromCol, int toCol, int row) =>
			Enumerable.Range(fromCol + 1, toCol - fromCol).Select(c => (c, row)).ToList();

		///	<summary>Checks that Area is the space of the prop.</summary>
		[Fact]
		public void Area_IsTheSpaceOfTheProp()
		{
			Assert.Equal(new HashSet<(int, int)> { (2, 3) }, MapTraps.Area(GridType.Square, 2, 3, 1));
			Assert.Equal(new HashSet<(int, int)> { (2, 3), (3, 3), (2, 4), (3, 4) }, MapTraps.Area(GridType.Square, 2, 3, 2));
			//	On hexes a prop takes its own cell whatever its size
			Assert.Single(MapTraps.Area(GridType.HexRows, 2, 3, 3));
		}

		///	<summary>Checks that Hits stops on the first cell of the trap.</summary>
		[Fact]
		public void Hits_StopsOnTheFirstCellOfTheTrap()
		{
			var pit = Zone(4, 0);
			var hits = MapTraps.Hits(GridType.Square, (0, 0), Row(0, 8, 0), 1, new[] { pit });
			var hit = Assert.Single(hits);
			Assert.Equal(pit.Id, hit.TrapId);
			Assert.Equal((4, 0), hit.At);
			Assert.Equal((4, 0), MapTraps.StopAt(hits, new[] { pit }, (8, 0)));
		}

		///	<summary>Checks that Hits entering the last cell counts.</summary>
		[Fact]
		public void Hits_EnteringTheLastCellCounts()
		{
			var pit = Zone(5, 0);
			var hit = Assert.Single(MapTraps.Hits(GridType.Square, (0, 0), Row(0, 5, 0), 1, new[] { pit }));
			Assert.Equal(4, hit.Step);
		}

		///	<summary>Checks that Hits nothing when the way misses the area.</summary>
		[Fact]
		public void Hits_NothingWhenTheWayMissesTheArea()
		{
			Assert.Empty(MapTraps.Hits(GridType.Square, (0, 0), Row(0, 8, 0), 1, new[] { Zone(4, 1), Zone(9, 0) }));
			Assert.Empty(MapTraps.Hits(GridType.Square, (0, 0), new List<(int, int)>(), 1, new[] { Zone(0, 0) }));
		}

		///	<summary>Checks that Hits a trap it starts in does not spring again.</summary>
		[Fact]
		public void Hits_ATrapItStartsInDoesNotSpringAgain()
		{
			var under = Zone(0, 0, size: 2);
			Assert.Empty(MapTraps.Hits(GridType.Square, (0, 0), Row(0, 6, 0), 1, new[] { under }));
		}

		///	<summary>Checks that Hits a large creature springs it with any of its cells.</summary>
		[Fact]
		public void Hits_ALargeCreatureSpringsItWithAnyOfItsCells()
		{
			//	A 2x2 creature moving along row 0 also covers row 1
			var plate = Zone(5, 1);
			var hit = Assert.Single(MapTraps.Hits(GridType.Square, (0, 0), Row(0, 8, 0), 2, new[] { plate }));
			//	Its corner reaches column 5 when it stands on column 4
			Assert.Equal((4, 0), hit.At);
		}

		///	<summary>Checks that Hits a trap that does not stop lets the way go on to the next.</summary>
		[Fact]
		public void Hits_ATrapThatDoesNotStopLetsTheWayGoOnToTheNext()
		{
			var wire = Zone(2, 0, stops: false);
			var pit = Zone(5, 0);
			var after = Zone(7, 0);
			var traps = new[] { wire, pit, after };
			var hits = MapTraps.Hits(GridType.Square, (0, 0), Row(0, 9, 0), 1, traps);
			Assert.Equal(new[] { wire.Id, pit.Id }, hits.Select(h => h.TrapId));
			Assert.Equal((5, 0), MapTraps.StopAt(hits, traps, (9, 0)));
			//	Only traps that do not stop: the creature gets where it was going
			var only = MapTraps.Hits(GridType.Square, (0, 0), Row(0, 9, 0), 1, new[] { wire });
			Assert.Equal((9, 0), MapTraps.StopAt(only, new[] { wire }, (9, 0)));
		}

		///	<summary>Checks that Hits a wide trap springs once.</summary>
		[Fact]
		public void Hits_AWideTrapSpringsOnce()
		{
			var hall = Zone(3, 0, size: 3);
			var hit = Assert.Single(MapTraps.Hits(GridType.Square, (0, 0), Row(0, 8, 0), 1, new[] { hall with { Stops = false } }));
			Assert.Equal((3, 0), hit.At);
		}

		///	<summary>Checks that Clean keeps a valid setup and trims it.</summary>
		[Fact]
		public void Clean_KeepsAValidSetupAndTrimsIt()
		{
			var clean = MapTraps.Clean(new TrapSetup
			{
				Notes = "  Lame dal soffitto  ",
				SpotDc = 15,
				SpotSkill = TrapSpot.Investigation,
				SaveAbility = 2,
				SaveDc = 14,
				Damage = "2d10 + 2",
				DamageType = " piercing ",
				Half = true,
				Condition = "prone",
				Stops = false,
				Reveal = true
			})!;
			Assert.Equal("Lame dal soffitto", clean.Notes);
			Assert.Equal("2d10+2", clean.Damage);
			Assert.Equal("piercing", clean.DamageType);
			Assert.Equal("prone", clean.Condition);
			Assert.True(clean.Half);
			Assert.False(clean.Stops);
			Assert.True(clean.Reveal);
		}

		///	<summary>Checks that Clean an alarm without a save is valid.</summary>
		[Fact]
		public void Clean_AnAlarmWithoutASaveIsValid()
		{
			var alarm = MapTraps.Clean(new TrapSetup { Notes = "Suona un gong" })!;
			Assert.Equal(0, alarm.SaveAbility);
			Assert.Null(alarm.Damage);
			Assert.True(alarm.Stops);
		}

		///	<summary>Checks that Clean refuses an invalid setup.</summary>
		[Theory]
		[InlineData(2, 0, null, null, null)]          // a save without its DC
		[InlineData(7, 12, null, null, null)]         // no such ability
		[InlineData(0, 0, "2d6", null, null)]         // damage without a save
		[InlineData(0, 0, null, "prone", null)]       // a condition without a save
		[InlineData(2, 12, "lots", null, null)]       // damage that is not dice
		[InlineData(2, 12, null, "sleepy", null)]     // a condition the table does not know
		[InlineData(0, 0, null, null, 41)]            // a DC to find it out of range
		public void Clean_RefusesAnInvalidSetup(int ability, int dc, string? damage, string? condition, int? spot)
		{
			Assert.Null(MapTraps.Clean(new TrapSetup { SaveAbility = ability, SaveDc = dc, Damage = damage, Condition = condition, SpotDc = spot }));
		}

		///	<summary>Checks that Clean drops half and type without damage.</summary>
		[Fact]
		public void Clean_DropsHalfAndTypeWithoutDamage()
		{
			var clean = MapTraps.Clean(new TrapSetup { SaveAbility = 1, SaveDc = 12, Half = true, DamageType = "fire", Condition = "restrained" })!;
			Assert.False(clean.Half);
			Assert.Null(clean.DamageType);
		}
	}
}
