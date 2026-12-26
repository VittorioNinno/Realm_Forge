namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A device of an account that receives push notifications: the address of its push service, the keys that encrypt the
	///	messages for it, the language they are written in and the events it asked for (RealmForge.Shared.Push.PushEvents).
	///	</summary>
	public class PushSubscription
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The account
		public string UserId { get; set; } = string.Empty;

		//	The address of the push service of the device
		public string Endpoint { get; set; } = string.Empty;

		//	The public key of the device (base64url)
		public string P256dh { get; set; } = string.Empty;

		//	The authentication secret of the device (base64url)
		public string Auth { get; set; } = string.Empty;

		//	The language of the messages (LanguageCode)
		public int Language { get; set; } = 2;

		//	The events the device asked for (PushEvents flags)
		public int Events { get; set; }

		//	When it was saved
		public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
