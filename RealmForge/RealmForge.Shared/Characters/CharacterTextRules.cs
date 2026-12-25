using System.Text.RegularExpressions;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;
using RealmForge.Shared.Text;

namespace RealmForge.Shared.Characters;

///	<summary>
///	Rules read from the English texts of the compendium: starting equipment as language-safe choices, the ability
///	increases of the feats and the free languages of the 2014 backgrounds.
///	</summary>
public static partial class CharacterTextRules
{
	///	<summary>
	///	Starting equipment of a class or background: the structure (kits, rows, options, items, quantities, coins,
	///	generic picks, compendium ids) always comes from the English text; the labels come from the localized text
	///	when it has the same structure, otherwise from the English one.
	///	</summary>
	public static ContextLoadout Loadout(string? englishText, string? localizedText, bool background, int? goldAlternative,
		LanguageCode lang, Func<string, Guid?> findItem)
	{
		var english = Parse(englishText, background, goldAlternative, LanguageCode.En);
		if (english.IsEmpty)
		{
			return ContextLoadout.Empty;
		}

		var localized = lang == LanguageCode.En || string.IsNullOrWhiteSpace(localizedText)
			? english
			: Parse(localizedText, background, goldAlternative, lang);
		if (!SameShape(english, localized))
		{
			localized = english;
		}

		ContextLoadoutOption Option(LoadoutOption en, LoadoutOption loc) => new(
			en.Letter ?? string.Empty,
			en.Items.Select((item, i) => Item(item, loc.Items[i], findItem)).ToList());

		return new ContextLoadout(
			english.Kits.Select((kit, k) => Option(kit, localized.Kits[k])).ToList(),
			english.Rows.Select((row, r) => new ContextLoadoutRow(row.Options.Select((o, i) => Option(o, localized.Rows[r].Options[i])).ToList())).ToList());
	}

	private static EquipmentLoadout Parse(string? text, bool background, int? gold, LanguageCode lang) => background
		? EquipmentLoadout.FromBackground(text, gold is null ? null : lang == LanguageCode.It ? $"{gold} mo" : $"{gold} GP")
		: EquipmentLoadout.FromClassText(text);

	///	<summary>Whether two loadouts have the same kits and rows, item for item.</summary>
	public static bool SameShape(EquipmentLoadout a, EquipmentLoadout b) =>
		a.Kits.Count == b.Kits.Count && a.Rows.Count == b.Rows.Count
		&& a.Kits.Zip(b.Kits).All(p => p.First.Letter == p.Second.Letter && p.First.Items.Count == p.Second.Items.Count)
		&& a.Rows.Zip(b.Rows).All(p => p.First.Options.Count == p.Second.Options.Count
			&& p.First.Options.Zip(p.Second.Options).All(o => o.First.Letter == o.Second.Letter && o.First.Items.Count == o.Second.Items.Count));

	private static ContextLoadoutItem Item(LoadoutItem english, LoadoutItem localized, Func<string, Guid?> findItem)
	{
		var label = string.Join(" ", new[] { localized.Text, localized.Coins }.Where(p => !string.IsNullOrWhiteSpace(p))).Trim();
		var text = english.Text.Trim();

		//	Coins: "15 GP", "a pouch containing 10 gp" (the pouch and the coins)
		int? amount = null;
		CoinType? type = null;
		var coins = Coins().Match(english.Coins ?? text);
		if (coins.Success)
		{
			amount = int.Parse(coins.Groups[1].Value);
			type = coins.Groups[2].Value.ToLowerInvariant() switch
			{
				"cp" => CoinType.Cp,
				"sp" => CoinType.Sp,
				"ep" => CoinType.Ep,
				"pp" => CoinType.Pp,
				_ => CoinType.Gp
			};
			text = Coins().Replace(text, string.Empty).Trim();
			if (text.Length == 0)
			{
				return new ContextLoadoutItem(label, 1, null, amount, type, null);
			}
		}

		//	"Gaming Set (the one chosen above)": the tool picked for the proficiency
		if (amount is null && ChosenAbove().IsMatch(text))
		{
			return new ContextLoadoutItem(label, 1, null, null, null, new LoadoutPick(LoadoutPickKind.ChosenTool, false, 1));
		}

		//	"any martial melee weapon", "two simple melee weapons", "any other musical instrument", "Gaming Set (any)"
		var pick = Pick().Match(text);
		if (pick.Success && amount is null)
		{
			var count = Number(pick.Groups["count"].Value) ?? 1;
			var kind = pick.Groups["instrument"].Success ? LoadoutPickKind.MusicalInstrument
				: pick.Groups["gaming"].Success ? LoadoutPickKind.GamingSet
				: pick.Groups["artisan"].Success ? LoadoutPickKind.ArtisansTools
				: pick.Groups["category"].Value.Equals("martial", StringComparison.OrdinalIgnoreCase) ? LoadoutPickKind.MartialWeapon : LoadoutPickKind.SimpleWeapon;
			return new ContextLoadoutItem(label, count, null, null, null, new LoadoutPick(kind, pick.Groups["melee"].Success, count));
		}

		var quantity = english.Quantity ?? LeadingQuantity(text);
		return new ContextLoadoutItem(label, Math.Max(1, quantity ?? 1), findItem(text), amount, type, null);
	}

	private static int? LeadingQuantity(string text)
	{
		var m = LeadingNumber().Match(text);
		return m.Success ? Number(m.Groups[1].Value) : null;
	}

	private static int? Number(string word) => word.Trim().ToLowerInvariant() switch
	{
		"" => null,
		"a" or "an" or "one" or "any" => 1,
		"two" => 2,
		"three" => 3,
		"four" => 4,
		"five" => 5,
		"six" => 6,
		"eight" => 8,
		"ten" => 10,
		var n when int.TryParse(n, out var v) => v,
		_ => null
	};

	///	<summary>
	///	Abilities raised by a feat's "Ability Score Increase" (all six for "of your choice"), with the maximum; none
	///	when the feat raises no ability.
	///	</summary>
	public static (List<AbilityScore> Abilities, int Maximum) FeatIncreases(string? englishDescription)
	{
		foreach (var sentence in (englishDescription ?? string.Empty).Replace("\r", string.Empty).Split('\n'))
		{
			if (!sentence.Contains("by 1", StringComparison.Ordinal) || !sentence.Contains("ncrease", StringComparison.Ordinal))
			{
				continue;
			}

			var maximum = Maximum().Match(sentence) is { Success: true } m ? int.Parse(m.Groups[1].Value) : 20;
			if (AnyAbility().IsMatch(sentence))
			{
				return (CharacterMath.Abilities.ToList(), maximum);
			}

			var abilities = CharacterMath.Abilities
				.Where(a => sentence.Contains(a.ToString(), StringComparison.Ordinal))
				.ToList();
			if (abilities.Count > 0)
			{
				return (abilities, maximum);
			}
		}

		return (new List<AbilityScore>(), 20);
	}

	///	<summary>
	///	"Two of your choice" → 2 (2014 backgrounds).
	///	</summary>
	public static int LanguageChoices(string? englishLanguages)
	{
		var m = LanguageCount().Match(englishLanguages ?? string.Empty);
		return m.Success ? Number(m.Groups[1].Value) ?? 0 : 0;
	}

	///	<summary>
	///	Tool proficiencies of a background or class from the English text: the parts to choose ("One type of gaming set",
	///	"Three musical instruments of your choice") give how many tools of which kinds; the others are fixed and keep the
	///	localized wording when the localized text has the same parts. Null when there are none.
	///	</summary>
	public static ContextTools? Tools(string? englishText, string? localizedText)
	{
		var english = Parts(englishText);
		if (english.Count == 0 || (english.Count == 1 && english[0].Equals("none", StringComparison.OrdinalIgnoreCase)))
		{
			return null;
		}

		var localized = Parts(localizedText);
		if (localized.Count != english.Count)
		{
			localized = english;
		}

		var count = 0;
		var categories = new List<ToolCategory>();
		var fixedParts = new List<string>();
		var choiceParts = new List<string>();
		for (var i = 0; i < english.Count; i++)
		{
			var part = english[i];
			var kinds = ToolKinds(part);
			var m = ToolCount().Match(part);
			if (kinds.Count > 0 && m.Success && Number(m.Groups["count"].Value) is { } n)
			{
				count += n;
				choiceParts.Add(localized[i]);
				categories.AddRange(kinds.Where(k => !categories.Contains(k)));
			}
			else
			{
				fixedParts.Add(localized[i]);
			}
		}

		return new ContextTools(fixedParts, count, categories, choiceParts.Count > 0 ? string.Join(", ", choiceParts) : null);
	}

	private static List<string> Parts(string? text) =>
		ToolSeparator().Split((text ?? string.Empty).Trim().TrimEnd('.')).Select(p => p.Trim()).Where(p => p.Length > 0).ToList();

	private static List<ToolCategory> ToolKinds(string part)
	{
		var kinds = new List<ToolCategory>();
		if (part.Contains("artisan", StringComparison.OrdinalIgnoreCase))
		{
			kinds.Add(ToolCategory.ArtisansTools);
		}
		if (part.Contains("gaming set", StringComparison.OrdinalIgnoreCase))
		{
			kinds.Add(ToolCategory.GamingSet);
		}
		if (part.Contains("musical instrument", StringComparison.OrdinalIgnoreCase))
		{
			kinds.Add(ToolCategory.MusicalInstrument);
		}
		return kinds;
	}

	///	<summary>The tool category a generic pick asks for; null for a pick that is not a tool.</summary>
	public static ToolCategory? PickCategory(LoadoutPickKind kind) => kind switch
	{
		LoadoutPickKind.MusicalInstrument => ToolCategory.MusicalInstrument,
		LoadoutPickKind.GamingSet => ToolCategory.GamingSet,
		LoadoutPickKind.ArtisansTools => ToolCategory.ArtisansTools,
		_ => null
	};

	///	<summary>
	///	With one tool to choose as a proficiency, a starting item of the same kind "of your choice" is that tool
	///	(2014 Guild Artisan: "One type of artisan's tools" and "A set of artisan's tools of your choice").
	///	</summary>
	public static ContextLoadout LinkTools(ContextLoadout loadout, ContextTools? tools)
	{
		if (tools is not { Count: 1 } || loadout.IsEmpty)
		{
			return loadout;
		}

		ContextLoadoutOption Option(ContextLoadoutOption o) => o with
		{
			Items = o.Items.Select(i => i.Pick is { Count: 1 } p && PickCategory(p.Kind) is { } c && tools.Categories.Contains(c)
				? i with { Pick = new LoadoutPick(LoadoutPickKind.ChosenTool, false, 1) }
				: i).ToList()
		};

		return new ContextLoadout(loadout.Kits.Select(Option).ToList(), loadout.Rows.Select(r => new ContextLoadoutRow(r.Options.Select(Option).ToList())).ToList());
	}

	///	<summary>
	///	The options described at the end of a feature ("**Agonizing Blast.** *Prerequisite: Level 2+ Warlock…*"): key,
	///	level and "Repeatable" from the English text, name and text from the localized one when it lists as many
	///	options (they are the last paragraphs with a bold title in both).
	///	</summary>
	public static List<ContextOption> FeatureOptions(string? englishText, string? localizedText)
	{
		var english = OptionParagraphs(englishText);
		var marker = (englishText ?? string.Empty).LastIndexOf("Invocation Options", StringComparison.OrdinalIgnoreCase);
		if (marker >= 0)
		{
			english = english.Where(p => p.Position > marker).ToList();
		}
		if (english.Count == 0)
		{
			return new List<ContextOption>();
		}

		var localized = OptionParagraphs(localizedText);
		localized = localized.Count >= english.Count ? localized.Skip(localized.Count - english.Count).ToList() : english;

		return english.Select((p, i) =>
		{
			var level = OptionLevel().Match(p.Body) is { Success: true } m ? int.Parse(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value) : 1;
			var key = OptionKey().Replace(p.Name.ToLowerInvariant().Replace("'", string.Empty).Replace("’", string.Empty), "-").Trim('-');
			return new ContextOption(key, localized[i].Name, level, p.Body.Contains("Repeatable", StringComparison.OrdinalIgnoreCase), localized[i].Body);
		}).ToList();
	}

	///	<summary>
	///	A paragraph of a feature text that names an option (its bold name), its body and where it starts in the text.
	///	</summary>
	private sealed record OptionParagraph(string Name, string Body, int Position);

	private static List<OptionParagraph> OptionParagraphs(string? text)
	{
		var result = new List<OptionParagraph>();
		var source = (text ?? string.Empty).Replace("\r", string.Empty);
		var position = 0;
		string? name = null;
		var body = new List<string>();
		var start = 0;
		foreach (var line in source.Split('\n'))
		{
			var m = OptionTitle().Match(line);
			if (m.Success)
			{
				if (name is not null)
				{
					result.Add(new OptionParagraph(name, string.Join("\n", body).Trim(), start));
				}
				name = m.Groups["name"].Value.Trim();
				body = new List<string> { m.Groups["body"].Value };
				start = position;
			}
			else if (name is not null)
			{
				body.Add(line);
			}
			position += line.Length + 1;
		}
		if (name is not null)
		{
			result.Add(new OptionParagraph(name, string.Join("\n", body).Trim(), start));
		}
		return result;
	}

	[GeneratedRegex(@"^\*{2,3}(?<name>[^*\n]+?)\.\*{2,3}\s*(?<body>.*)$")]
	private static partial Regex OptionTitle();

	[GeneratedRegex(@"Prerequisite:?\*?\s*(?:Level\s+(\d+)\+|(\d+)(?:st|nd|rd|th)\s+level)", RegexOptions.IgnoreCase)]
	private static partial Regex OptionLevel();

	[GeneratedRegex(@"[^a-z0-9]+")]
	private static partial Regex OptionKey();

	[GeneratedRegex(@"(?:^|\b)(\d+)\s*(gp|sp|cp|ep|pp)\b", RegexOptions.IgnoreCase)]
	private static partial Regex Coins();

	[GeneratedRegex(@"\b(?:(?<count>any|two|three|a|an)\s+)?(?:other\s+)?(?:(?<category>simple|martial)(?<melee>\s+melee)?\s+weapons?\b|(?<instrument>musical\s+instrument)\b|(?:(?:set|kind|type)\s+of\s+)?(?:(?<gaming>gaming\s+set)|(?<artisan>artisan['’]s\s+tools))\s*(?:\(any\)|of\s+your\s+choice))", RegexOptions.IgnoreCase)]
	private static partial Regex Pick();

	[GeneratedRegex(@"chosen\s+above|chosen\s+for\s+the\s+tool\s+proficiency", RegexOptions.IgnoreCase)]
	private static partial Regex ChosenAbove();

	//	A tool proficiency to choose: "One kind of Gaming Set of your choice", "Choose 3 Musical Instruments",
	//	"Choose one type of artisan's tools or one musical instrument"
	[GeneratedRegex(@"^\s*(?:choose\s+)?(?<count>one|two|three|\d+)\s+(?:(?:kind|type)s?\s+of\s+)?", RegexOptions.IgnoreCase)]
	private static partial Regex ToolCount();

	[GeneratedRegex(@"[,;]\s*")]
	private static partial Regex ToolSeparator();

	[GeneratedRegex(@"^(\d+|two|three|four|five|six|eight|ten)\s+", RegexOptions.IgnoreCase)]
	private static partial Regex LeadingNumber();

	[GeneratedRegex(@"maximum of (\d+)")]
	private static partial Regex Maximum();

	[GeneratedRegex(@"of your choice|Choose one ability|Choose an ability", RegexOptions.IgnoreCase)]
	private static partial Regex AnyAbility();

	[GeneratedRegex(@"^\s*(one|two|three|\d+)\s+of your choice", RegexOptions.IgnoreCase)]
	private static partial Regex LanguageCount();
}
