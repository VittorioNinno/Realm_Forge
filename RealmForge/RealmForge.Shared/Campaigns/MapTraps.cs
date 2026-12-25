using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Campaigns;

///	<summary>
///	The skill that finds a hidden trap before it is sprung
///	</summary>
public enum TrapSpot
{
	Perception = 0,
	Investigation = 1
}

///	<summary>
///	What a trap does (a trap is a prop of type Trap: its cells are its area, its label its name, its state armed
///	(Closed), sprung (Open) or disarmed (Broken), hidden from the players until revealed). Kept in its TokenGear.
///	</summary>
public sealed class TrapSetup
{
	//	For the masters only
	public string? Notes { get; set; }

	//	The DC to find it (with Perception or Investigation), if any
	public int? SpotDc { get; set; }

	//	The skill that finds it
	public TrapSpot SpotSkill { get; set; }

	//	The save of whoever springs it (AbilityScore: 1 Strength ... 6 Charisma; 0 none) and its DC
	public int SaveAbility { get; set; }

	//	The DC of the save
	public int SaveDc { get; set; }

	//	The damage rolled when it springs (dice or a number), its type, half on a made save; the condition on a failed one
	public string? Damage { get; set; }

	//	The damage type
	public string? DamageType { get; set; }

	//	Whether a made save halves the damage
	public bool Half { get; set; }

	//	The condition put on a failed save
	public string? Condition { get; set; }

	//	The creature that springs it stops on its first cell (else it goes on through); the players see the trap once sprung
	public bool Stops { get; set; } = true;

	//	Whether the players see the trap once sprung
	public bool Reveal { get; set; }
}

///	<summary>
///	A trap in the way: its cells, and whether it stops whoever springs it
///	</summary>
public record TrapZone(Guid Id, IReadOnlySet<(int Col, int Row)> Cells, bool Stops);

///	<summary>
///	A trap sprung along a move: which, and the step of the way where the creature entered it
///	</summary>
public record TrapHit(Guid TrapId, int Step, (int Col, int Row) At);

///	<summary>
///	The rules of the traps on a map: a valid setup, and which armed traps a creature springs as it moves.
///	</summary>
public static class MapTraps
{
	//	The longest notes of a trap
	public const int MaxNotes = 1000;

	//	The longest damage text
	public const int MaxDamage = 40;

	//	The longest damage type text
	public const int MaxDamageType = 40;

	//	The highest DC
	public const int MaxDc = 40;

	//	The setup made valid (texts trimmed and cut), or null when it cannot be: a DC out of 1-40, a save without its DC,
	//	damage or a condition without a save, damage that is not dice or a number, a condition the table does not know
	public static TrapSetup? Clean(TrapSetup? setup)
	{
		if (setup is null)
		{
			return null;
		}
		static string? Text(string? text, int max)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			var trimmed = text.Trim();
			return trimmed.Length > max ? trimmed[..max].TrimEnd() : trimmed;
		}
		var damage = Text(setup.Damage, MaxDamage)?.Replace(" ", string.Empty).Replace('−', '-');
		var condition = Text(setup.Condition, 40);
		var saves = setup.SaveAbility is >= 1 and <= 6;
		if (setup.SaveAbility is < 0 or > 6 || (saves && setup.SaveDc is < 1 or > MaxDc) || setup.SpotDc is < 1 or > MaxDc
			|| !Enum.IsDefined(setup.SpotSkill) || (!saves && (damage is not null || condition is not null))
			|| (damage is not null && !DamageValid(damage)) || (condition is not null && !EncounterRules.Conditions.Contains(condition)))
		{
			return null;
		}
		return new TrapSetup
		{
			Notes = Text(setup.Notes, MaxNotes),
			SpotDc = setup.SpotDc,
			SpotSkill = setup.SpotSkill,
			SaveAbility = saves ? setup.SaveAbility : 0,
			SaveDc = saves ? setup.SaveDc : 0,
			Damage = damage,
			DamageType = damage is null ? null : Text(setup.DamageType, MaxDamageType),
			Half = damage is not null && setup.Half,
			Condition = condition,
			Stops = setup.Stops,
			Reveal = setup.Reveal
		};
	}

	//	Dice ("2d10+2") or a number of 0-1000
	public static bool DamageValid(string text) => DiceNotation.TryParse(text, out _) || (int.TryParse(text, out var flat) && flat is >= 0 and <= 1000);

	//	The cells a trap covers: the space of its prop
	public static IReadOnlySet<(int Col, int Row)> Area(GridType type, int col, int row, int size) =>
		MapTerrain.Footprint(type, col, row, size).ToHashSet();

	///	<summary>
	///	The armed traps a creature of this size springs along its way (the cells after its start, the last one where it
	///	ends), in the order it meets them: one it was already in at the start does not spring again, one that stops it
	///	ends the list (the creature stays on that step).
	///	</summary>
	public static List<TrapHit> Hits(GridType type, (int Col, int Row) from, IReadOnlyList<(int Col, int Row)> path, int size, IEnumerable<TrapZone> traps)
	{
		var hits = new List<TrapHit>();
		var start = MapTerrain.Footprint(type, from.Col, from.Row, size).ToHashSet();
		var waiting = traps.Where(t => !t.Cells.Overlaps(start)).ToList();
		for (var step = 0; step < path.Count && waiting.Count > 0; step++)
		{
			var covers = MapTerrain.Footprint(type, path[step].Col, path[step].Row, size).ToHashSet();
			foreach (var trap in waiting.Where(t => t.Cells.Overlaps(covers)).ToList())
			{
				hits.Add(new TrapHit(trap.Id, step, path[step]));
				waiting.Remove(trap);
				if (trap.Stops)
				{
					return hits;
				}
			}
		}
		return hits;
	}

	//	Where the creature ends its move: on the step of the first trap that stops it, else where it was going
	public static (int Col, int Row) StopAt(IReadOnlyList<TrapHit> hits, IEnumerable<TrapZone> traps, (int Col, int Row) to)
	{
		var stopping = traps.Where(t => t.Stops).Select(t => t.Id).ToHashSet();
		return hits.FirstOrDefault(h => stopping.Contains(h.TrapId))?.At ?? to;
	}
}
