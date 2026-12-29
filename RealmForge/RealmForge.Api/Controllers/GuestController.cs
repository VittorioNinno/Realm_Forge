using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Identity;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Security;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	Trying the site without an account: a guest gets the same tokens as a sign-in and their own tutorial campaign, and
	///	can turn into an account later, keeping what they made.
	///	</summary>
	[ApiController]
	[Route("api/guest")]
	[Authorize]
	public class GuestController : ControllerBase
	{
		private readonly GuestAccounts _guests;
		private readonly UserManager<ApplicationUser> _users;
		private readonly SignInManager<ApplicationUser> _signIn;

		public GuestController(GuestAccounts guests, UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
		{
			_guests = guests;
			_users = users;
			_signIn = signIn;
		}

		//	POST: api/guest?lang= — the tokens of a new guest, as /api/auth/login gives them
		[HttpPost]
		[AllowAnonymous]
		[EnableRateLimiting(Program.GuestRateLimit)]
		public async Task<IActionResult> Start([FromQuery] LanguageCode lang = LanguageCode.En)
		{
			if (await _guests.CreateAsync(lang, DateTimeOffset.UtcNow) is not { } guest)
			{
				return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Too many people are trying the site now.");
			}
			//	The bearer handler writes the token response itself
			_signIn.AuthenticationScheme = IdentityConstants.BearerScheme;
			await _signIn.SignInAsync(guest, isPersistent: false);
			return new EmptyResult();
		}

		//	POST: api/guest/account — the guest becomes an account; the errors have the shape of /api/auth/register
		[HttpPost("account")]
		[EnableRateLimiting(Program.AuthRateLimit)]
		public async Task<IActionResult> CreateAccount([FromBody] GuestAccountDto dto)
		{
			if (await _users.GetUserAsync(User) is not { GuestUntil: not null } guest)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "Already an account.");
			}
			var email = (dto.Email ?? string.Empty).Trim();
			var result = email.Length is 0 or > 256 || !new EmailAddressAttribute().IsValid(email) || GuestRules.IsGuest(email)
				? IdentityResult.Failed(_users.ErrorDescriber.InvalidEmail(email))
				: await _guests.UpgradeAsync(guest, email, dto.Password ?? string.Empty);
			if (!result.Succeeded)
			{
				return ValidationProblem(new ValidationProblemDetails(result.Errors.GroupBy(e => e.Code).ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray())));
			}
			return NoContent();
		}

		//	DELETE: api/guest — the guest leaves: nothing of theirs is kept
		[HttpDelete]
		public async Task<IActionResult> Leave()
		{
			if (await _users.GetUserAsync(User) is { GuestUntil: not null } guest)
			{
				await _guests.DeleteAsync(guest);
			}
			return NoContent();
		}
	}
}
