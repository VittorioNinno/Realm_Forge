using System.Net.Http.Json;
using RealmForge.Shared.Campaigns;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	Writes in the Discord channel of a campaign through its webhook. Only addresses of Discord are called
	///	(DiscordWebhook), and a message never mentions anybody, whatever the names in it say.
	///	</summary>
	public class DiscordNotifier
	{
		private readonly HttpClient _http;
		private readonly ILogger<DiscordNotifier> _logger;

		///	<summary>A notifier on the client the factory gives it.</summary>
		public DiscordNotifier(HttpClient http, ILogger<DiscordNotifier> logger)
		{
			_http = http;
			_logger = logger;
		}

		///	<summary>Sends a message; false when the address is not a webhook or Discord refuses it (the channel or the webhook is gone).</summary>
		public async Task<bool> SendAsync(string? webhook, string content)
		{
			if (!DiscordWebhook.IsValid(webhook))
			{
				return false;
			}
			try
			{
				using var response = await _http.PostAsJsonAsync(webhook, new
				{
					username = "RealmForge",
					content = content.Length > 1900 ? content[..1900] : content,
					allowed_mentions = new { parse = Array.Empty<string>() }
				});
				if (!response.IsSuccessStatusCode)
				{
					//	Never the address: whoever has it can write in the channel
					_logger.LogWarning("Discord refused a message: {Status}", (int)response.StatusCode);
				}
				return response.IsSuccessStatusCode;
			}
			catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
			{
				_logger.LogWarning("Discord could not be reached: {Reason}", ex.GetType().Name);
				return false;
			}
		}
	}
}
