namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	What one person has done in one campaign, counted as it happens (RealmForge.Shared.Campaigns.CampaignCounters): the
	///	rolls, natural 20s and finishing blows of their rolls, the bosses of the fights won with their characters, the times
	///	the party fell and the rolls made since. Never kept for the tutorial campaign.
	///	</summary>
	public class CampaignTrophyStat
	{
		public string UserId { get; set; } = string.Empty;
		public Guid CampaignId { get; set; }
		public int Rolls { get; set; }
		public int NaturalTwenties { get; set; }
		public int FinishingBlows { get; set; }
		public int BossesDefeated { get; set; }
		public int PartyWipes { get; set; }
		public int RollsSinceWipe { get; set; }
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A campaign trophy a person has earned in a campaign (RealmForge.Shared.Campaigns.CampaignTrophies). Seen: they have
	///	been told. It goes with the campaign.
	///	</summary>
	public class UserCampaignTrophy
	{
		public string UserId { get; set; } = string.Empty;
		public Guid CampaignId { get; set; }
		public string Key { get; set; } = string.Empty;
		public DateTimeOffset EarnedAt { get; set; } = DateTimeOffset.UtcNow;
		public bool Seen { get; set; }
	}

	///	<summary>The frame a person picked for their character tokens (RealmForge.Shared.Campaigns.TokenFrames); no row, no frame.</summary>
	public class UserTokenFrame
	{
		public string UserId { get; set; } = string.Empty;
		public string Frame { get; set; } = string.Empty;
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
