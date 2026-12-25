namespace RealmForge.Shared.Campaigns;

///	<summary>
///	What a token on the virtual tabletop stands for.
///	</summary>
public enum TokenLayer
{
	Tokens = 0,

	//	Props under the other tokens
	Below = 1
}

///	<summary>The kinds of drawings on a map: freehand lines, texts and the areas of spells.</summary>
public enum ShapeKind
{
	Freehand = 1,
	Text = 2,

	//	Areas of spells
	Cone = 3,
	Sphere = 4,
	Line = 5,
	Cube = 6
}

///	<summary>
///	What a token stands for: a character, an NPC, a monster, a plain marker, or an object the table interacts with.
///	</summary>
public enum TokenKind
{
	Character = 1,
	Npc = 2,
	Monster = 3,
	Marker = 4,

	//	Something on the map the table interacts with: a door, a chest, a lever…
	Prop = 5
}

///	<summary>The objects of the map a token can interact with (doors, gates, windows, chests, levers, traps…).</summary>
public enum PropType
{
	Door = 1,
	Gate = 2,
	Window = 3,
	Chest = 4,
	Lever = 5,
	Trap = 6,
	Secret = 7,

	//	Something lying on the ground (a dropped weapon): taken by a token next to it
	Item = 8,

	//	Ways to another place: stairs or a ladder to another floor (another map), a portal or a teleportation circle
	//	(anywhere): a creature next to it goes to the one it leads to (TokenGear.LinkTo). Open: usable
	Stairs = 9,
	Portal = 10
}

///	<summary>The state of an object of the map: closed, open, ajar, locked, barred, broken and the others its type allows.</summary>
public enum PropState
{
	Closed = 0,
	Open = 1,
	Ajar = 2,
	Locked = 3,
	Barred = 4,
	Broken = 5,
	Empty = 6
}

///	<summary>
///	The states each kind of object can be in, and what a player's interaction does: open what is closed or ajar,
///	close what is open; a locked or barred object does not move (a master unlocks it).
///	</summary>
public static class PropRules
{
	///	<summary>The states an object of a type can be in.</summary>
	public static IReadOnlyList<PropState> States(PropType type) => type switch
	{
		PropType.Chest => new[] { PropState.Closed, PropState.Open, PropState.Locked, PropState.Empty, PropState.Broken },
		PropType.Lever => new[] { PropState.Closed, PropState.Open, PropState.Broken },
		PropType.Trap => new[] { PropState.Closed, PropState.Open, PropState.Broken },
		PropType.Item => new[] { PropState.Closed },
		PropType.Stairs or PropType.Portal => new[] { PropState.Open, PropState.Closed, PropState.Broken },
		PropType.Window => new[] { PropState.Closed, PropState.Open, PropState.Ajar, PropState.Locked, PropState.Broken },
		_ => new[] { PropState.Closed, PropState.Open, PropState.Ajar, PropState.Locked, PropState.Barred, PropState.Broken }
	};

	///	<summary>Whether an object of a type can be in a state.</summary>
	public static bool Valid(PropType type, PropState state) => States(type).Contains(state);

	//	Stairs and portals: a way somewhere else
	public static bool Leads(PropType? type) => type is PropType.Stairs or PropType.Portal;

	//	null: it does not move
	public static PropState? Toggle(PropState state) => state switch
	{
		PropState.Closed or PropState.Ajar => PropState.Open,
		PropState.Open => PropState.Closed,
		_ => null
	};
}

///	<summary>
///	The grid of a map: squares, or hexagons in rows (pointy top, odd rows shifted right) or in columns (flat top, odd
///	columns shifted down).
///	</summary>
public enum GridType
{
	Square = 0,
	HexRows = 1,
	HexColumns = 2
}

///	<summary>
///	Where the cells of a grid are, in pixels of the map picture. The grid size is the side of a square, or the distance
///	between two opposite sides of a hexagon; the offset moves the whole grid. A token stands on a cell (col, row): its
///	centre is the centre of the cell (a square token of size n covers n × n squares from there).
///	</summary>
public static class MapGeometry
{
	private const double Sqrt3 = 1.7320508075688772;

	///	<summary>The width and height of a cell in pixels of the picture.</summary>
	public static (double Width, double Height) Cell(GridType type, int grid) => type switch
	{
		GridType.HexRows => (grid, 2 * grid / Sqrt3),
		GridType.HexColumns => (2 * grid / Sqrt3, grid),
		_ => (grid, grid)
	};

	///	<summary>The centre of a cell (or of a token of several cells) in pixels of the picture.</summary>
	public static (double X, double Y) Center(GridType type, int grid, int offsetX, int offsetY, int col, int row, int size = 1)
	{
		var (w, h) = Cell(type, grid);
		return type switch
		{
			GridType.HexRows => (offsetX + w / 2 + col * w + ((row & 1) == 1 ? w / 2 : 0), offsetY + h / 2 + row * 0.75 * h),
			GridType.HexColumns => (offsetX + w / 2 + col * 0.75 * w, offsetY + h / 2 + row * h + ((col & 1) == 1 ? h / 2 : 0)),
			_ => (offsetX + (col + size / 2.0) * grid, offsetY + (row + size / 2.0) * grid)
		};
	}

	///	<summary>
	///	The cell whose centre is nearest to a point (the centre of a token being dropped).
	///	</summary>
	public static (int Col, int Row) Nearest(GridType type, int grid, int offsetX, int offsetY, double x, double y, int size = 1)
	{
		if (type == GridType.Square)
		{
			return (Math.Max(-1, (int)Math.Round((x - offsetX) / grid - size / 2.0)), Math.Max(-1, (int)Math.Round((y - offsetY) / grid - size / 2.0)));
		}
		var (w, h) = Cell(type, grid);
		int guessCol, guessRow;
		if (type == GridType.HexRows)
		{
			guessRow = (int)Math.Round((y - offsetY - h / 2) / (0.75 * h));
			guessCol = (int)Math.Round((x - offsetX - w / 2) / w);
		}
		else
		{
			guessCol = (int)Math.Round((x - offsetX - w / 2) / (0.75 * w));
			guessRow = (int)Math.Round((y - offsetY - h / 2) / h);
		}
		var best = (Col: Math.Max(-1, guessCol), Row: Math.Max(-1, guessRow));
		var bestDistance = double.MaxValue;
		for (var dc = -1; dc <= 1; dc++)
		{
			for (var dr = -1; dr <= 1; dr++)
			{
				var (c, r) = (guessCol + dc, guessRow + dr);
				if (c < -1 || r < -1)
				{
					continue;
				}
				var (cx, cy) = Center(type, grid, offsetX, offsetY, c, r);
				var distance = (cx - x) * (cx - x) + (cy - y) * (cy - y);
				if (distance < bestDistance)
				{
					bestDistance = distance;
					best = (c, r);
				}
			}
		}
		return best;
	}

	///	<summary>
	///	A token on the map: on a cell of the grid that is at least partly on the picture.
	///	</summary>
	public static bool Inside(GridType type, int grid, int offsetX, int offsetY, int col, int row, int size, int width, int height)
	{
		//	The cells cut by the edges count too: the partial column and row before the offset are -1, a cell is on the map
		//	when a fair part of it is on the picture (its centre less than 0.3 of a cell outside: a fifth of it shows)
		if (col < -1 || row < -1)
		{
			return false;
		}
		var (x, y) = Center(type, grid, offsetX, offsetY, col, row, size);
		var (w, h) = Cell(type, grid);
		return x > -w * 0.3 && y > -h * 0.3 && x < width + w * 0.3 && y < height + h * 0.3;
	}

	///	<summary>
	///	Cells between two cells, as the rules count them: squares by the longest side (every diagonal square counts 1),
	///	hexagons by the steps between them.
	///	</summary>
	public static int Distance(GridType type, int col1, int row1, int col2, int row2)
	{
		if (type == GridType.Square)
		{
			return Math.Max(Math.Abs(col1 - col2), Math.Abs(row1 - row2));
		}
		var (q1, r1) = Axial(type, col1, row1);
		var (q2, r2) = Axial(type, col2, row2);
		var (dq, dr) = (q1 - q2, r1 - r2);
		return (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(dq + dr)) / 2;
	}

	///	<summary>
	///	The grid that puts a cell exactly on a box drawn over one cell of the picture: the size (the side of a square, the
	///	distance between opposite flat sides of a hexagon) and the offsets, the smallest that place a cell there.
	///	</summary>
	public static (int Grid, int OffsetX, int OffsetY) Calibrate(GridType type, double x, double y, double width, double height)
	{
		var grid = (int)Math.Round(type switch
		{
			GridType.HexRows => width,
			GridType.HexColumns => height,
			_ => (width + height) / 2
		});
		grid = Math.Clamp(grid, MapRules.MinGrid, MapRules.MaxGrid);
		var (w, h) = Cell(type, grid);
		double ox, oy;
		if (type == GridType.Square)
		{
			(ox, oy) = (x, y);
		}
		else
		{
			//	As if the hexagon in the box were the first one, then back by whole rows (or columns) towards the corner
			ox = x + width / 2 - w / 2;
			oy = y + height / 2 - h / 2;
			if (type == GridType.HexRows)
			{
				var rows = (int)Math.Floor(oy / (0.75 * h));
				oy -= rows * 0.75 * h;
				if ((rows & 1) == 1)
				{
					ox -= w / 2;
				}
			}
			else
			{
				var cols = (int)Math.Floor(ox / (0.75 * w));
				ox -= cols * 0.75 * w;
				if ((cols & 1) == 1)
				{
					oy -= h / 2;
				}
			}
		}
		var offsetX = Modulo((int)Math.Round(ox), type == GridType.HexColumns ? (int)Math.Round(0.75 * w) : grid);
		var offsetY = Modulo((int)Math.Round(oy), type == GridType.HexRows ? (int)Math.Round(0.75 * h) : grid);
		return (grid, Math.Min(offsetX, grid - 1), Math.Min(offsetY, grid - 1));
	}

	///	<summary>
	///	The first free cell from the top left for a token of a size, or (0, 0) when the map is full.
	///	</summary>
	public static (int X, int Y) FreeCell(GridType type, int grid, int offsetX, int offsetY, int size, int width, int height,
		IEnumerable<(int X, int Y, int Size)> taken)
	{
		var others = taken.ToList();
		for (var row = 0; row < 64; row++)
		{
			for (var col = 0; col < 64; col++)
			{
				if (!Inside(type, grid, offsetX, offsetY, col, row, size, width, height))
				{
					continue;
				}
				var free = type == GridType.Square
					? others.All(t => col + size <= t.X || t.X + t.Size <= col || row + size <= t.Y || t.Y + t.Size <= row)
					: others.All(t => t.X != col || t.Y != row);
				if (free)
				{
					return (col, row);
				}
			}
		}
		return (0, 0);
	}

	private static int Modulo(int value, int by) => by <= 0 ? 0 : ((value % by) + by) % by;

	private static (int Q, int R) Axial(GridType type, int col, int row) => type == GridType.HexRows
		? (col - (row - (row & 1)) / 2, row)
		: (col, row - (col - (col & 1)) / 2);
}

///	<summary>
///	The areas of spells on the grid: a cone (as wide at its end as it is long), a sphere (by its radius), a line one cell
///	wide, a cube; all but the sphere start at the edge of the caster's cell and point towards a target. A cell is in the
///	area when its centre is (on the border included); the caster's own cell is not, except for a sphere.
///	</summary>
public static class MapAreas
{
	///	<summary>
	///	The corners of the area of a cone, a line or a cube from the caster's centre towards a target; empty for a
	///	sphere.
	///	</summary>
	public static IReadOnlyList<(double X, double Y)> Outline(ShapeKind kind, double ox, double oy, double tx, double ty, double length, double cell)
	{
		if (kind == ShapeKind.Sphere)
		{
			return Array.Empty<(double, double)>();
		}
		var distance = Math.Sqrt((tx - ox) * (tx - ox) + (ty - oy) * (ty - oy));
		var (dx, dy) = distance < 0.001 ? (1.0, 0.0) : ((tx - ox) / distance, (ty - oy) / distance);
		var (nx, ny) = (-dy, dx);
		var reach = length + cell / 2;
		var half = kind switch
		{
			ShapeKind.Line => cell / 2,
			ShapeKind.Cube => length / 2,
			_ => reach / 2
		};
		var (ex, ey) = (ox + dx * reach, oy + dy * reach);
		if (kind == ShapeKind.Cone)
		{
			return new[] { (ox, oy), (ex + nx * half, ey + ny * half), (ex - nx * half, ey - ny * half) };
		}
		//	A line and a cube start at the edge of the caster's cell
		var (sx, sy) = (ox + dx * cell / 2, oy + dy * cell / 2);
		return new[] { (sx + nx * half, sy + ny * half), (ex + nx * half, ey + ny * half), (ex - nx * half, ey - ny * half), (sx - nx * half, sy - ny * half) };
	}

	///	<summary>The cells of the grid in an area cast from a centre towards a target.</summary>
	public static List<(int Col, int Row)> Cells(GridType type, int grid, int offsetX, int offsetY, ShapeKind kind,
		double ox, double oy, double tx, double ty, int size, int width, int height)
	{
		var length = size * (double)grid;
		var outline = Outline(kind, ox, oy, tx, ty, length, grid);
		var (minX, minY, maxX, maxY) = kind == ShapeKind.Sphere
			? (ox - length, oy - length, ox + length, oy + length)
			: (outline.Min(p => p.X), outline.Min(p => p.Y), outline.Max(p => p.X), outline.Max(p => p.Y));
		var (c1, r1) = MapGeometry.Nearest(type, grid, offsetX, offsetY, minX, minY);
		var (c2, r2) = MapGeometry.Nearest(type, grid, offsetX, offsetY, maxX, maxY);
		var origin = MapGeometry.Nearest(type, grid, offsetX, offsetY, ox, oy);
		var cells = new List<(int, int)>();
		for (var col = Math.Max(0, c1 - 1); col <= c2 + 1; col++)
		{
			for (var row = Math.Max(0, r1 - 1); row <= r2 + 1; row++)
			{
				var (x, y) = MapGeometry.Center(type, grid, offsetX, offsetY, col, row);
				if (x < 0 || y < 0 || x > width || y > height || (kind != ShapeKind.Sphere && (col, row) == origin))
				{
					continue;
				}
				var inside = kind == ShapeKind.Sphere
					? (x - ox) * (x - ox) + (y - oy) * (y - oy) <= length * length + 0.01
					: Contains(outline, x, y);
				if (inside)
				{
					cells.Add((col, row));
				}
			}
		}
		return cells;
	}

	//	The corners of a cell, to draw it
	public static IReadOnlyList<(double X, double Y)> Corners(GridType type, int grid, int offsetX, int offsetY, int col, int row)
	{
		var (cx, cy) = MapGeometry.Center(type, grid, offsetX, offsetY, col, row);
		if (type == GridType.Square)
		{
			var h = grid / 2.0;
			return new[] { (cx - h, cy - h), (cx + h, cy - h), (cx + h, cy + h), (cx - h, cy + h) };
		}
		var (w, hh) = MapGeometry.Cell(type, grid);
		var radius = type == GridType.HexRows ? hh / 2 : w / 2;
		var start = type == GridType.HexRows ? -90 : 0;
		return Enumerable.Range(0, 6)
			.Select(i => (cx + radius * Math.Cos((start + 60 * i) * Math.PI / 180), cy + radius * Math.Sin((start + 60 * i) * Math.PI / 180)))
			.ToArray();
	}

	private static bool Contains(IReadOnlyList<(double X, double Y)> polygon, double x, double y)
	{
		const double border = 0.5;
		for (int i = 0, j = polygon.Count - 1; i < polygon.Count; j = i++)
		{
			if (SegmentDistance(polygon[j], polygon[i], x, y) <= border)
			{
				return true;
			}
		}
		var inside = false;
		for (int i = 0, j = polygon.Count - 1; i < polygon.Count; j = i++)
		{
			var (xi, yi) = polygon[i];
			var (xj, yj) = polygon[j];
			if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi)
			{
				inside = !inside;
			}
		}
		return inside;
	}

	private static double SegmentDistance((double X, double Y) a, (double X, double Y) b, double x, double y)
	{
		var (vx, vy) = (b.X - a.X, b.Y - a.Y);
		var lengthSquared = vx * vx + vy * vy;
		var t = lengthSquared < 1e-9 ? 0 : Math.Clamp(((x - a.X) * vx + (y - a.Y) * vy) / lengthSquared, 0, 1);
		var (px, py) = (a.X + t * vx - x, a.Y + t * vy - y);
		return Math.Sqrt(px * px + py * py);
	}
}

///	<summary>
///	Fog of war. Each step is 5 numbers: the kind (1 reveal a rectangle, 2 cover a rectangle, 3 reveal a circle, 4 cover a
///	circle), then x, y and width, height (a rectangle) or radius, 0 (a circle), in pixels of the picture. The map starts
///	all covered and the steps apply in order.
///	</summary>
public static class MapFog
{
	//	Reveals a rectangle
	public const int Reveal = 1;

	//	Covers a rectangle
	public const int Cover = 2;

	//	Reveals a circle
	public const int RevealCircle = 3;

	//	Covers a circle
	public const int CoverCircle = 4;

	//	A hexagon of the grid: centre, radius (centre to corner) and the grid's type (1 rows, pointy top; 2 columns, flat top)
	public const int RevealHex = 5;

	//	Covers a hexagon
	public const int CoverHex = 6;

	//	The most steps a fog keeps
	public const int MaxSteps = 6000;

	///	<summary>Whether a step kind reveals.</summary>
	public static bool Reveals(int kind) => kind is Reveal or RevealCircle or RevealHex;

	///	<summary>Whether a point of the picture is covered, after every step in order.</summary>
	public static bool Covered(IReadOnlyList<double> fog, double x, double y)
	{
		var covered = true;
		for (var i = 0; i + 4 < fog.Count; i += 5)
		{
			var kind = (int)fog[i];
			var inside = kind switch
			{
				RevealCircle or CoverCircle => (x - fog[i + 1]) * (x - fog[i + 1]) + (y - fog[i + 2]) * (y - fog[i + 2]) <= fog[i + 3] * fog[i + 3],
				RevealHex or CoverHex => InHex(fog[i + 1], fog[i + 2], fog[i + 3], (int)fog[i + 4], x, y),
				_ => x >= fog[i + 1] && y >= fog[i + 2] && x <= fog[i + 1] + fog[i + 3] && y <= fog[i + 2] + fog[i + 4]
			};
			if (inside)
			{
				covered = !Reveals(kind);
			}
		}
		return covered;
	}

	//	Inside a regular hexagon (with a hair of margin, so that the shared sides of two cells belong to both)
	public static bool InHex(double cx, double cy, double radius, int type, double x, double y)
	{
		var (along, across) = type == 2 ? (Math.Abs(y - cy), Math.Abs(x - cx)) : (Math.Abs(x - cx), Math.Abs(y - cy));
		var r = radius + 0.01;
		return along <= r * Math.Sqrt(3) / 2 && across <= r - along / Math.Sqrt(3);
	}

	///	<summary>Whether a fog is well formed: groups of five, known kinds, finite numbers.</summary>
	public static bool Valid(IReadOnlyList<double> fog) =>
		fog.Count % 5 == 0 && fog.Count / 5 <= MaxSteps
		&& Enumerable.Range(0, fog.Count / 5).All(i => fog[5 * i] is Reveal or Cover or RevealCircle or CoverCircle or RevealHex or CoverHex)
		&& fog.All(v => !double.IsNaN(v) && !double.IsInfinity(v) && Math.Abs(v) < 100_000);
}

///	<summary>
///	Limits of the virtual tabletop: maps per campaign, tokens per map, the picture (a JPEG data URL), the grid.
///	</summary>
public static class MapRules
{
	//	The most maps a campaign keeps
	public const int MaxMaps = 20;

	//	The most tokens a map holds
	public const int MaxTokens = 200;

	//	The longest picture, as data URL characters
	public const int MaxImageLength = 4_000_000;

	//	The longest side of the picture in pixels
	public const int MaxImageSide = 4096;

	//	The smallest grid size in pixels
	public const int MinGrid = 16;

	//	The largest grid size in pixels
	public const int MaxGrid = 300;

	//	The largest token, in cells per side
	public const int MaxTokenSize = 6;

	//	The most drawings a map holds
	public const int MaxShapes = 300;

	//	The most points a drawing holds
	public const int MaxShapePoints = 2000;

	//	The longest text of a drawing
	public const int MaxShapeText = 200;

	//	The largest area of a spell, in cells
	public const int MaxAreaSize = 40;

	///	<summary>Whether a drawing is the area of a spell.</summary>
	public static bool IsArea(ShapeKind kind) => kind is ShapeKind.Cone or ShapeKind.Sphere or ShapeKind.Line or ShapeKind.Cube;

	///	<summary>
	///	Drawings stay with whoever drew them: every stroke and the players' texts are seen by their author only; a master
	///	chooses whether a text is for the whole table. The areas of spells are for everyone.
	///	</summary>
	public static bool IsPrivate(ShapeKind kind, bool runsTheTable, bool shared) =>
		kind == ShapeKind.Freehand || (kind == ShapeKind.Text && !(runsTheTable && shared));

	//	Strokes drawn before they became private (Private false) stay with their author too
	public static bool Sees(ShapeKind kind, bool isPrivate, bool mine) => mine || (!isPrivate && kind != ShapeKind.Freehand);

	///	<summary>Whether a user may delete a drawing: their own, or as a master one they see.</summary>
	public static bool CanDeleteShape(ShapeKind kind, bool isPrivate, bool mine, bool runsTheTable) =>
		mine || (runsTheTable && Sees(kind, isPrivate, mine));

	//	A drawing reaches into a box (pixels of the picture) when one of its points falls in it
	public static bool Touches(IReadOnlyList<double> points, double x, double y, double width, double height)
	{
		for (var i = 0; i + 1 < points.Count; i += 2)
		{
			if (points[i] >= x && points[i] <= x + width && points[i + 1] >= y && points[i + 1] <= y + height)
			{
				return true;
			}
		}
		return false;
	}

	///	<summary>Whether a user may move a drawing: only texts, their own, or as a master the shared ones.</summary>
	public static bool CanMoveShape(ShapeKind kind, bool isPrivate, bool mine, bool runsTheTable) =>
		kind == ShapeKind.Text && (mine || (runsTheTable && !isPrivate));

	//	Cells across a map: the picture over the grid, at least one
	public static int Columns(int width, int grid, int offset) => Math.Max(1, (width - offset + grid - 1) / grid);

	///	<summary>Rows across a map: the picture over the grid, at least one.</summary>
	public static int Rows(int height, int grid, int offset) => Math.Max(1, (height - offset + grid - 1) / grid);

	///	<summary>
	///	A master moves any token; a player only the tokens they control (their own characters, and those a master assigned
	///	them), on a map shown to the players and not hidden.
	///	</summary>
	public static bool CanMove(CampaignRole role, bool controls, bool mapShown, bool hidden) =>
		CampaignRules.RunsTheTable(role) || (controls && mapShown && !hidden);

	//	The most players a master can let move a token
	public const int MaxControllers = 12;

	//	A player pings at most once in this time (the others are not flooded)
	public static readonly TimeSpan PingEvery = TimeSpan.FromSeconds(3);
}

///	<summary>How a creature moves on the map: on foot, flying, climbing, swimming or burrowing.</summary>
public enum TokenMovement
{
	Walk = 0,
	Fly = 1,
	Climb = 2,
	Swim = 3,
	Burrow = 4
}

///	<summary>
///	Height on the map: a token's elevation in feet (above the ground; below it when burrowing or underwater), the
///	distance between two tokens counting it (5-5-5 in three dimensions: the larger of the two), the speeds of a statblock
///	by kind of movement, and the optional rule of the high ground.
///	</summary>
public static partial class MapHeight
{
	//	The deepest elevation, in feet
	public const int MinElevation = -500;

	//	The highest elevation, in feet
	public const int MaxElevation = 5000;

	//	The high ground: an attacker this many feet above the target has advantage (optional rule of the map)
	public const int HighGroundFeet = 10;

	///	<summary>Whether an elevation is within the limits and a multiple of 5 feet.</summary>
	public static bool Valid(int elevation) => elevation is >= MinElevation and <= MaxElevation && elevation % 5 == 0;

	///	<summary>The distance in cells counting the height: the larger of the gap on the map and the height between them.</summary>
	public static int Gap(int gap, int elevationA, int elevationB) => Math.Max(gap, Math.Abs(elevationA - elevationB) / 5);

	///	<summary>The cells a change of height costs: one per 5 feet, two when the creature lacks the speed for it.</summary>
	public static int Cost(int from, int to, bool hard) => Math.Abs(to - from) / 5 * (hard ? 2 : 1);

	///	<summary>Whether the attacker stands high enough above the target for the high ground.</summary>
	public static bool HighGround(int attacker, int target) => attacker - target >= HighGroundFeet;

	///	<summary>
	///	The speeds of a statblock's speed line by kind ("9 m, volare 18 m (fluttuare), nuotare 9 m" or "30 ft., fly 60 ft."),
	///	in feet; walking is the first number.
	///	</summary>
	public static Dictionary<TokenMovement, int> SpeedsOf(string? text)
	{
		var speeds = new Dictionary<TokenMovement, int>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return speeds;
		}
		foreach (System.Text.RegularExpressions.Match m in SpeedPart().Matches(text))
		{
			var word = m.Groups["kind"].Value.ToLowerInvariant();
			var value = double.Parse(m.Groups["n"].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
			var feet = m.Groups["unit"].Value.StartsWith('m') ? (int)Math.Round(value / 1.5 * 5) : (int)value;
			var kind = word switch
			{
				_ when word.StartsWith("vol") || word.StartsWith("fly") => TokenMovement.Fly,
				_ when word.StartsWith("nuot") || word.StartsWith("swim") => TokenMovement.Swim,
				_ when word.StartsWith("scal") || word.StartsWith("arramp") || word.StartsWith("climb") => TokenMovement.Climb,
				_ when word.StartsWith("scav") || word.StartsWith("burrow") => TokenMovement.Burrow,
				_ => TokenMovement.Walk
			};
			speeds.TryAdd(kind, feet);
		}
		return speeds;
	}

	[System.Text.RegularExpressions.GeneratedRegex(@"(?<kind>[A-Za-zàèéìòù]+)?\s*(?<n>\d+(?:[.,]\d+)?)\s*(?<unit>m|ft|feet|piedi)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase)]
	private static partial System.Text.RegularExpressions.Regex SpeedPart();
}
