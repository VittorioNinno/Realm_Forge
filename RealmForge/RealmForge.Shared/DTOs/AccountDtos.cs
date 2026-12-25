namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	Profile shown on the account page: identity data plus the Homebrew content the user has created.
	///	</summary>
	public record AccountSummaryDto(
		string Email,
		bool EmailConfirmed,
		bool IsAdmin,
		DateTimeOffset? RegisteredAt,
		HomebrewCountsDto Homebrew,

		//	Public name shown to the other players (null: not chosen yet)
		string? Nickname = null
	);

	///	<summary>The public name the account chooses; null or empty removes it.</summary>
	public class NicknameRequestDto
	{
		//	The new nickname
		public string? Nickname { get; set; }
	}

	///	<summary>
	///	Number of Homebrew entries created by the user, per module.
	///	</summary>
	public record HomebrewCountsDto(int Feats, int Species, int Subspecies, int Backgrounds, int Spells = 0, int Classes = 0, int Subclasses = 0, int Equipment = 0, int Monsters = 0, int MagicItems = 0)
	{
		//	Every Homebrew entry of the account
		public int Total => Feats + Species + Subspecies + Backgrounds + Spells + Classes + Subclasses + Equipment + Monsters + MagicItems;
	}

	///	<summary>The current password, asked again before the account is deleted.</summary>
	public class DeleteAccountRequestDto
	{
		//	The password of the account, to confirm
		public string Password { get; set; } = string.Empty;
	}

	///	<summary>
	///	What the deletion of an account did: characters deleted, Homebrew deleted and kept without an author
	///	(others could use it), campaigns deleted (left empty) and handed over to another master.
	///	</summary>
	public record AccountDeletedDto(int Characters, int HomebrewDeleted, int HomebrewKept, int CampaignsDeleted, int CampaignsHandedOver);
}
