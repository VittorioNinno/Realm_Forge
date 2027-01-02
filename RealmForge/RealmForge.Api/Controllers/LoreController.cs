using System.Text.Json;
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
	///	The Lorebinder documents (session notes and lore laid out as a printed manual, edited at /lorebinder/): the
	///	account's own ones and those of its campaigns. A campaign's document is written by who runs the table and read by
	///	the players once shared with them. A save names the version it started from: one made after it wins and the late
	///	one is refused (409), so that two masters never overwrite each other.
	///	</summary>
	[ApiController]
	[Route("api/lore")]
	[Authorize]
	public class LoreController : ControllerBase
	{
		private const int MaxRequest = LoreBook.MaxContentLength + LoreBook.MaxContentLength / 2;

		private readonly RealmForgeDbContext _context;

		public LoreController(RealmForgeDbContext context)
		{
			_context = context;
		}

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		//	GET: api/lore?campaignId= — without a campaign: the personal documents and those of every campaign of the
		//	account (all of them for who runs the table, the shared ones for a player); with one: that campaign's only
		[HttpGet]
		public async Task<ActionResult<List<LoreBookDto>>> List([FromQuery] Guid? campaignId)
		{
			var roles = await _context.CampaignMembers.AsNoTracking()
				.Where(m => m.UserId == UserId && (campaignId == null || m.CampaignId == campaignId))
				.Select(m => new { m.CampaignId, m.Role, m.Campaign.Name }).ToListAsync();
			if (campaignId is not null && roles.Count == 0)
			{
				return NotFound();
			}
			var runs = roles.Where(r => CampaignRules.RunsTheTable(r.Role)).Select(r => (Guid?)r.CampaignId).ToList();
			var reads = roles.Select(r => (Guid?)r.CampaignId).ToList();
			var books = await _context.LoreBooks.AsNoTracking()
				.Where(b => (campaignId == null && b.CampaignId == null && b.OwnerId == UserId)
					|| (b.CampaignId != null && (runs.Contains(b.CampaignId) || (b.Shared && reads.Contains(b.CampaignId)))))
				.OrderByDescending(b => b.UpdatedAt)
				.Select(b => new { b.Id, b.Title, b.CampaignId, b.Shared, b.Length, b.UpdatedAt, b.OwnerId })
				.ToListAsync();
			var names = roles.ToDictionary(r => r.CampaignId, r => r.Name);
			return Ok(books.Select(b => new LoreBookDto(b.Id, b.Title, b.CampaignId,
				b.CampaignId is { } c ? names.GetValueOrDefault(c) : null, b.Shared,
				b.CampaignId is null ? b.OwnerId == UserId : runs.Contains(b.CampaignId), b.Length, b.UpdatedAt, VersionOf(b.UpdatedAt))).ToList());
		}

		//	GET: api/lore/{id}
		[HttpGet("{id:guid}")]
		public async Task<ActionResult<LoreBookContentDto>> Get(Guid id)
		{
			var book = await _context.LoreBooks.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
			if (book is null || await AccessAsync(book) is not { } access)
			{
				return NotFound();
			}
			return Ok(new LoreBookContentDto(book.Id, book.Title, book.CampaignId, access.CampaignName, book.Shared, access.CanEdit,
				book.UpdatedAt, VersionOf(book.UpdatedAt), book.Content));
		}

		//	POST: api/lore — a personal document, or one of a campaign whose table the account runs
		[HttpPost]
		[RequireConfirmedEmail]
		[RequestSizeLimit(MaxRequest)]
		public async Task<ActionResult<LoreBookDto>> Create([FromBody] CreateLoreBookDto dto)
		{
			string? campaignName = null;
			if (dto.CampaignId is { } campaignId)
			{
				if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
				{
					return NotFound();
				}
				if (!CampaignRules.RunsTheTable(role))
				{
					return Forbid();
				}
				if (await _context.LoreBooks.CountAsync(b => b.CampaignId == campaignId) >= LoreBook.MaxPerCampaign)
				{
					return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {LoreBook.MaxPerCampaign} documents per campaign.");
				}
				campaignName = await _context.Campaigns.Where(c => c.Id == campaignId).Select(c => c.Name).FirstOrDefaultAsync();
			}
			else if (await _context.LoreBooks.CountAsync(b => b.CampaignId == null && b.OwnerId == UserId) >= LoreBook.MaxPersonal)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {LoreBook.MaxPersonal} personal documents.");
			}
			var title = TitleOf(dto.Title);
			var content = string.IsNullOrWhiteSpace(dto.Content) ? Blank(title) : dto.Content;
			if (Invalid(content) is { } error)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}
			if (!await FitsAsync(UserId, content.Length))
			{
				return Full();
			}
			var book = new LoreBook
			{
				OwnerId = UserId,
				CampaignId = dto.CampaignId,
				Title = string.IsNullOrWhiteSpace(dto.Title) ? TitleOf(TitleIn(content)) : title,
				Content = content,
				Length = content.Length,
			};
			_context.LoreBooks.Add(book);
			await _context.SaveChangesAsync();
			return Ok(new LoreBookDto(book.Id, book.Title, book.CampaignId, campaignName, book.Shared, true, book.Length, book.UpdatedAt, VersionOf(book.UpdatedAt)));
		}

		//	PUT: api/lore/{id} — the editor's save; the title follows the document's own
		[HttpPut("{id:guid}")]
		[RequestSizeLimit(MaxRequest)]
		public async Task<ActionResult<LoreBookSavedDto>> Save(Guid id, [FromBody] SaveLoreBookDto dto)
		{
			var (book, failure) = await EditableAsync(id);
			if (book is null)
			{
				return failure!;
			}
			if (VersionOf(book.UpdatedAt) != dto.BaseVersion)
			{
				return Problem(statusCode: StatusCodes.Status409Conflict, title: "The document was saved by someone else in the meantime.");
			}
			var content = dto.Content ?? string.Empty;
			if (Invalid(content) is { } error)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);
			}
			if (content.Length > book.Length && !await FitsAsync(book.OwnerId, content.Length - book.Length))
			{
				return Full();
			}
			book.Content = content;
			book.Length = content.Length;
			book.Title = TitleOf(TitleIn(content));
			book.UpdatedAt = Later(book.UpdatedAt);
			await _context.SaveChangesAsync();
			return Ok(new LoreBookSavedDto(VersionOf(book.UpdatedAt), book.UpdatedAt));
		}

		//	PUT: api/lore/{id}/settings — the title and, for a campaign's document, whether the players read it
		[HttpPut("{id:guid}/settings")]
		public async Task<ActionResult<LoreBookSavedDto>> Settings(Guid id, [FromBody] LoreBookSettingsDto dto)
		{
			var (book, failure) = await EditableAsync(id);
			if (book is null)
			{
				return failure!;
			}
			if (dto.Title is not null)
			{
				book.Title = TitleOf(dto.Title);
				book.Content = Retitle(book.Content, book.Title);
				book.Length = book.Content.Length;
			}
			if (dto.Shared is { } shared && book.CampaignId is not null)
			{
				book.Shared = shared;
			}
			book.UpdatedAt = Later(book.UpdatedAt);
			await _context.SaveChangesAsync();
			return Ok(new LoreBookSavedDto(VersionOf(book.UpdatedAt), book.UpdatedAt));
		}

		//	DELETE: api/lore/{id}
		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> Delete(Guid id)
		{
			var (book, failure) = await EditableAsync(id);
			if (book is null)
			{
				return failure!;
			}
			_context.LoreBooks.Remove(book);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		///	<summary>What the signed-in account may do with a document: edit it or only read it, and the campaign it belongs to.</summary>
		private sealed record Access(bool CanEdit, string? CampaignName);

		//	Who reads a document: its owner (personal); the members of its campaign, the players once shared
		private async Task<Access?> AccessAsync(LoreBook book)
		{
			if (book.CampaignId is not { } campaignId)
			{
				return book.OwnerId == UserId ? new Access(true, null) : null;
			}
			if (await CampaignAccess.RoleAsync(_context, campaignId, UserId) is not { } role)
			{
				return null;
			}
			var runs = CampaignRules.RunsTheTable(role);
			if (!runs && !book.Shared)
			{
				return null;
			}
			var name = await _context.Campaigns.Where(c => c.Id == campaignId).Select(c => c.Name).FirstOrDefaultAsync();
			return new Access(runs, name);
		}

		private async Task<(LoreBook? Book, ActionResult? Failure)> EditableAsync(Guid id)
		{
			var book = await _context.LoreBooks.FirstOrDefaultAsync(b => b.Id == id);
			if (book is null || await AccessAsync(book) is not { } access)
			{
				return (null, NotFound());
			}
			return access.CanEdit ? (book, null) : (null, Forbid());
		}

		//	Whether the documents made by an account can grow by this many characters
		private async Task<bool> FitsAsync(string ownerId, int added) =>
			await _context.LoreBooks.Where(b => b.OwnerId == ownerId).SumAsync(b => (long)b.Length) + added <= LoreBook.MaxTotalLength;

		private ObjectResult Full() =>
			Problem(statusCode: StatusCodes.Status400BadRequest, title: $"At most {LoreBook.MaxTotalLength / 1_000_000} MB of documents per account.");

		//	Milliseconds: what a browser keeps exactly
		private static long VersionOf(DateTimeOffset at) => at.ToUnixTimeMilliseconds();

		//	Two saves in the same millisecond are still two versions
		private static DateTimeOffset Later(DateTimeOffset before)
		{
			var now = DateTimeOffset.UtcNow;
			return VersionOf(now) > VersionOf(before) ? now : before.AddMilliseconds(1);
		}

		private static string TitleOf(string? title)
		{
			var t = (title ?? string.Empty).Trim();
			if (t.Length == 0)
			{
				t = "Lorebinder";
			}
			return t.Length > LoreBook.MaxTitleLength ? t[..LoreBook.MaxTitleLength] : t;
		}

		private static string Blank(string title) =>
			JsonSerializer.Serialize(new { title, subtitle = string.Empty, toc = true, sections = Array.Empty<object>() });

		//	The editor's document: an object with its sections
		private static string? Invalid(string content)
		{
			if (content.Length == 0 || content.Length > LoreBook.MaxContentLength)
			{
				return $"The document is empty or larger than {LoreBook.MaxContentLength / 1_000_000} MB.";
			}
			try
			{
				using var json = JsonDocument.Parse(content);
				return json.RootElement.ValueKind == JsonValueKind.Object
					&& json.RootElement.TryGetProperty("sections", out var sections) && sections.ValueKind == JsonValueKind.Array
					? null
					: "Not a Lorebinder document.";
			}
			catch (JsonException)
			{
				return "Not a Lorebinder document.";
			}
		}

		private static string? TitleIn(string content)
		{
			try
			{
				using var json = JsonDocument.Parse(content);
				return json.RootElement.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String ? title.GetString() : null;
			}
			catch (JsonException)
			{
				return null;
			}
		}

		//	A new title written into the document too, so that the editor shows it
		private static string Retitle(string content, string title)
		{
			try
			{
				var node = System.Text.Json.Nodes.JsonNode.Parse(content);
				if (node is System.Text.Json.Nodes.JsonObject obj)
				{
					obj["title"] = title;
					return obj.ToJsonString();
				}
			}
			catch (JsonException)
			{
			}
			return content;
		}
	}
}
