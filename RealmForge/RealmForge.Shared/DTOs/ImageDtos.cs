namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A picture of the account's images (without the picture itself: it is served by api/images/{id}/file). Monsters:
	///	the monsters and NPCs it pictures for the account.
	///	</summary>
	public record UserImageDto(Guid Id, string Name, int Width, int Height, DateTimeOffset CreatedAt, List<Guid> Monsters);

	///	<summary>An image of the account as it is uploaded or renamed: its name, the picture as a data URL and its size.</summary>
	public class SaveImageDto
	{
		//	The name of the picture
		public string Name { get; set; } = string.Empty;

		//	A data URL (image/jpeg, png or webp); left out when only renaming
		public string? Image { get; set; }

		//	The width in pixels
		public int Width { get; set; }

		//	The height in pixels
		public int Height { get; set; }
	}

	///	<summary>The image chosen as the portrait of a monster or NPC, for the account only.</summary>
	public class ChooseImageDto
	{
		//	null: back to the monster's own portrait, or to its initials
		public Guid? ImageId { get; set; }
	}
}
