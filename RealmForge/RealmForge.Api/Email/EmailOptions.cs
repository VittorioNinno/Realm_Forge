namespace RealmForge.Api.Email
{
	///	<summary>
	///	E-mail settings ("Email" section). The way to send is chosen automatically: the Brevo HTTP API when BrevoApiKey is
	///	set (hosting plans that block SMTP ports, e.g. Render free), otherwise SMTP (e.g. Gmail with an app password) when
	///	Host and Username are set.
	///	Keep passwords and keys in user-secrets or in the hosting environment, never in appsettings.
	///	With neither configured no e-mail is sent and the links are written to the API log instead.
	///	</summary>
	public class EmailOptions
	{
		//	The SMTP server
		public string? Host { get; set; }

		//	The SMTP port
		public int Port { get; set; } = 587;

		//	The SMTP user name
		public string? Username { get; set; }

		//	The SMTP password
		public string? Password { get; set; }

		//	The sender address
		public string? FromAddress { get; set; }

		//	The sender name
		public string FromName { get; set; } = "RealmForge";

		//	Brevo transactional e-mail API (https://developers.brevo.com); the sender address must be verified in Brevo
		public string? BrevoApiKey { get; set; }

		//	The address of the Brevo API
		public string BrevoApiUrl { get; set; } = "https://api.brevo.com/v3/smtp/email";

		//	Client address used in e-mail links when the request does not come from an allowed client origin
		public string? ClientBaseUrl { get; set; }

		//	Whether the e-mails go through Brevo
		public bool UsesBrevo => !string.IsNullOrWhiteSpace(BrevoApiKey);

		//	Whether the e-mails go through SMTP
		public bool UsesSmtp => !UsesBrevo && !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(Username);

		//	Whether e-mails can be sent at all
		public bool IsConfigured => UsesBrevo || UsesSmtp;

		//	Sender shown to the recipient
		public string? SenderAddress => FromAddress ?? Username;
	}
}
