using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>
///	The texts of a ready-made hero in one language: its name, a line that sums it up and the details of its sheet.
///	</summary>
public sealed class HeroTexts
{
	//	The name of the hero
	public string Name { get; set; } = string.Empty;

	//	A line that sums it up
	public string Concept { get; set; } = string.Empty;

	//	Age
	public string? Age { get; set; }

	//	Height
	public string? Height { get; set; }

	//	Weight
	public string? Weight { get; set; }

	//	Appearance
	public string? Appearance { get; set; }

	//	Personality traits
	public string? Traits { get; set; }

	//	Ideals
	public string? Ideals { get; set; }

	//	Bonds
	public string? Bonds { get; set; }

	//	Flaws
	public string? Flaws { get; set; }

	//	Backstory
	public string? Backstory { get; set; }
}

///	<summary>A ready-made hero as the code ships it: the admins can change it, and bring it back to this.</summary>
public sealed record HeroDefault(string Key, RulesetVersion Ruleset, int Position, string Rules, HeroTexts It, HeroTexts En);

///	<summary>
///	Ready-made heroes: level 1 characters of the Base content a player can start from in the wizard. Their rules choices
///	are kept "portable": a character's input (CharacterInput, as JSON) where every compendium id is written as the key
///	of the Base entry ("class:fighter", "spell:fire-bolt", "item:Longsword"), so they hold in every database and in
///	every language. The wizard turns them back into ids with the compendium of the edition.
///	</summary>
public static partial class HeroTemplates
{
	//	How the portable input is written: enums by name, empty values left out
	public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
	{
		Converters = { new JsonStringEnumConverter() },
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	private static readonly string[] Kinds = { "species", "subspecies", "background", "class", "subclass", "feat", "spell", "item" };

	//	Every Base entry of the compendium of an edition: id → token and token → id
	private static (Dictionary<Guid, string> Tokens, Dictionary<string, Guid> Ids) Index(CharacterContextDto context)
	{
		var tokens = new Dictionary<Guid, string>();
		void Add(Guid id, string kind, string? key)
		{
			if (!string.IsNullOrWhiteSpace(key))
			{
				tokens.TryAdd(id, $"{kind}:{key}");
			}
		}

		foreach (var c in context.Classes)
		{
			Add(c.Id, "class", c.Key);
			foreach (var s in c.Subclasses)
			{
				Add(s.Id, "subclass", s.Key);
			}
		}
		foreach (var s in context.Species)
		{
			Add(s.Id, "species", s.Key);
			foreach (var x in s.Subspecies)
			{
				Add(x.Id, "subspecies", x.Key);
			}
		}
		foreach (var b in context.Backgrounds)
		{
			Add(b.Id, "background", b.Key);
		}
		foreach (var f in context.Feats)
		{
			Add(f.Id, "feat", f.Key);
		}
		foreach (var s in context.Spells)
		{
			Add(s.Id, "spell", s.Key);
		}
		foreach (var i in context.Items)
		{
			Add(i.Id, "item", i.EnglishName);
		}

		var ids = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
		foreach (var (id, token) in tokens)
		{
			ids.TryAdd(token, id);
		}
		return (tokens, ids);
	}

	///	<summary>
	///	The rules choices of a character as a portable hero (its play state and texts left out). Missing: the entries
	///	that are not Base content (Homebrew), which a ready-made hero cannot use.
	///	</summary>
	public static string ToPortable(CharacterInput input, CharacterContextDto context, out List<string> missing)
	{
		var (tokens, _) = Index(context);
		var rules = new CharacterInput
		{
			Ruleset = input.Ruleset,
			SpeciesId = input.SpeciesId,
			SubspeciesId = input.SubspeciesId,
			BackgroundId = input.BackgroundId,
			Build = input.Build
		};
		var node = JsonSerializer.SerializeToNode(rules, Json)!;
		node.AsObject().Remove("name");
		node.AsObject().Remove("sheet");
		node.AsObject().Remove("campaignModuleIds");
		var unknown = new List<string>();
		node = Walk(node, value =>
		{
			if (Guid.TryParse(value, out var id) && id != Guid.Empty)
			{
				if (tokens.TryGetValue(id, out var token))
				{
					return token;
				}
				unknown.Add(value);
			}
			return value;
		});
		missing = unknown.Distinct().ToList();
		return node.ToJsonString(Json);
	}

	///	<summary>
	///	A portable hero as a character input of the compendium given (null when its JSON cannot be read). Missing: the
	///	keys the compendium does not have.
	///	</summary>
	public static CharacterInput? FromPortable(string rules, CharacterContextDto context, out List<string> missing)
	{
		var (_, ids) = Index(context);
		var unknown = new List<string>();
		try
		{
			var node = JsonNode.Parse(rules);
			if (node is null)
			{
				missing = unknown;
				return null;
			}
			node = Walk(node, value =>
			{
				var colon = value.IndexOf(':');
				if (colon > 0 && Kinds.Contains(value[..colon]))
				{
					if (ids.TryGetValue(value, out var id))
					{
						return id.ToString();
					}
					unknown.Add(value);
					return Guid.Empty.ToString();
				}
				return value;
			});
			var input = node.Deserialize<CharacterInput>(Json);
			missing = unknown.Distinct().ToList();
			if (input is null)
			{
				return null;
			}
			input.Ruleset = context.Ruleset;
			return input;
		}
		catch (Exception e) when (e is JsonException or FormatException or InvalidOperationException)
		{
			missing = unknown;
			return null;
		}
	}

	///	<summary>The sheet details of a hero's texts, on a new character's sheet.</summary>
	public static void ApplyTexts(CharacterInput input, HeroTexts texts)
	{
		input.Name = texts.Name;
		var sheet = input.Sheet;
		sheet.Age = texts.Age;
		sheet.Height = texts.Height;
		sheet.Weight = texts.Weight;
		sheet.Appearance = texts.Appearance;
		sheet.Traits = texts.Traits;
		sheet.Ideals = texts.Ideals;
		sheet.Bonds = texts.Bonds;
		sheet.Flaws = texts.Flaws;
		sheet.Backstory = texts.Backstory;
	}

	///	<summary>A hero's texts taken from a character's sheet (its name and details).</summary>
	public static HeroTexts TextsOf(string name, CharacterSheetState sheet, string concept) => new()
	{
		Name = name,
		Concept = concept,
		Age = sheet.Age,
		Height = sheet.Height,
		Weight = sheet.Weight,
		Appearance = sheet.Appearance,
		Traits = sheet.Traits,
		Ideals = sheet.Ideals,
		Bonds = sheet.Bonds,
		Flaws = sheet.Flaws,
		Backstory = sheet.Backstory
	};

	private static JsonNode Walk(JsonNode node, Func<string, string> map)
	{
		switch (node)
		{
			case JsonObject o:
				foreach (var key in o.Select(p => p.Key).ToList())
				{
					if (o[key] is { } child)
					{
						o[key] = Walk(child.DeepClone(), map);
					}
				}
				return o;
			case JsonArray a:
				for (var i = 0; i < a.Count; i++)
				{
					if (a[i] is { } child)
					{
						a[i] = Walk(child.DeepClone(), map);
					}
				}
				return a;
			case JsonValue v when v.TryGetValue<string>(out var s):
				return JsonValue.Create(map(s))!;
			default:
				return node;
		}
	}

	///	<summary>The hero the code ships with a key; null when there is none.</summary>
	public static HeroDefault? Default(string key) => Defaults.FirstOrDefault(d => d.Key == key);
}
