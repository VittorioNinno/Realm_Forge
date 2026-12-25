namespace RealmForge.Shared.DTOs
{
	///	<summary>The special dice a user has unlocked (resin is always there).</summary>
	public record DiceSkinsDto(List<string> Unlocked);

	///	<summary>
	///	An achievement as shown: earned (when; Given: by an administrator), revoked by an administrator, and how far it has
	///	come (Progress of Target). Hidden achievements reach the person only once earned.
	///	</summary>
	//	Skin: the die it unlocks, null for a trophy of the shelf only
	public record AchievementDto(string Key, string? Skin, bool Hidden, bool Earned, DateTimeOffset? EarnedAt, bool Given, bool Revoked, int Progress, int Target, string? Frame = null);

	///	<summary>
	///	A trophy earned inside one campaign (the same one can be earned in each campaign), with how far it has come; Frame:
	///	the token frame it unlocks, if any.
	///	</summary>
	public record CampaignTrophyDto(Guid CampaignId, string CampaignName, string Key, string? Frame, bool Earned, DateTimeOffset? EarnedAt, int Progress, int Target);

	public class CampaignTrophiesSeenDto
	{
		public List<CampaignTrophySeenKey> Trophies { get; set; } = new();
	}

	public record CampaignTrophySeenKey(Guid CampaignId, string Key);

	///	<summary>A frame for the tokens and whether the person has unlocked it; Account/CampaignKey: the trophy that unlocks it.</summary>
	public record TokenFrameOptionDto(string Frame, bool Unlocked, string? AccountKey, string? CampaignKey);

	///	<summary>The frames, which ones are unlocked and the one picked (none: null).</summary>
	public record TokenFramesDto(string? Selected, List<TokenFrameOptionDto> Options);

	public class TokenFrameChoiceDto
	{
		//	Empty or null: no frame
		public string? Frame { get; set; }
	}

	public class AchievementsSeenDto
	{
		public List<string> Keys { get; set; } = new();
	}

	///	<summary>The person's own clock (an IANA time zone, e.g. Europe/Rome), for the achievements made at night.</summary>
	public class TimeZoneDto
	{
		public string TimeZone { get; set; } = string.Empty;
	}
}
