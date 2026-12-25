using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns;

///	<summary>An award of the evening: who won it (as the log names them, with their colour) and the number behind it.</summary>
public sealed record SessionAward(string Key, string Roller, string Color, double Value, string? Detail = null);

///	<summary>
///	The awards of a session, from the rolls of its day that the whole table saw: the most natural 20s, the most natural 1s,
///	the best and the worst d20 average ("Cecchino", "Sfortuna Cronica"; from <see cref="MinD20ForAverage"/> d20s on, and only
///	when two people got there), the heaviest single hit ("Mano Pesante"; from <see cref="MinHitsForHeavy"/> hits that dealt
///	damage), the most finishing blows ("Colpo di Grazia"; from <see cref="MinFinishingBlows"/>), the biggest total, the most
///	rolls. A roll with advantage or disadvantage counts the die it kept. Hidden rolls do not count. A tie goes to whoever got
///	there first.
///	</summary>
public static class SessionAwards
{
	//	The d20s a person rolls before their average counts
	public const int MinD20ForAverage = 5;

	//	The hits that dealt damage before the heaviest one counts
	public const int MinHitsForHeavy = 3;

	//	The finishing blows before they count
	public const int MinFinishingBlows = 2;

	///	<summary>The awards of a set of rolls; hidden and removed rolls do not count.</summary>
	public static List<SessionAward> From(IEnumerable<CampaignRollDto> rolls)
	{
		var seen = rolls.Where(r => !r.Hidden && !r.Removed && r.Roller.Length > 0).OrderBy(r => r.CreatedAt).ToList();
		var awards = new List<SessionAward>();
		if (seen.Count == 0)
		{
			return awards;
		}
		var byRoller = seen.GroupBy(r => r.Roller).Select(g => new
		{
			Roller = g.Key,
			Color = g.Last().Color,
			First = g.First().CreatedAt,
			Rolls = g.Count(),
			D20 = g.SelectMany(r => r.Dice.Where(d => d.Sides == 20 && !d.Dropped)).Select(d => d.Value).ToList(),
			Hits = g.Where(r => r.Damage is > 0).ToList(),
			Finishers = g.Count(r => r.FinishingBlow)
		}).ToList();

		void Best<T>(string key, Func<T, double> value, IEnumerable<T> who, Func<T, (string Roller, string Color, DateTimeOffset First)> id, bool lowest = false, Func<T, string?>? detail = null)
		{
			var candidates = who.Select(w => (w, v: value(w))).Where(x => lowest || x.v > 0).ToList();
			if (candidates.Count == 0)
			{
				return;
			}
			var target = lowest ? candidates.Min(x => x.v) : candidates.Max(x => x.v);
			var winner = candidates.Where(x => x.v == target).OrderBy(x => id(x.w).First).First();
			var (roller, color, _) = id(winner.w);
			awards.Add(new SessionAward(key, roller, color, Math.Round(winner.v, 1), detail?.Invoke(winner.w)));
		}

		Best("nat20", r => r.D20.Count(v => v == 20), byRoller, r => (r.Roller, r.Color, r.First));
		Best("nat1", r => r.D20.Count(v => v == 1), byRoller, r => (r.Roller, r.Color, r.First));
		var averaged = byRoller.Where(r => r.D20.Count >= MinD20ForAverage).ToList();
		if (averaged.Count >= 2 && averaged.Max(r => r.D20.Average()) > averaged.Min(r => r.D20.Average()))
		{
			Best("sniper", r => r.D20.Average(), averaged, r => (r.Roller, r.Color, r.First));
			Best("jinx", r => r.D20.Average(), averaged, r => (r.Roller, r.Color, r.First), lowest: true);
		}
		Best("heavy", r => r.Hits.Max(h => h.Damage!.Value), byRoller.Where(r => r.Hits.Count >= MinHitsForHeavy), r => (r.Roller, r.Color, r.First),
			detail: r => r.Hits.OrderByDescending(h => h.Damage).ThenBy(h => h.CreatedAt).First().Label);
		Best("finisher", r => r.Finishers, byRoller.Where(r => r.Finishers >= MinFinishingBlows), r => (r.Roller, r.Color, r.First));
		Best("biggest", r => r.Total, seen, r => (r.Roller, r.Color, r.CreatedAt), detail: r => r.Label);
		Best("busiest", r => r.Rolls, byRoller, r => (r.Roller, r.Color, r.First));
		return awards;
	}
}
