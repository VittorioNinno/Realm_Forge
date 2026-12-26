namespace RealmForge.Api.Push
{
	///	<summary>
	///	The keys that sign the push notifications (VAPID, a P-256 pair in base64url) and the contact of the site for the
	///	push services (a mailto: or https: address). They come from user-secrets or from the environment ("Push" section);
	///	without them the notifications are off. A new pair is printed by running the API with --push-keys.
	///	</summary>
	public class PushOptions
	{
		//	The public key (65 bytes, base64url)
		public string? PublicKey { get; set; }

		//	The private key (32 bytes, base64url)
		public string? PrivateKey { get; set; }

		//	The contact of the site for the push services
		public string? Subject { get; set; }

		//	Whether the notifications can be sent
		public bool Ready => !string.IsNullOrWhiteSpace(PublicKey) && !string.IsNullOrWhiteSpace(PrivateKey) && !string.IsNullOrWhiteSpace(Subject);
	}
}
