namespace RealmForge.Shared.Campaigns;

///	<summary>
///	What a ranged attack looks like before it is rolled: how far the target is (the height between the two included), in
///	which band of the weapon's range it falls, and the cover between them along the line from the middle of the attacker
///	to the middle of the target.
///	</summary>
///	<param name="Gap">The distance in cells, the height between the two included (MapHeight.Gap).</param>
///	<param name="Can">Whether the target is within reach or range.</param>
///	<param name="Far">Past the normal range, within the long range: the attack has disadvantage.</param>
///	<param name="Cover">0 none, 2 half, 5 three-quarters, MapTerrain.TotalCover behind a wall or a closed door.</param>
///	<param name="ByCreature">The cover comes from a creature in the way (half cover), not from the terrain.</param>
public sealed record ShotPreview(int Gap, bool Can, bool Far, int Cover, bool ByCreature)
{
	//	Whether total cover stops the shot
	public bool Blocked => Cover >= MapTerrain.TotalCover;

	//	What is added to the target's armour class: nothing when the cover is waived (total cover is never waived, it
	//	stops the attack)
	public int ArmorBonus(bool ignoreCover) => Blocked || ignoreCover ? 0 : Cover;

	//	Whether the long range still gives disadvantage
	public bool LongDisadvantage(bool ignoreLongRange) => Can && Far && !ignoreLongRange;
}

///	<summary>
///	The line of fire between two tokens: the cells it crosses and what stands in them. On a square grid the cells are the
///	exact ones the segment passes through (a line running through a corner does not touch the two cells beside it); on
///	hexagons the line is sampled finely.
///	</summary>
public static class LineOfFire
{
	private const double Epsilon = 1e-9;

	///	<summary>The cells crossed by a segment, in order, the cells of its two ends included.</summary>
	public static List<(int Col, int Row)> Crossed(GridType type, int grid, int offsetX, int offsetY, (double X, double Y) a, (double X, double Y) b)
	{
		return type == GridType.Square && grid > 0
			? SquareCells(grid, offsetX, offsetY, a, b)
			: Sampled(type, grid, offsetX, offsetY, a, b);
	}

	//	A walk through the squares (Amanatides and Woo): from the cell of one end, always into the next cell whose border
	//	the segment meets first; through a corner it goes on diagonally
	private static List<(int Col, int Row)> SquareCells(int grid, int offsetX, int offsetY, (double X, double Y) a, (double X, double Y) b)
	{
		var x0 = (a.X - offsetX) / grid;
		var y0 = (a.Y - offsetY) / grid;
		var x1 = (b.X - offsetX) / grid;
		var y1 = (b.Y - offsetY) / grid;
		var col = (int)Math.Floor(x0);
		var row = (int)Math.Floor(y0);
		var endCol = (int)Math.Floor(x1);
		var endRow = (int)Math.Floor(y1);
		var cells = new List<(int Col, int Row)> { (col, row) };
		var dx = x1 - x0;
		var dy = y1 - y0;
		var stepCol = Math.Sign(dx);
		var stepRow = Math.Sign(dy);
		//	How far along the segment (0 to 1) the next vertical and horizontal borders are, and the distance between two
		var nextX = stepCol == 0 ? double.PositiveInfinity : ((stepCol > 0 ? col + 1 : col) - x0) / dx;
		var nextY = stepRow == 0 ? double.PositiveInfinity : ((stepRow > 0 ? row + 1 : row) - y0) / dy;
		var deltaX = stepCol == 0 ? double.PositiveInfinity : Math.Abs(1 / dx);
		var deltaY = stepRow == 0 ? double.PositiveInfinity : Math.Abs(1 / dy);
		var guard = Math.Abs(endCol - col) + Math.Abs(endRow - row) + 2;
		while ((col != endCol || row != endRow) && guard-- > 0)
		{
			if (Math.Min(nextX, nextY) > 1 + Epsilon)
			{
				break;
			}
			if (Math.Abs(nextX - nextY) < Epsilon)
			{
				//	Exactly through a corner: neither cell beside it is crossed
				col += stepCol;
				row += stepRow;
				nextX += deltaX;
				nextY += deltaY;
			}
			else if (nextX < nextY)
			{
				col += stepCol;
				nextX += deltaX;
			}
			else
			{
				row += stepRow;
				nextY += deltaY;
			}
			cells.Add((col, row));
		}
		return cells;
	}

	private static List<(int Col, int Row)> Sampled(GridType type, int grid, int offsetX, int offsetY, (double X, double Y) a, (double X, double Y) b)
	{
		var length = Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
		var steps = Math.Max(1, (int)Math.Ceiling(length / Math.Max(1, grid / 6.0)));
		var cells = new List<(int Col, int Row)>();
		for (var i = 0; i <= steps; i++)
		{
			var cell = MapGeometry.Nearest(type, grid, offsetX, offsetY, a.X + (b.X - a.X) * i / steps, a.Y + (b.Y - a.Y) * i / steps);
			if (cells.Count == 0 || cells[^1] != cell)
			{
				cells.Add(cell);
			}
		}
		return cells;
	}

	///	<summary>
	///	The cover along a line: the cells crossed, those in <paramref name="own"/> left out. A wall or a closed door stops
	///	it (TotalCover), a low wall gives half cover, an arrow slit three-quarters, a creature in the way half cover.
	///	</summary>
	public static (int Cover, bool ByCreature) CoverAlong(GridType type, int grid, int offsetX, int offsetY,
		IReadOnlyDictionary<(int Col, int Row), TerrainKind> terrain, IReadOnlySet<(int Col, int Row)> closed,
		(double X, double Y) a, (double X, double Y) b, IReadOnlySet<(int Col, int Row)> own, IReadOnlySet<(int Col, int Row)>? creatures = null)
	{
		var cover = 0;
		var creature = false;
		foreach (var cell in Crossed(type, grid, offsetX, offsetY, a, b))
		{
			if (own.Contains(cell))
			{
				continue;
			}
			if (closed.Contains(cell))
			{
				return (MapTerrain.TotalCover, false);
			}
			switch (terrain.GetValueOrDefault(cell))
			{
				case TerrainKind.Wall:
					return (MapTerrain.TotalCover, false);
				case TerrainKind.ThreeQuarterCover:
					cover = Math.Max(cover, 5);
					break;
				case TerrainKind.HalfCover:
					cover = Math.Max(cover, 2);
					break;
			}
			if (creatures?.Contains(cell) == true)
			{
				creature = true;
			}
		}
		//	A creature in the way gives half cover, unless the terrain already gives as much or more
		return creature && cover < 2 ? (2, true) : (cover, false);
	}

	///	<summary>
	///	The preview of an attack: the distance with the height, the band of the range, the cover from the terrain and the
	///	creatures in between (<paramref name="creatures"/>: the other creatures on the map, the two tokens are left out).
	///	</summary>
	public static ShotPreview Preview(GridType type, int grid, int offsetX, int offsetY,
		IReadOnlyDictionary<(int Col, int Row), TerrainKind> terrain, IReadOnlySet<(int Col, int Row)> closed,
		(int Col, int Row, int Size, int Elevation) from, (int Col, int Row, int Size, int Elevation) to, AttackReach reach,
		IEnumerable<(int Col, int Row, int Size)>? creatures = null)
	{
		var gap = MapHeight.Gap(TableCombat.Gap(type, from.Col, from.Row, from.Size, to.Col, to.Row, to.Size), from.Elevation, to.Elevation);
		var (can, far) = reach.At(gap);
		var a = MapGeometry.Center(type, grid, offsetX, offsetY, from.Col, from.Row, from.Size);
		var b = MapGeometry.Center(type, grid, offsetX, offsetY, to.Col, to.Row, to.Size);
		var own = MapTerrain.Footprint(type, from.Col, from.Row, from.Size).Concat(MapTerrain.Footprint(type, to.Col, to.Row, to.Size)).ToHashSet();
		var others = creatures?.SelectMany(c => MapTerrain.Footprint(type, c.Col, c.Row, c.Size)).Where(c => !own.Contains(c)).ToHashSet();
		var (cover, byCreature) = CoverAlong(type, grid, offsetX, offsetY, terrain, closed, a, b, own, others);
		return new ShotPreview(gap, can, far, cover, byCreature);
	}
}
