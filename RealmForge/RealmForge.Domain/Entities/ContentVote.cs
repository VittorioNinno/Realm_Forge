namespace RealmForge.Domain.Entities
{
	///	<summary>A vote of an account for a public Homebrew entry: one each, taken back at will.</summary>
	public class ContentVote
	{
		//	The Homebrew entry
		public Guid EntityId { get; set; }

		//	The account that votes
		public string UserId { get; set; } = string.Empty;

		//	When it voted
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
