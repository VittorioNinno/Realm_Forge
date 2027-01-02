using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RealmForge.Api.Push;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Push;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The push notifications of an account: the public key of the site, the devices that subscribe (one row a device, by
	///	the address of its push service), the events each one asks for, and a test message.
	///	</summary>
	[ApiController]
	[Route("api/push")]
	public class PushController : ControllerBase
	{
		//	The most devices an account subscribes
		public const int MaxDevices = 20;

		private readonly RealmForgeDbContext _context;
		private readonly PushOptions _options;
		private readonly PushNotifier _notifier;

		public PushController(RealmForgeDbContext context, IOptions<PushOptions> options, PushNotifier notifier)
		{
			_context = context;
			_options = options.Value;
			_notifier = notifier;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		///	<summary>The public key of the site, null when the notifications are not set up.</summary>
		[HttpGet("config")]
		public ActionResult<PushConfigDto> Config() => Ok(new PushConfigDto(_options.Ready ? _options.PublicKey : null));

		///	<summary>Whether this device (by its push address) is subscribed for the account, and to what.</summary>
		[HttpGet("subscriptions")]
		[Authorize]
		public async Task<ActionResult<PushStatusDto>> Status([FromQuery] string endpoint)
		{
			var row = await _context.PushSubscriptions.AsNoTracking().FirstOrDefaultAsync(s => s.Endpoint == endpoint && s.UserId == UserId);
			return Ok(new PushStatusDto(row is null ? null : (PushEvents)row.Events));
		}

		///	<summary>Subscribes a device (or changes its events); a device that was another account's moves to this one.</summary>
		[HttpPost("subscriptions")]
		[Authorize]
		public async Task<IActionResult> Subscribe([FromBody] SavePushSubscriptionDto dto)
		{
			if (!_options.Ready)
			{
				return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Push notifications are not set up.");
			}
			if (!WebPushSender.IsPushService(dto.Endpoint) || dto.Endpoint.Length > 1000
				|| string.IsNullOrWhiteSpace(dto.P256dh) || dto.P256dh.Length > 200 || string.IsNullOrWhiteSpace(dto.Auth) || dto.Auth.Length > 100)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "The address of a push service and the keys of the device.");
			}
			var row = await _context.PushSubscriptions.FirstOrDefaultAsync(s => s.Endpoint == dto.Endpoint);
			if (row?.UserId != UserId && await _context.PushSubscriptions.CountAsync(s => s.UserId == UserId) >= MaxDevices)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {MaxDevices} devices per account.");
			}
			if (row is null)
			{
				row = new PushSubscription { Endpoint = dto.Endpoint };
				_context.PushSubscriptions.Add(row);
			}
			row.UserId = UserId;
			row.P256dh = dto.P256dh;
			row.Auth = dto.Auth;
			row.Language = dto.Language is 1 or 2 ? dto.Language : 2;
			row.Events = (int)(dto.Events & PushEvents.All);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>Unsubscribes a device of the account.</summary>
		[HttpDelete("subscriptions")]
		[Authorize]
		public async Task<IActionResult> Unsubscribe([FromQuery] string endpoint)
		{
			var row = await _context.PushSubscriptions.FirstOrDefaultAsync(s => s.Endpoint == endpoint && s.UserId == UserId);
			if (row is not null)
			{
				_context.PushSubscriptions.Remove(row);
				await _context.SaveChangesAsync();
			}
			return NoContent();
		}

		///	<summary>Sends a test message to the devices of the account.</summary>
		[HttpPost("test")]
		[Authorize]
		public IActionResult Test()
		{
			if (!_options.Ready)
			{
				return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Push notifications are not set up.");
			}
			_notifier.Notify(new[] { UserId }, PushEvents.All, ("RealmForge", "RealmForge"),
				("Le notifiche funzionano su questo dispositivo.", "Notifications work on this device."), "account", "rf-test");
			return NoContent();
		}
	}
}
