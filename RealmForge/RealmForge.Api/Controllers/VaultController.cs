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
	///	The Obsidian vault of a campaign, for its masters only: uploaded (replaced) in batches, its index, a note, a picture,
	///	the notes that mention words or link to a note. Notes in Markdown and the pictures they show; anything else in the
	///	vault (its settings, other files) stays out.
	///	</summary>
	[ApiController]
	[Route("api/campaigns/{id:guid}/vault")]
	[Authorize]
	public class VaultController : ControllerBase
	{
		//	The most files of a vault
		public const int MaxFiles = 5000;

		//	The largest vault, in bytes
		public const long MaxBytes = 100L * 1024 * 1024;

		//	The largest note, in bytes
		public const int MaxNote = 1024 * 1024;

		//	The largest picture, in bytes
		public const int MaxImage = 4 * 1024 * 1024;

		private static readonly Dictionary<string, string> Pictures = new(StringComparer.OrdinalIgnoreCase)
		{
			[".png"] = "image/png",
			[".jpg"] = "image/jpeg",
			[".jpeg"] = "image/jpeg",
			[".gif"] = "image/gif",
			[".webp"] = "image/webp",
			[".avif"] = "image/avif",
			[".bmp"] = "image/bmp"
		};

		private readonly RealmForgeDbContext _context;

		public VaultController(RealmForgeDbContext context) => _context = context;

		private string UserId => ContentAccess.GetUserId(User) ?? string.Empty;

		private async Task<bool> RunsTheTableAsync(Guid id) =>
			await CampaignAccess.RoleAsync(_context, id, UserId) is { } role && CampaignRules.RunsTheTable(role);

		///	<summary>A path of the vault as kept: forward slashes, no leading slash, nothing that climbs out, nothing hidden.</summary>
		public static string? CleanPath(string? path)
		{
			var parts = (path ?? string.Empty).Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length == 0 || parts.Any(p => p is "." or ".." || p.StartsWith('.')))
			{
				return null;
			}
			var clean = string.Join('/', parts);
			return clean.Length <= 400 ? clean : null;
		}

		//	GET: api/campaigns/{id}/vault — the files of the vault
		[HttpGet]
		public async Task<ActionResult<VaultIndexDto>> Index(Guid id)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			var files = await _context.CampaignVaultFiles.AsNoTracking().Where(f => f.CampaignId == id).OrderBy(f => f.Path)
				.Select(f => new { f.Path, f.IsNote, f.Size, f.UpdatedAt }).ToListAsync();
			return Ok(new VaultIndexDto(files.Select(f => new VaultEntryDto(f.Path, f.IsNote, f.Size)).ToList(),
				files.Count(f => f.IsNote), files.Count(f => !f.IsNote), files.Sum(f => (long)f.Size),
				files.Count == 0 ? null : files.Max(f => f.UpdatedAt)));
		}

		//	DELETE: api/campaigns/{id}/vault — the vault emptied (before a new upload, or for good)
		[HttpDelete]
		public async Task<IActionResult> Clear(Guid id)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			await _context.CampaignVaultFiles.Where(f => f.CampaignId == id).ExecuteDeleteAsync();
			return NoContent();
		}

		//	POST: api/campaigns/{id}/vault/files — some files of the vault (a file already there is replaced)
		[HttpPost("files")]
		[RequireConfirmedEmail]
		[RequestSizeLimit(16 * 1024 * 1024)]
		public async Task<ActionResult<VaultIndexDto>> Upload(Guid id, [FromBody] VaultUploadDto dto)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			var now = DateTimeOffset.UtcNow;
			var incoming = new List<CampaignVaultFile>();
			foreach (var file in dto.Files.Take(500))
			{
				if (CleanPath(file.Path) is not { } path)
				{
					continue;
				}
				var extension = System.IO.Path.GetExtension(path);
				if (extension.Equals(".md", StringComparison.OrdinalIgnoreCase) && file.Text is { } text && text.Length <= MaxNote)
				{
					incoming.Add(new CampaignVaultFile { CampaignId = id, Path = path, IsNote = true, Text = text, ContentType = "text/markdown", Size = System.Text.Encoding.UTF8.GetByteCount(text), UpdatedAt = now });
				}
				else if (Pictures.TryGetValue(extension, out var type) && file.Base64 is { Length: > 0 } base64)
				{
					byte[] bytes;
					try
					{
						bytes = Convert.FromBase64String(base64);
					}
					catch (FormatException)
					{
						continue;
					}
					if (bytes.Length <= MaxImage)
					{
						incoming.Add(new CampaignVaultFile { CampaignId = id, Path = path, IsNote = false, Data = bytes, ContentType = type, Size = bytes.Length, UpdatedAt = now });
					}
				}
			}
			var paths = incoming.Select(f => f.Path).ToList();
			var replaced = await _context.CampaignVaultFiles.Where(f => f.CampaignId == id && paths.Contains(f.Path)).ToListAsync();
			var kept = await _context.CampaignVaultFiles.Where(f => f.CampaignId == id && !paths.Contains(f.Path))
				.GroupBy(f => 1).Select(g => new { Count = g.Count(), Bytes = g.Sum(f => (long)f.Size) }).FirstOrDefaultAsync();
			if ((kept?.Count ?? 0) + incoming.Count > MaxFiles || (kept?.Bytes ?? 0) + incoming.Sum(f => (long)f.Size) > MaxBytes)
			{
				return StatusCode(StatusCodes.Status413PayloadTooLarge);
			}
			_context.CampaignVaultFiles.RemoveRange(replaced);
			_context.CampaignVaultFiles.AddRange(incoming.GroupBy(f => f.Path).Select(g => g.Last()));
			await _context.SaveChangesAsync();
			return await Index(id);
		}

		//	GET: api/campaigns/{id}/vault/note?path= — a note
		[HttpGet("note")]
		public async Task<ActionResult<VaultNoteDto>> Note(Guid id, [FromQuery] string path)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			var note = await _context.CampaignVaultFiles.AsNoTracking().Where(f => f.CampaignId == id && f.IsNote && f.Path == path)
				.Select(f => new VaultNoteDto(f.Path, f.Text ?? string.Empty, f.UpdatedAt)).FirstOrDefaultAsync();
			return note is null ? NotFound() : Ok(note);
		}

		//	GET: api/campaigns/{id}/vault/image?path= — a picture of the notes
		[HttpGet("image")]
		public async Task<IActionResult> Image(Guid id, [FromQuery] string path)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			var picture = await _context.CampaignVaultFiles.AsNoTracking().Where(f => f.CampaignId == id && !f.IsNote && f.Path == path)
				.Select(f => new { f.Data, f.ContentType }).FirstOrDefaultAsync();
			return picture?.Data is null ? NotFound() : File(picture.Data, picture.ContentType);
		}

		//	GET: api/campaigns/{id}/vault/search?q= — the notes whose name or text has the words
		[HttpGet("search")]
		public async Task<ActionResult<List<VaultHitDto>>> Search(Guid id, [FromQuery] string q)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			var words = (q ?? string.Empty).Trim();
			if (words.Length < 2)
			{
				return Ok(new List<VaultHitDto>());
			}
			var like = $"%{words.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
			var notes = await _context.CampaignVaultFiles.AsNoTracking()
				.Where(f => f.CampaignId == id && f.IsNote && (EF.Functions.ILike(f.Path, like) || EF.Functions.ILike(f.Text!, like)))
				.OrderBy(f => f.Path).Take(50).Select(f => new { f.Path, f.Text }).ToListAsync();
			return Ok(notes.Select(n => new VaultHitDto(n.Path, Snippet(n.Text, words))).ToList());
		}

		//	GET: api/campaigns/{id}/vault/backlinks?path= — the notes that link to this one ([[its name]])
		[HttpGet("backlinks")]
		public async Task<ActionResult<List<VaultHitDto>>> Backlinks(Guid id, [FromQuery] string path)
		{
			if (!await RunsTheTableAsync(id))
			{
				return NotFound();
			}
			var name = System.IO.Path.GetFileNameWithoutExtension(path ?? string.Empty);
			if (name.Length == 0)
			{
				return Ok(new List<VaultHitDto>());
			}
			var like = $"%[[{name.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
			var notes = await _context.CampaignVaultFiles.AsNoTracking()
				.Where(f => f.CampaignId == id && f.IsNote && f.Path != path && EF.Functions.ILike(f.Text!, like))
				.OrderBy(f => f.Path).Take(100).Select(f => new { f.Path, f.Text }).ToListAsync();
			return Ok(notes.Select(n => new VaultHitDto(n.Path, Snippet(n.Text, "[[" + name))).ToList());
		}

		//	A line of text around the first place the words are
		private static string? Snippet(string? text, string words)
		{
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			var at = text.IndexOf(words, StringComparison.OrdinalIgnoreCase);
			if (at < 0)
			{
				return null;
			}
			var start = Math.Max(0, at - 60);
			var end = Math.Min(text.Length, at + words.Length + 80);
			return (start > 0 ? "…" : string.Empty) + text[start..end].Replace('\n', ' ').Trim() + (end < text.Length ? "…" : string.Empty);
		}
	}
}
