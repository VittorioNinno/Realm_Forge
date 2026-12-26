using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Monsters;

///	<summary>Where a file of monsters comes from.</summary>
public enum MonsterImportFormat
{
	Unknown = 0,
	FiveTools = 1,
	Foundry = 2
}

///	<summary>
///	A file of monsters read: the statblocks ready to be saved as Homebrew (English texts), the entries left out with the
///	reason, and the format it was read as.
///	</summary>
public sealed record MonsterImportResult(MonsterImportFormat Format, List<SaveMonsterDto> Monsters, List<string> Skipped);

///	<summary>
///	Reads the monsters of a 5etools file (the "monster" list, or one entry) or of Foundry VTT (an exported NPC actor, or
///	a list of them) into Homebrew statblocks: numbers, lines and the entries as Markdown, with the markup of each tool
///	turned into plain text. Nothing is fetched: the file brings everything.
///	</summary>
public static partial class MonsterImport
{
	//	The most monsters a file brings in at a time
	public const int MaxMonsters = 100;

	//	The largest file read, in characters
	public const int MaxLength = 4_000_000;

	///	<summary>Reads a file of monsters of either tool, for an edition.</summary>
	public static MonsterImportResult Read(string json, RulesetVersion ruleset)
	{
		var monsters = new List<SaveMonsterDto>();
		var skipped = new List<string>();
		if (string.IsNullOrWhiteSpace(json) || json.Length > MaxLength)
		{
			return new(MonsterImportFormat.Unknown, monsters, new() { "The file is empty or too large." });
		}
		JsonDocument document;
		try
		{
			document = JsonDocument.Parse(json, new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip, MaxDepth = 128 });
		}
		catch (JsonException)
		{
			return new(MonsterImportFormat.Unknown, monsters, new() { "The file is not valid JSON." });
		}
		using (document)
		{
			var entries = Entries(document.RootElement);
			var format = entries.Count == 0 ? MonsterImportFormat.Unknown : FormatOf(entries[0]);
			foreach (var entry in entries)
			{
				var name = Str(entry, "name") ?? "?";
				if (monsters.Count >= MaxMonsters)
				{
					skipped.Add($"{name}: more than {MaxMonsters} monsters in the file.");
					continue;
				}
				try
				{
					var monster = FormatOf(entry) switch
					{
						MonsterImportFormat.FiveTools => FromFiveTools(entry, ruleset, out var why) ?? Skip(skipped, name, why),
						MonsterImportFormat.Foundry => FromFoundry(entry, ruleset, out var why) ?? Skip(skipped, name, why),
						_ => Skip(skipped, name, "not a monster of 5etools or Foundry.")
					};
					if (monster is not null)
					{
						monsters.Add(monster);
					}
				}
				catch (Exception ex) when (ex is InvalidOperationException or FormatException or KeyNotFoundException or OverflowException)
				{
					skipped.Add($"{name}: it could not be read.");
				}
			}
			return new(format, monsters, skipped);
		}
	}

	private static SaveMonsterDto? Skip(List<string> skipped, string name, string? why)
	{
		skipped.Add($"{name}: {why ?? "it could not be read."}");
		return null;
	}

	//	The monsters of a file: the "monster" list of 5etools, a list, or a single entry
	private static List<JsonElement> Entries(JsonElement root)
	{
		if (root.ValueKind == JsonValueKind.Array)
		{
			return root.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object).ToList();
		}
		if (root.ValueKind != JsonValueKind.Object)
		{
			return new();
		}
		if (root.TryGetProperty("monster", out var list) && list.ValueKind == JsonValueKind.Array)
		{
			return list.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object).ToList();
		}
		return new() { root };
	}

	private static MonsterImportFormat FormatOf(JsonElement e) =>
		e.TryGetProperty("system", out var system) && system.ValueKind == JsonValueKind.Object ? MonsterImportFormat.Foundry
		: e.TryGetProperty("name", out _) && (e.TryGetProperty("cr", out _) || e.TryGetProperty("hp", out _) || e.TryGetProperty("_copy", out _)) ? MonsterImportFormat.FiveTools
		: MonsterImportFormat.Unknown;

	// ---------------------------------------------------------------- 5etools

	private static readonly string[] AbilityKeys = { "str", "dex", "con", "int", "wis", "cha" };
	private static readonly string[] AbilityNames = { "Str", "Dex", "Con", "Int", "Wis", "Cha" };

	private static SaveMonsterDto? FromFiveTools(JsonElement e, RulesetVersion ruleset, out string? why)
	{
		why = null;
		if (e.TryGetProperty("_copy", out _))
		{
			why = "it is a copy of another entry (5etools \"_copy\"): export the full monster.";
			return null;
		}
		var name = Str(e, "name");
		if (string.IsNullOrWhiteSpace(name))
		{
			why = "no name.";
			return null;
		}
		var abilities = AbilityKeys.Select(k => Math.Clamp(Int(e, k) ?? 10, 1, 30)).ToList();
		var size = SizeOf(First(e, "size") ?? "M");
		var (type, typeText) = TypeOf5e(e);
		var cr = ChallengeOf(e.TryGetProperty("cr", out var crValue) ? (crValue.ValueKind == JsonValueKind.Object ? Str(crValue, "cr") : Text(crValue)) : null);
		var (ac, acText) = ArmorOf5e(e);
		var (hp, formula) = HitPointsOf5e(e, abilities);
		var (walk, speedText) = SpeedOf5e(e);
		var proficiency = MonsterMath.ProficiencyFor(cr);
		var passive = Int(e, "passive") ?? 10 + MonsterMath.Modifier(abilities[4]);
		var text = new MonsterTextDto
		{
			Language = LanguageCode.En,
			Name = Cut(name.Trim(), 150),
			Subtitle = Cut($"{SizeName(size)} {typeText}{Alignment5e(e)}", 120),
			ArmorClass = Cut(acText, 120),
			Speed = Cut(speedText, 120),
			SavingThrows = Cut(Bonuses(e, "save", k => AbilityNames[Array.IndexOf(AbilityKeys, k) is var i and >= 0 ? i : 0]), 120),
			Skills = Cut(Bonuses(e, "skill", Title), 300),
			DamageVulnerabilities = Cut(DamageLine(e, "vulnerable"), 300),
			DamageResistances = Cut(DamageLine(e, "resist"), 300),
			DamageImmunities = Cut(DamageLine(e, "immune"), 300),
			ConditionImmunities = Cut(DamageLine(e, "conditionImmune"), 300),
			Senses = Cut(string.Join(", ", Strings(e, "senses").Append($"passive Perception {passive}")), 300),
			Languages = Cut(Strings(e, "languages") is { Count: > 0 } languages ? string.Join(", ", languages) : "—", 300),
			Traits = Blocks(e, "trait", Spellcasting(e, "trait")),
			Actions = Blocks(e, "action", Spellcasting(e, "action")),
			BonusActions = Blocks(e, "bonus", Spellcasting(e, "bonus")),
			Reactions = Blocks(e, "reaction", null),
			LegendaryActions = Legendary5e(e, name.Trim())
		};
		return Monster(ruleset, size, type, ac, hp, formula, walk, abilities, cr, proficiency, passive, text);
	}

	private static (CreatureType, string) TypeOf5e(JsonElement e)
	{
		if (!e.TryGetProperty("type", out var t))
		{
			return (CreatureType.Monstrosity, "monstrosity");
		}
		if (t.ValueKind == JsonValueKind.String)
		{
			var s = t.GetString() ?? "monstrosity";
			return (TypeOf(s), s);
		}
		var main = t.TryGetProperty("type", out var inner) ? (inner.ValueKind == JsonValueKind.String ? inner.GetString() : First(inner, "choose")) : null;
		var tags = t.TryGetProperty("tags", out var tagList) && tagList.ValueKind == JsonValueKind.Array
			? tagList.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.String ? x.GetString() : Str(x, "tag")).Where(x => !string.IsNullOrEmpty(x)).ToList()
			: new List<string?>();
		var label = (main ?? "monstrosity") + (tags.Count > 0 ? $" ({string.Join(", ", tags)})" : string.Empty);
		return (TypeOf(main ?? "monstrosity"), label);
	}

	private static string Alignment5e(JsonElement e)
	{
		var codes = Strings(e, "alignment");
		if (codes.Count == 0)
		{
			return string.Empty;
		}
		var words = codes.Select(c => c switch
		{
			"L" => "lawful",
			"N" => "neutral",
			"C" => "chaotic",
			"G" => "good",
			"E" => "evil",
			"U" => "unaligned",
			"A" => "any alignment",
			"NX" or "NY" => "neutral",
			_ => c.ToLowerInvariant()
		}).Distinct().ToList();
		return ", " + (words.SequenceEqual(new[] { "neutral" }) ? "neutral" : string.Join(" ", words));
	}

	private static (int, string) ArmorOf5e(JsonElement e)
	{
		if (!e.TryGetProperty("ac", out var list) || list.ValueKind != JsonValueKind.Array || list.GetArrayLength() == 0)
		{
			return (10, "10");
		}
		var first = list[0];
		if (first.ValueKind == JsonValueKind.Number)
		{
			return (Math.Clamp(first.GetInt32(), 1, 40), first.GetInt32().ToString(CultureInfo.InvariantCulture));
		}
		var ac = Math.Clamp(Int(first, "ac") ?? 10, 1, 40);
		var from = Strings(first, "from");
		return (ac, from.Count > 0 ? $"{ac} ({string.Join(", ", from.Select(Plain))})" : ac.ToString(CultureInfo.InvariantCulture));
	}

	private static (int, string) HitPointsOf5e(JsonElement e, List<int> abilities)
	{
		if (!e.TryGetProperty("hp", out var hp) || hp.ValueKind != JsonValueKind.Object)
		{
			return (1, string.Empty);
		}
		var formula = (Str(hp, "formula") ?? string.Empty).Replace(" ", string.Empty);
		var average = Int(hp, "average") ?? MonsterMath.Average(formula) ?? 1;
		return (Math.Clamp(average, 1, 5000), Cut(formula, 40));
	}

	private static (int, string) SpeedOf5e(JsonElement e)
	{
		if (!e.TryGetProperty("speed", out var speed) || speed.ValueKind != JsonValueKind.Object)
		{
			return (30, "30 ft.");
		}
		int? Feet(JsonElement v) => v.ValueKind == JsonValueKind.Number ? v.GetInt32() : v.ValueKind == JsonValueKind.Object ? Int(v, "number") : null;
		string? Note(JsonElement v) => v.ValueKind == JsonValueKind.Object ? Str(v, "condition") : null;
		var parts = new List<string>();
		var walk = 0;
		foreach (var kind in new[] { "walk", "burrow", "climb", "fly", "swim" })
		{
			if (!speed.TryGetProperty(kind, out var v) || Feet(v) is not { } feet)
			{
				continue;
			}
			if (kind == "walk")
			{
				walk = feet;
			}
			var hover = kind == "fly" && speed.TryGetProperty("canHover", out var h) && h.ValueKind == JsonValueKind.True ? " (hover)" : string.Empty;
			var note = Note(v) is { } n ? $" {Plain(n)}" : string.Empty;
			parts.Add(kind == "walk" ? $"{feet} ft.{note}" : $"{kind} {feet} ft.{hover}{note}");
		}
		return (Math.Clamp(walk, 0, 500), parts.Count > 0 ? string.Join(", ", parts) : "0 ft.");
	}

	private static string Bonuses(JsonElement e, string property, Func<string, string> label)
	{
		if (!e.TryGetProperty(property, out var map) || map.ValueKind != JsonValueKind.Object)
		{
			return string.Empty;
		}
		return string.Join(", ", map.EnumerateObject()
			.Where(p => p.Value.ValueKind is JsonValueKind.String or JsonValueKind.Number)
			.Select(p => $"{label(p.Name)} {Text(p.Value)}"));
	}

	private static string DamageLine(JsonElement e, string property)
	{
		if (!e.TryGetProperty(property, out var list) || list.ValueKind != JsonValueKind.Array)
		{
			return string.Empty;
		}
		var parts = new List<string>();
		foreach (var item in list.EnumerateArray())
		{
			if (item.ValueKind == JsonValueKind.String)
			{
				parts.Add(item.GetString()!);
			}
			else if (item.ValueKind == JsonValueKind.Object)
			{
				if (Str(item, "special") is { } special)
				{
					parts.Add(Plain(special));
					continue;
				}
				var inner = item.TryGetProperty(property, out _) ? DamageLine(item, property) : string.Empty;
				var text = string.Join(" ", new[] { Str(item, "preNote"), inner, Str(item, "note") }.Where(s => !string.IsNullOrWhiteSpace(s)));
				if (text.Length > 0)
				{
					parts.Add(Plain(text));
				}
			}
		}
		return string.Join(parts.Any(p => p.Contains(',')) ? "; " : ", ", parts);
	}

	//	Named entries as Markdown paragraphs ("***Name.*** text"), with the spellcasting that sits among them
	private static string Blocks(JsonElement e, string property, string? extra)
	{
		var paragraphs = new List<string>();
		if (extra is { Length: > 0 })
		{
			paragraphs.Add(extra);
		}
		if (e.TryGetProperty(property, out var list) && list.ValueKind == JsonValueKind.Array)
		{
			foreach (var item in list.EnumerateArray())
			{
				var name = Str(item, "name");
				var body = item.TryGetProperty("entries", out var entries) ? Render(entries) : string.Empty;
				paragraphs.Add(name is null ? body : $"***{Plain(name)}.*** {body}".TrimEnd());
			}
		}
		return Cut(string.Join("\n\n", paragraphs.Where(p => p.Length > 0)), 20000);
	}

	private static string Legendary5e(JsonElement e, string name)
	{
		if (!e.TryGetProperty("legendary", out var list) || list.ValueKind != JsonValueKind.Array || list.GetArrayLength() == 0)
		{
			return string.Empty;
		}
		var count = Int(e, "legendaryActions") ?? 3;
		var header = e.TryGetProperty("legendaryHeader", out var h)
			? Render(h)
			: $"The {name.ToLowerInvariant()} can take {count} legendary actions, choosing from the options below. Only one legendary action option can be used at a time and only at the end of another creature's turn. The {name.ToLowerInvariant()} regains spent legendary actions at the start of its turn.";
		var body = Blocks(e, "legendary", null);
		return Cut($"{header}\n\n{body}".Trim(), 20000);
	}

	//	The spellcasting entries of 5etools shown where they belong (traits by default)
	private static string? Spellcasting(JsonElement e, string place)
	{
		if (!e.TryGetProperty("spellcasting", out var list) || list.ValueKind != JsonValueKind.Array)
		{
			return null;
		}
		var paragraphs = new List<string>();
		foreach (var cast in list.EnumerateArray())
		{
			var shown = Str(cast, "displayAs") ?? "trait";
			if (shown != place)
			{
				continue;
			}
			var lines = new List<string>();
			if (cast.TryGetProperty("headerEntries", out var header))
			{
				lines.Add(Render(header));
			}
			if (cast.TryGetProperty("will", out var will))
			{
				lines.Add($"At will: {SpellList(will)}");
			}
			foreach (var key in new[] { "daily", "rest", "weekly" })
			{
				if (cast.TryGetProperty(key, out var map) && map.ValueKind == JsonValueKind.Object)
				{
					foreach (var p in map.EnumerateObject())
					{
						var times = p.Name.TrimEnd('e');
						var each = p.Name.EndsWith('e') ? " each" : string.Empty;
						var per = key == "daily" ? "day" : key == "rest" ? "rest" : "week";
						lines.Add($"{times}/{per}{each}: {SpellList(p.Value)}");
					}
				}
			}
			if (cast.TryGetProperty("spells", out var levels) && levels.ValueKind == JsonValueKind.Object)
			{
				foreach (var level in levels.EnumerateObject())
				{
					var slots = Int(level.Value, "slots");
					var spells = level.Value.TryGetProperty("spells", out var s) ? SpellList(s) : string.Empty;
					lines.Add(level.Name == "0" ? $"Cantrips (at will): {spells}" : $"Level {level.Name}{(slots is { } n ? $" ({n} slots)" : string.Empty)}: {spells}");
				}
			}
			if (cast.TryGetProperty("footerEntries", out var footer))
			{
				lines.Add(Render(footer));
			}
			var name = Str(cast, "name") ?? "Spellcasting";
			paragraphs.Add($"***{Plain(name)}.*** {string.Join("\n\n", lines.Where(l => l.Length > 0))}");
		}
		return paragraphs.Count > 0 ? string.Join("\n\n", paragraphs) : null;
	}

	private static string SpellList(JsonElement list) => list.ValueKind == JsonValueKind.Array
		? string.Join(", ", list.EnumerateArray().Select(s => s.ValueKind == JsonValueKind.String ? Plain(s.GetString()!) : Str(s, "entry") is { } entry ? Plain(entry) : string.Empty).Where(s => s.Length > 0))
		: string.Empty;

	//	The entries of 5etools as text: strings, lists (one bullet per item) and named sub-entries
	private static string Render(JsonElement entries)
	{
		var parts = new List<string>();
		void Walk(JsonElement x)
		{
			switch (x.ValueKind)
			{
				case JsonValueKind.String:
					parts.Add(Plain(x.GetString()!));
					break;
				case JsonValueKind.Array:
					foreach (var item in x.EnumerateArray())
					{
						Walk(item);
					}
					break;
				case JsonValueKind.Object:
					var kind = Str(x, "type");
					if (kind == "list" && x.TryGetProperty("items", out var items))
					{
						foreach (var item in items.EnumerateArray())
						{
							var line = item.ValueKind == JsonValueKind.String ? Plain(item.GetString()!)
								: $"{(Str(item, "name") is { } n ? $"**{Plain(n)}** " : string.Empty)}{(item.TryGetProperty("entries", out var ie) ? Render(ie) : item.TryGetProperty("entry", out var one) ? Render(one) : string.Empty)}";
							parts.Add($"- {line.Trim()}");
						}
					}
					else if (x.TryGetProperty("entries", out var inner))
					{
						var body = Render(inner);
						parts.Add(Str(x, "name") is { } name ? $"**{Plain(name)}.** {body}" : body);
					}
					else if (x.TryGetProperty("entry", out var entry))
					{
						parts.Add(Render(entry));
					}
					break;
			}
		}
		Walk(entries);
		return string.Join("\n\n", parts.Where(p => p.Length > 0));
	}

	[GeneratedRegex(@"\{@(\w+)\s?([^{}]*)\}")]
	private static partial Regex Tag();

	///	<summary>A text of 5etools with its {@tag …} markup turned into plain words.</summary>
	public static string Plain(string text)
	{
		var result = text;
		for (var pass = 0; pass < 5 && result.Contains("{@"); pass++)
		{
			result = Tag().Replace(result, m =>
			{
				var tag = m.Groups[1].Value;
				var body = m.Groups[2].Value;
				var parts = body.Split('|');
				var shown = parts.Length >= 3 && parts[2].Length > 0 ? parts[2] : parts[0];
				return tag switch
				{
					"atk" => body switch
					{
						"mw" => "Melee Weapon Attack:",
						"rw" => "Ranged Weapon Attack:",
						"mw,rw" or "rw,mw" => "Melee or Ranged Weapon Attack:",
						"ms" => "Melee Spell Attack:",
						"rs" => "Ranged Spell Attack:",
						"ms,rs" or "rs,ms" => "Melee or Ranged Spell Attack:",
						_ => "Attack:"
					},
					"atkr" => body switch
					{
						"m" => "Melee Attack Roll:",
						"r" => "Ranged Attack Roll:",
						_ => "Melee or Ranged Attack Roll:"
					},
					"hit" => parts[0].StartsWith('+') || parts[0].StartsWith('-') ? parts[0] : $"+{parts[0]}",
					"h" => "Hit: ",
					"m" => "Miss: ",
					"hom" => "Hit or Miss: ",
					"dc" => $"DC {parts[0]}",
					"recharge" => parts[0].Length > 0 ? $"(Recharge {parts[0]}–6)" : "(Recharge 6)",
					"actSave" => $"{Title(AbilityLong(parts[0]))} Saving Throw:",
					"actSaveFail" => "Failure:",
					"actSaveSuccess" => "Success:",
					"actSaveSuccessOrFail" => "Failure or Success:",
					"actTrigger" => "Trigger:",
					"actResponse" => "Response:",
					_ => shown
				};
			});
		}
		return Regex.Replace(result, @"[ \t]{2,}", " ").Trim();
	}

	private static string AbilityLong(string key) => key switch
	{
		"str" => "strength",
		"dex" => "dexterity",
		"con" => "constitution",
		"int" => "intelligence",
		"wis" => "wisdom",
		"cha" => "charisma",
		_ => key
	};

	// ---------------------------------------------------------------- Foundry VTT (dnd5e)

	private static SaveMonsterDto? FromFoundry(JsonElement e, RulesetVersion ruleset, out string? why)
	{
		why = null;
		var name = Str(e, "name");
		var system = e.GetProperty("system");
		if (string.IsNullOrWhiteSpace(name))
		{
			why = "no name.";
			return null;
		}
		if (Str(e, "type") is { } actorType && actorType != "npc")
		{
			why = $"it is a Foundry \"{actorType}\", not an NPC.";
			return null;
		}
		var abilities = AbilityKeys.Select(k => Math.Clamp(Path(system, "abilities", k, "value") is { } v ? IntOf(v) ?? 10 : 10, 1, 30)).ToList();
		var cr = ChallengeOf(Path(system, "details", "cr") is { } crValue ? Text(crValue) : null);
		var proficiency = MonsterMath.ProficiencyFor(cr);
		var size = SizeOf(Path(system, "traits", "size") is { } s ? Text(s) : "med");
		var typeValue = Path(system, "details", "type", "value") is { } tv ? Text(tv) : "monstrosity";
		var subtype = Path(system, "details", "type", "subtype") is { } st ? Text(st) : string.Empty;
		var alignment = Path(system, "details", "alignment") is { } al ? Text(al) : string.Empty;

		var flat = Path(system, "attributes", "ac", "flat") is { } f ? IntOf(f) : null;
		var ac = Math.Clamp(flat ?? 10 + MonsterMath.Modifier(abilities[1]), 1, 40);
		var hpMax = Path(system, "attributes", "hp", "max") is { } hm ? IntOf(hm) : null;
		var hpValue = Path(system, "attributes", "hp", "value") is { } hv ? IntOf(hv) : null;
		var formula = Path(system, "attributes", "hp", "formula") is { } hf ? Text(hf).Replace(" ", string.Empty) : string.Empty;
		var hp = Math.Clamp(hpMax ?? hpValue ?? MonsterMath.Average(formula) ?? 1, 1, 5000);

		var movement = Path(system, "attributes", "movement");
		var units = movement is { } mv && Str(mv, "units") is { } u && u.Length > 0 ? u : "ft";
		var speeds = new List<string>();
		var walk = 30;
		if (movement is { } moves)
		{
			foreach (var kind in new[] { "walk", "burrow", "climb", "fly", "swim" })
			{
				if (Path(moves, kind) is { } value && IntOf(value) is { } amount and > 0)
				{
					if (kind == "walk")
					{
						walk = amount;
					}
					var hover = kind == "fly" && Path(moves, "hover") is { ValueKind: JsonValueKind.True } ? " (hover)" : string.Empty;
					speeds.Add(kind == "walk" ? $"{amount} {units}." : $"{kind} {amount} {units}.{hover}");
				}
			}
		}

		var senses = new List<string>();
		if (Path(system, "attributes", "senses") is { ValueKind: JsonValueKind.Object } sensesMap)
		{
			var senseUnits = Str(sensesMap, "units") is { Length: > 0 } su ? su : "ft";
			foreach (var kind in new[] { "blindsight", "darkvision", "tremorsense", "truesight" })
			{
				if (Path(sensesMap, kind) is { } value && IntOf(value) is { } range and > 0)
				{
					senses.Add($"{kind} {range} {senseUnits}.");
				}
			}
			if (Str(sensesMap, "special") is { Length: > 0 } special)
			{
				senses.Add(special);
			}
		}
		var perceptionRank = Path(system, "skills", "prc", "value") is { } pr ? IntOf(pr) ?? 0 : 0;
		var passive = 10 + MonsterMath.Modifier(abilities[4]) + perceptionRank * proficiency;
		senses.Add($"passive Perception {passive}");

		var saves = AbilityKeys.Select((k, i) => (k, i))
			.Where(x => Path(system, "abilities", x.k, "proficient") is { } p && IntOf(p) is > 0)
			.Select(x => $"{AbilityNames[x.i]} {MonsterMath.Signed(MonsterMath.Modifier(abilities[x.i]) + proficiency)}");
		var skills = new List<string>();
		if (Path(system, "skills") is { ValueKind: JsonValueKind.Object } skillMap)
		{
			foreach (var skill in skillMap.EnumerateObject())
			{
				if (Path(skill.Value, "value") is { } rank && IntOf(rank) is { } r and > 0 && SkillOf(skill.Name) is { } known)
				{
					var skillBonus = MonsterMath.Modifier(abilities[known.Ability]) + r * proficiency;
					skills.Add($"{known.Name} {MonsterMath.Signed(skillBonus)}");
				}
			}
		}

		var traits = new List<string>();
		var actions = new List<string>();
		var bonus = new List<string>();
		var reactions = new List<string>();
		var legendary = new List<string>();
		var spells = new List<string>();
		if (e.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array)
		{
			foreach (var item in items.EnumerateArray())
			{
				var itemName = Str(item, "name") ?? string.Empty;
				var itemType = Str(item, "type") ?? string.Empty;
				if (itemType == "spell")
				{
					spells.Add(itemName);
					continue;
				}
				if (itemType is not ("feat" or "weapon" or "consumable" or "equipment" or "tool" or "loot"))
				{
					continue;
				}
				if (itemType is "equipment" or "loot" or "tool" && Activation(item) is null)
				{
					continue;
				}
				var description = Path(item, "system", "description", "value") is { } d ? Html(Text(d)) : string.Empty;
				var paragraph = $"***{itemName}.*** {description}".TrimEnd();
				switch (Activation(item) ?? (itemType == "weapon" ? "action" : null))
				{
					case "action":
						actions.Add(paragraph);
						break;
					case "bonus":
						bonus.Add(paragraph);
						break;
					case "reaction":
						reactions.Add(paragraph);
						break;
					case "legendary":
						legendary.Add(paragraph);
						break;
					default:
						traits.Add(paragraph);
						break;
				}
			}
		}
		if (spells.Count > 0)
		{
			traits.Add($"***Spellcasting.*** Spells: {string.Join(", ", spells)}.");
		}

		var text = new MonsterTextDto
		{
			Language = LanguageCode.En,
			Name = Cut(name.Trim(), 150),
			Subtitle = Cut($"{SizeName(size)} {typeValue}{(subtype.Length > 0 ? $" ({subtype})" : string.Empty)}{(alignment.Length > 0 ? $", {alignment}" : string.Empty)}", 120),
			ArmorClass = ac.ToString(CultureInfo.InvariantCulture),
			Speed = Cut(speeds.Count > 0 ? string.Join(", ", speeds) : $"{walk} {units}.", 120),
			SavingThrows = Cut(string.Join(", ", saves), 120),
			Skills = Cut(string.Join(", ", skills), 300),
			DamageVulnerabilities = Cut(TraitLine(system, "dv"), 300),
			DamageResistances = Cut(TraitLine(system, "dr"), 300),
			DamageImmunities = Cut(TraitLine(system, "di"), 300),
			ConditionImmunities = Cut(TraitLine(system, "ci"), 300),
			Senses = Cut(string.Join(", ", senses), 300),
			Languages = Cut(TraitLine(system, "languages") is { Length: > 0 } languages ? languages : "—", 300),
			Traits = Cut(string.Join("\n\n", traits), 20000),
			Actions = Cut(string.Join("\n\n", actions), 20000),
			BonusActions = Cut(string.Join("\n\n", bonus), 20000),
			Reactions = Cut(string.Join("\n\n", reactions), 20000),
			LegendaryActions = Cut(string.Join("\n\n", legendary), 20000),
			Description = Cut(Path(system, "details", "biography", "value") is { } bio ? Html(Text(bio)) : string.Empty, 20000)
		};
		var walkFeet = units == "m" ? (int)Math.Round(walk / 1.5 * 5) : walk;
		return Monster(ruleset, size, TypeOf(typeValue), ac, hp, Cut(formula, 40), walkFeet, abilities, cr, proficiency, passive, text);
	}

	//	When an item of Foundry is used: the old activation, or the first activity of the newer versions
	private static string? Activation(JsonElement item)
	{
		if (Path(item, "system", "activation", "type") is { } old && Text(old) is { Length: > 0 } type)
		{
			return type;
		}
		if (Path(item, "system", "activities") is { ValueKind: JsonValueKind.Object } activities)
		{
			foreach (var activity in activities.EnumerateObject())
			{
				if (Path(activity.Value, "activation", "type") is { } at && Text(at) is { Length: > 0 } t)
				{
					return t;
				}
			}
		}
		return null;
	}

	//	A list of Foundry traits (damage, conditions, languages): its codes and its custom text
	private static string TraitLine(JsonElement system, string key)
	{
		var parts = new List<string>();
		if (Path(system, "traits", key, "value") is { ValueKind: JsonValueKind.Array } values)
		{
			parts.AddRange(values.EnumerateArray().Select(v => Text(v)).Where(v => v.Length > 0));
		}
		if (Path(system, "traits", key, "custom") is { } custom && Text(custom) is { Length: > 0 } c)
		{
			parts.AddRange(c.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
		}
		return string.Join(", ", parts);
	}

	[GeneratedRegex(@"@\w+\[[^\]]*\]\{([^}]*)\}")]
	private static partial Regex Enricher();

	[GeneratedRegex(@"\[\[/?\w*\s*([^\]]*)\]\]")]
	private static partial Regex InlineRoll();

	[GeneratedRegex(@"&Reference\[([^\]]+)\]")]
	private static partial Regex Reference();

	///	<summary>
	///	A description of Foundry as text: paragraphs and line breaks kept, the other HTML dropped, links and inline rolls
	///	turned into their words.
	///	</summary>
	public static string Html(string html)
	{
		var text = Regex.Replace(html, @"<\s*(br|/p|/div|/li|/h\d)\s*/?>", "\n", RegexOptions.IgnoreCase);
		text = Regex.Replace(text, @"<\s*li[^>]*>", "- ", RegexOptions.IgnoreCase);
		text = Regex.Replace(text, @"<\s*(strong|b)\s*>|<\s*/\s*(strong|b)\s*>", "**", RegexOptions.IgnoreCase);
		text = Regex.Replace(text, @"<[^>]+>", string.Empty);
		text = Enricher().Replace(text, "$1");
		text = Reference().Replace(text, m => m.Groups[1].Value.Split(' ')[0].Replace('=', ' '));
		text = InlineRoll().Replace(text, "$1");
		text = Regex.Replace(text, @"@UUID\[[^\]]*\]", string.Empty);
		text = WebUtility.HtmlDecode(text);
		text = Regex.Replace(text, @"[ \t]+", " ");
		text = Regex.Replace(text, @"\n\s*\n\s*(\n\s*)+", "\n\n");
		return string.Join("\n\n", text.Split("\n\n").Select(p => p.Trim().Replace("\n", " ")).Where(p => p.Length > 0));
	}

	private static (string Name, int Ability)? SkillOf(string key) => key switch
	{
		"acr" => ("Acrobatics", 1),
		"ani" => ("Animal Handling", 4),
		"arc" => ("Arcana", 3),
		"ath" => ("Athletics", 0),
		"dec" => ("Deception", 5),
		"his" => ("History", 3),
		"ins" => ("Insight", 4),
		"itm" => ("Intimidation", 5),
		"inv" => ("Investigation", 3),
		"med" => ("Medicine", 4),
		"nat" => ("Nature", 3),
		"prc" => ("Perception", 4),
		"prf" => ("Performance", 5),
		"per" => ("Persuasion", 5),
		"rel" => ("Religion", 3),
		"slt" => ("Sleight of Hand", 1),
		"ste" => ("Stealth", 1),
		"sur" => ("Survival", 4),
		_ => null
	};

	// ---------------------------------------------------------------- both

	private static SaveMonsterDto Monster(RulesetVersion ruleset, CreatureSize size, CreatureType type, int ac, int hp, string formula, int walk,
		List<int> abilities, decimal cr, int proficiency, int passive, MonsterTextDto text) => new()
	{
		Ruleset = ruleset,
		Visibility = ContentVisibility.Private,
		Size = size,
		Type = type,
		ArmorClass = ac,
		HitPoints = hp,
		HitDice = formula,
		Speed = Math.Clamp(walk, 0, 500),
		Abilities = abilities,
		ChallengeRating = cr,
		Xp = MonsterMath.XpFor(cr),
		ProficiencyBonus = proficiency,
		PassivePerception = Math.Clamp(passive, 0, 50),
		Translations = new() { text }
	};

	private static decimal ChallengeOf(string? text)
	{
		var t = (text ?? "0").Trim();
		var value = t switch
		{
			"1/8" => 0.125m,
			"1/4" => 0.25m,
			"1/2" => 0.5m,
			_ => decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : 0m
		};
		return MonsterMath.IsChallenge(value) ? value : MonsterMath.Challenges.OrderBy(c => Math.Abs(c.Rating - value)).First().Rating;
	}

	private static CreatureSize SizeOf(string code) => code.Trim().ToLowerInvariant() switch
	{
		"t" or "tiny" => CreatureSize.Tiny,
		"s" or "sm" or "small" => CreatureSize.Small,
		"l" or "lg" or "large" => CreatureSize.Large,
		"h" or "huge" => CreatureSize.Huge,
		"g" or "grg" or "gargantuan" => CreatureSize.Gargantuan,
		_ => CreatureSize.Medium
	};

	private static string SizeName(CreatureSize size) => size switch
	{
		CreatureSize.Tiny => "Tiny",
		CreatureSize.Small => "Small",
		CreatureSize.Large => "Large",
		CreatureSize.Huge => "Huge",
		CreatureSize.Gargantuan => "Gargantuan",
		_ => "Medium"
	};

	private static CreatureType TypeOf(string text) => text.Trim().ToLowerInvariant() switch
	{
		"humanoid" => CreatureType.Humanoid,
		"beast" => CreatureType.Beast,
		"fey" => CreatureType.Fey,
		"fiend" => CreatureType.Fiend,
		"celestial" => CreatureType.Celestial,
		"undead" => CreatureType.Undead,
		"construct" => CreatureType.Construct,
		"dragon" => CreatureType.Dragon,
		"elemental" => CreatureType.Elemental,
		"aberration" => CreatureType.Aberration,
		"giant" => CreatureType.Giant,
		"ooze" => CreatureType.Ooze,
		"plant" => CreatureType.Plant,
		_ => CreatureType.Monstrosity
	};

	private static JsonElement? Path(JsonElement e, params string[] keys)
	{
		var current = e;
		foreach (var key in keys)
		{
			if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(key, out var next))
			{
				return null;
			}
			current = next;
		}
		return current;
	}

	private static string? Str(JsonElement e, string key) =>
		e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

	private static int? Int(JsonElement e, string key) =>
		e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) ? IntOf(v) : null;

	private static int? IntOf(JsonElement v) => v.ValueKind switch
	{
		JsonValueKind.Number => v.TryGetInt32(out var i) ? i : (int)Math.Round(v.GetDouble()),
		JsonValueKind.String => int.TryParse(v.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var s) ? s : null,
		JsonValueKind.True => 1,
		JsonValueKind.False => 0,
		_ => null
	};

	private static string Text(JsonElement v) => v.ValueKind switch
	{
		JsonValueKind.String => v.GetString() ?? string.Empty,
		JsonValueKind.Number => v.GetRawText(),
		_ => string.Empty
	};

	private static string? First(JsonElement e, string key) =>
		e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Array && v.GetArrayLength() > 0 && v[0].ValueKind == JsonValueKind.String
			? v[0].GetString()
			: Str(e, key);

	private static List<string> Strings(JsonElement e, string key) =>
		e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Array
			? v.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => Plain(x.GetString()!)).ToList()
			: new List<string>();

	private static string Title(string text) => text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];

	private static string Cut(string text, int max) => text.Length <= max ? text : text[..max].TrimEnd();
}
