using System.Text.RegularExpressions;

namespace RealmForge.Shared.Campaigns;

///	<summary>
///	When the counter of a timer in rounds goes down: at the start of its anchor's turn (a spell or a feature tied to
///	its caster: it lasts until the start of the caster's turn N rounds later) or at the end of it (a condition tied to
///	its target: it lasts until the end of the target's N-th turn).
///	</summary>
public enum RoundTick
{
	TurnStart = 1,
	TurnEnd = 2
}

///	<summary>
///	A short effect counted in rounds of a fight (1 round, 1 minute = 10 rounds, a number of rounds), carried by the
///	combatant it is on. Its counter is tied to the turn of a combatant (the anchor: the caster or the target); when the
///	anchor is no longer in the fight the counter goes down at the start of every round. Condition: the condition it
///	put on its carrier, taken off when it ends; SpellId and Concentration: the spell it comes from.
///	</summary>
public sealed class RoundTimer
{
	//	The id of the timer
	public Guid Id { get; set; } = Guid.NewGuid();

	//	The name shown on the combatant ("Bless", "Stunning Strike")
	public string Name { get; set; } = string.Empty;

	//	The condition it puts on its carrier, taken off when it ends
	public string? Condition { get; set; }

	//	The spell it comes from
	public Guid? SpellId { get; set; }

	//	Whether that spell needs concentration (it ends when the concentration does)
	public bool Concentration { get; set; }

	//	The combatant whose turn moves the counter, and who cast it (null: nobody in the fight)
	public Guid AnchorId { get; set; }

	//	The combatant who cast it
	public Guid? CasterId { get; set; }

	//	Whether the counter goes down at the start or at the end of the anchor's turn
	public RoundTick Tick { get; set; } = RoundTick.TurnStart;

	//	The rounds left and the rounds it started with
	public int Rounds { get; set; }

	//	The rounds it started with
	public int Total { get; set; }

	//	The moments of the fight that already moved the counter (round, anchor, start or end): a turn taken back and
	//	given again does not count twice
	public List<string> Ticks { get; set; } = new();

	//	Ended at the last step of the initiative: kept until the next one, so every table shows the notice
	public bool Ended { get; set; }
}

///	<summary>A timer that ended (or was cleared) and the combatant that carried it.</summary>
public sealed record RoundTimerEnd(Guid CarrierId, RoundTimer Timer, bool ConditionRemoved);

///	<summary>
///	The timers in rounds of a fight: started on a combatant, moved on with the initiative, ended at 0 (taking off the
///	condition they put), cleared when the fight is over. Pure rules on the combatants of an encounter: the callers
///	write the sheets, the log and the encounter.
///	</summary>
public static class RoundTimers
{
	//	Rounds in one minute
	public const int RoundsPerMinute = 10;

	//	The longest timer, in rounds
	public const int MaxRounds = 100;

	//	The most timers a combatant carries
	public const int MaxPerCombatant = 12;

	//	The longest name of a timer
	public const int MaxNameLength = 60;

	//	"1 round", "3 rounds", "1 turno"; "1 minute", "Concentration, up to 1 minute", "fino a 1 minuto"
	private static readonly Regex RoundPattern = new(@"(\d+)\s*(rounds?|turn[oi])\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	private static readonly Regex MinutePattern = new(@"(\d+)\s*minut[eoi]s?\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	///	<summary>The rounds in some minutes (1 minute = 10 rounds).</summary>
	public static int FromMinutes(int minutes) => Math.Max(0, minutes) * RoundsPerMinute;

	///	<summary>
	///	The rounds a spell or a feature lasts, from its duration as printed: rounds as they are, minutes shorter than
	///	the ones the game clock follows (<see cref="GameClock.ShortestTracked"/>) ten rounds each; null for an instant,
	///	longer durations or anything else.
	///	</summary>
	public static int? RoundsOf(string? duration)
	{
		if (string.IsNullOrWhiteSpace(duration))
		{
			return null;
		}
		if (RoundPattern.Match(duration) is { Success: true } rounds && int.TryParse(rounds.Groups[1].Value, out var count))
		{
			return count is >= 1 and <= MaxRounds ? count : null;
		}
		if (MinutePattern.Match(duration) is { Success: true } minutes && int.TryParse(minutes.Groups[1].Value, out var amount)
			&& amount >= 1 && amount < GameClock.ShortestTracked)
		{
			return FromMinutes(amount);
		}
		return null;
	}

	///	<summary>The timers still running on a combatant.</summary>
	public static IEnumerable<RoundTimer> Live(EncounterCombatant c) => c.Timers.Where(t => !t.Ended);

	///	<summary>
	///	Starts a timer on a combatant (the carrier), tied to the turn of the anchor: its condition put on the carrier, a
	///	timer of the same name and condition on it replaced. Started during the anchor's own turn, that turn does not
	///	count. A spell with concentration ends the other concentration effects of the same caster (in Ended).
	///	</summary>
	public static RoundTimer Start(IList<EncounterCombatant> combatants, int round, Guid? currentId, Guid carrierId, Guid anchorId,
		string name, int rounds, RoundTick tick, string? condition = null, Guid? spellId = null, Guid? casterId = null,
		bool concentration = false, List<RoundTimerEnd>? ended = null)
	{
		var carrier = combatants.First(c => c.Id == carrierId);
		var at = Math.Max(1, round);
		if (concentration && casterId is { } caster)
		{
			foreach (var holder in combatants)
			{
				foreach (var old in Live(holder).Where(t => t.Concentration && t.CasterId == caster).ToList())
				{
					ended?.Add(Finish(holder, old, combatants));
				}
			}
		}
		foreach (var same in Live(carrier).Where(t => t.Name == name && t.Condition == condition).ToList())
		{
			carrier.Timers.Remove(same);
		}
		var timer = new RoundTimer
		{
			Name = name.Length > MaxNameLength ? name[..MaxNameLength] : name,
			Condition = condition,
			SpellId = spellId,
			Concentration = concentration,
			AnchorId = anchorId,
			CasterId = casterId,
			Tick = tick,
			Rounds = Math.Clamp(rounds, 1, MaxRounds),
			Total = Math.Clamp(rounds, 1, MaxRounds)
		};
		if (currentId == anchorId)
		{
			timer.Ticks.Add(Key(at, anchorId, tick));
		}
		carrier.Timers.Add(timer);
		while (carrier.Timers.Count(t => !t.Ended) > MaxPerCombatant)
		{
			carrier.Timers.Remove(carrier.Timers.First(t => !t.Ended));
		}
		if (condition is not null && !carrier.Conditions.Contains(condition))
		{
			carrier.Conditions.Add(condition);
		}
		//	A creature without a sheet shows its concentration on the fight (a character's is on its sheet)
		if (concentration && casterId is { } concentrating && combatants.FirstOrDefault(c => c.Id == concentrating) is { Kind: not CombatantKind.Character } concentrator
			&& !concentrator.Conditions.Contains(EncounterRules.Concentrating))
		{
			concentrator.Conditions.Add(EncounterRules.Concentrating);
		}
		return timer;
	}

	///	<summary>
	///	The initiative moves on, from the turn of one combatant to the next one (a new round when toRound is past
	///	fromRound): the counters tied to the turn that ends (TurnEnd) and to the one that starts (TurnStart) go down,
	///	and those of anchors no longer taking turns (out of the fight, or skipped) at a new round. The timers ended at
	///	the step before are gone; those that reach 0 now end (their condition taken off) and are returned.
	///	</summary>
	public static List<RoundTimerEnd> Advance(IList<EncounterCombatant> combatants, IReadOnlyCollection<Guid> acting,
		int fromRound, Guid? fromId, int toRound, Guid? toId)
	{
		Purge(combatants);
		var ended = new List<RoundTimerEnd>();
		foreach (var carrier in combatants)
		{
			foreach (var timer in Live(carrier).ToList())
			{
				string? key = null;
				if (!acting.Contains(timer.AnchorId))
				{
					key = toRound > fromRound ? $"{toRound}:r" : null;
				}
				else if (timer.Tick == RoundTick.TurnEnd && fromId == timer.AnchorId)
				{
					key = Key(Math.Max(1, fromRound), timer.AnchorId, RoundTick.TurnEnd);
				}
				else if (timer.Tick == RoundTick.TurnStart && toId == timer.AnchorId)
				{
					key = Key(Math.Max(1, toRound), timer.AnchorId, RoundTick.TurnStart);
				}
				if (key is null || timer.Ticks.Contains(key))
				{
					continue;
				}
				timer.Ticks.Add(key);
				timer.Rounds = Math.Max(0, timer.Rounds - 1);
				if (timer.Rounds == 0)
				{
					ended.Add(Finish(carrier, timer, combatants));
				}
			}
		}
		return ended;
	}

	///	<summary>
	///	Ends a timer at once (a master takes it off): its condition taken off its carrier. Null when there is no such
	///	timer running.
	///	</summary>
	public static RoundTimerEnd? Stop(IList<EncounterCombatant> combatants, Guid timerId)
	{
		foreach (var carrier in combatants)
		{
			if (Live(carrier).FirstOrDefault(t => t.Id == timerId) is { } timer)
			{
				var end = Finish(carrier, timer, combatants);
				carrier.Timers.Remove(timer);
				return end;
			}
		}
		return null;
	}

	///	<summary>
	///	The fight is over (or starts over): every timer goes, the conditions of those still running taken off their
	///	carriers. Returns the ones that were still running.
	///	</summary>
	public static List<RoundTimerEnd> Clear(IList<EncounterCombatant> combatants)
	{
		var cleared = new List<RoundTimerEnd>();
		foreach (var carrier in combatants)
		{
			foreach (var timer in Live(carrier).ToList())
			{
				cleared.Add(Finish(carrier, timer, combatants));
			}
			carrier.Timers.Clear();
		}
		return cleared;
	}

	///	<summary>
	///	A combatant leaves the fight: the timers it carries go (their conditions taken off) and are returned; the
	///	timers tied to its turn go on at every new round.
	///	</summary>
	public static List<RoundTimerEnd> Leave(EncounterCombatant leaving, IList<EncounterCombatant> combatants)
	{
		var gone = Live(leaving).Select(t => Finish(leaving, t, combatants)).ToList();
		leaving.Timers.Clear();
		return gone;
	}

	///	<summary>The timers ended at the last step of the initiative, for the notices of the tables.</summary>
	public static IEnumerable<RoundTimerEnd> JustEnded(IEnumerable<EncounterCombatant> combatants) =>
		combatants.SelectMany(c => c.Timers.Where(t => t.Ended).Select(t => new RoundTimerEnd(c.Id, t, t.Condition is not null)));

	///	<summary>Takes the timers ended at the last step away.</summary>
	public static void Purge(IEnumerable<EncounterCombatant> combatants)
	{
		foreach (var c in combatants)
		{
			c.Timers.RemoveAll(t => t.Ended);
		}
	}

	///	<summary>
	///	Whether a caster still keeps the concentration on a spell through some timer that is running (to know whether
	///	the concentration ends with the one that just ended).
	///	</summary>
	public static bool Concentrates(IEnumerable<EncounterCombatant> combatants, Guid casterId) =>
		combatants.Any(c => Live(c).Any(t => t.Concentration && t.CasterId == casterId));

	private static RoundTimerEnd Finish(EncounterCombatant carrier, RoundTimer timer, IList<EncounterCombatant> combatants)
	{
		timer.Ended = true;
		timer.Rounds = 0;
		var removed = false;
		if (timer.Condition is { } key && !Live(carrier).Any(t => t.Condition == key))
		{
			removed = carrier.Conditions.Remove(key);
		}
		//	A creature without a sheet loses its concentration with the last effect it held it for
		if (timer.Concentration && timer.CasterId is { } casterId && !Concentrates(combatants, casterId)
			&& combatants.FirstOrDefault(c => c.Id == casterId) is { Kind: not CombatantKind.Character } caster)
		{
			caster.Conditions.Remove(EncounterRules.Concentrating);
		}
		return new RoundTimerEnd(carrier.Id, timer, removed);
	}

	private static string Key(int round, Guid anchorId, RoundTick tick) => $"{round}:{anchorId:N}:{(tick == RoundTick.TurnStart ? "s" : "e")}";
}
