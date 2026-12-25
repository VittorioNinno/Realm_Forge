namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A person's year on RealmForge: the dice (rolls, natural 20s and 1s, the best total, the favourite die, the hour they
	///	roll most, the days they played), the character and campaign they rolled for most, the characters made and levels
	///	gained, the Homebrew written, the campaigns joined and sessions played, the achievements earned, the persona; and
	///	the years there is a Wrapped for.
	///	</summary>
	public record WrappedDto(
		int Year,
		int Rolls,
		int NaturalTwenties,
		int NaturalOnes,
		int BestTotal,
		string? BestLabel,
		int? FavoriteDie,
		int FavoriteDieRolls,
		int? FavoriteHour,
		int ActiveDays,
		string? TopCharacter,
		int TopCharacterRolls,
		string? TopCampaign,
		int TopCampaignRolls,
		int CharactersCreated,
		int LevelsGained,
		int HomebrewCreated,
		string? TopHomebrewKind,
		int CampaignsJoined,
		int SessionsPlayed,
		int Achievements,
		string Persona,
		List<int> Years)
	{
		//	The person's nickname, for the cards that name them
		public string? Nickname { get; init; }

		//	The d20s rolled: the natural 20s over these give the rate (5% on average)
		public int D20Rolls { get; init; }

		//	The class and the species of the characters they rolled for most (weighted by the rolls)
		public string? FavoriteClass { get; init; }

		//	The species they rolled for most
		public string? FavoriteSpecies { get; init; }

		//	The sessions played behind the screen (master or co-master) and as a player
		public int SessionsAsMaster { get; init; }

		//	The sessions played as a player
		public int SessionsAsPlayer { get; init; }
	}

	///	<summary>A year in the archive of the Wrapped: its title and two numbers.</summary>
	public record WrappedSummaryDto(int Year, string Persona, int Rolls, int SessionsPlayed);
}
