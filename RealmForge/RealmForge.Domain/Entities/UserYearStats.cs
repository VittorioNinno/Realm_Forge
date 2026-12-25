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
		//	The account
		public string UserId { get; set; } = string.Empty;

		//	The year counted
		public int Year { get; set; }

		//	Dice rolls
		public int Rolls { get; set; }

		//	Natural 20s
		public int NaturalTwenties { get; set; }

		//	Natural 1s
		public int NaturalOnes { get; set; }

		//	The d20s rolled (kept ones), what the natural 20s are counted on
		public int D20Rolls { get; set; }

		//	The best total of a roll
		public int BestTotal { get; set; }

		//	What that roll was for
		public string? BestLabel { get; set; }

		//	Rolls per die size (JSON of die → count)
		public string Dice { get; set; } = "{}";

		//	Rolls per hour of the day (JSON of hour → count)
		public string Hours { get; set; } = "{}";

		//	Rolls per character (JSON of character → count)
		public string Characters { get; set; } = "{}";

		//	Rolls per campaign (JSON of campaign → count)
		public string Campaigns { get; set; } = "{}";

		//	Rolls per day of the year (JSON of "MM-dd" → count)
		public string Days { get; set; } = "{}";

		//	Characters created
		public int CharactersCreated { get; set; }

		//	Levels gained by its characters
		public int LevelsGained { get; set; }

		//	Homebrew entries created
		public int HomebrewCreated { get; set; }

		//	Homebrew entries created per kind (JSON of kind → count)
		public string HomebrewKinds { get; set; } = "{}";

		//	Campaigns joined
		public int CampaignsJoined { get; set; }

		//	Sessions played
		public int SessionsPlayed { get; set; }

		//	Of the sessions played, those at a table the person runs (master or co-master)
		public int SessionsAsMaster { get; set; }

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
