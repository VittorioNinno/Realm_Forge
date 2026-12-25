namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A picture in an account's images: used for the tokens of the virtual tabletop and to picture monsters and NPCs
	///	(MonsterImageChoice). Image is a data URL, already reduced by the browser.
	///	</summary>
	public class UserImage
	{
		//	The longest picture, in characters of its data URL
		public const int MaxImageLength = 400_000;

		//	The most pictures an account keeps
		public const int MaxPerAccount = 300;

		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The account that owns it
		public string OwnerId { get; set; } = string.Empty;

		//	The name of the picture
		public string Name { get; set; } = string.Empty;

		//	The picture, as a data URL
		public string Image { get; set; } = string.Empty;

		//	The width in pixels
		public int Width { get; set; }

		//	The height in pixels
		public int Height { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}

	///	<summary>
	///	The picture an account chose for a monster or an NPC (any, the Base ones included): shown on its page, its sheet
	///	and its tokens, for that account only.
	///	</summary>
	public class MonsterImageChoice
	{
		//	The account that chose it
		public string OwnerId { get; set; } = string.Empty;

		//	The monster it belongs to
		public Guid MonsterId { get; set; }

		//	The image it belongs to
		public Guid ImageId { get; set; }

		//	The image it belongs to (navigation)
		public UserImage Image { get; set; } = null!;
	}
}
