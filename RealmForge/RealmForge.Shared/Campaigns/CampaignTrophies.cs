namespace RealmForge.Shared.Campaigns;

///	<summary>What a campaign trophy counts, inside one campaign.</summary>
public enum CampaignTrophyMeasure
{
	//	Once: the party fell (every character down when a fight ended) and the person kept playing afterwards
	PartyWipeSurvived = 1,

	//	Strong monsters (challenge rating from CampaignTrophies.BossChallenge) down when a fight was won
	BossesDefeated = 2,

	//	Cards and strings the person put on the investigation board
	BoardContributions = 3,

	//	Sessions marked as played, from the day before the person joined
	SessionsPlayed = 4,

	//	Hits of the person's rolls that took the target to 0 hit points
	FinishingBlows = 5,

	//	Natural 20s of the person's d20s in this campaign
	NaturalTwenties = 6
}

///	<summary>
///	A trophy that is earned inside one campaign (the same one can be earned in each campaign): what it counts, how far,
///	and the token frame it unlocks, if any.
///	</summary>
public sealed record CampaignTrophy(string Key, CampaignTrophyMeasure Measure, int Target, string? Frame);

///	<summary>
///	What a person has done in one campaign, as counted while they played (the dice log keeps only its latest rolls, so
///	these are counted as each roll and each ended fight is saved) plus what is read from the campaign when asked.
///	</summary>
public sealed record CampaignCounters(
	int Rolls = 0,
	int NaturalTwenties = 0,
	int FinishingBlows = 0,
	int BossesDefeated = 0,
	int PartyWipes = 0,
	int RollsSinceWipe = 0,
	int SessionsPlayed = 0,
	int BoardContributions = 0);

///	<summary>
///	The campaign trophies and their rules. The tutorial campaign is practice: nothing in it is ever counted (the server
///	skips it everywhere it counts, see <see cref="Counts"/>).
///	</summary>
public static class CampaignTrophies
{
	///	<summary>A monster of this challenge rating or more is a boss.</summary>
	public const decimal BossChallenge = 5m;

	///	<summary>Rolls a person has to make after the party fell for "survived": they sat down again and played on.</summary>
	public const int RollsToSurvive = 3;

	///	<summary>A party needs at least this many characters in the fight for its fall to be a party wipe.</summary>
	public const int MinPartyForWipe = 2;

	//	Every campaign trophy
	public static readonly IReadOnlyList<CampaignTrophy> All =
	[
		new("tpk-survivor", CampaignTrophyMeasure.PartyWipeSurvived, 1, TokenFrames.ArcaneFlame),
		new("boss-slayer", CampaignTrophyMeasure.BossesDefeated, 3, TokenFrames.DragonScale),
		new("mastermind", CampaignTrophyMeasure.BoardContributions, 10, null),
		new("veteran", CampaignTrophyMeasure.SessionsPlayed, 10, TokenFrames.AncientStone),
		new("finisher", CampaignTrophyMeasure.FinishingBlows, 10, null),
		new("lucky", CampaignTrophyMeasure.NaturalTwenties, 10, null)
	];

	///	<summary>A trophy by its key; null for an unknown one.</summary>
	public static CampaignTrophy? Find(string? key) => All.FirstOrDefault(t => t.Key == key);

	///	<summary>Whether something that happened in a campaign counts at all: never in the tutorial.</summary>
	public static bool Counts(bool isTutorial) => !isTutorial;

	///	<summary>How far the counters have got on what a trophy counts.</summary>
	public static int ValueOf(CampaignTrophyMeasure measure, CampaignCounters c) => measure switch
	{
		CampaignTrophyMeasure.PartyWipeSurvived => c.PartyWipes > 0 && c.RollsSinceWipe >= RollsToSurvive ? 1 : 0,
		CampaignTrophyMeasure.BossesDefeated => c.BossesDefeated,
		CampaignTrophyMeasure.BoardContributions => c.BoardContributions,
		CampaignTrophyMeasure.SessionsPlayed => c.SessionsPlayed,
		CampaignTrophyMeasure.FinishingBlows => c.FinishingBlows,
		CampaignTrophyMeasure.NaturalTwenties => c.NaturalTwenties,
		_ => 0
	};

	///	<summary>Whether the counters have reached a trophy.</summary>
	public static bool Reached(CampaignTrophy trophy, CampaignCounters counters) => ValueOf(trophy.Measure, counters) >= trophy.Target;

	///	<summary>The trophies the counters have reached.</summary>
	public static IEnumerable<CampaignTrophy> ReachedBy(CampaignCounters counters) => All.Where(t => Reached(t, counters));

	///	<summary>How a fight that has just ended counts: the party fell, or the strong monsters left down.</summary>
	public sealed record FightOutcome(bool PartyWiped, int BossesDefeated);

	///	<summary>
	///	Reads an ended fight from its combatants (a kind, hit points, challenge rating). The party fell when at least
	///	<see cref="MinPartyForWipe"/> characters were in it and every one of them is at 0. Bosses count only when the party
	///	did not fall: monsters of <see cref="BossChallenge"/> or more, with hit points, left at 0.
	///	</summary>
	public static FightOutcome Read(IEnumerable<(CombatantKind Kind, int Hp, int MaxHp, decimal? ChallengeRating)> combatants)
	{
		var list = combatants.ToList();
		var party = list.Where(c => c.Kind == CombatantKind.Character).ToList();
		var wiped = party.Count >= MinPartyForWipe && party.All(c => c.Hp <= 0);
		var bosses = wiped ? 0 : list.Count(c => c.Kind == CombatantKind.Monster && c.MaxHp > 0 && c.Hp <= 0 && c.ChallengeRating is { } cr && cr >= BossChallenge);
		return new FightOutcome(wiped, bosses);
	}
}
