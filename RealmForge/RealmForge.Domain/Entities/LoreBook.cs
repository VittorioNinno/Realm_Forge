namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A Lorebinder document (the editor of session notes and lore in the layout of a printed manual, served by the app at
	///	/lorebinder/): its sections and blocks as the editor's JSON, pictures included as data URLs. Personal (its owner
	///	only) or of a campaign: written by who runs the table, read by the players when shared with them.
	///	</summary>
	public class LoreBook
	{
		//	The longest document, in characters of its JSON
		public const int MaxContentLength = 20_000_000;

		//	The longest title
		public const int MaxTitleLength = 200;

		//	The most personal documents of an account
		public const int MaxPersonal = 50;

		//	The most documents of a campaign
		public const int MaxPerCampaign = 50;

		//	The most characters in all the documents an account has made
		public const long MaxTotalLength = 300_000_000;

		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The account that owns it
		public string OwnerId { get; set; } = string.Empty;

		//	The campaign, when there is one
		public Guid? CampaignId { get; set; }

		//	The title
		public string Title { get; set; } = string.Empty;

		//	The sections and blocks, as the editor's JSON
		public string Content { get; set; } = string.Empty;

		//	Characters of the content, to list the documents without reading them
		public int Length { get; set; }

		//	A campaign's document the players can read
		public bool Shared { get; set; }

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
