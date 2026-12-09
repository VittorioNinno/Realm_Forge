namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A person's year on RealmForge, counted as things are saved (the dice logs keep only their latest rolls): the rolls,
	///	natural 20s and 1s, the best total, the dice and hours used, the characters and campaigns they rolled for most, the
	///	days they played; the characters made and the levels gained, the Homebrew written, the campaigns joined, the
	///	sessions played. The maps are JSON objects (key → count). It feeds the Wrapped.
	///	</summary>
	public class UserYearStats
	{
		public string UserId { get; set; } = string.Empty;
		public int Year { get; set; }
		public int Rolls { get; set; }
		public int NaturalTwenties { get; set; }
		public int NaturalOnes { get; set; }

		//	The d20s rolled (kept ones), what the natural 20s are counted on
		public int D20Rolls { get; set; }
		public int BestTotal { get; set; }
		public string? BestLabel { get; set; }
		public string Dice { get; set; } = "{}";
		public string Hours { get; set; } = "{}";
		public string Characters { get; set; } = "{}";
		public string Campaigns { get; set; } = "{}";
		public string Days { get; set; } = "{}";
		public int CharactersCreated { get; set; }
		public int LevelsGained { get; set; }
		public int HomebrewCreated { get; set; }
		public string HomebrewKinds { get; set; } = "{}";
		public int CampaignsJoined { get; set; }
		public int SessionsPlayed { get; set; }

		//	Of the sessions played, those at a table the person runs (master or co-master)
		public int SessionsAsMaster { get; set; }
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
