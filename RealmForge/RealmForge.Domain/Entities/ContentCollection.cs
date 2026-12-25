namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A collection of Homebrew: entries of one author under one name and one link (Code). Whoever has the link reads
	///	it, adds every entry to their own collection, or switches it on in a campaign as a block (CampaignContent rows
	///	with its CollectionId).
	///	</summary>
	public class ContentCollection
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The account that wrote it
		public string AuthorId { get; set; } = string.Empty;

		//	The name of the collection
		public string Name { get; set; } = string.Empty;

		//	The description
		public string Description { get; set; } = string.Empty;

		//	The code of its link
		public string Code { get; set; } = string.Empty;

		//	The Homebrew entries in it
		public List<Guid> EntityIds { get; set; } = new();

		//	When it was created
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
