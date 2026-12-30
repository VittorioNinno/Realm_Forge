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

	///	<summary>The campaign trophies the person has now been told about.</summary>
	public class CampaignTrophiesSeenDto
	{
		//	The campaign trophies seen
		public List<CampaignTrophySeenKey> Trophies { get; set; } = new();
	}

	///	<summary>A campaign trophy named by its campaign and its key.</summary>
	public record CampaignTrophySeenKey(Guid CampaignId, string Key);

	///	<summary>A frame for the tokens and whether the person has unlocked it; Account/CampaignKey: the trophy that unlocks it.</summary>
	public record TokenFrameOptionDto(string Frame, bool Unlocked, string? AccountKey, string? CampaignKey);

	///	<summary>
	///	A frame of an account as an administrator sees it: unlocked, given by hand, taken back by hand, and the trophy that
	///	unlocks it
	///	</summary>
	public record AdminFrameDto(string Frame, bool Unlocked, bool Given, bool Revoked, string? AccountKey, string? CampaignKey);

	///	<summary>The frames, which ones are unlocked and the one picked (none: null).</summary>
	public record TokenFramesDto(string? Selected, List<TokenFrameOptionDto> Options);

	///	<summary>The token frame the person picks.</summary>
	public class TokenFrameChoiceDto
	{
		//	Empty or null: no frame
		public string? Frame { get; set; }
	}

	///	<summary>The achievements the person has now been told about, by key.</summary>
	public class AchievementsSeenDto
	{
		//	The keys of the achievements seen
		public List<string> Keys { get; set; } = new();
	}

	///	<summary>The person's own clock (an IANA time zone, e.g. Europe/Rome), for the achievements made at night.</summary>
	public class TimeZoneDto
	{
		//	The IANA time zone of the browser ("Europe/Rome")
		public string TimeZone { get; set; } = string.Empty;
	}
}
