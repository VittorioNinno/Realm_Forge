namespace RealmForge.Shared.DTOs
{
	///	<summary>The account a guest creates: what they made while trying stays with it.</summary>
	public class GuestAccountDto
	{
		//	The e-mail address of the account
		public string Email { get; set; } = string.Empty;

		//	Its password
		public string Password { get; set; } = string.Empty;
	}
}
