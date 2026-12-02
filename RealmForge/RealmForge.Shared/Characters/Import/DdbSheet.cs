using System.Globalization;
using System.Text.RegularExpressions;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters.Import;

///	<summary>
///	A character sheet exported as PDF by D&amp;D Beyond, read from its form fields (CharacterName, "CLASS  LEVEL", STR,
///	ArcanaProf, Eq Name0, spellName0…): the same fields in every sheet, whatever the class and level; only the rows of
///	equipment and spells change in number. What the sheet does not say in a field (the subclass, the lineage, the
///	feats, the weapon masteries) is read from the names of the features and of the choices listed in their text.
///	</summary>
public sealed partial class DdbSheet
{
	public string Name { get; init; } = string.Empty;
	public List<(string Class, int Level)> Classes { get; init; } = new();
	public string Species { get; init; } = string.Empty;
	public string Background { get; init; } = string.Empty;
	public RulesetVersion Ruleset { get; init; } = RulesetVersion.Dnd5e_2024;

	//	Final scores, in the order Strength … Charisma (null when the sheet has none)
	public int?[] Scores { get; init; } = new int?[6];
	public List<Skill> Proficient { get; init; } = new();
	public List<Skill> Expertise { get; init; } = new();
	public List<string> Languages { get; init; } = new();
	public int? MaxHitPoints { get; init; }
	public int Experience { get; init; }

	//	Names of the features ("Evocation Savant", "Magic Initiate (Wizard)") and of the choices made in them
	//	("High Elf Lineage", "High Elf - Intelligence", "Longsword (Sap)", "Warden")
	public List<string> Features { get; init; } = new();
	public List<string> Choices { get; init; } = new();
	public List<string> Feats { get; init; } = new();

	public List<(string Name, string Source)> Spells { get; init; } = new();
	public List<(string Name, int Quantity)> Equipment { get; init; } = new();
	public int[] Coins { get; init; } = new int[5];

	public string? Gender { get; init; }
	public string? Age { get; init; }
	public string? Height { get; init; }
	public string? Weight { get; init; }
	public string? Alignment { get; init; }
	public string? Faith { get; init; }
	public string? Skin { get; init; }
	public string? Eyes { get; init; }
	public string? Hair { get; init; }
	public string? Appearance { get; init; }
	public string? Traits { get; init; }
	public string? Ideals { get; init; }
	public string? Bonds { get; init; }
	public string? Flaws { get; init; }
	public string? Backstory { get; init; }
	public string? Allies { get; init; }
	public string? Notes { get; init; }

	private static readonly (string Field, Skill Skill)[] SkillFields =
	{
		("Acrobatics", Skill.Acrobatics), ("AnimalHandling", Skill.AnimalHandling), ("Arcana", Skill.Arcana), ("Athletics", Skill.Athletics),
		("Deception", Skill.Deception), ("History", Skill.History), ("Insight", Skill.Insight), ("Intimidation", Skill.Intimidation),
		("Investigation", Skill.Investigation), ("Medicine", Skill.Medicine), ("Nature", Skill.Nature), ("Perception", Skill.Perception),
		("Performance", Skill.Performance), ("Persuasion", Skill.Persuasion), ("Religion", Skill.Religion), ("SleightOfHand", Skill.SleightOfHand),
		("Stealth", Skill.Stealth), ("Survival", Skill.Survival)
	};

	///	<summary>Whether these fields are a D&amp;D Beyond sheet (its name, class and abilities are there).</summary>
	public static bool Looks(IReadOnlyDictionary<string, string> fields) =>
		fields.ContainsKey("CharacterName") && fields.ContainsKey("CLASS  LEVEL") && fields.ContainsKey("STR");

	public static DdbSheet Read(IReadOnlyDictionary<string, string> fields)
	{
		string? Get(string key) => fields.TryGetValue(key, out var v) && !string.IsNullOrWhiteSpace(v) && v.Trim() != "--" ? v.Trim() : null;
		int? Int(string key) => int.TryParse(Get(key)?.Replace(",", string.Empty), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : null;

		var features = string.Join("\n", Enumerable.Range(1, 12).Select(i => Get($"FeaturesTraits{i}")).Where(t => t is not null));
		var proficiencies = Get("ProficienciesLang") ?? string.Empty;

		//	"Fighter 2 / Wizard 1"
		var classes = new List<(string, int)>();
		foreach (Match m in ClassLevel().Matches(Get("CLASS  LEVEL") ?? string.Empty))
		{
			classes.Add((m.Groups[1].Value.Trim(), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)));
		}

		var proficient = new List<Skill>();
		var expertise = new List<Skill>();
		foreach (var (field, skill) in SkillFields)
		{
			var mark = Get(field + "Prof");
			if (mark is "P" or "E")
			{
				proficient.Add(skill);
			}
			if (mark == "E")
			{
				expertise.Add(skill);
			}
		}

		var spells = new List<(string, string)>();
		for (var i = 0; i < 200; i++)
		{
			if (Get($"spellName{i}") is { } spell)
			{
				spells.Add((Clean(spell), Get($"spellSource{i}") ?? string.Empty));
			}
		}

		var equipment = new List<(string, int)>();
		foreach (var prefix in new[] { "Eq Name", "Attuned Name" })
		{
			var qty = prefix == "Eq Name" ? "Eq Qty" : "Attuned Qty";
			for (var i = 0; i < 200; i++)
			{
				if (Get($"{prefix}{i}") is { } item)
				{
					equipment.Add((item, Int($"{qty}{i}") ?? 1));
				}
			}
		}

		//	The feats are the features listed under "=== FEATS ==="
		var feats = new List<string>();
		var featsAt = features.IndexOf("=== FEATS ===", StringComparison.Ordinal);
		if (featsAt >= 0)
		{
			var tail = features[featsAt..];
			var next = tail.IndexOf("===", 13, StringComparison.Ordinal);
			feats.AddRange(FeatureName().Matches(next > 0 ? tail[..next] : tail).Select(m => m.Groups[1].Value.Trim()));
		}

		var notes = string.Join("\n\n", Enumerable.Range(1, 6).Select(i => Get($"AdditionalNotes{i}")).Where(t => t is not null));
		return new DdbSheet
		{
			Name = Get("CharacterName") ?? string.Empty,
			Classes = classes,
			Species = Get("RACE") ?? string.Empty,
			Background = Get("BACKGROUND") ?? string.Empty,
			Ruleset = features.Contains("PHB-2024", StringComparison.Ordinal) || features.Contains("2024", StringComparison.Ordinal) ? RulesetVersion.Dnd5e_2024 : RulesetVersion.Dnd5e_2014,
			Scores = new[] { Int("STR"), Int("DEX"), Int("CON"), Int("INT"), Int("WIS"), Int("CHA") },
			Proficient = proficient,
			Expertise = expertise,
			Languages = Section(proficiencies, "LANGUAGES"),
			MaxHitPoints = Int("MaxHP"),
			Experience = Int("EXPERIENCE POINTS") ?? 0,
			Features = FeatureName().Matches(features).Select(m => m.Groups[1].Value.Trim()).Distinct().ToList(),
			Choices = ChoiceName().Matches(features).Select(m => m.Groups[1].Value.Trim()).Distinct().ToList(),
			Feats = feats.Distinct().ToList(),
			Spells = spells,
			Equipment = equipment,
			Coins = new[] { Int("CP") ?? 0, Int("SP") ?? 0, Int("EP") ?? 0, Int("GP") ?? 0, Int("PP") ?? 0 },
			Gender = Get("GENDER"),
			Age = Get("AGE"),
			Height = Get("HEIGHT"),
			Weight = Get("WEIGHT"),
			Alignment = Get("ALIGNMENT"),
			Faith = Get("FAITH"),
			Skin = Get("SKIN"),
			Eyes = Get("EYES"),
			Hair = Get("HAIR"),
			Appearance = Get("Appearance"),
			Traits = Get("PersonalityTraits"),
			Ideals = Get("Ideals"),
			Bonds = Get("Bonds"),
			Flaws = Get("Flaws"),
			Backstory = Get("Backstory"),
			Allies = Get("AlliesOrganizations"),
			Notes = notes.Length > 0 ? notes : null
		};
	}

	//	"Detect Magic [R]" → "Detect Magic"
	private static string Clean(string spell) => RitualMark().Replace(spell, string.Empty).Trim();

	//	The comma-separated list under "=== LANGUAGES ===" (or another section)
	private static List<string> Section(string text, string name)
	{
		var at = text.IndexOf($"=== {name} ===", StringComparison.Ordinal);
		if (at < 0)
		{
			return new();
		}
		var body = text[(at + name.Length + 8)..];
		var end = body.IndexOf("===", StringComparison.Ordinal);
		return (end >= 0 ? body[..end] : body).Split(',', '\n').Select(s => s.Trim()).Where(s => s.Length > 0).ToList();
	}

	[GeneratedRegex(@"([A-Za-z' ]+?)\s+(\d+)")]
	private static partial Regex ClassLevel();

	//	"* Evocation Savant • PHB-2024 168"
	[GeneratedRegex(@"\*\s+([^•\n*]+?)\s+•")]
	private static partial Regex FeatureName();

	//	"   | High Elf Lineage • " (a choice made in a feature)
	[GeneratedRegex(@"\|\s*([^•|\n]+?)\s*•")]
	private static partial Regex ChoiceName();

	[GeneratedRegex(@"\s*\[[A-Z]+\]")]
	private static partial Regex RitualMark();
}
