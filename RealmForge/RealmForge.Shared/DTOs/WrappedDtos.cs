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
		List<int> Years);
}
