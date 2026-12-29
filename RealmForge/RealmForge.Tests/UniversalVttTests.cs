using System.Text.Json;
using RealmForge.Shared.Campaigns;

namespace RealmForge.Tests;

///	<summary>The map files of the map makers: lines between the cells become walls of cells around the rooms.</summary>
public class UniversalVttTests
{
	private static string File(int cols, int rows, object walls, object? portals = null, object? lights = null, object? origin = null) => JsonSerializer.Serialize(new
	{
		format = 0.3, resolution = new { map_origin = origin ?? new { x = 0, y = 0 }, map_size = new { x = cols, y = rows }, pixels_per_grid = 70 },
		line_of_sight = walls, portals = portals ?? Array.Empty<object>(), lights = lights ?? Array.Empty<object>(), image = ""
	});

	private static object P(double x, double y) => new { x, y };

	private static object Room(double l, double t, double r, double b) => new[] { P(l, t), P(r, t), P(r, b), P(l, b), P(l, t) };

	private static HashSet<(int, int)> Walls(ImportedMap map) => MapTerrain.Read(map.Terrain).Where(c => c.Value == TerrainKind.Wall).Select(c => c.Key).ToHashSet();

	///	<summary>A room keeps its floor: the walls stand just outside, all around.</summary>
	[Fact]
	public void ARoomKeepsItsFloor()
	{
		var map = UniversalVtt.Read(File(10, 8, new[] { Room(3, 2, 7, 6) }))!;
		var walls = Walls(map);
		for (var col = 3; col < 7; col++)
		{
			Assert.Contains((col, 1), walls);
			Assert.Contains((col, 6), walls);
			for (var row = 2; row < 6; row++)
			{
				Assert.DoesNotContain((col, row), walls);
			}
		}
		for (var row = 2; row < 6; row++)
		{
			Assert.Contains((2, row), walls);
			Assert.Contains((7, row), walls);
		}
		Assert.Equal(16, walls.Count);
	}

	///	<summary>A door stands in the line of the walls, in the state the file gives, and is the only way in.</summary>
	[Fact]
	public void ADoorIsTheOnlyWayIn()
	{
		var walls = new object[] { new[] { P(5, 6), P(3, 6), P(3, 2), P(7, 2), P(7, 6), P(6, 6) } };
		var map = UniversalVtt.Read(File(10, 9, walls, new[] { new { position = P(5.5, 6), bounds = new[] { P(5, 6), P(6, 6) }, closed = true } }))!;
		Assert.Equal(new ImportedDoor(5, 6, false), Assert.Single(map.Doors));
		Assert.Equal(TerrainKind.Door, MapTerrain.Read(map.Terrain)[(5, 6)]);
		(int, List<(int, int)>)? Way(bool closed) => MapTerrain.FindPath(GridType.Square, MapTerrain.Read(map.Terrain),
			closed ? new HashSet<(int, int)> { (5, 6) } : new HashSet<(int, int)>(), (5, 8), (4, 3), 1, 60, (c, r) => c >= 0 && r >= 0 && c < 10 && r < 9);
		Assert.NotNull(Way(false));
		Assert.Null(Way(true));
	}

	///	<summary>A pillar is filled, the floor around it stays free.</summary>
	[Fact]
	public void APillarIsFilled()
	{
		var map = UniversalVtt.Read(File(12, 12, new[] { Room(1, 1, 11, 11), Room(5, 5, 6, 6) }))!;
		var walls = Walls(map);
		Assert.Contains((5, 5), walls);
		Assert.DoesNotContain((4, 5), walls);
		Assert.DoesNotContain((6, 5), walls);
	}

	///	<summary>A slanted wall takes the cells it crosses; the origin of the file is taken away; lights are read.</summary>
	[Fact]
	public void SlantedWallsOriginAndLights()
	{
		var slanted = Walls(UniversalVtt.Read(File(8, 8, new[] { new[] { P(1, 1), P(5, 5) } }))!);
		Assert.Equal(new HashSet<(int, int)> { (1, 1), (2, 2), (3, 3), (4, 4) }, slanted);
		var moved = UniversalVtt.Read(File(10, 8, new[] { Room(13, 12, 17, 16) }, lights: new[] { new { position = P(15.5, 14.5), range = 8.0 } }, origin: P(10, 10)))!;
		Assert.Contains((3, 1), Walls(moved));
		Assert.Equal(new ImportedLight(5, 4, 20, 20), Assert.Single(moved.Lights));
	}

	///	<summary>What is not a map file is refused, and nothing in one can make a map the server refuses.</summary>
	[Fact]
	public void OtherFilesAreRefused()
	{
		Assert.Null(UniversalVtt.Read("{}"));
		Assert.Null(UniversalVtt.Read("[1,2]"));
		Assert.Null(UniversalVtt.Read("nope"));
		Assert.Null(UniversalVtt.Read(File(5000, 10, Array.Empty<object>())));
		var wild = UniversalVtt.Read(File(6, 6, new object[] { new[] { P(-50, 3), P(50, 3) }, new[] { P(2, 2) }, "x", new object[] { 1, P(1, 1) } }, new object[] { 3, new { bounds = "x" } }, new object[] { new { position = P(99, 99), range = 5 } }))!;
		Assert.True(MapTerrain.Valid(wild.Terrain));
		Assert.All(MapTerrain.Read(wild.Terrain).Keys, c => Assert.True(c.Col is >= 0 and < 6 && c.Row is >= 0 and < 6));
		Assert.Empty(wild.Lights);
	}
}
