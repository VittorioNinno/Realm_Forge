using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The account's tutorial campaign: made on request from the same model as everyone's, kept for the account alone;
	///	started over (a fresh copy), hidden from the list or shown again.
	///	</summary>
	[ApiController]
	[Route("api/tutorial")]
	[Authorize]
	public class TutorialController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		public TutorialController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		private IQueryable<Domain.Entities.Campaign> Mine => _context.Campaigns.Where(c => c.IsTutorial && c.CreatedById == UserId);

		//	GET: api/tutorial — the tutorial campaign of the account, if made
		[HttpGet]
		public async Task<ActionResult<TutorialStateDto>> Get()
		{
			var campaign = await Mine.AsNoTracking().Select(c => new { c.Id, c.TutorialHidden }).FirstOrDefaultAsync();
			return Ok(new TutorialStateDto(campaign?.Id, campaign?.TutorialHidden ?? false));
		}

		//	POST: api/tutorial?lang=2&restart=true — makes it (or gives back the one there is; restart: a fresh copy)
		[HttpPost]
		public async Task<ActionResult<TutorialStateDto>> Start([FromQuery] LanguageCode lang = LanguageCode.It, [FromQuery] bool restart = false)
		{
			var existing = await Mine.ToListAsync();
			if (existing.Count > 0 && !restart)
			{
				existing[0].TutorialHidden = false;
				await _context.SaveChangesAsync();
				return Ok(new TutorialStateDto(existing[0].Id, false));
			}
			_context.Campaigns.RemoveRange(existing);
			await _context.SaveChangesAsync();
			var campaign = await TutorialBuilder.BuildAsync(_context, UserId, lang);
			return Ok(new TutorialStateDto(campaign.Id, false));
		}

		//	PUT: api/tutorial/hidden — out of the list of campaigns (or back in it)
		[HttpPut("hidden")]
		public async Task<IActionResult> Hide([FromBody] TutorialHiddenDto dto)
		{
			var campaign = await Mine.FirstOrDefaultAsync();
			if (campaign is null)
			{
				return NotFound();
			}
			campaign.TutorialHidden = dto.Hidden;
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}
