using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	The catalogue of the public Homebrew: everyone browses it, whoever signed in votes (once per entry, never for their
	///	own). What an entry is used for counts other people only: the campaigns it was shared in and the copies made of it.
	///	</summary>
	[ApiController]
	[Route("api/showcase")]
	public class ShowcaseController : ControllerBase
	{
		//	How long the list is kept before it is read again (the votes are always counted anew)
		private static readonly TimeSpan Kept = TimeSpan.FromMinutes(1);

		private readonly RealmForgeDbContext _context;
		private readonly HomebrewLookup _homebrew;
		private readonly IMemoryCache _cache;

		///	<summary>A controller on the database and the Homebrew of every kind.</summary>
		public ShowcaseController(RealmForgeDbContext context, HomebrewLookup homebrew, IMemoryCache cache)
		{
			_context = context;
			_homebrew = homebrew;
			_cache = cache;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	The public entries and how many times other people use each
		private sealed record Catalogue(List<HomebrewEntry> Entries, Dictionary<Guid, int> Uses, Dictionary<string, string> Authors);

		//	GET: api/showcase?sort=1&kind=spell&ruleset=2&q=…&page=0&lang=2
		[HttpGet]
		[AllowAnonymous]
		public async Task<ActionResult<ShowcasePageDto>> Browse([FromQuery] ShowcaseSort sort = ShowcaseSort.Trending, [FromQuery] string? kind = null,
			[FromQuery] RulesetVersion? ruleset = null, [FromQuery] string? q = null, [FromQuery] int page = 0, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			lang = lang == LanguageCode.En ? LanguageCode.En : LanguageCode.It;
			var catalogue = await CatalogueAsync(lang);
			var text = (q ?? string.Empty).Trim();
			var found = catalogue.Entries
				.Where(e => ruleset is null || e.Ruleset == ruleset)
				.Where(e => text.Length == 0 || e.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)
					|| (catalogue.Authors.GetValueOrDefault(e.AuthorId!) ?? string.Empty).Contains(text, StringComparison.CurrentCultureIgnoreCase))
				.ToList();
			var kinds = found.GroupBy(e => CampaignKinds.Shown(e.Kind, e.Link)).ToDictionary(g => g.Key, g => g.Count());
			if (!string.IsNullOrWhiteSpace(kind))
			{
				found = found.Where(e => CampaignKinds.Shown(e.Kind, e.Link) == kind).ToList();
			}
			var since = DateTimeOffset.UtcNow - ShowcaseRules.TrendingSpan;
			var votes = await _context.ContentVotes.AsNoTracking().GroupBy(v => v.EntityId)
				.Select(g => new { g.Key, All = g.Count(), Recent = g.Count(v => v.CreatedAt >= since) }).ToDictionaryAsync(g => g.Key);
			var ordered = ShowcaseRules.Order(found.Select(e => new ShowcaseEntryDto(e.Id, CampaignKinds.Shown(e.Kind, e.Link), e.Name, e.Link, e.Ruleset,
				catalogue.Authors.GetValueOrDefault(e.AuthorId!) ?? "?", votes.GetValueOrDefault(e.Id)?.All ?? 0, votes.GetValueOrDefault(e.Id)?.Recent ?? 0,
				catalogue.Uses.GetValueOrDefault(e.Id), false, e.AuthorId == UserId)), sort);
			var items = ordered.Skip(Math.Clamp(page, 0, 10_000) * ShowcaseRules.PageSize).Take(ShowcaseRules.PageSize).ToList();
			var ids = items.Select(i => i.Id).ToList();
			var mine = UserId.Length == 0 ? new HashSet<Guid>()
				: (await _context.ContentVotes.AsNoTracking().Where(v => v.UserId == UserId && ids.Contains(v.EntityId)).Select(v => v.EntityId).ToListAsync()).ToHashSet();
			return Ok(new ShowcasePageDto(items.Select(i => i with { Voted = mine.Contains(i.Id) }).ToList(), found.Count, kinds));
		}

		//	GET: api/showcase/{id} — the votes of an entry (204 when it is not public Homebrew)
		[HttpGet("{id:guid}")]
		[AllowAnonymous]
		public async Task<ActionResult<ShowcaseVoteDto>> Votes(Guid id) =>
			await _homebrew.FindEntityAsync(id) is { Visibility: ContentVisibility.Public, AuthorId: { } author } ? Ok(await CountAsync(id, author)) : NoContent();

		//	PUT: api/showcase/{id}/vote
		[HttpPut("{id:guid}/vote")]
		[Authorize]
		[RequireConfirmedEmail]
		public async Task<ActionResult<ShowcaseVoteDto>> Vote(Guid id)
		{
			if (await _homebrew.FindEntityAsync(id) is not { Visibility: ContentVisibility.Public, AuthorId: { } author })
			{
				return NotFound();
			}
			if (author == UserId)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Nobody votes for their own Homebrew.");
			}
			if (!await _context.ContentVotes.AnyAsync(v => v.EntityId == id && v.UserId == UserId))
			{
				_context.ContentVotes.Add(new ContentVote { EntityId = id, UserId = UserId });
				try
				{
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateException)
				{
					//	Two taps at once: the first vote stands
					_context.ChangeTracker.Clear();
				}
			}
			return Ok(await CountAsync(id, author));
		}

		//	DELETE: api/showcase/{id}/vote — taken back
		[HttpDelete("{id:guid}/vote")]
		[Authorize]
		public async Task<ActionResult<ShowcaseVoteDto>> Unvote(Guid id)
		{
			if (await _context.ContentVotes.FirstOrDefaultAsync(v => v.EntityId == id && v.UserId == UserId) is { } vote)
			{
				_context.ContentVotes.Remove(vote);
				await _context.SaveChangesAsync();
			}
			return Ok(await CountAsync(id, null));
		}

		private async Task<ShowcaseVoteDto> CountAsync(Guid id, string? author) =>
			new(await _context.ContentVotes.CountAsync(v => v.EntityId == id),
				UserId.Length > 0 && await _context.ContentVotes.AnyAsync(v => v.EntityId == id && v.UserId == UserId),
				author is not null && author == UserId);

		private async Task<Catalogue> CatalogueAsync(LanguageCode lang)
		{
			if (_cache.TryGetValue(("showcase", lang), out Catalogue? kept) && kept is not null)
			{
				return kept;
			}
			var entries = await _homebrew.PublicAsync(lang);
			var authors = entries.ToDictionary(e => e.Id, e => e.AuthorId);
			var ids = authors.Keys.ToList();
			var shared = await _context.CampaignContents.AsNoTracking().Where(c => ids.Contains(c.EntityId) && c.Status == CampaignContentStatus.Approved)
				.Select(c => new { c.EntityId, c.CampaignId, c.SharedById }).ToListAsync();
			var uses = shared.Where(c => c.SharedById != authors[c.EntityId]).Select(c => c.EntityId)
				.Concat((await _homebrew.CopiesAsync()).Where(c => authors.TryGetValue(c.From, out var author) && c.By is not null && c.By != author).Select(c => c.From))
				.GroupBy(id => id).ToDictionary(g => g.Key, g => g.Count());
			var catalogue = new Catalogue(entries, uses, await PublicNames.LoadAsync(_context, entries.Select(e => e.AuthorId!)));
			_cache.Set(("showcase", lang), catalogue, Kept);
			return catalogue;
		}
	}
}
