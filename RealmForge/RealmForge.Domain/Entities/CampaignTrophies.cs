namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	What one person has done in one campaign, counted as it happens (RealmForge.Shared.Campaigns.CampaignCounters): the
	///	rolls, natural 20s and finishing blows of their rolls, the bosses of the fights won with their characters, the times
	///	the party fell and the rolls made since. Never kept for the tutorial campaign.
	///	</summary>
	public class CampaignTrophyStat
	{
		//	The account
		public string UserId { get; set; } = string.Empty;

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	Its rolls in the campaign
		public int Rolls { get; set; }

		//	Its natural 20s
		public int NaturalTwenties { get; set; }

		//	Its finishing blows
		public int FinishingBlows { get; set; }

		//	The bosses of the fights it won
		public int BossesDefeated { get; set; }

		//	The fights where the party fell
		public int PartyWipes { get; set; }

		//	Its rolls since the last time the party fell
		public int RollsSinceWipe { get; set; }

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	A campaign trophy a person has earned in a campaign (RealmForge.Shared.Campaigns.CampaignTrophies). Seen: they have
	///	been told. It goes with the campaign.
	///	</summary>
	public class UserCampaignTrophy
	{
		//	The account
		public string UserId { get; set; } = string.Empty;

		//	The campaign it belongs to
		public Guid CampaignId { get; set; }

		//	The key of the trophy
		public string Key { get; set; } = string.Empty;

		//	When it was earned
		public DateTimeOffset EarnedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Whether the account has been told
		public bool Seen { get; set; }
	}

	///	<summary>The frame a person picked for their character tokens (RealmForge.Shared.Campaigns.TokenFrames); no row, no frame.</summary>
	public class UserTokenFrame
	{
		//	The account
		public string UserId { get; set; } = string.Empty;

		//	The frame (TokenFrames)
		public string Frame { get; set; } = string.Empty;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
