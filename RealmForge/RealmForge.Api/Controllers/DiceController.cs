using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Achievements;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Dice;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The special looks of the 3D dice of the user and the achievements that unlock them: what has been reached, the ones
	///	earned and not told yet (the notices), and the person's own clock (for the achievements made at night).
	///	</summary>
	[ApiController]
	[Route("api/account")]
	[Authorize]
	public class DiceController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;
		private readonly AchievementService _achievements;
		private readonly CampaignTrophyService _campaignTrophies;
		private readonly TokenFrameService _frames;

		public DiceController(RealmForgeDbContext context, AchievementService achievements, CampaignTrophyService campaignTrophies, TokenFrameService frames)
		{
			_context = context;
			_achievements = achievements;
			_campaignTrophies = campaignTrophies;
			_frames = frames;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/account/dice — the special dice of the user (what was reached in the meantime counts)
		[HttpGet("dice")]
		public async Task<ActionResult<DiceSkinsDto>> Get()
		{
			await _achievements.EvaluateAsync(UserId);
			var mine = await _context.UserDiceSkins.AsNoTracking().Where(s => s.UserId == UserId).Select(s => s.Skin).ToListAsync();
			return Ok(new DiceSkinsDto(DiceSkins.Unlockable.Where(mine.Contains).ToList()));
		}

		//	GET: api/account/achievements — the achievements of the profile (the hidden ones only once earned)
		[HttpGet("achievements")]
		public async Task<ActionResult<List<AchievementDto>>> GetAchievements() =>
			Ok(await _achievements.ListAsync(UserId, all: false));

		//	GET: api/account/achievements/news — earned and not told yet
		[HttpGet("achievements/news")]
		public async Task<ActionResult<List<AchievementDto>>> GetNews() =>
			Ok(await _achievements.NewsAsync(UserId));

		//	POST: api/account/achievements/seen — told
		[HttpPost("achievements/seen")]
		public async Task<IActionResult> Seen([FromBody] AchievementsSeenDto dto)
		{
			await _achievements.SeenAsync(UserId, dto.Keys.Take(50).ToList());
			return NoContent();
		}

		//	GET: api/account/campaign-trophies — the trophies of each campaign the person is in (never the tutorial)
		[HttpGet("campaign-trophies")]
		public async Task<ActionResult<List<CampaignTrophyDto>>> GetCampaignTrophies() =>
			Ok(await _campaignTrophies.ListAsync(UserId));

		//	GET: api/account/campaign-trophies/news — earned and not told yet
		[HttpGet("campaign-trophies/news")]
		public async Task<ActionResult<List<CampaignTrophyDto>>> GetCampaignNews() =>
			Ok(await _campaignTrophies.NewsAsync(UserId));

		//	POST: api/account/campaign-trophies/seen — told
		[HttpPost("campaign-trophies/seen")]
		public async Task<IActionResult> CampaignSeen([FromBody] CampaignTrophiesSeenDto dto)
		{
			await _campaignTrophies.SeenAsync(UserId, dto.Trophies.Take(50).ToList());
			return NoContent();
		}

		//	GET: api/account/token-frame — the frames for the tokens, the ones unlocked and the one picked
		[HttpGet("token-frame")]
		public async Task<ActionResult<TokenFramesDto>> GetTokenFrame() =>
			Ok(await _frames.GetAsync(UserId));

		//	PUT: api/account/token-frame — picks a frame (empty: none); 403 when it is not unlocked, 400 when unknown
		[HttpPut("token-frame")]
		public async Task<IActionResult> PickTokenFrame([FromBody] TokenFrameChoiceDto dto)
		{
			var frame = RealmForge.Shared.Campaigns.TokenFrames.Normalize(dto.Frame);
			if (frame is not null && !RealmForge.Shared.Campaigns.TokenFrames.IsKnown(frame))
			{
				return BadRequest();
			}
			return await _frames.PickAsync(UserId, frame) ? NoContent() : Forbid();
		}

		//	PUT: api/account/timezone — the person's own clock
		[HttpPut("timezone")]
		public async Task<IActionResult> SetTimeZone([FromBody] TimeZoneDto dto) =>
			await _achievements.SetTimeZoneAsync(UserId, dto.TimeZone?.Trim()) ? NoContent() : BadRequest();
	}
}
