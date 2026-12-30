namespace RealmForge.Shared.Dice;

///	<summary>What an achievement counts.</summary>
public enum AchievementMeasure
{
	//	Rolls made at a table (any roll of the campaign's dice log)
	Rolls = 1,
	NaturalTwenties = 2,
	NaturalOnes = 3,
	//	Sessions marked as played in a campaign the person was in by then
	SessionsPlayed = 4,
	//	Sessions marked as played in a campaign the person runs (master or co-master)
	SessionsMastered = 5,
	//	Different months with a session played
	PlayedMonths = 6,
	Homebrew = 7,
	//	Maps created for a campaign (not copies)
	Maps = 8,
	//	The highest level among one's characters
	CharacterLevel = 9,
	//	The richest of one's characters, in gold pieces
	CharacterGold = 10,
	//	Once: a natural 1 followed right away by a natural 20 (one's own d20s)
	OneThenTwenty = 11,
	//	Once: two natural 20s at the same table within a sitting
	TwoTwentiesInASitting = 12,
	//	Once: a natural 20 between midnight and five in the morning, the person's own time
	TwentyAfterMidnight = 13,
	//	Characters made (the ones still there)
	CharactersCreated = 14,
	//	Campaigns the person runs as the master (not the tutorial)
	CampaignsRun = 15,
	//	Campaigns the person is in, in any role (not the tutorial)
	CampaignsJoined = 16,
	//	Risks taken at a table whose coin came up calm
	RisksWithstood = 17,
	//	Risks taken at a table whose coin came up cracked
	RisksBroken = 18,
	//	Creatures called to the map by one's characters
	Summons = 19
}

///	<summary>
///	An achievement: the die it unlocks (none for the trophies of the shelf only), what it counts and how far; hidden ones
///	are not shown until earned.
///	</summary>
public sealed record Achievement(string Key, string? Skin, AchievementMeasure Measure, int Target, bool Hidden)
{
	//	Whether it unlocks a die
	public bool UnlocksDie => Skin is not null;
}

///	<summary>
///	The achievements of RealmForge. Fifteen unlock a die of their own: the three special dice have visible missions, the
///	secret dice hidden ones, shown only once completed. The others are trophies of the shelf only, all visible. Whenever a
///	new feature of the table is added, think of a trophy for it here. An
///	administrator can grant or revoke any of them.
///	</summary>
public static class Achievements
{
	///	<summary>How long a sitting lasts for "two natural 20s in the same session".</summary>
	public static readonly TimeSpan Sitting = TimeSpan.FromHours(6);

	///	<summary>The night of "after midnight": from 00:00 to 04:59 of the person's own clock.</summary>
	public const int NightEndsAtHour = 5;

	//	Every achievement
	public static readonly IReadOnlyList<Achievement> All =
	[
		new("ember", DiceSkins.Ember, AchievementMeasure.Rolls, 100, false),
		new("stardust", DiceSkins.Stardust, AchievementMeasure.NaturalTwenties, 5, false),
		new("dawn", DiceSkins.Dawn, AchievementMeasure.SessionsPlayed, 1, false),
		new("frost", DiceSkins.Frost, AchievementMeasure.SessionsPlayed, 10, true),
		new("storm", DiceSkins.Storm, AchievementMeasure.TwoTwentiesInASitting, 1, true),
		new("bone", DiceSkins.Bone, AchievementMeasure.NaturalOnes, 13, true),
		new("hoard", DiceSkins.Hoard, AchievementMeasure.CharacterGold, 1000, true),
		new("abyss", DiceSkins.Abyss, AchievementMeasure.OneThenTwenty, 1, true),
		new("fey", DiceSkins.Fey, AchievementMeasure.CharacterLevel, 5, true),
		new("acid", DiceSkins.Acid, AchievementMeasure.Homebrew, 5, true),
		new("arcane", DiceSkins.Arcane, AchievementMeasure.SessionsMastered, 5, true),
		new("tide", DiceSkins.Tide, AchievementMeasure.Rolls, 1000, true),
		new("blood", DiceSkins.Blood, AchievementMeasure.TwentyAfterMidnight, 1, true),
		new("gear", DiceSkins.Gear, AchievementMeasure.Maps, 3, true),
		new("sands", DiceSkins.Sands, AchievementMeasure.PlayedMonths, 6, true),

		//	The trophies of the shelf (no die): characters, campaigns, sessions, Homebrew, maps, a year of play
		new("hero", null, AchievementMeasure.CharactersCreated, 1, false),
		new("party", null, AchievementMeasure.CharactersCreated, 5, false),
		new("champion", null, AchievementMeasure.CharacterLevel, 10, false),
		new("legend", null, AchievementMeasure.CharacterLevel, 20, false),
		new("first-table", null, AchievementMeasure.CampaignsRun, 1, false),
		new("wanderer", null, AchievementMeasure.CampaignsJoined, 3, false),
		new("regular", null, AchievementMeasure.SessionsPlayed, 25, false),
		new("saga", null, AchievementMeasure.SessionsPlayed, 50, false),
		new("dungeon-master", null, AchievementMeasure.SessionsMastered, 20, false),
		new("tinker", null, AchievementMeasure.Homebrew, 1, false),
		new("artisan", null, AchievementMeasure.Homebrew, 25, false),
		new("atlas", null, AchievementMeasure.Maps, 10, false),
		new("midas", null, AchievementMeasure.CharacterGold, 10000, false),
		new("seasons", null, AchievementMeasure.PlayedMonths, 12, false),
		new("chosen", null, AchievementMeasure.NaturalTwenties, 100, false),

		//	The coin of the risks and the creatures called to the table
		new("cracked-coin", null, AchievementMeasure.RisksBroken, 1, false),
		new("steady-hand", null, AchievementMeasure.RisksWithstood, 10, false),
		new("summoner", null, AchievementMeasure.Summons, 10, false),
		new("horde", null, AchievementMeasure.Summons, 100, false)
	];

	///	<summary>An achievement by its key; null for an unknown one.</summary>
	public static Achievement? Find(string? key) => All.FirstOrDefault(a => a.Key == key);

	///	<summary>The achievement that unlocks a die; null for none.</summary>
	public static Achievement? OfSkin(string? skin) => skin is null ? null : All.FirstOrDefault(a => a.Skin == skin);

	///	<summary>A d20 roll's natural results, in order: the d20s kept (not the dropped one of advantage or disadvantage).</summary>
	public static IEnumerable<int> NaturalD20s(IEnumerable<(int Sides, int Value, bool Dropped)> dice) =>
		dice.Where(d => d.Sides == 20 && !d.Dropped).Select(d => d.Value);

	///	<summary>Whether a moment falls in the night after midnight on the person's own clock.</summary>
	public static bool AfterMidnight(DateTimeOffset at, TimeZoneInfo zone) =>
		TimeZoneInfo.ConvertTime(at, zone).Hour < NightEndsAtHour;
}
