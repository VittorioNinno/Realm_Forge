using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The quest log of a campaign: the masters write the quests and tick their objectives, the players read the shown ones
	///	(never the masters' note).
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/quests")]
	[Authorize]
	public class QuestsController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;

		public QuestsController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		///	<summary>The quests the user may see: under way first, then the rumours and the closed ones, the latest first.</summary>
		[HttpGet]
		public async Task<ActionResult<List<QuestDto>>> Get(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var runs = CampaignRules.RunsTheTable(role);
			var quests = await _context.CampaignQuests.AsNoTracking().Where(q => q.CampaignId == campaignId && (runs || q.Shown)).ToListAsync();
			return Ok(quests.OrderBy(q => QuestRules.Rank(q.Status)).ThenByDescending(q => q.UpdatedAt).Select(q => ToDto(q, runs)).ToList());
		}

		///	<summary>Adds a quest.</summary>
		[HttpPost]
		public async Task<ActionResult<QuestDto>> Add(Guid campaignId, [FromBody] SaveQuestDto dto)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return denied;
			}
			if (await _context.CampaignQuests.CountAsync(q => q.CampaignId == campaignId) >= QuestRules.MaxQuests)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {QuestRules.MaxQuests} quests per campaign.");
			}
			var quest = new CampaignQuest { CampaignId = campaignId };
			if (Apply(quest, dto) is { } error)
			{
				return error;
			}
			_context.CampaignQuests.Add(quest);
			await _context.SaveChangesAsync();
			return Ok(ToDto(quest, true));
		}

		///	<summary>Changes a quest.</summary>
		[HttpPut("{id:guid}")]
		public async Task<ActionResult<QuestDto>> Update(Guid campaignId, Guid id, [FromBody] SaveQuestDto dto)
		{
			var (quest, error) = await MastersQuestAsync(campaignId, id);
			if (quest is null)
			{
				return error!;
			}
			if (Apply(quest, dto) is { } invalid)
			{
				return invalid;
			}
			quest.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(ToDto(quest, true));
		}

		///	<summary>Ticks (or clears) an objective of a quest.</summary>
		[HttpPost("{id:guid}/objectives/{index:int}")]
		public async Task<ActionResult<QuestDto>> ToggleObjective(Guid campaignId, Guid id, int index)
		{
			var (quest, error) = await MastersQuestAsync(campaignId, id);
			if (quest is null)
			{
				return error!;
			}
			var objectives = QuestRules.Read(quest.Objectives);
			if (index < 0 || index >= objectives.Count)
			{
				return NotFound();
			}
			objectives[index] = objectives[index] with { Done = !objectives[index].Done };
			quest.Objectives = QuestRules.Write(objectives);
			quest.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(ToDto(quest, true));
		}

		///	<summary>Deletes a quest.</summary>
		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> Delete(Guid campaignId, Guid id)
		{
			var (quest, error) = await MastersQuestAsync(campaignId, id);
			if (quest is null)
			{
				return error!;
			}
			_context.CampaignQuests.Remove(quest);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		private ActionResult? Apply(CampaignQuest quest, SaveQuestDto dto)
		{
			var title = (dto.Title ?? string.Empty).Trim();
			var summary = (dto.Summary ?? string.Empty).Trim();
			var giver = (dto.Giver ?? string.Empty).Trim();
			var reward = (dto.Reward ?? string.Empty).Trim();
			var secret = dto.Secret?.Trim();
			if (title.Length is 0 or > QuestRules.MaxTitle || summary.Length > QuestRules.MaxSummary || giver.Length > QuestRules.MaxGiver
				|| reward.Length > QuestRules.MaxReward || secret?.Length > QuestRules.MaxSecret || !Enum.IsDefined(dto.Status))
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A title up to 100 characters, a summary up to 2000, a giver up to 80, a reward up to 300.");
			}
			quest.Title = title;
			quest.Summary = summary;
			quest.Giver = giver;
			quest.Reward = reward;
			quest.Status = dto.Status;
			quest.Shown = dto.Shown;
			quest.Objectives = QuestRules.Write(dto.Objectives ?? new());
			quest.Secret = string.IsNullOrEmpty(secret) ? null : secret;
			return null;
		}

		private static QuestDto ToDto(CampaignQuest q, bool runs) =>
			new(q.Id, q.Title, q.Summary, q.Giver, q.Reward, q.Status, q.Shown, QuestRules.Read(q.Objectives), runs ? q.Secret : null, q.UpdatedAt);

		private async Task<ActionResult?> MasterAsync(Guid campaignId)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			return CampaignRules.RunsTheTable(role) ? null : Forbid();
		}

		private async Task<(CampaignQuest? Quest, ActionResult? Error)> MastersQuestAsync(Guid campaignId, Guid id)
		{
			if (await MasterAsync(campaignId) is { } denied)
			{
				return (null, denied);
			}
			var quest = await _context.CampaignQuests.FirstOrDefaultAsync(q => q.Id == id && q.CampaignId == campaignId);
			return quest is null ? (null, NotFound()) : (quest, null);
		}
	}
}
