using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The investigation board of a campaign (InvestigationBoard): cards for NPCs, revealed handouts, places, clues and
	///	notes, dragged around by the masters and the players and tied with coloured, labelled strings. Everyone looking at
	///	the board long-polls it (?after=revision): a change bumps the campaign's BoardRevision and wakes the waiters through
	///	TableSignals, the same way the map of the table is kept in step.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{campaignId:guid}/board")]
	[Authorize]
	public class CampaignBoardController : ControllerBase
	{
		private readonly RealmForgeDbContext _context;
		private readonly Realtime.TableSignals? _signals;

		///	<summary>A controller on the database, with the signals that wake the open tables.</summary>
		public CampaignBoardController(RealmForgeDbContext context, Realtime.TableSignals? signals = null)
		{
			_context = context;
			_signals = signals;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/campaigns/{campaignId}/board — with after (a revision), the answer waits up to 20 seconds for a change
		[HttpGet]
		public async Task<ActionResult<CampaignBoardDto>> Get(Guid campaignId, [FromQuery] long? after, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			if (after is { } since)
			{
				await WaitForChangeAsync(campaignId, since, HttpContext.RequestAborted);
			}
			var revision = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.BoardRevision).FirstOrDefaultAsync();
			var (sight, names) = await SightAsync(campaignId, role, lang);
			var cards = await _context.CampaignBoardCards.AsNoTracking().Where(c => c.CampaignId == campaignId).OrderBy(c => c.CreatedAt).ToListAsync();
			var strings = await _context.CampaignBoardStrings.AsNoTracking().Where(s => s.CampaignId == campaignId).OrderBy(s => s.CreatedAt).ToListAsync();
			var (shownCards, shownStrings) = InvestigationBoard.Visible(cards.Select(Facts), strings.Select(Facts), sight);
			var cardIds = shownCards.Select(c => c.Id).ToHashSet();
			var stringIds = shownStrings.Select(s => s.Id).ToHashSet();
			var authors = await PublicNames.LoadAsync(_context, cards.Select(c => c.CreatedById));

			return Ok(new CampaignBoardDto(
				revision,
				cards.Where(c => cardIds.Contains(c.Id)).Select(c =>
				{
					var missing = InvestigationBoard.HasReference(c.Kind) && (c.RefId is not { } r || !names.ContainsKey(r));
					var title = c.RefId is { } id && names.TryGetValue(id, out var now) ? now : c.Title;
					return new BoardCardDto(c.Id, c.Kind, c.RefId, title, c.Body, c.X, c.Y, c.Hidden,
						InvestigationBoard.CanEdit(c.CreatedById, c.Hidden, sight), missing, authors.GetValueOrDefault(c.CreatedById) ?? string.Empty);
				}).ToList(),
				strings.Where(s => stringIds.Contains(s.Id))
					.Select(s => new BoardStringDto(s.Id, s.FromCardId, s.ToCardId, s.Label, s.Color, s.Hidden, InvestigationBoard.CanEdit(s.CreatedById, s.Hidden, sight)))
					.ToList(),
				Choices(sight, names),
				sight.Runs));
		}

		//	POST: api/campaigns/{campaignId}/board/cards
		[HttpPost("cards")]
		public async Task<ActionResult<BoardChangeDto>> AddCard(Guid campaignId, [FromBody] SaveBoardCardDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var (sight, names) = await SightAsync(campaignId, role, LanguageCode.It);
			if (InvestigationBoard.ValidateCard(dto.Kind, dto.RefId, dto.Title, dto.Body, dto.Hidden, sight) is { } error)
			{
				return error == "hidden" ? Forbid() : Invalid(error);
			}
			if (await _context.CampaignBoardCards.CountAsync(c => c.CampaignId == campaignId) >= InvestigationBoard.MaxCards)
			{
				return Invalid("limit");
			}
			var refId = InvestigationBoard.HasReference(dto.Kind) ? dto.RefId : null;
			if (refId is { } pinned && await _context.CampaignBoardCards.AnyAsync(c => c.CampaignId == campaignId && c.RefId == pinned))
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "Already on the board.", detail: "pinned");
			}
			var (x, y) = InvestigationBoard.Clamp(dto.X, dto.Y);
			var card = new CampaignBoardCard
			{
				CampaignId = campaignId,
				Kind = dto.Kind,
				RefId = refId,
				Title = refId is { } r ? InvestigationBoard.Cut(names[r], InvestigationBoard.MaxTitle) : InvestigationBoard.Cut(dto.Title, InvestigationBoard.MaxTitle),
				Body = InvestigationBoard.Cut(dto.Body, InvestigationBoard.MaxBody),
				X = x,
				Y = y,
				Hidden = dto.Hidden && sight.Runs,
				CreatedById = UserId
			};
			_context.CampaignBoardCards.Add(card);
			await _context.SaveChangesAsync();
			return Ok(new BoardChangeDto(await BumpAsync(campaignId), card.Id));
		}

		//	PUT: api/campaigns/{campaignId}/board/cards/{id} — the words of a card (and, for the masters, whether it is hidden)
		[HttpPut("cards/{id:guid}")]
		public async Task<ActionResult<BoardChangeDto>> UpdateCard(Guid campaignId, Guid id, [FromBody] SaveBoardCardDto dto)
		{
			var (card, sight, error) = await CardAsync(campaignId, id);
			if (card is null)
			{
				return error!;
			}
			if (!InvestigationBoard.CanEdit(card.CreatedById, card.Hidden, sight))
			{
				return Forbid();
			}
			var invalid = InvestigationBoard.ValidateTexts(dto.Title, dto.Body)
				?? (!InvestigationBoard.HasReference(card.Kind) && string.IsNullOrWhiteSpace(dto.Title) ? "title" : null);
			if (invalid is not null)
			{
				return Invalid(invalid);
			}
			if (dto.Hidden && !sight.Runs)
			{
				return Forbid();
			}
			if (!InvestigationBoard.HasReference(card.Kind))
			{
				card.Title = InvestigationBoard.Cut(dto.Title, InvestigationBoard.MaxTitle);
			}
			card.Body = InvestigationBoard.Cut(dto.Body, InvestigationBoard.MaxBody);
			card.Hidden = sight.Runs && dto.Hidden;
			card.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(new BoardChangeDto(await BumpAsync(campaignId), card.Id));
		}

		//	PUT: api/campaigns/{campaignId}/board/cards/{id}/position — anyone who sees the card moves it
		[HttpPut("cards/{id:guid}/position")]
		public async Task<ActionResult<BoardChangeDto>> MoveCard(Guid campaignId, Guid id, [FromBody] MoveBoardCardDto dto)
		{
			var (card, _, error) = await CardAsync(campaignId, id);
			if (card is null)
			{
				return error!;
			}
			(card.X, card.Y) = InvestigationBoard.Clamp(dto.X, dto.Y);
			card.UpdatedAt = DateTimeOffset.UtcNow;
			await _context.SaveChangesAsync();
			return Ok(new BoardChangeDto(await BumpAsync(campaignId), card.Id));
		}

		//	DELETE: api/campaigns/{campaignId}/board/cards/{id} — its strings go with it
		[HttpDelete("cards/{id:guid}")]
		public async Task<ActionResult<BoardChangeDto>> DeleteCard(Guid campaignId, Guid id)
		{
			var (card, sight, error) = await CardAsync(campaignId, id);
			if (card is null)
			{
				return error!;
			}
			if (!InvestigationBoard.CanEdit(card.CreatedById, card.Hidden, sight))
			{
				return Forbid();
			}
			_context.CampaignBoardStrings.RemoveRange(await _context.CampaignBoardStrings
				.Where(s => s.CampaignId == campaignId && (s.FromCardId == id || s.ToCardId == id)).ToListAsync());
			_context.CampaignBoardCards.Remove(card);
			await _context.SaveChangesAsync();
			return Ok(new BoardChangeDto(await BumpAsync(campaignId), null));
		}

		//	POST: api/campaigns/{campaignId}/board/strings
		[HttpPost("strings")]
		public async Task<ActionResult<BoardChangeDto>> AddString(Guid campaignId, [FromBody] SaveBoardStringDto dto)
		{
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return NotFound();
			}
			var (sight, _) = await SightAsync(campaignId, role, LanguageCode.It);
			var cards = await _context.CampaignBoardCards.AsNoTracking().Where(c => c.CampaignId == campaignId).ToListAsync();
			var visible = cards.Select(Facts).Where(c => InvestigationBoard.CanSee(c, sight)).Select(c => c.Id).ToHashSet();
			var tied = await _context.CampaignBoardStrings.AsNoTracking().Where(s => s.CampaignId == campaignId)
				.Select(s => new { s.FromCardId, s.ToCardId }).ToListAsync();
			if (InvestigationBoard.ValidateString(dto.FromCardId, dto.ToCardId, dto.Label, dto.Color, dto.Hidden, visible,
				tied.Select(t => (t.FromCardId, t.ToCardId)), sight) is { } error)
			{
				return error switch
				{
					"hidden" => Forbid(),
					"tied" => Problem(statusCode: StatusCodes.Status409Conflict, title: "These cards are already tied.", detail: error),
					_ => Invalid(error)
				};
			}
			if (tied.Count >= InvestigationBoard.MaxStrings)
			{
				return Invalid("limit");
			}
			var thread = new CampaignBoardString
			{
				CampaignId = campaignId,
				FromCardId = dto.FromCardId,
				ToCardId = dto.ToCardId,
				Label = InvestigationBoard.Cut(dto.Label, InvestigationBoard.MaxLabel),
				Color = dto.Color,
				Hidden = dto.Hidden && sight.Runs,
				CreatedById = UserId
			};
			_context.CampaignBoardStrings.Add(thread);
			await _context.SaveChangesAsync();
			return Ok(new BoardChangeDto(await BumpAsync(campaignId), thread.Id));
		}

		//	PUT: api/campaigns/{campaignId}/board/strings/{id} — its label, colour and (masters) secrecy
		[HttpPut("strings/{id:guid}")]
		public async Task<ActionResult<BoardChangeDto>> UpdateString(Guid campaignId, Guid id, [FromBody] SaveBoardStringDto dto)
		{
			var (thread, sight, error) = await StringAsync(campaignId, id);
			if (thread is null)
			{
				return error!;
			}
			if (!InvestigationBoard.CanEdit(thread.CreatedById, thread.Hidden, sight) || (dto.Hidden && !sight.Runs))
			{
				return Forbid();
			}
			if (!Enum.IsDefined(dto.Color) || (dto.Label ?? string.Empty).Trim().Length > InvestigationBoard.MaxLabel)
			{
				return Invalid("label");
			}
			thread.Label = InvestigationBoard.Cut(dto.Label, InvestigationBoard.MaxLabel);
			thread.Color = dto.Color;
			thread.Hidden = sight.Runs && dto.Hidden;
			await _context.SaveChangesAsync();
			return Ok(new BoardChangeDto(await BumpAsync(campaignId), thread.Id));
		}

		//	DELETE: api/campaigns/{campaignId}/board/strings/{id}
		[HttpDelete("strings/{id:guid}")]
		public async Task<ActionResult<BoardChangeDto>> DeleteString(Guid campaignId, Guid id)
		{
			var (thread, sight, error) = await StringAsync(campaignId, id);
			if (thread is null)
			{
				return error!;
			}
			if (!InvestigationBoard.CanEdit(thread.CreatedById, thread.Hidden, sight))
			{
				return Forbid();
			}
			_context.CampaignBoardStrings.Remove(thread);
			await _context.SaveChangesAsync();
			return Ok(new BoardChangeDto(await BumpAsync(campaignId), null));
		}

		//	What the reader may see of the campaign, and the names (in their language) of the NPCs, handouts and notes:
		//	the same as what a note may mention (MentionsController)
		private async Task<(BoardSight Sight, Dictionary<Guid, string> Names)> SightAsync(Guid campaignId, CampaignRole role, LanguageCode lang)
		{
			var runs = CampaignRules.RunsTheTable(role);
			var en = lang == LanguageCode.En;
			var names = new Dictionary<Guid, string>();

			var shared = await _context.CampaignContents.AsNoTracking()
				.Where(c => c.CampaignId == campaignId && (runs || c.Status == CampaignContentStatus.Approved)).Select(c => c.EntityId).ToListAsync();
			var npcs = await _context.Monsters.AsNoTracking().Include(m => m.Translations).Where(m => m.IsNpc && shared.Contains(m.Id)).ToListAsync();
			foreach (var m in npcs)
			{
				names[m.Id] = (m.Translations.FirstOrDefault(t => t.Language == lang) ?? m.Translations.FirstOrDefault())?.Name ?? "?";
			}

			var handouts = await _context.CampaignHandouts.AsNoTracking().Where(h => h.CampaignId == campaignId && (runs || h.RevealedAt != null))
				.Select(h => new { h.Id, h.TitleIt, h.TitleEn }).ToListAsync();
			foreach (var h in handouts)
			{
				names[h.Id] = Either(en ? h.TitleEn : h.TitleIt, en ? h.TitleIt : h.TitleEn);
			}

			var notes = await _context.CampaignNotes.AsNoTracking()
				.Where(n => n.CampaignId == campaignId && (n.Kind == CampaignNoteKind.Journal || (runs && n.Kind == CampaignNoteKind.Masters)))
				.Select(n => new { n.Id, n.Title }).ToListAsync();
			foreach (var n in notes)
			{
				names[n.Id] = string.IsNullOrWhiteSpace(n.Title) ? "…" : n.Title;
			}

			return (new BoardSight(runs, UserId, npcs.Select(m => m.Id).ToHashSet(), handouts.Select(h => h.Id).ToHashSet(), notes.Select(n => n.Id).ToHashSet()), names);
		}

		private static List<BoardChoiceDto> Choices(BoardSight sight, Dictionary<Guid, string> names) =>
			sight.Npcs.Select(id => new BoardChoiceDto(BoardCardKind.Npc, id, names[id]))
				.Concat(sight.Handouts.Select(id => new BoardChoiceDto(BoardCardKind.Handout, id, names[id])))
				.Concat(sight.Notes.Select(id => new BoardChoiceDto(BoardCardKind.Note, id, names[id])))
				.Where(c => !string.IsNullOrWhiteSpace(c.Name))
				.OrderBy(c => c.Kind).ThenBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase)
				.ToList();

		private static BoardCardFacts Facts(CampaignBoardCard c) => new(c.Id, c.Kind, c.RefId, c.Hidden, c.CreatedById);

		private static BoardStringFacts Facts(CampaignBoardString s) => new(s.Id, s.FromCardId, s.ToCardId, s.Hidden, s.CreatedById);

		//	A card of the board the reader sees (tracked, to change it), or why not
		private async Task<(CampaignBoardCard? Card, BoardSight Sight, ActionResult? Error)> CardAsync(Guid campaignId, Guid id)
		{
			var none = new BoardSight(false, UserId, new HashSet<Guid>(), new HashSet<Guid>(), new HashSet<Guid>());
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return (null, none, NotFound());
			}
			var (sight, _) = await SightAsync(campaignId, role, LanguageCode.It);
			var card = await _context.CampaignBoardCards.FirstOrDefaultAsync(c => c.Id == id && c.CampaignId == campaignId);
			return card is null || !InvestigationBoard.CanSee(Facts(card), sight) ? (null, sight, NotFound()) : (card, sight, null);
		}

		//	A string of the board the reader sees (tracked), or why not
		private async Task<(CampaignBoardString? String, BoardSight Sight, ActionResult? Error)> StringAsync(Guid campaignId, Guid id)
		{
			var none = new BoardSight(false, UserId, new HashSet<Guid>(), new HashSet<Guid>(), new HashSet<Guid>());
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return (null, none, NotFound());
			}
			var (sight, _) = await SightAsync(campaignId, role, LanguageCode.It);
			var thread = await _context.CampaignBoardStrings.FirstOrDefaultAsync(s => s.Id == id && s.CampaignId == campaignId);
			if (thread is null)
			{
				return (null, sight, NotFound());
			}
			var ends = await _context.CampaignBoardCards.AsNoTracking().Where(c => c.Id == thread.FromCardId || c.Id == thread.ToCardId).ToListAsync();
			var visible = ends.Select(Facts).Where(c => InvestigationBoard.CanSee(c, sight)).Select(c => c.Id).ToHashSet();
			return InvestigationBoard.CanSee(Facts(thread), visible, sight) ? (thread, sight, null) : (null, sight, NotFound());
		}

		//	A change saved: the board's revision goes up by one in the database (two changes at once both count) and whoever
		//	waits on the board looks again
		private async Task<long> BumpAsync(Guid campaignId)
		{
			await _context.Campaigns.Where(c => c.Id == campaignId)
				.ExecuteUpdateAsync(s => s.SetProperty(c => c.BoardRevision, c => c.BoardRevision + 1));
			_signals?.Pulse();
			return await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.BoardRevision).FirstOrDefaultAsync();
		}

		//	Waits (up to 20 seconds) for the board to move past a revision: woken at once by a save on this server, a look
		//	every half second finds what another server saved
		private async Task WaitForChangeAsync(Guid campaignId, long since, CancellationToken aborted)
		{
			var until = DateTimeOffset.UtcNow.AddSeconds(20);
			try
			{
				while (DateTimeOffset.UtcNow < until)
				{
					var now = await _context.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.BoardRevision).FirstOrDefaultAsync(aborted);
					if (now != since)
					{
						return;
					}
					if (_signals is not null)
					{
						await _signals.WaitAsync(TimeSpan.FromMilliseconds(500), aborted);
					}
					else
					{
						await Task.Delay(400, aborted);
					}
				}
			}
			catch (OperationCanceledException)
			{
				//	The reader left the board
			}
		}

		private ObjectResult Invalid(string detail) =>
			Problem(statusCode: StatusCodes.Status400BadRequest, title: "A card or a string the board cannot keep.", detail: detail);

		private static string Either(string first, string second) => string.IsNullOrWhiteSpace(first) ? second : first;
	}
}
