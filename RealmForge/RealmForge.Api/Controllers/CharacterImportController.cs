using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Characters;
using RealmForge.Api.Characters.Import;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Characters.Import;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Controllers
{
	///	<summary>
	///	A character from the PDF of another site (D&amp;D Beyond): the sheet read and matched to the Base content, for the
	///	wizard to open filled in. Nothing is saved here: the player reviews it and saves it from the wizard.
	///	</summary>
	[ApiController]
	[Route("api/characters/import/pdf")]
	[Authorize]
	public class CharacterImportController : ControllerBase
	{
		//	The largest PDF accepted, in bytes
		public const int MaxPdfBytes = 10 * 1024 * 1024;

		private readonly RealmForgeDbContext _context;
		private readonly CharacterContextBuilder _builder;

		public CharacterImportController(RealmForgeDbContext context, CharacterContextBuilder builder)
		{
			_context = context;
			_builder = builder;
		}

		//	POST: api/characters/import/pdf?lang=1 (multipart: file)
		[HttpPost]
		[RequestSizeLimit(MaxPdfBytes + 64 * 1024)]
		[RequestFormLimits(MultipartBodyLengthLimit = MaxPdfBytes + 64 * 1024)]
		public async Task<ActionResult<CharacterImportResult>> Import(IFormFile? file, [FromQuery] LanguageCode lang = LanguageCode.It)
		{
			if (file is null || file.Length is 0 or > MaxPdfBytes)
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "A PDF up to 10 MB.");
			}
			byte[] data;
			using (var stream = new MemoryStream((int)file.Length))
			{
				await file.CopyToAsync(stream);
				data = stream.ToArray();
			}
			if (data.Length < 5 || data[0] != '%' || data[1] != 'P' || data[2] != 'D' || data[3] != 'F')
			{
				return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Not a PDF.");
			}

			var fields = PdfFormFields.Read(data);
			if (!DdbSheet.Looks(fields))
			{
				return Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Not a character sheet this site can read.");
			}
			var sheet = DdbSheet.Read(fields);
			var context = await _builder.BuildAsync(sheet.Ruleset, Enum.IsDefined(lang) ? lang : LanguageCode.It, User);

			//	The English names of the features of every Base subclass of the edition, to tell the subclass of the sheet
			var features = await _context.ClassFeatures.AsNoTracking()
				.Where(f => f.SubclassId != null && f.IsOfficialSRD && f.Ruleset == sheet.Ruleset)
				.Select(f => new { SubclassId = f.SubclassId!.Value, f.Subclass!.CharacterClassId, Name = f.Translations.Where(t => t.Language == LanguageCode.En).Select(t => t.Name).FirstOrDefault() })
				.ToListAsync();

			var result = DdbImporter.Map(sheet, context, (classId, names) =>
			{
				var wanted = names.Select(DdbImporter.KeyOf).ToHashSet();
				return features.Where(f => f.CharacterClassId == classId && f.Name is not null && wanted.Contains(DdbImporter.KeyOf(f.Name)))
					.GroupBy(f => f.SubclassId)
					.OrderByDescending(g => g.Count())
					.Select(g => (Guid?)g.Key)
					.FirstOrDefault();
			});
			return Ok(result);
		}
	}
}
