using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using RealmForge.Domain.Common;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Content
{
	///	<summary>A row of content as JSON: its entity type and the values of its columns.</summary>
	public sealed class ContentRow
	{
		//	The entity type of the row
		public string Type { get; set; } = string.Empty;

		//	The values of its columns, by name
		public Dictionary<string, JsonElement> Values { get; set; } = new();
	}

	///	<summary>
	///	Copies Homebrew and Base content as rows of JSON and back as new content: an entry with what belongs to it (its
	///	translations, the traits of a species, the features and subclasses of a class, recursively along the cascading
	///	relationships, content only). A copy gets new ids (the references among its own rows follow them), belongs to the
	///	account that makes it, is private Homebrew. References to content outside the copy stay when that content exists
	///	here; otherwise an optional reference is cleared and a required one makes the copy fail (by kind).
	///	</summary>
	public class ContentCopier
	{
		//	How rows are written as JSON
		public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		//	The content types a copy may hold, by the kind its root goes by (the kinds of the bin)
		public static readonly IReadOnlyDictionary<string, Type> Kinds = new Dictionary<string, Type>
		{
			["species"] = typeof(Species),
			["subspecies"] = typeof(Subspecies),
			["class"] = typeof(CharacterClass),
			["subclass"] = typeof(Subclass),
			["background"] = typeof(Background),
			["feat"] = typeof(Feat),
			["spell"] = typeof(Spell),
			["equipment"] = typeof(Equipment),
			["monster"] = typeof(Monster),
			["magic-item"] = typeof(MagicItem),
			["module"] = typeof(RuleModule),
			["table"] = typeof(RandomTable)
		};

		//	At most this many rows in one copy (a class with all its features and subclasses fits many times)
		public const int MaxRows = 3000;

		private static readonly MethodInfo QueryMethod =
			typeof(ContentCopier).GetMethod(nameof(QueryByAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

		private readonly RealmForgeDbContext _context;

		public ContentCopier(RealmForgeDbContext context)
		{
			_context = context;
		}

		///	<summary>The kind a content type goes by; null for a type a copy cannot hold.</summary>
		public static string? KindOf(Type type) => Kinds.FirstOrDefault(k => k.Value == type).Key;

		//	Rows of content: Homebrew and Base entries and their translations
		private static bool IsContent(Type type) => typeof(GameEntity).IsAssignableFrom(type) || typeof(ITranslation).IsAssignableFrom(type);

		///	<summary>The rows of an entry and of what belongs to it, the entry first.</summary>
		public async Task<List<ContentRow>> SnapshotAsync(object entity)
		{
			var rows = new List<ContentRow>();
			await CollectAsync(entity, rows, new HashSet<string>());
			return rows;
		}

		private async Task CollectAsync(object entity, List<ContentRow> rows, HashSet<string> seen)
		{
			var entry = _context.Entry(entity);
			var type = entry.Metadata;
			var keyValues = type.FindPrimaryKey()!.Properties.Select(p => entry.Property(p.Name).CurrentValue).ToArray();
			if (!seen.Add($"{type.Name}|{string.Join("|", keyValues)}") || rows.Count >= MaxRows)
			{
				return;
			}
			rows.Add(new ContentRow
			{
				Type = type.ClrType.Name,
				//	Who wrote it is not part of the content (the copy belongs to whoever makes it)
				Values = type.GetProperties().Where(p => p.Name != nameof(GameEntity.AuthorId)).ToDictionary(p => p.Name, p => JsonSerializer.SerializeToElement(entry.Property(p.Name).CurrentValue, p.ClrType, Json))
			});
			foreach (var fk in type.GetReferencingForeignKeys())
			{
				if (!fk.PrincipalKey.IsPrimaryKey() || fk.DeleteBehavior is not (DeleteBehavior.Cascade or DeleteBehavior.ClientCascade) || !IsContent(fk.DeclaringEntityType.ClrType))
				{
					continue;
				}
				var query = (Task<List<object>>)QueryMethod.MakeGenericMethod(fk.DeclaringEntityType.ClrType)
					.Invoke(null, new object?[] { _context, fk.Properties, keyValues })!;
				foreach (var dependent in await query)
				{
					await CollectAsync(dependent, rows, seen);
				}
			}
		}

		///	<summary>
		///	New content from rows (a snapshot of this RealmForge or of another one): added to the context, not saved. The
		///	root is the first row; the result is its new entity, or the kind of the content it needs and is missing here.
		///	</summary>
		public async Task<(object? Root, string? Missing)> InsertAsync(IReadOnlyList<ContentRow> rows, string authorId, Action<object>? root = null)
		{
			if (rows.Count == 0 || rows.Count > MaxRows)
			{
				return (null, "empty");
			}
			var types = new List<IEntityType>();
			foreach (var row in rows)
			{
				var type = _context.Model.GetEntityTypes().FirstOrDefault(t => t.ClrType.Name == row.Type && IsContent(t.ClrType));
				if (type is null || type.FindPrimaryKey() is not { Properties: [{ ClrType: var keyType }] } || keyType != typeof(Guid))
				{
					return (null, "type");
				}
				types.Add(type);
			}
			if (KindOf(types[0].ClrType) is null)
			{
				return (null, "type");
			}

			//	New ids for every row, the references among the rows following them
			var ids = new Dictionary<Guid, Guid>();
			for (var i = 0; i < rows.Count; i++)
			{
				var key = types[i].FindPrimaryKey()!.Properties[0].Name;
				if (rows[i].Values.TryGetValue(key, out var old) && old.ValueKind == JsonValueKind.String && Guid.TryParse(old.GetString(), out var id))
				{
					ids[id] = Guid.NewGuid();
				}
			}
			object? first = null;
			for (var i = 0; i < rows.Count; i++)
			{
				var type = types[i];
				var instance = Activator.CreateInstance(type.ClrType, nonPublic: true)!;
				var foreignKeys = type.GetForeignKeys().SelectMany(f => f.Properties).Select(p => p.Name).ToHashSet();
				foreach (var property in type.GetProperties().Where(p => !p.IsShadowProperty() && p.PropertyInfo is { SetMethod: not null }))
				{
					if (!rows[i].Values.TryGetValue(property.Name, out var json))
					{
						continue;
					}
					object? value;
					try
					{
						value = json.Deserialize(property.ClrType, Json);
					}
					catch (JsonException)
					{
						continue;
					}
					if (value is Guid guid && ids.TryGetValue(guid, out var mapped) && (property.IsPrimaryKey() || foreignKeys.Contains(property.Name)))
					{
						value = mapped;
					}
					property.PropertyInfo!.SetValue(instance, value);
				}

				//	References to content outside the copy: kept when it is here
				foreach (var fk in type.GetForeignKeys().Where(f => f.PrincipalKey.IsPrimaryKey()))
				{
					var values = fk.Properties.Select(p => p.PropertyInfo?.GetValue(instance)).ToArray();
					if (values.Any(v => v is null) || values.All(v => v is Guid g && ids.ContainsValue(g)))
					{
						continue;
					}
					if (await _context.FindAsync(fk.PrincipalEntityType.ClrType, values) is not null)
					{
						continue;
					}
					if (fk.IsRequired)
					{
						if (i == 0)
						{
							return (null, KindOf(fk.PrincipalEntityType.ClrType) ?? fk.PrincipalEntityType.ClrType.Name.ToLowerInvariant());
						}
						goto next;
					}
					foreach (var p in fk.Properties)
					{
						p.PropertyInfo?.SetValue(instance, null);
					}
				}

				if (instance is GameEntity content)
				{
					content.AuthorId = authorId;
					content.IsOfficialSRD = false;
					content.Source = null;
					content.Visibility = ContentVisibility.Private;
				}
				if (i == 0)
				{
					root?.Invoke(instance);
					first = instance;
				}
				_context.Add(instance);
			next:;
			}
			return (first, null);
		}

		///	<summary>
		///	The author's own Homebrew entry of the kind of a file's root with one of its names and its edition, to update
		///	from the file; null when there is none.
		///	</summary>
		public async Task<object?> FindOwnAsync(IReadOnlyList<ContentRow> rows, string authorId)
		{
			if (rows.Count == 0 || _context.Model.GetEntityTypes().FirstOrDefault(t => t.ClrType.Name == rows[0].Type && typeof(GameEntity).IsAssignableFrom(t.ClrType)) is not { } type
				|| KindOf(type.ClrType) is null)
			{
				return null;
			}
			var types = rows.Select(r => _context.Model.GetEntityTypes().FirstOrDefault(t => t.ClrType.Name == r.Type && IsContent(t.ClrType))).ToList();
			if (types.Any(t => t is null))
			{
				return null;
			}
			var rootId = IdOf(rows[0], type);
			var names = rootId is { } id ? NamesOf(rows, types!).GetValueOrDefault(id) : null;
			if (names is not { Count: > 0 })
			{
				return null;
			}
			var ruleset = rows[0].Values.TryGetValue(nameof(GameEntity.Ruleset), out var r) && r.ValueKind == JsonValueKind.Number ? (RulesetVersion?)r.GetInt32() : null;
			var mine = (Task<List<object>>)OwnMethod.MakeGenericMethod(type.ClrType).Invoke(null, new object?[] { _context, authorId })!;
			foreach (var candidate in await mine)
			{
				var entity = (GameEntity)candidate;
				var theirs = (candidate.GetType().GetProperty("Translations")?.GetValue(candidate) as System.Collections.IEnumerable)?
					.OfType<ITranslation>().Select(t => Normal(t.Name)).ToHashSet() ?? new HashSet<string>();
				if ((ruleset is null || entity.Ruleset == ruleset) && theirs.Overlaps(names))
				{
					return candidate;
				}
			}
			return null;
		}

		///	<summary>
		///	Updates in place an entry of the author from the rows of a file (added to the context, not saved): the root and
		///	what belongs to it keep their ids when the file has them under the same name (a lineage, a trait, a
		///	feature…) or language (a translation), so characters, collections and links that point at them still do; what
		///	the file no longer has goes, what is new is added. Who can see it and where it comes from stay as they are.
		///	</summary>
		public async Task<(object? Root, string? Missing)> UpdateAsync(object existing, IReadOnlyList<ContentRow> rows, string authorId)
		{
			if (rows.Count == 0 || rows.Count > MaxRows)
			{
				return (null, "empty");
			}
			var types = new List<IEntityType>();
			foreach (var row in rows)
			{
				var type = _context.Model.GetEntityTypes().FirstOrDefault(t => t.ClrType.Name == row.Type && IsContent(t.ClrType));
				if (type is null || type.FindPrimaryKey() is not { Properties: [{ ClrType: var keyType }] } || keyType != typeof(Guid))
				{
					return (null, "type");
				}
				types.Add(type);
			}
			if (types[0].ClrType != existing.GetType() || IdOf(rows[0], types[0]) is not { } fileRoot)
			{
				return (null, "type");
			}

			//	What is there now, row by row
			var current = await SnapshotAsync(existing);
			var currentTypes = current.Select(r => _context.Model.GetEntityTypes().First(t => t.ClrType.Name == r.Type)).ToList();
			var currentNames = NamesOf(current, currentTypes);
			var fileNames = NamesOf(rows, types);

			//	Each row of the file takes the id of the row it replaces, else a new one. A row is matched once the rows it
			//	points at are (a lineage before its traits), so the matching runs until nothing more is found
			var ids = new Dictionary<Guid, Guid> { [fileRoot] = ((GameEntity)existing).Id };
			var claimed = new HashSet<Guid> { ((GameEntity)existing).Id };
			var fileIds = rows.Select((row, i) => IdOf(row, types[i])).OfType<Guid>().ToHashSet();
			bool found;
			do
			{
				found = false;
				for (var i = 1; i < rows.Count; i++)
				{
					if (IdOf(rows[i], types[i]) is not { } fileId || ids.ContainsKey(fileId))
					{
						continue;
					}
					var references = types[i].GetForeignKeys().Where(f => f.PrincipalKey.IsPrimaryKey()).SelectMany(f => f.Properties).Select(p => p.Name).ToList();
					if (references.Any(name => Guid.TryParse(Raw(rows[i], name), out var to) && fileIds.Contains(to) && !ids.ContainsKey(to)))
					{
						continue;
					}
					for (var j = 0; j < current.Count; j++)
					{
						if (currentTypes[j] != types[i] || IdOf(current[j], currentTypes[j]) is not { } currentId || claimed.Contains(currentId))
						{
							continue;
						}
						var sameOwner = references.All(name => Same(Reference(rows[i], name, ids), Raw(current[j], name)));
						var sameIdentity = typeof(ITranslation).IsAssignableFrom(types[i].ClrType)
							? Raw(rows[i], nameof(ITranslation.Language)) == Raw(current[j], nameof(ITranslation.Language))
							: fileNames.GetValueOrDefault(fileId) is { Count: > 0 } a && currentNames.GetValueOrDefault(currentId) is { Count: > 0 } b ? a.Overlaps(b) : !fileNames.ContainsKey(fileId);
						if (sameOwner && sameIdentity)
						{
							ids[fileId] = currentId;
							claimed.Add(currentId);
							found = true;
							break;
						}
					}
				}
			}
			while (found);
			foreach (var fileId in fileIds.Where(id => !ids.ContainsKey(id)))
			{
				ids[fileId] = Guid.NewGuid();
			}

			//	What the file no longer has
			for (var j = 0; j < current.Count; j++)
			{
				if (IdOf(current[j], currentTypes[j]) is { } currentId && !claimed.Contains(currentId)
					&& await _context.FindAsync(currentTypes[j].ClrType, currentId) is { } gone)
				{
					_context.Remove(gone);
				}
			}

			for (var i = 0; i < rows.Count; i++)
			{
				var type = types[i];
				if (IdOf(rows[i], type) is not { } fileId)
				{
					continue;
				}
				var target = ids[fileId];
				var kept = claimed.Contains(target) ? await _context.FindAsync(type.ClrType, target) : null;
				var instance = kept ?? Activator.CreateInstance(type.ClrType, nonPublic: true)!;
				var foreignKeys = type.GetForeignKeys().SelectMany(f => f.Properties).Select(p => p.Name).ToHashSet();
				foreach (var property in type.GetProperties().Where(p => !p.IsShadowProperty() && p.PropertyInfo is { SetMethod: not null }))
				{
					//	An entry kept keeps its id, its author, who can see it and where it comes from
					if (kept is not null && (property.IsPrimaryKey() || property.Name is nameof(GameEntity.AuthorId) or nameof(GameEntity.Visibility)
						or nameof(GameEntity.IsOfficialSRD) or nameof(GameEntity.Source) or nameof(GameEntity.ForkedFromId)))
					{
						continue;
					}
					if (!rows[i].Values.TryGetValue(property.Name, out var json))
					{
						continue;
					}
					object? value;
					try
					{
						value = json.Deserialize(property.ClrType, Json);
					}
					catch (JsonException)
					{
						continue;
					}
					if (value is Guid guid && ids.TryGetValue(guid, out var mapped) && (property.IsPrimaryKey() || foreignKeys.Contains(property.Name)))
					{
						value = mapped;
					}
					property.PropertyInfo!.SetValue(instance, value);
				}

				//	References to content outside the file: kept when it is here
				var skip = false;
				foreach (var fk in type.GetForeignKeys().Where(f => f.PrincipalKey.IsPrimaryKey()))
				{
					var values = fk.Properties.Select(p => p.PropertyInfo?.GetValue(instance)).ToArray();
					if (values.Any(v => v is null) || values.All(v => v is Guid g && ids.ContainsValue(g)))
					{
						continue;
					}
					if (await _context.FindAsync(fk.PrincipalEntityType.ClrType, values) is not null)
					{
						continue;
					}
					if (fk.IsRequired)
					{
						if (i == 0)
						{
							return (null, KindOf(fk.PrincipalEntityType.ClrType) ?? fk.PrincipalEntityType.ClrType.Name.ToLowerInvariant());
						}
						skip = true;
						break;
					}
					foreach (var p in fk.Properties)
					{
						p.PropertyInfo?.SetValue(instance, null);
					}
				}
				if (skip)
				{
					if (kept is not null)
					{
						_context.Remove(kept);
					}
					continue;
				}
				if (kept is null)
				{
					if (instance is GameEntity content)
					{
						content.AuthorId = authorId;
						content.IsOfficialSRD = false;
						content.Source = null;
						content.Visibility = ContentVisibility.Private;
					}
					_context.Add(instance);
				}
			}
			return (existing, null);
		}

		private static readonly MethodInfo OwnMethod =
			typeof(ContentCopier).GetMethod(nameof(OwnAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

		//	The author's Homebrew of a type, with its translations
		private static async Task<List<object>> OwnAsync<T>(DbContext context, string authorId) where T : GameEntity
		{
			var rows = await context.Set<T>().Include("Translations").Where(e => e.AuthorId == authorId && !e.IsOfficialSRD).ToListAsync();
			return rows.Cast<object>().ToList();
		}

		private static string Normal(string? name) => (name ?? string.Empty).Trim().ToLowerInvariant();

		private static Guid? IdOf(ContentRow row, IEntityType type) =>
			row.Values.TryGetValue(type.FindPrimaryKey()!.Properties[0].Name, out var value) && value.ValueKind == JsonValueKind.String && Guid.TryParse(value.GetString(), out var id) ? id : null;

		private static string? Raw(ContentRow row, string property) =>
			row.Values.TryGetValue(property, out var value) && value.ValueKind != JsonValueKind.Null ? value.ToString() : null;

		//	A reference of a file row as it will be stored: to a row of the file, the id that row takes
		private static string? Reference(ContentRow row, string property, IReadOnlyDictionary<Guid, Guid> ids)
		{
			var raw = Raw(row, property);
			return Guid.TryParse(raw, out var id) && ids.TryGetValue(id, out var mapped) ? mapped.ToString() : raw;
		}

		private static bool Same(string? a, string? b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

		//	The names of the entries among some rows, from their translations (by the id of the entry)
		private static Dictionary<Guid, HashSet<string>> NamesOf(IReadOnlyList<ContentRow> rows, IReadOnlyList<IEntityType> types)
		{
			var names = new Dictionary<Guid, HashSet<string>>();
			for (var i = 0; i < rows.Count; i++)
			{
				if (!typeof(ITranslation).IsAssignableFrom(types[i].ClrType))
				{
					continue;
				}
				var owner = types[i].GetForeignKeys().FirstOrDefault(f => typeof(GameEntity).IsAssignableFrom(f.PrincipalEntityType.ClrType));
				if (owner is null || !Guid.TryParse(Raw(rows[i], owner.Properties[0].Name), out var ownerId) || Raw(rows[i], nameof(ITranslation.Name)) is not { } name)
				{
					continue;
				}
				if (!names.TryGetValue(ownerId, out var set))
				{
					names[ownerId] = set = new HashSet<string>();
				}
				set.Add(Normal(name));
			}
			return names;
		}

		///	<summary>The name of an entry in a language (its translation in it, else any).</summary>
		public static string NameOf(object entity, LanguageCode lang)
		{
			var translations = (entity.GetType().GetProperty("Translations")?.GetValue(entity) as System.Collections.IEnumerable)?
				.OfType<ITranslation>().ToList() ?? new List<ITranslation>();
			return translations.FirstOrDefault(t => t.Language == lang)?.Name ?? translations.FirstOrDefault()?.Name ?? "?";
		}

		//	The rows of a type whose foreign key equals the given values
		private static async Task<List<object>> QueryByAsync<T>(DbContext context, IReadOnlyList<IProperty> properties, object?[] values) where T : class
		{
			var e = Expression.Parameter(typeof(T), "e");
			Expression? body = null;
			for (var i = 0; i < properties.Count; i++)
			{
				var property = properties[i];
				var access = Expression.Call(typeof(EF), nameof(EF.Property), new[] { property.ClrType }, e, Expression.Constant(property.Name));
				var equal = Expression.Equal(access, Expression.Constant(values[i], property.ClrType));
				body = body is null ? equal : Expression.AndAlso(body, equal);
			}
			var rows = await context.Set<T>().Where(Expression.Lambda<Func<T, bool>>(body!, e)).ToListAsync();
			return rows.Cast<object>().ToList();
		}
	}
}
