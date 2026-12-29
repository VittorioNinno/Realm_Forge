using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Localization;
using RealmForge.Domain.Common;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	A Homebrew entry of any kind, as the campaign pages show it: kind, name in one language, the client page that
	///	opens it, its author and edition.
	///	</summary>
	public sealed record HomebrewEntry(Guid Id, string Kind, string Name, string Link, string? AuthorId, RulesetVersion Ruleset, bool IsBase,
		ContentVisibility Visibility = ContentVisibility.Public, Guid? ParentId = null, IReadOnlyList<LanguageCode>? Languages = null);

	///	<summary>
	///	Finds Homebrew entries by id across every content table (species, subspecies, classes, subclasses, backgrounds,
	///	feats, spells, equipment, monsters, rule modules, random tables) and lists the entries an account wrote.
	///	</summary>
	public class HomebrewLookup
	{
		private readonly RealmForgeDbContext _context;

		public HomebrewLookup(RealmForgeDbContext context)
		{
			_context = context;
		}

		///	<summary>The Homebrew entries with these ids, of any kind, with their names in a language.</summary>
		public async Task<Dictionary<Guid, HomebrewEntry>> FindAsync(IReadOnlyCollection<Guid> ids, LanguageCode lang)
		{
			var found = new Dictionary<Guid, HomebrewEntry>();
			if (ids.Count == 0)
			{
				return found;
			}
			await foreach (var entry in QueryAsync(lang, e => ids.Contains(e.Id)))
			{
				found[entry.Id] = entry;
			}
			return found;
		}

		//	The Homebrew entries this account wrote
		public async Task<List<HomebrewEntry>> ByAuthorAsync(string userId, LanguageCode lang)
		{
			var list = new List<HomebrewEntry>();
			await foreach (var entry in QueryAsync(lang, e => !e.IsOfficialSRD && e.AuthorId == userId))
			{
				list.Add(entry);
			}
			return list.OrderBy(e => e.Kind).ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
		}

		//	Every Homebrew entry of the site (the administrators' moderation)
		public async Task<List<HomebrewEntry>> AllAsync(LanguageCode lang)
		{
			var list = new List<HomebrewEntry>();
			await foreach (var entry in QueryAsync(lang, e => !e.IsOfficialSRD))
			{
				list.Add(entry);
			}
			return list;
		}

		///	<summary>Every public Homebrew entry of the site (the catalogue).</summary>
		public async Task<List<HomebrewEntry>> PublicAsync(LanguageCode lang)
		{
			var list = new List<HomebrewEntry>();
			await foreach (var entry in QueryAsync(lang, e => !e.IsOfficialSRD && e.AuthorId != null && e.Visibility == ContentVisibility.Public))
			{
				list.Add(entry);
			}
			return list;
		}

		///	<summary>The copies made of Homebrew and Base entries, of any kind: the entry copied and who made the copy.</summary>
		public async Task<List<(Guid From, string? By)>> CopiesAsync()
		{
			var copies = new List<(Guid, string?)>();
			async Task Add<T>(IQueryable<T> set) where T : GameEntity =>
				copies.AddRange((await set.AsNoTracking().Where(e => e.ForkedFromId != null).Select(e => new { From = e.ForkedFromId!.Value, e.AuthorId }).ToListAsync())
					.Select(e => (e.From, e.AuthorId)));
			await Add(_context.Species);
			await Add(_context.Subspecies);
			await Add(_context.Classes);
			await Add(_context.Subclasses);
			await Add(_context.Backgrounds);
			await Add(_context.Feats);
			await Add(_context.Spells);
			await Add(_context.Equipment);
			await Add(_context.Monsters);
			await Add(_context.MagicItems);
			await Add(_context.RuleModules);
			await Add(_context.RandomTables);
			return copies;
		}

		///	<summary>
		///	The tracked Homebrew entity with this id, of any kind (null for base content or an unknown id).
		///	</summary>
		public async Task<GameEntity?> FindEntityAsync(Guid id)
		{
			GameEntity? entity = await _context.Species.FindAsync(id);
			entity ??= await _context.Subspecies.FindAsync(id);
			entity ??= await _context.Classes.FindAsync(id);
			entity ??= await _context.Subclasses.FindAsync(id);
			entity ??= await _context.Backgrounds.FindAsync(id);
			entity ??= await _context.Feats.FindAsync(id);
			entity ??= await _context.Spells.FindAsync(id);
			entity ??= await _context.Equipment.FindAsync(id);
			entity ??= await _context.Monsters.FindAsync(id);
			entity ??= await _context.MagicItems.FindAsync(id);
			entity ??= await _context.RuleModules.FindAsync(id);
			entity ??= await _context.RandomTables.FindAsync(id);
			return entity is { IsOfficialSRD: false } ? entity : null;
		}

		private async IAsyncEnumerable<HomebrewEntry> QueryAsync(LanguageCode lang, System.Linq.Expressions.Expression<Func<GameEntity, bool>> filter)
		{
			//	The languages its texts are written in: the author's page tells what is left to translate
			HomebrewEntry Entry(GameEntity e, string kind, string? name, string link, Guid? parent = null, IEnumerable<ITranslation>? texts = null) =>
				new(e.Id, kind, name ?? "?", link, e.AuthorId, e.Ruleset, e.IsOfficialSRD, e.Visibility, parent,
					texts?.Where(t => !string.IsNullOrWhiteSpace(t.Name)).Select(t => t.Language).Distinct().OrderBy(l => l).ToList());

			foreach (var e in await _context.Species.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Species>(filter)).ToListAsync())
			{
				yield return Entry(e, "species", e.Translations.Localize(lang)?.Name, $"species?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.Subspecies.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Subspecies>(filter)).ToListAsync())
			{
				yield return Entry(e, "subspecies", e.Translations.Localize(lang)?.Name, $"species?id={e.SpeciesId}&subspecies={e.Id}", e.SpeciesId, texts: e.Translations);
			}
			foreach (var e in await _context.Classes.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.CharacterClass>(filter)).ToListAsync())
			{
				yield return Entry(e, "class", e.Translations.Localize(lang)?.Name, $"classes?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.Subclasses.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Subclass>(filter)).ToListAsync())
			{
				yield return Entry(e, "subclass", e.Translations.Localize(lang)?.Name, $"classes?id={e.CharacterClassId}&subclass={e.Id}", e.CharacterClassId, texts: e.Translations);
			}
			foreach (var e in await _context.Backgrounds.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Background>(filter)).ToListAsync())
			{
				yield return Entry(e, "background", e.Translations.Localize(lang)?.Name, $"backgrounds?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.Feats.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Feat>(filter)).ToListAsync())
			{
				yield return Entry(e, "feat", e.Translations.Localize(lang)?.Name, $"feats?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.Spells.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Spell>(filter)).ToListAsync())
			{
				yield return Entry(e, "spell", e.Translations.Localize(lang)?.Name, $"spells?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.Equipment.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Equipment>(filter)).ToListAsync())
			{
				yield return Entry(e, "equipment", e.Translations.Localize(lang)?.Name, $"equipment?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.Monsters.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.Monster>(filter)).ToListAsync())
			{
				yield return Entry(e, "monster", e.Translations.Localize(lang)?.Name, e.IsNpc ? $"npcs/{e.Id}" : $"monsters?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.MagicItems.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.MagicItem>(filter)).ToListAsync())
			{
				yield return Entry(e, "magic-item", e.Translations.Localize(lang)?.Name, $"magic-items?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.RuleModules.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.RuleModule>(filter)).ToListAsync())
			{
				yield return Entry(e, "module", e.Translations.Localize(lang)?.Name, $"modules?id={e.Id}", texts: e.Translations);
			}
			foreach (var e in await _context.RandomTables.AsNoTracking().Include(x => x.Translations).Where(Cast<RealmForge.Domain.Entities.RandomTable>(filter)).ToListAsync())
			{
				yield return Entry(e, "table", e.Translations.Localize(lang)?.Name, $"tables?id={e.Id}", texts: e.Translations);
			}
		}

		//	The same filter on a concrete entity type (EF translates it like the original)
		private static System.Linq.Expressions.Expression<Func<T, bool>> Cast<T>(System.Linq.Expressions.Expression<Func<GameEntity, bool>> filter) where T : GameEntity
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(T), "e");
			var body = new ParameterSwap(filter.Parameters[0], parameter).Visit(filter.Body)!;
			return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, parameter);
		}

		///	<summary>
		///	Rewrites an expression so that it uses another lambda parameter: lets one filter be reused on a different query.
		///	</summary>
		private sealed class ParameterSwap : System.Linq.Expressions.ExpressionVisitor
		{
			private readonly System.Linq.Expressions.ParameterExpression _from;
			private readonly System.Linq.Expressions.ParameterExpression _to;

			public ParameterSwap(System.Linq.Expressions.ParameterExpression from, System.Linq.Expressions.ParameterExpression to)
			{
				_from = from;
				_to = to;
			}

			///	<summary>Replaces the parameter of one expression with the parameter of another.</summary>
			protected override System.Linq.Expressions.Expression VisitParameter(System.Linq.Expressions.ParameterExpression node) =>
				node == _from ? _to : base.VisitParameter(node);
		}
	}
}
