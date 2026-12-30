namespace RealmForge.Shared.Campaigns;

///	<summary>
///	Decorative frames for the tokens of a player, each unlocked by one trophy: an account trophy (RealmForge.Shared.Dice
///	.Achievements) or a campaign trophy. A person picks one among those they have earned; it is drawn on their character
///	tokens for everyone at the table.
///	</summary>
public static class TokenFrames
{
	//	Runic bronze, unlocked by an account trophy
	public const string RunicBronze = "runic-bronze";

	//	Royal gold, unlocked by an account trophy
	public const string RoyalGold = "royal-gold";

	//	Arcane flame, unlocked by a campaign trophy (it moves)
	public const string ArcaneFlame = "arcane-flame";

	//	Ancient stone, unlocked by a campaign trophy
	public const string AncientStone = "ancient-stone";

	//	Dragon scale, unlocked by a campaign trophy
	public const string DragonScale = "dragon-scale";

	///	<summary>The frame and the trophy that unlocks it: an account trophy key, or a campaign trophy key.</summary>
	public sealed record Source(string Frame, string? AccountKey, string? CampaignKey);

	//	Every frame with the trophy that unlocks it
	public static readonly IReadOnlyList<Source> All =
	[
		new(RunicBronze, "hero", null),
		new(RoyalGold, "midas", null),
		new(AncientStone, null, "veteran"),
		new(ArcaneFlame, null, "tpk-survivor"),
		new(DragonScale, null, "boss-slayer")
	];

	///	<summary>The frames that move (a flame): the table keeps them still under reduced or off visual effects.</summary>
	public static readonly IReadOnlySet<string> Animated = new HashSet<string> { ArcaneFlame };

	///	<summary>Whether a frame is one of those above.</summary>
	public static bool IsKnown(string? frame) => All.Any(s => s.Frame == frame);

	///	<summary>The source of a frame; null for an unknown one.</summary>
	public static Source? Find(string? frame) => All.FirstOrDefault(s => s.Frame == frame);

	///	<summary>The frame an account trophy unlocks; null for none.</summary>
	public static string? OfAccountTrophy(string? key) => key is null ? null : All.FirstOrDefault(s => s.AccountKey == key)?.Frame;

	///	<summary>The frame a campaign trophy unlocks; null for none.</summary>
	public static string? OfCampaignTrophy(string? key) => key is null ? null : All.FirstOrDefault(s => s.CampaignKey == key)?.Frame;

	///	<summary>The frames a person has unlocked, from the trophies they hold (account keys and campaign keys, none revoked).</summary>
	public static HashSet<string> Unlocked(IEnumerable<string> accountKeys, IEnumerable<string> campaignKeys)
	{
		var account = accountKeys.ToHashSet();
		var campaign = campaignKeys.ToHashSet();
		return All.Where(s => (s.AccountKey is not null && account.Contains(s.AccountKey)) || (s.CampaignKey is not null && campaign.Contains(s.CampaignKey)))
			.Select(s => s.Frame).ToHashSet();
	}

	//	A frame given or taken back by an administrator is kept among the achievements of the account, under this key
	private const string GrantPrefix = "frame:";

	///	<summary>The key under which an administrator's decision on a frame is kept.</summary>
	public static string GrantKey(string frame) => GrantPrefix + frame;

	///	<summary>The frame of such a key; null for the key of an achievement.</summary>
	public static string? OfGrantKey(string? key) =>
		key?.StartsWith(GrantPrefix, StringComparison.Ordinal) == true && IsKnown(key[GrantPrefix.Length..]) ? key[GrantPrefix.Length..] : null;

	///	<summary>What a person may pick: no frame (null or empty) always, else a known frame they have unlocked.</summary>
	public static bool CanUse(string? frame, IReadOnlySet<string> unlocked) =>
		string.IsNullOrEmpty(frame) || (IsKnown(frame) && unlocked.Contains(frame));

	///	<summary>The frame as stored: empty means none.</summary>
	public static string? Normalize(string? frame) => string.IsNullOrWhiteSpace(frame) ? null : frame.Trim();
}
