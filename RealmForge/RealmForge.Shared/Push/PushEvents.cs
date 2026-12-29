namespace RealmForge.Shared.Push
{
	///	<summary>What a device asks to be told about.</summary>
	[Flags]
	public enum PushEvents
	{
		None = 0,
		TableOpened = 1,
		YourTurn = 2,
		Sessions = 4,
		All = TableOpened | YourTurn | Sessions
	}

	///	<summary>The push key of the site; null when the push notifications are not set up on the server.</summary>
	public record PushConfigDto(string? PublicKey);

	///	<summary>A device that subscribes to the push notifications, with its keys, its language and its events.</summary>
	public class SavePushSubscriptionDto
	{
		//	The address of its push service
		public string Endpoint { get; set; } = string.Empty;

		//	Its public key (base64url)
		public string P256dh { get; set; } = string.Empty;

		//	Its authentication secret (base64url)
		public string Auth { get; set; } = string.Empty;

		//	The language of the messages
		public int Language { get; set; } = 2;

		//	The events it asks for
		public PushEvents Events { get; set; } = PushEvents.All;
	}

	///	<summary>A device of the account and the events it receives (null: it is not subscribed).</summary>
	public record PushStatusDto(PushEvents? Events);
}
