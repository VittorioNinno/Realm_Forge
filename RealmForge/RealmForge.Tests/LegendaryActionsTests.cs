using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Monsters;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the legendary and lair actions: the numbers read from a statblock in English and Italian, the spending of
///	the actions, their return at the start of the turn, and the reminder of the lair at initiative 20.
///	</summary>
public class LegendaryActionsTests
{
	private const string English = "The aboleth can take 3 legendary actions, choosing from the options below.\n\n***Detect.*** The aboleth makes a Wisdom (Perception) check.\n\n***Tail Swipe.*** The aboleth makes one tail attack.\n\n***Psychic Drain (Costs 2 Actions).*** One creature charmed by the aboleth takes 10 (3d6) psychic damage.";

	private const string Italian = "L'aboleth può eseguire 2 azioni leggendarie a scelta tra le opzioni seguenti.\n\n***Individuazione.*** L'aboleth effettua una prova.\n\n***Risucchio psichico (costa 2 azioni).*** Una creatura subisce danni.";

	///	<summary>Checks that the actions per round and the options with their cost are read in both languages.</summary>
	[Fact]
	public void The_statblock_is_read_in_both_languages()
	{
		Assert.Equal(3, LegendaryActions.PerRound(English));
		Assert.Equal(2, LegendaryActions.PerRound(Italian));
		Assert.Equal(0, LegendaryActions.PerRound(""));
		Assert.Equal(LegendaryActions.DefaultPerRound, LegendaryActions.PerRound("***Bite.*** It bites."));
		var options = LegendaryActions.Options(English);
		Assert.Equal(new[] { "Detect", "Tail Swipe", "Psychic Drain" }, options.Select(o => o.Name));
		Assert.Equal(new[] { 1, 1, 2 }, options.Select(o => o.Cost));
		Assert.Equal(2, LegendaryActions.Options(Italian).Single(o => o.Name == "Risucchio psichico").Cost);
	}

	///	<summary>Checks that actions are spent only while enough are left, and come back when the turn starts.</summary>
	[Fact]
	public void Actions_are_spent_and_come_back_at_the_start_of_the_turn()
	{
		var dragon = new EncounterCombatant { LegendaryMax = 3 };
		Assert.True(LegendaryActions.Spend(dragon, 2));
		Assert.False(LegendaryActions.Spend(dragon, 2));
		Assert.Equal(1, LegendaryActions.Left(dragon));
		EncounterRules.StartTurn(dragon);
		Assert.Equal(3, LegendaryActions.Left(dragon));
	}

	///	<summary>Checks that the lair is due once the initiative goes below 20, once per round.</summary>
	[Fact]
	public void The_lair_acts_once_per_round_at_initiative_20()
	{
		var lair = new EncounterCombatant { Kind = CombatantKind.Monster, InLair = true, MaxHp = 100, Hp = 100, Initiative = 12 };
		var fast = new EncounterCombatant { Initiative = 22 };
		var slow = new EncounterCombatant { Initiative = 15 };
		Assert.Same(lair, LegendaryActions.LairOf(new[] { fast, lair, slow }));
		Assert.False(LegendaryActions.LairDue(lair, 1, fast));
		Assert.True(LegendaryActions.LairDue(lair, 1, slow));
		LegendaryActions.LairActed(lair, 1);
		Assert.False(LegendaryActions.LairDue(lair, 1, slow));
		Assert.True(LegendaryActions.LairDue(lair, 2, slow));
		lair.Hp = 0;
		Assert.Null(LegendaryActions.LairOf(new[] { lair }));
	}
}
