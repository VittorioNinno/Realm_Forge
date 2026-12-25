using System.Text.Json;
using System.Text.RegularExpressions;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Tables;

///	<summary>A result of a random table: the range of the die that lands on it and its text in each language.</summary>
public sealed class RandomTableRow
{
	//	The lowest total that lands on this result
	public int Min { get; set; } = 1;

	//	The highest total that lands on this result
	public int Max { get; set; } = 1;

	//	The text in each language
	public Dictionary<LanguageCode, string> Text { get; set; } = new();

	///	<summary>The text in a language, the other one when it is missing.</summary>
	public string TextIn(LanguageCode lang) =>
		Text.TryGetValue(lang, out var t) && !string.IsNullOrWhiteSpace(t) ? t : Text.Values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;
}

///	<summary>
///	The rules of random tables: what a valid table is (a die expression, results that cover every total it can give
///	exactly once), which result a total lands on, and the dice written in a result ([[1d6]], [[2d4+1]]) rolled when it
///	comes up.
///	</summary>
public static partial class RandomTableRules
{
	//	The most results a table holds
	public const int MaxRows = 200;

	//	The longest text of a result
	public const int MaxText = 300;

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

	///	<summary>The results of a JSON text; an empty list when it is missing or not valid.</summary>
	public static List<RandomTableRow> Read(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return new();
		}
		try
		{
			return JsonSerializer.Deserialize<List<RandomTableRow>>(json, Json) ?? new();
		}
		catch (JsonException)
		{
			return new();
		}
	}

	///	<summary>The JSON of the results, ordered by their lowest total.</summary>
	public static string Write(IEnumerable<RandomTableRow> rows) => JsonSerializer.Serialize(rows.OrderBy(r => r.Min).ToList(), Json);

	///	<summary>The lowest and highest total of a die expression.</summary>
	public static (int Min, int Max) RangeOf(DiceNotation.Parsed parsed)
	{
		int low = parsed.Modifier, high = parsed.Modifier;
		foreach (var g in parsed.Groups)
		{
			var dice = g.Keep > 0 ? Math.Min(g.Keep, g.Count) : g.Count;
			if (g.Sign >= 0)
			{
				low += dice;
				high += dice * g.Sides;
			}
			else
			{
				low -= dice * g.Sides;
				high -= dice;
			}
		}
		return (low, high);
	}

	///	<summary>
	///	Null for a valid table, else what is wrong: dice (not an expression), rows (none or too many), text (a result
	///	without text or too long), range (a range upside down or outside the dice), overlap, gap (a total with no result).
	///	</summary>
	public static string? Validate(string? dice, IReadOnlyList<RandomTableRow> rows)
	{
		if (!DiceNotation.TryParse(dice, out var parsed))
		{
			return "dice";
		}
		if (rows.Count is 0 or > MaxRows)
		{
			return "rows";
		}
		if (rows.Any(r => r.Text.Values.All(string.IsNullOrWhiteSpace) || r.Text.Values.Any(t => (t?.Length ?? 0) > MaxText)))
		{
			return "text";
		}
		var (low, high) = RangeOf(parsed);
		if (rows.Any(r => r.Min > r.Max || r.Min < low || r.Max > high))
		{
			return "range";
		}
		var ordered = rows.OrderBy(r => r.Min).ToList();
		for (var i = 1; i < ordered.Count; i++)
		{
			if (ordered[i].Min <= ordered[i - 1].Max)
			{
				return "overlap";
			}
		}
		if (ordered[0].Min != low || ordered[^1].Max != high || ordered.Zip(ordered.Skip(1)).Any(p => p.Second.Min != p.First.Max + 1))
		{
			return "gap";
		}
		return null;
	}

	///	<summary>
	///	Ranges for results written one after the other: one total each with the die that has as many faces (1d6 for six
	///	results), else the totals of a d100 shared out as evenly as they go.
	///	</summary>
	public static (string Dice, List<(int Min, int Max)> Ranges) Spread(int count)
	{
		var ranges = new List<(int, int)>();
		if (count <= 0)
		{
			return ("1d20", ranges);
		}
		if (count <= 20 || count is 100)
		{
			for (var i = 1; i <= count; i++)
			{
				ranges.Add((i, i));
			}
			return ($"1d{count}", ranges);
		}
		var start = 1;
		for (var i = 0; i < count; i++)
		{
			var size = 100 / count + (i < 100 % count ? 1 : 0);
			ranges.Add((start, start + size - 1));
			start += size;
		}
		return ("1d100", ranges);
	}

	///	<summary>The result a total lands on; null when none covers it.</summary>
	public static RandomTableRow? Pick(IReadOnlyList<RandomTableRow> rows, int total) =>
		rows.FirstOrDefault(r => total >= r.Min && total <= r.Max);

	///	<summary>The dice written in a result, rolled: "[[2d6]] monete" becomes "7 monete".</summary>
	public static string RollInline(string text, Func<int, int> die) => InlineDice().Replace(text, m =>
		DiceNotation.TryParse(m.Groups[1].Value, out var parsed) ? DiceNotation.Roll(parsed, die).Total.ToString() : m.Value);

	[GeneratedRegex(@"\[\[\s*([^\[\]]{1,40}?)\s*\]\]")]
	private static partial Regex InlineDice();
}
