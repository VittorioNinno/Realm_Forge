using System.Globalization;
using System.Text.Json;

namespace RealmForge.Shared.Campaigns;

///	<summary>A door of an imported map: its cell and whether it is open.</summary>
public sealed record ImportedDoor(int Col, int Row, bool Open);

///	<summary>A light of an imported map: its cell, its bright and dim radius in feet.</summary>
public sealed record ImportedLight(int Col, int Row, int Bright, int Dim);

///	<summary>What a map file says besides its picture: the walls as terrain cells, the doors and the lights.</summary>
public sealed record ImportedMap(int Cols, int Rows, List<int> Terrain, List<ImportedDoor> Doors, List<ImportedLight> Lights);

///	<summary>
///	Reads the Universal VTT files (.dd2vtt, .uvtt, .df2vtt) that Dungeondraft, DungeonFog and other map makers write. Their
///	walls are lines, usually between two cells; here a wall is a cell, so each line takes one of the two cells it divides:
///	the one outside the rooms (the side that reaches the edge of the map, else the larger one), so that the rooms keep their
///	size. A door follows the walls around it; a small closed shape (a pillar) is filled.
///	</summary>
public static class UniversalVtt
{
	//	The largest map, in cells per side
	public const int MaxSide = 250;

	//	The most doors and lights taken from a file: the rest of the tokens of the map are for the creatures
	public const int MaxDoors = 60;
	public const int MaxLights = 40;

	//	How far from the line between two cells a wall still counts as lying on it, in cells
	private const double Snap = 0.25;

	//	A closed shape of at most this many cells is a pillar, not a room
	private const int Pillar = 4;

	private readonly record struct Edge(int Col, int Row, bool Vertical);

	private readonly record struct Point(double X, double Y);

	///	<summary>The map in a file (the picture is not needed); null when it is not a Universal VTT file or its size is out of range.</summary>
	public static ImportedMap? Read(string json)
	{
		try
		{
			using var document = JsonDocument.Parse(json, new JsonDocumentOptions { AllowTrailingCommas = true });
			var root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("resolution", out var resolution) || !resolution.TryGetProperty("map_size", out var size))
			{
				return null;
			}
			var cols = (int)Math.Round(Number(size, "x"));
			var rows = (int)Math.Round(Number(size, "y"));
			if (cols is < 1 or > MaxSide || rows is < 1 or > MaxSide)
			{
				return null;
			}
			var origin = resolution.TryGetProperty("map_origin", out var start) ? PointOf(start) : new Point(0, 0);
			Point At(JsonElement e)
			{
				var p = PointOf(e);
				return new Point(p.X - origin.X, p.Y - origin.Y);
			}

			var walls = Lines(root, "line_of_sight").Select(line => line.Select(At).ToList()).ToList();
			var doors = Items(root, "portals").Select(p => (Line: Array(p, "bounds").Select(At).ToList(), Closed: !p.TryGetProperty("closed", out var c) || c.ValueKind != JsonValueKind.False))
				.Where(d => d.Line.Count >= 2).ToList();
			var lights = Items(root, "lights").Where(l => l.TryGetProperty("position", out _)).Select(l => (At: At(l.GetProperty("position")), Range: Number(l, "range"))).ToList();
			return Build(cols, rows, walls, doors, lights);
		}
		catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException or OverflowException)
		{
			return null;
		}
	}

	private static ImportedMap Build(int cols, int rows, List<List<Point>> walls, List<(List<Point> Line, bool Closed)> doors, List<(Point At, double Range)> lights)
	{
		bool Inside(int col, int row) => col >= 0 && row >= 0 && col < cols && row < rows;
		var wallEdges = new HashSet<Edge>();
		var wallCells = new HashSet<(int Col, int Row)>();
		foreach (var line in walls)
		{
			for (var i = 0; i + 1 < line.Count; i++)
			{
				Trace(line[i], line[i + 1], wallEdges, wallCells);
			}
		}
		var doorEdges = new Dictionary<Edge, bool>();
		var doorCells = new Dictionary<(int Col, int Row), bool>();
		foreach (var (line, closed) in doors)
		{
			var edges = new HashSet<Edge>();
			var cells = new HashSet<(int, int)>();
			Trace(line[0], line[^1], edges, cells);
			foreach (var edge in edges)
			{
				doorEdges[edge] = !closed;
			}
			foreach (var cell in cells.Where(c => Inside(c.Item1, c.Item2)))
			{
				doorCells[cell] = !closed;
			}
		}
		wallEdges.ExceptWith(doorEdges.Keys);
		wallCells.ExceptWith(doorCells.Keys);
		wallCells.RemoveWhere(c => !Inside(c.Col, c.Row));

		//	The rooms: the cells joined without crossing a wall or a door
		var region = new int[cols, rows];
		var sizes = new List<int> { 0 };
		var border = new List<bool> { false };
		bool Blocked((int Col, int Row) a, (int Col, int Row) b)
		{
			var edge = a.Row == b.Row ? new Edge(Math.Max(a.Col, b.Col), a.Row, true) : new Edge(a.Col, Math.Max(a.Row, b.Row), false);
			return wallEdges.Contains(edge) || doorEdges.ContainsKey(edge);
		}
		bool Solid((int Col, int Row) c) => wallCells.Contains(c) || doorCells.ContainsKey(c);
		for (var row = 0; row < rows; row++)
		{
			for (var col = 0; col < cols; col++)
			{
				if (region[col, row] != 0 || Solid((col, row)))
				{
					continue;
				}
				var id = sizes.Count;
				sizes.Add(0);
				border.Add(false);
				var queue = new Queue<(int Col, int Row)>();
				queue.Enqueue((col, row));
				region[col, row] = id;
				while (queue.TryDequeue(out var at))
				{
					sizes[id]++;
					border[id] |= at.Col == 0 || at.Row == 0 || at.Col == cols - 1 || at.Row == rows - 1;
					foreach (var next in new[] { (Col: at.Col + 1, at.Row), (Col: at.Col - 1, at.Row), (at.Col, Row: at.Row + 1), (at.Col, Row: at.Row - 1) })
					{
						if (Inside(next.Col, next.Row) && region[next.Col, next.Row] == 0 && !Solid(next) && !Blocked(at, next))
						{
							region[next.Col, next.Row] = id;
							queue.Enqueue(next);
						}
					}
				}
			}
		}

		//	The two cells an edge divides, when both are on the map
		((int Col, int Row) A, (int Col, int Row) B)? Sides(Edge e)
		{
			var a = e.Vertical ? (e.Col - 1, e.Row) : (e.Col, e.Row - 1);
			var b = (e.Col, e.Row);
			return Inside(a.Item1, a.Item2) && Inside(b.Item1, b.Item2) ? (a, b) : null;
		}

		//	The pillars: small closed shapes with no door, filled instead of walled around
		var open = doorEdges.Keys.Select(Sides).Where(s => s is not null).SelectMany(s => new[] { region[s!.Value.A.Col, s.Value.A.Row], region[s.Value.B.Col, s.Value.B.Row] }).ToHashSet();
		var pillars = Enumerable.Range(1, sizes.Count - 1).Where(id => sizes[id] <= Pillar && !border[id] && !open.Contains(id)).ToHashSet();
		var cellsOf = new Dictionary<(int Col, int Row), TerrainKind>();
		foreach (var cell in wallCells)
		{
			cellsOf[cell] = TerrainKind.Wall;
		}
		if (pillars.Count > 0)
		{
			for (var row = 0; row < rows; row++)
			{
				for (var col = 0; col < cols; col++)
				{
					if (pillars.Contains(region[col, row]))
					{
						cellsOf[(col, row)] = TerrainKind.Wall;
					}
				}
			}
		}

		//	The side a line takes: the outside of the rooms, else the larger room; within one room always the same side
		(int Col, int Row)? Pick(Edge edge)
		{
			if (Sides(edge) is not var (a, b))
			{
				return null;
			}
			var (ra, rb) = (region[a.Col, a.Row], region[b.Col, b.Row]);
			if (ra == rb || ra == 0 || rb == 0)
			{
				return ra == 0 ? a : b;
			}
			return border[ra] != border[rb] ? border[ra] ? a : b : sizes[ra] > sizes[rb] ? a : b;
		}
		foreach (var edge in wallEdges)
		{
			if (Sides(edge) is not var (a, b) || cellsOf.GetValueOrDefault(a) == TerrainKind.Wall && pillars.Contains(region[a.Col, a.Row])
				|| cellsOf.GetValueOrDefault(b) == TerrainKind.Wall && pillars.Contains(region[b.Col, b.Row]))
			{
				continue;
			}
			if (Pick(edge) is { } cell)
			{
				cellsOf[cell] = TerrainKind.Wall;
			}
		}
		var placed = new Dictionary<(int Col, int Row), bool>(doorCells);
		foreach (var (edge, isOpen) in doorEdges)
		{
			if (Pick(edge) is { } cell)
			{
				placed[cell] = isOpen;
			}
		}
		var kept = placed.OrderBy(d => d.Key.Row).ThenBy(d => d.Key.Col).Take(MaxDoors).ToList();
		foreach (var door in placed)
		{
			//	Past the limit a door is left as a free passage
			cellsOf[door.Key] = TerrainKind.Door;
		}

		var lit = lights.Where(l => l.Range > 0 && Inside((int)Math.Floor(l.At.X), (int)Math.Floor(l.At.Y)))
			.Select(l =>
			{
				//	The range of the file is where the light ends: half of it bright, as a torch is
				var feet = Math.Clamp((int)Math.Round(l.Range / 2) * 5, 5, TokenLight.MaxFeet);
				return new ImportedLight((int)Math.Floor(l.At.X), (int)Math.Floor(l.At.Y), feet, feet);
			})
			.DistinctBy(l => (l.Col, l.Row)).Take(MaxLights).ToList();
		var terrain = MapTerrain.Write(cellsOf);
		if (terrain.Count > MapTerrain.MaxCells * 3)
		{
			terrain = terrain.Take(MapTerrain.MaxCells * 3).ToList();
		}
		return new ImportedMap(cols, rows, terrain, kept.Select(d => new ImportedDoor(d.Key.Col, d.Key.Row, d.Value)).ToList(), lit);
	}

	//	A line as the borders it lies on, or as the cells it crosses when it runs through them
	private static void Trace(Point a, Point b, HashSet<Edge> edges, HashSet<(int, int)> cells)
	{
		var length = Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
		if (!double.IsFinite(length) || length < 0.05 || length > 4 * MaxSide)
		{
			return;
		}
		var steps = Math.Max(1, (int)Math.Ceiling(length / 0.1));
		var onEdges = new Dictionary<Edge, double>();
		var inCells = new Dictionary<(int, int), double>();
		var straightX = Math.Abs(a.X - b.X) <= Snap;
		var straightY = Math.Abs(a.Y - b.Y) <= Snap;
		for (var i = 0; i < steps; i++)
		{
			var t = (i + 0.5) / steps;
			var (x, y) = (a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
			var share = length / steps;
			if (straightX && Math.Abs(x - Math.Round(x)) <= Snap)
			{
				var edge = new Edge((int)Math.Round(x), (int)Math.Floor(y), true);
				onEdges[edge] = onEdges.GetValueOrDefault(edge) + share;
			}
			else if (straightY && Math.Abs(y - Math.Round(y)) <= Snap)
			{
				var edge = new Edge((int)Math.Floor(x), (int)Math.Round(y), false);
				onEdges[edge] = onEdges.GetValueOrDefault(edge) + share;
			}
			else
			{
				var cell = ((int)Math.Floor(x), (int)Math.Floor(y));
				inCells[cell] = inCells.GetValueOrDefault(cell) + share;
			}
		}
		//	Most of a side: a line that only touches it does not close it (a short one counts where it is longest)
		var enough = Math.Min(0.5, length * 0.5);
		edges.UnionWith(onEdges.Where(e => e.Value >= enough - 1e-6).Select(e => e.Key));
		cells.UnionWith(inCells.Where(c => c.Value >= enough - 1e-6).Select(c => c.Key));
	}

	private static double Number(JsonElement e, string name) =>
		!e.TryGetProperty(name, out var v) ? 0
		: v.ValueKind == JsonValueKind.Number ? v.GetDouble()
		: v.ValueKind == JsonValueKind.String && double.TryParse(v.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var n) ? n : 0;

	private static Point PointOf(JsonElement e) => new(Number(e, "x"), Number(e, "y"));

	private static IEnumerable<JsonElement> Items(JsonElement root, string name) =>
		root.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array ? list.EnumerateArray().Where(i => i.ValueKind == JsonValueKind.Object) : [];

	private static IEnumerable<JsonElement> Array(JsonElement item, string name) => Items(item, name);

	private static IEnumerable<IEnumerable<JsonElement>> Lines(JsonElement root, string name) =>
		root.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array
			? list.EnumerateArray().Where(l => l.ValueKind == JsonValueKind.Array).Select(l => l.EnumerateArray().Where(p => p.ValueKind == JsonValueKind.Object))
			: [];
}
