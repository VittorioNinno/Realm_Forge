namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A Lorebinder document (the editor of session notes and lore in the layout of a printed manual, served by the app at
	///	/lorebinder/): its sections and blocks as the editor's JSON, pictures included as data URLs. Personal (its owner
	///	only) or of a campaign: written by who runs the table, read by the players when shared with them.
	///	</summary>
	public class LoreBook
	{
		public const int MaxContentLength = 20_000_000;
		public const int MaxTitleLength = 200;
		public const int MaxPersonal = 50;
		public const int MaxPerCampaign = 50;

		public Guid Id { get; set; } = Guid.NewGuid();
		public string OwnerId { get; set; } = string.Empty;
		public Guid? CampaignId { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Content { get; set; } = string.Empty;

		//	Characters of the content, to list the documents without reading them
		public int Length { get; set; }

		//	A campaign's document the players can read
		public bool Shared { get; set; }
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
