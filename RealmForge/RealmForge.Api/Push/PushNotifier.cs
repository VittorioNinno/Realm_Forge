using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Push;

namespace RealmForge.Api.Push
{
	///	<summary>
	///	Tells accounts about something on the devices they subscribed for that event, in the language of each device, away
	///	from the request that caused it (a slow push service never slows the table down); the devices gone are forgotten.
	///	</summary>
	public class PushNotifier
	{
		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		private readonly IServiceScopeFactory _scopes;
		private readonly ILogger<PushNotifier> _logger;

		///	<summary>A notifier that opens its own scope for each sending.</summary>
		public PushNotifier(IServiceScopeFactory scopes, ILogger<PushNotifier> logger)
		{
			_scopes = scopes;
			_logger = logger;
		}

		///	<summary>
		///	Sends a message to the devices of the accounts that asked for the event: title and text in Italian and English,
		///	the page it opens, and a tag (a new message with the same tag takes the place of the old one).
		///	</summary>
		public void Notify(IEnumerable<string> userIds, PushEvents ev, (string It, string En) title, (string It, string En) body, string url, string tag)
		{
			var users = userIds.Where(u => !string.IsNullOrEmpty(u)).Distinct().ToList();
			if (users.Count == 0)
			{
				return;
			}
			_ = Task.Run(async () =>
			{
				try
				{
					using var scope = _scopes.CreateScope();
					var context = scope.ServiceProvider.GetRequiredService<RealmForgeDbContext>();
					var sender = scope.ServiceProvider.GetRequiredService<WebPushSender>();
					var flag = (int)ev;
					var devices = await context.PushSubscriptions.Where(s => users.Contains(s.UserId) && (s.Events & flag) != 0).ToListAsync();
					foreach (var device in devices)
					{
						var italian = device.Language == (int)LanguageCode.It;
						var payload = JsonSerializer.Serialize(new { title = italian ? title.It : title.En, body = italian ? body.It : body.En, url, tag }, Json);
						if (await sender.SendAsync(device.Endpoint, device.P256dh, device.Auth, payload) == WebPushSender.Outcome.Gone)
						{
							context.PushSubscriptions.Remove(device);
						}
					}
					await context.SaveChangesAsync();
				}
				catch (Exception ex)
				{
					_logger.LogWarning(ex, "The push notifications of {Event} could not be sent", ev);
				}
			});
		}
	}
}
