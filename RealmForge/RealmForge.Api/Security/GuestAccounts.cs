using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using RealmForge.Infrastructure.Identity;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Security;

namespace RealmForge.Api.Security
{
	///	<summary>
	///	The guests: accounts without an address or a password, made for whoever tries the tutorial campaign without
	///	registering. The campaign and the table work for them as for anybody else; GuestRules says what they cannot do.
	///	They are deleted with everything they made when they do not come back for a while.
	///	</summary>
	public class GuestAccounts
	{
		private readonly RealmForgeDbContext _context;
		private readonly UserManager<ApplicationUser> _users;
		private readonly AccountDeletion _deletion;

		///	<summary>The guests of a database.</summary>
		public GuestAccounts(RealmForgeDbContext context, UserManager<ApplicationUser> users, AccountDeletion deletion)
		{
			_context = context;
			_users = users;
			_deletion = deletion;
		}

		///	<summary>A new guest; null when there is no room for one.</summary>
		public async Task<ApplicationUser?> CreateAsync(LanguageCode lang, DateTimeOffset now)
		{
			if (await _context.Users.CountAsync(u => u.GuestUntil != null) >= GuestRules.MaxGuests)
			{
				//	The one away for the longest gives their place, unless everyone was here a moment ago
				var seenBefore = now + GuestRules.Kept - GuestRules.SafeFor;
				var away = await _context.Users.Where(u => u.GuestUntil != null && u.GuestUntil < seenBefore).OrderBy(u => u.GuestUntil).FirstOrDefaultAsync();
				if (away is null || !await DeleteAsync(away))
				{
					return null;
				}
			}
			var name = $"{(lang == LanguageCode.It ? "ospite" : "guest")}-{Guid.NewGuid():N}{GuestRules.EmailDomain}";
			var guest = new ApplicationUser { UserName = name, Email = name, GuestUntil = now + GuestRules.Kept };
			return (await _users.CreateAsync(guest)).Succeeded ? guest : null;
		}

		///	<summary>
		///	Turns a guest into an account with an address and a password: the campaign and the characters stay. The errors of
		///	Identity when the address is taken or the password too weak.
		///	</summary>
		public async Task<IdentityResult> UpgradeAsync(ApplicationUser guest, string email, string password)
		{
			(guest.UserName, guest.Email, guest.EmailConfirmed) = (email, email, false);
			(guest.GuestUntil, guest.RegisteredAt) = (null, DateTimeOffset.UtcNow);
			//	Checks the name and the address too, and saves everything at once
			return await _users.AddPasswordAsync(guest, password);
		}

		///	<summary>Deletes a guest with everything they made.</summary>
		public async Task<bool> DeleteAsync(ApplicationUser guest)
		{
			if (guest.GuestUntil is null)
			{
				return false;
			}
			await _deletion.RemoveDataAsync(guest.Id);
			return (await _users.DeleteAsync(guest)).Succeeded;
		}

		///	<summary>Deletes the guests who did not come back; how many.</summary>
		public async Task<int> PurgeAsync(DateTimeOffset now, CancellationToken stop = default)
		{
			var gone = await _context.Users.Where(u => u.GuestUntil != null && u.GuestUntil < now).OrderBy(u => u.GuestUntil).Take(100).ToListAsync(stop);
			var deleted = 0;
			foreach (var guest in gone)
			{
				stop.ThrowIfCancellationRequested();
				if (await DeleteAsync(guest))
				{
					deleted++;
				}
			}
			return deleted;
		}

		///	<summary>
		///	Stops the calls a guest cannot make (403 with the code GuestAccount), counts what they send and, once a day, notes
		///	that they came back.
		///	</summary>
		public static async Task Middleware(HttpContext http, RequestDelegate next)
		{
			if (!http.User.HasClaim(c => c.Type == GuestRules.Claim) || ContentAccess.GetUserId(http.User) is not { } id)
			{
				await next(http);
				return;
			}
			var cache = http.RequestServices.GetRequiredService<IMemoryCache>();
			var writes = !HttpMethods.IsGet(http.Request.Method) && !HttpMethods.IsHead(http.Request.Method) && !HttpMethods.IsOptions(http.Request.Method);
			if (!GuestRules.Allows(http.Request.Method, http.Request.Path.Value) || (writes && !Fits(cache, id, http.Request)))
			{
				http.Response.StatusCode = StatusCodes.Status403Forbidden;
				http.Response.Headers[RequireConfirmedEmailFilter.ErrorHeader] = GuestRules.ErrorCode;
				await http.Response.WriteAsJsonAsync(new ProblemDetails { Status = StatusCodes.Status403Forbidden, Title = "An account is needed.", Detail = GuestRules.ErrorCode });
				return;
			}
			if (!cache.TryGetValue($"guest-seen-{id}", out _))
			{
				cache.Set($"guest-seen-{id}", true, TimeSpan.FromHours(20));
				var until = DateTimeOffset.UtcNow + GuestRules.Kept;
				await http.RequestServices.GetRequiredService<RealmForgeDbContext>().Users.Where(u => u.Id == id && u.GuestUntil != null)
					.ExecuteUpdateAsync(s => s.SetProperty(u => u.GuestUntil, until), http.RequestAborted);
			}
			await next(http);
		}

		//	Someone unknown does not fill the disk of the server: a body of unknown length is refused too
		private static bool Fits(IMemoryCache cache, string id, HttpRequest request)
		{
			if (request.ContentLength is not { } length)
			{
				return !request.Headers.ContainsKey("Transfer-Encoding");
			}
			if (length > GuestRules.MaxCallBytes)
			{
				return false;
			}
			//	The small calls of play (a die, a token moved) are not what fills it
			if (length < 16 * 1024)
			{
				return true;
			}
			var key = $"guest-bytes-{id}";
			var sent = cache.TryGetValue(key, out long before) ? before + length : length;
			if (sent > GuestRules.MaxBytes)
			{
				return false;
			}
			cache.Set(key, sent, GuestRules.Kept);
			return true;
		}
	}

	///	<summary>
	///	Marks the sign-in of a guest, and of an account with a confirmed e-mail address, with a claim read again each time
	///	the tokens are renewed.
	///	</summary>
	public class GuestClaimsFactory : UserClaimsPrincipalFactory<ApplicationUser>
	{
		///	<summary>The factory of Identity, with the claim of the guests.</summary>
		public GuestClaimsFactory(UserManager<ApplicationUser> users, IOptions<IdentityOptions> options) : base(users, options)
		{
		}

		///	<summary>The claims of an account, and those of a guest and of a confirmed address.</summary>
		protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
		{
			var identity = await base.GenerateClaimsAsync(user);
			if (user.GuestUntil is not null)
			{
				identity.AddClaim(new Claim(GuestRules.Claim, "true"));
			}
			if (user.EmailConfirmed)
			{
				identity.AddClaim(new Claim(ContentAccess.ConfirmedEmailClaim, "true"));
			}
			return identity;
		}
	}

	///	<summary>Every hour, deletes the guests who did not come back.</summary>
	public sealed class GuestPurgeService : BackgroundService
	{
		private readonly IServiceScopeFactory _scopes;
		private readonly ILogger<GuestPurgeService> _logger;

		///	<summary>A service that opens its own scope for each check.</summary>
		public GuestPurgeService(IServiceScopeFactory scopes, ILogger<GuestPurgeService> logger)
		{
			_scopes = scopes;
			_logger = logger;
		}

		///	<summary>Checks the guests at intervals, until the API stops.</summary>
		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			try
			{
				//	After the migrations applied at startup
				await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
				using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
				do
				{
					try
					{
						using var scope = _scopes.CreateScope();
						var deleted = await scope.ServiceProvider.GetRequiredService<GuestAccounts>().PurgeAsync(DateTimeOffset.UtcNow, stoppingToken);
						if (deleted > 0)
						{
							_logger.LogInformation("Guests: {Count} who did not come back deleted", deleted);
						}
					}
					catch (Exception ex) when (ex is not OperationCanceledException)
					{
						_logger.LogWarning(ex, "Guests: the ones who did not come back could not be deleted");
					}
				}
				while (await timer.WaitForNextTickAsync(stoppingToken));
			}
			catch (OperationCanceledException)
			{
				//	Shutting down
			}
		}
	}
}
