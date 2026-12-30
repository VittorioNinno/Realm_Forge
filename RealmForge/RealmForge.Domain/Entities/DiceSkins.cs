namespace RealmForge.Domain.Entities
{
	///	<summary>A special look of the dice a user has (from an achievement, or given by an administrator).</summary>
	public class UserDiceSkin
	{
		//	The account
		public string UserId { get; set; } = string.Empty;

		//	The look of the dice (DiceSkins)
		public string Skin { get; set; } = string.Empty;

		//	When it was unlocked
		public DateTimeOffset UnlockedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	An achievement of a user (RealmForge.Shared.Dice.Achievements): earned on its own, or given by an administrator
	///	(GrantedById). A revoked one stays, with RevokedAt, so that it is not earned again on its own until an administrator
	///	gives it back. Seen: the person has been told.
	///	</summary>
	public class UserAchievement
	{
		//	The account
		public string UserId { get; set; } = string.Empty;

		//	The key of the achievement
		public string Key { get; set; } = string.Empty;

		//	When it was earned
		public DateTimeOffset EarnedAt { get; set; } = DateTimeOffset.UtcNow;

		//	The administrator who gave it, when it was given
		public string? GrantedById { get; set; }

		//	When it was revoked
		public DateTimeOffset? RevokedAt { get; set; }

		//	The administrator who revoked it
		public string? RevokedById { get; set; }

		//	Whether the account has been told
		public bool Seen { get; set; }
	}

	///	<summary>
	///	What the dice of a user have done at the tables, counted as the rolls are saved (the dice log of a campaign keeps only
	///	its latest rolls): rolls, natural 20s and 1s, the last d20 and the last natural 20 (for the achievements made of a
	///	sequence), the moments already met, and the person's time zone (for "after midnight").
	///	</summary>
	public class UserDiceStats
	{
		//	The account
		public string UserId { get; set; } = string.Empty;

		//	Dice rolls counted
		public int Rolls { get; set; }

		//	Natural 20s
		public int NaturalTwenties { get; set; }

		//	Natural 1s
		public int NaturalOnes { get; set; }

		//	The last d20 rolled
		public int? LastD20 { get; set; }

		//	The campaign of the last natural 20
		public Guid? LastTwentyCampaignId { get; set; }

		//	When the last natural 20 was rolled
		public DateTimeOffset? LastTwentyAt { get; set; }

		//	Whether a natural 1 was followed by a natural 20
		public bool OneThenTwenty { get; set; }

		//	Whether two natural 20s came in one sitting
		public bool TwoTwentiesInASitting { get; set; }

		//	Whether a natural 20 came after midnight
		public bool TwentyAfterMidnight { get; set; }

		//	Risks taken whose coin came up calm
		public int RisksWithstood { get; set; }

		//	Risks taken whose coin came up cracked
		public int RisksBroken { get; set; }

		//	Creatures called to the map by its characters
		public int Summons { get; set; }

		//	The IANA time zone of the person, for "after midnight"
		public string? TimeZone { get; set; }

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
