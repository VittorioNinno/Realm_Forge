using RealmForge.Shared.Campaigns;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the round timers: durations read in both languages, and when a counter goes down and ends in the initiative order.
///	</summary>
public class RoundTimersTests
{
	///	<summary>
	///	A fight of three in initiative order (A, B, C), stepped on as the table does: the next turn, a new round after C
	///	</summary>
	private sealed class Fight
	{
		//	Three combatants in initiative order, A first
		public List<EncounterCombatant> Combatants { get; } = new()
		{
			new EncounterCombatant { Name = "A", Initiative = 20, MaxHp = 10, Hp = 10 },
			new EncounterCombatant { Name = "B", Initiative = 15, MaxHp = 10, Hp = 10 },
			new EncounterCombatant { Name = "C", Initiative = 10, MaxHp = 10, Hp = 10 }
		};

		//	The round
		public int Round { get; private set; } = 1;

		//	The combatant whose turn it is
		public Guid? CurrentId { get; private set; }

		public Fight()
		{
			CurrentId = A.Id;
		}

		//	The first combatant
		public EncounterCombatant A => Combatants[0];

		//	The second combatant
		public EncounterCombatant B => Combatants[1];

		//	The third combatant
		public EncounterCombatant C => Combatants[2];

		private List<EncounterCombatant> Acting => EncounterRules.Order(Combatants).Where(c => c.Kind == CombatantKind.Character || c.MaxHp == 0 || c.Hp > 0).ToList();

		///	<summary>Moves the initiative to the next combatant, returning the timers that ended.</summary>
		public List<RoundTimerEnd> Next()
		{
			var order = Acting;
			var (fromRound, fromId) = (Round, CurrentId);
			var next = order.FindIndex(c => c.Id == CurrentId) + 1;
			if (next >= order.Count)
			{
				next = 0;
				Round++;
			}
			CurrentId = order[next].Id;
			return RoundTimers.Advance(Combatants, order.Select(c => c.Id).ToHashSet(), fromRound, fromId, Round, CurrentId);
		}

		///	<summary>Takes the turn back to the previous combatant.</summary>
		public void Previous()
		{
			var order = Acting;
			var index = order.FindIndex(c => c.Id == CurrentId) - 1;
			if (index < 0)
			{
				index = order.Count - 1;
				Round--;
			}
			CurrentId = order[index].Id;
		}

		//	Steps until the turn of a combatant comes (at most a few rounds)
		public List<RoundTimerEnd> NextUntil(EncounterCombatant who, int round)
		{
			var ended = new List<RoundTimerEnd>();
			while (!(CurrentId == who.Id && Round == round))
			{
				ended.AddRange(Next());
			}
			return ended;
		}

		///	<summary>Starts a timer on a carrier, tied to the turn of an anchor.</summary>
		public RoundTimer Start(EncounterCombatant carrier, EncounterCombatant anchor, int rounds, RoundTick tick, string? condition = null,
			bool concentration = false, List<RoundTimerEnd>? ended = null) =>
			RoundTimers.Start(Combatants, Round, CurrentId, carrier.Id, anchor.Id, condition ?? "Bless", rounds, tick, condition,
				casterId: anchor.Id, concentration: concentration, ended: ended);
	}

	///	<summary>Checks that durations in rounds are read in both languages.</summary>
	[Theory]
	[InlineData("1 round", 1)]
	[InlineData("3 rounds", 3)]
	[InlineData("Concentration, up to 1 minute", 10)]
	[InlineData("Concentrazione, fino a 1 minuto", 10)]
	[InlineData("1 minuto", 10)]
	[InlineData("5 minutes", 50)]
	[InlineData("Concentration, up to 10 minutes", null)]
	[InlineData("1 hour", null)]
	[InlineData("Instantaneous", null)]
	[InlineData("Istantanea", null)]
	[InlineData(null, null)]
	public void Durations_in_rounds_are_read_in_both_languages(string? text, int? rounds) =>
		Assert.Equal(rounds, RoundTimers.RoundsOf(text));

	///	<summary>Checks that one minute is ten rounds.</summary>
	[Fact]
	public void One_minute_is_ten_rounds()
	{
		Assert.Equal(10, RoundTimers.RoundsPerMinute);
		Assert.Equal(10, RoundTimers.FromMinutes(1));
		Assert.Equal(30, RoundTimers.FromMinutes(3));
	}

	///	<summary>Checks that the counter goes down at the start of the casters turn and ends at zero.</summary>
	[Fact]
	public void The_counter_goes_down_at_the_start_of_the_casters_turn_and_ends_at_zero()
	{
		var fight = new Fight();
		//	A casts on its own turn: that turn does not count
		var bless = fight.Start(fight.B, fight.A, 2, RoundTick.TurnStart);
		Assert.Equal(2, bless.Rounds);

		Assert.Empty(fight.Next());
		Assert.Empty(fight.Next());
		Assert.Equal(2, bless.Rounds);

		//	Round 2, A's turn starts: one round gone
		Assert.Empty(fight.Next());
		Assert.Equal(2, fight.Round);
		Assert.Equal(1, bless.Rounds);

		//	Round 3, A's turn starts: it ends
		var ended = fight.NextUntil(fight.A, 3);
		var end = Assert.Single(ended);
		Assert.Equal(fight.B.Id, end.CarrierId);
		Assert.Equal(0, bless.Rounds);
		Assert.True(bless.Ended);
		Assert.Empty(RoundTimers.Live(fight.B));
	}

	///	<summary>
	///	Checks that a condition tied to its target ends at the end of the targets turn and comes off.
	///	</summary>
	[Fact]
	public void A_condition_tied_to_its_target_ends_at_the_end_of_the_targets_turn_and_comes_off()
	{
		var fight = new Fight();
		//	A stuns C for 1 round, until the end of C's next turn
		fight.Start(fight.C, fight.C, 1, RoundTick.TurnEnd, "stunned");
		Assert.Contains("stunned", fight.C.Conditions);

		Assert.Empty(fight.Next());
		Assert.Empty(fight.Next());
		//	C acts stunned for its whole turn
		Assert.Equal(fight.C.Id, fight.CurrentId);
		Assert.Contains("stunned", fight.C.Conditions);

		//	Its turn ends: the condition comes off
		var end = Assert.Single(fight.Next());
		Assert.True(end.ConditionRemoved);
		Assert.DoesNotContain("stunned", fight.C.Conditions);
	}

	///	<summary>Checks that started during the anchors own turn that turn does not count.</summary>
	[Fact]
	public void Started_during_the_anchors_own_turn_that_turn_does_not_count()
	{
		var fight = new Fight();
		//	On A's turn, A gets a condition until the end of its next turn
		var timer = fight.Start(fight.A, fight.A, 1, RoundTick.TurnEnd, "invisible");
		Assert.Empty(fight.Next());
		Assert.Equal(1, timer.Rounds);
		fight.NextUntil(fight.A, 2);
		Assert.Single(fight.Next());
		Assert.DoesNotContain("invisible", fight.A.Conditions);
	}

	///	<summary>Checks that counters tied to another turn wait for it.</summary>
	[Fact]
	public void Counters_tied_to_another_turn_wait_for_it()
	{
		var fight = new Fight();
		//	On A's turn, an effect on A tied to the start of C's turn
		var timer = fight.Start(fight.A, fight.C, 1, RoundTick.TurnStart);
		Assert.Empty(fight.Next());
		Assert.Equal(1, timer.Rounds);
		Assert.Single(fight.Next());
		Assert.Equal(fight.C.Id, fight.CurrentId);
		Assert.True(timer.Ended);
	}

	///	<summary>Checks that each round of one minute counts once.</summary>
	[Fact]
	public void Each_round_of_one_minute_counts_once()
	{
		var fight = new Fight();
		var timer = fight.Start(fight.A, fight.A, RoundTimers.FromMinutes(1), RoundTick.TurnStart);
		for (var round = 2; round <= 10; round++)
		{
			Assert.Empty(fight.NextUntil(fight.A, round));
			Assert.Equal(11 - round, timer.Rounds);
		}
		Assert.Single(fight.NextUntil(fight.A, 11));
	}

	///	<summary>Checks that a turn taken back and given again does not count twice.</summary>
	[Fact]
	public void A_turn_taken_back_and_given_again_does_not_count_twice()
	{
		var fight = new Fight();
		var timer = fight.Start(fight.A, fight.B, 3, RoundTick.TurnStart);
		fight.Next();
		Assert.Equal(2, timer.Rounds);
		fight.Previous();
		fight.Next();
		Assert.Equal(2, timer.Rounds);
	}

	///	<summary>Checks that an anchor out of the turns counts at every new round.</summary>
	[Fact]
	public void An_anchor_out_of_the_turns_counts_at_every_new_round()
	{
		var fight = new Fight();
		var timer = fight.Start(fight.A, fight.B, 2, RoundTick.TurnStart);
		//	B drops: skipped, the counter goes on at every new round
		fight.B.Hp = 0;
		fight.Next();
		Assert.Equal(2, timer.Rounds);
		fight.Next();
		Assert.Equal(2, fight.Round);
		Assert.Equal(1, timer.Rounds);
		Assert.Single(fight.NextUntil(fight.A, 3));
	}

	///	<summary>Checks that ended timers stay for one step for the notices then go.</summary>
	[Fact]
	public void Ended_timers_stay_for_one_step_for_the_notices_then_go()
	{
		var fight = new Fight();
		fight.Start(fight.B, fight.B, 1, RoundTick.TurnStart);
		Assert.Single(fight.Next());
		Assert.Single(RoundTimers.JustEnded(fight.Combatants));
		fight.Next();
		Assert.Empty(RoundTimers.JustEnded(fight.Combatants));
		Assert.Empty(fight.B.Timers);
	}

	///	<summary>Checks that a condition kept by another running timer stays.</summary>
	[Fact]
	public void A_condition_kept_by_another_running_timer_stays()
	{
		var fight = new Fight();
		fight.Start(fight.C, fight.C, 1, RoundTick.TurnEnd, "frightened");
		var longer = RoundTimers.Start(fight.Combatants, fight.Round, fight.CurrentId, fight.C.Id, fight.A.Id, "Fear", 3, RoundTick.TurnStart, "frightened");
		fight.NextUntil(fight.A, 2);
		Assert.Contains("frightened", fight.C.Conditions);
		Assert.False(longer.Ended);
	}

	///	<summary>Checks that a new concentration of the same caster ends the old one.</summary>
	[Fact]
	public void A_new_concentration_of_the_same_caster_ends_the_old_one()
	{
		var fight = new Fight();
		fight.C.Conditions.Add(EncounterRules.Concentrating);
		var first = RoundTimers.Start(fight.Combatants, 1, fight.CurrentId, fight.A.Id, fight.C.Id, "Bless", 10, RoundTick.TurnStart, casterId: fight.C.Id, concentration: true);
		var ended = new List<RoundTimerEnd>();
		RoundTimers.Start(fight.Combatants, 1, fight.CurrentId, fight.B.Id, fight.C.Id, "Hex", 10, RoundTick.TurnStart, casterId: fight.C.Id, concentration: true, ended: ended);
		Assert.True(first.Ended);
		Assert.Equal(first.Id, Assert.Single(ended).Timer.Id);
		Assert.Single(RoundTimers.Live(fight.B));
	}

	///	<summary>Checks that a monster loses its concentration with the last effect.</summary>
	[Fact]
	public void A_monster_loses_its_concentration_with_the_last_effect()
	{
		var fight = new Fight();
		fight.B.Conditions.Add(EncounterRules.Concentrating);
		fight.Start(fight.A, fight.B, 1, RoundTick.TurnStart, concentration: true);
		Assert.Single(fight.Next());
		Assert.DoesNotContain(EncounterRules.Concentrating, fight.B.Conditions);
	}

	///	<summary>Checks that the same effect started again replaces the old one.</summary>
	[Fact]
	public void The_same_effect_started_again_replaces_the_old_one()
	{
		var fight = new Fight();
		fight.Start(fight.B, fight.B, 2, RoundTick.TurnEnd, "prone");
		fight.Start(fight.B, fight.B, 5, RoundTick.TurnEnd, "prone");
		var timer = Assert.Single(RoundTimers.Live(fight.B));
		Assert.Equal(5, timer.Rounds);
		Assert.Single(fight.B.Conditions, "prone");
	}

	///	<summary>Checks that durations are kept within limits.</summary>
	[Fact]
	public void Durations_are_kept_within_limits()
	{
		var fight = new Fight();
		Assert.Equal(1, fight.Start(fight.A, fight.A, 0, RoundTick.TurnStart).Rounds);
		Assert.Equal(RoundTimers.MaxRounds, RoundTimers.Start(fight.Combatants, 1, null, fight.B.Id, fight.B.Id, "Long", 500, RoundTick.TurnStart).Rounds);
	}

	///	<summary>Checks that stopping a timer takes its condition off.</summary>
	[Fact]
	public void Stopping_a_timer_takes_its_condition_off()
	{
		var fight = new Fight();
		var timer = fight.Start(fight.B, fight.B, 3, RoundTick.TurnEnd, "restrained");
		var end = RoundTimers.Stop(fight.Combatants, timer.Id);
		Assert.NotNull(end);
		Assert.True(end!.ConditionRemoved);
		Assert.Empty(fight.B.Timers);
		Assert.DoesNotContain("restrained", fight.B.Conditions);
		Assert.Null(RoundTimers.Stop(fight.Combatants, timer.Id));
	}

	///	<summary>Checks that closing the fight clears every timer and its condition.</summary>
	[Fact]
	public void Closing_the_fight_clears_every_timer_and_its_condition()
	{
		var fight = new Fight();
		fight.Start(fight.A, fight.A, 10, RoundTick.TurnStart);
		fight.Start(fight.B, fight.A, 3, RoundTick.TurnEnd, "blinded");
		fight.Start(fight.C, fight.C, 1, RoundTick.TurnEnd, "poisoned");
		fight.C.Conditions.Add("prone");
		fight.Next();

		var cleared = RoundTimers.Clear(fight.Combatants);
		Assert.Equal(3, cleared.Count);
		Assert.All(fight.Combatants, c => Assert.Empty(c.Timers));
		Assert.DoesNotContain("blinded", fight.B.Conditions);
		Assert.DoesNotContain("poisoned", fight.C.Conditions);
		//	A condition put on without a duration stays
		Assert.Contains("prone", fight.C.Conditions);
	}

	///	<summary>Checks that resetting the fight ends only the timers still running.</summary>
	[Fact]
	public void Resetting_the_fight_ends_only_the_timers_still_running()
	{
		var fight = new Fight();
		fight.Start(fight.B, fight.B, 1, RoundTick.TurnStart);
		fight.Next();
		Assert.Single(RoundTimers.JustEnded(fight.Combatants));
		Assert.Empty(RoundTimers.Clear(fight.Combatants));
		Assert.Empty(RoundTimers.JustEnded(fight.Combatants));
	}

	///	<summary>Checks that a combatant leaving takes its timers and the ones tied to it count by rounds.</summary>
	[Fact]
	public void A_combatant_leaving_takes_its_timers_and_the_ones_tied_to_it_count_by_rounds()
	{
		var fight = new Fight();
		fight.Start(fight.B, fight.B, 3, RoundTick.TurnEnd, "grappled");
		var tied = fight.Start(fight.A, fight.B, 2, RoundTick.TurnStart);
		var gone = RoundTimers.Leave(fight.B, fight.Combatants);
		Assert.Single(gone);
		Assert.DoesNotContain("grappled", fight.B.Conditions);
		fight.Combatants.Remove(fight.B);

		fight.Next();
		Assert.Equal(2, tied.Rounds);
		fight.Next();
		Assert.Equal(1, tied.Rounds);
	}
}
