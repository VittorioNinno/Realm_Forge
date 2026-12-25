using System.Text.Json;

namespace RealmForge.Shared.Wrapped;

///	<summary>
///	The arithmetic of the Wrapped: counters kept as JSON objects (key → count), the most frequent key, and the persona of
///	a year (the title on its last card), from what the person did most.
///	</summary>
public static class WrappedRules
{
	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

	///	<summary>The counters of a JSON object; empty when missing or not valid.</summary>
	public static Dictionary<string, int> Read(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return new();
		}
		try
		{
			return JsonSerializer.Deserialize<Dictionary<string, int>>(json, Json) ?? new();
		}
		catch (JsonException)
		{
			return new();
		}
	}

	///	<summary>The JSON of the counters.</summary>
	public static string Write(Dictionary<string, int> counts) => JsonSerializer.Serialize(counts, Json);

	///	<summary>The counter one (or more) up.</summary>
	public static string Bump(string? json, string key, int by = 1)
	{
		var counts = Read(json);
		counts[key] = counts.GetValueOrDefault(key) + by;
		return Write(counts);
	}

	///	<summary>
	///	The key with the most weight once the weights of the same key are summed (the class or the species of the characters
	///	rolled for, each weighing its rolls); on a tie the first in order; null when nothing weighs.
	///	</summary>
	public static string? Heaviest(IEnumerable<(string? Key, int Weight)> items) =>
		items.Where(i => !string.IsNullOrWhiteSpace(i.Key) && i.Weight > 0)
			.GroupBy(i => i.Key!, StringComparer.Ordinal)
			.Select(g => (g.Key, Weight: g.Sum(i => i.Weight)))
			.OrderByDescending(g => g.Weight).ThenBy(g => g.Key, StringComparer.Ordinal)
			.Select(g => g.Key).FirstOrDefault();

	///	<summary>
	///	The Wrapped of a year comes out when the year is ending, like the ones of the music apps: from 1 December to 31
	///	January (then it stays in the archive of the account). The year whose Wrapped is out on that day, or null.
	///	</summary>
	public static int? SeasonYear(DateTime local) => local.Month switch
	{
		12 => local.Year,
		1 => local.Year - 1,
		_ => null
	};

	///	<summary>
	///	The years shown in the archive on that day: those already ended, and the one of the season; a year still going on
	///	(before its December) is not shown.
	///	</summary>
	public static bool Shown(int year, DateTime local) => year < local.Year || SeasonYear(local) == year;

	///	<summary>The most frequent key (on a tie the first in order) and its count.</summary>
	public static (string? Key, int Count) Top(string? json)
	{
		var counts = Read(json);
		if (counts.Count == 0)
		{
			return (null, 0);
		}
		var best = counts.OrderByDescending(c => c.Value).ThenBy(c => c.Key, StringComparer.Ordinal).First();
		return (best.Key, best.Value);
	}

	///	<summary>
	///	What the person was this year, in order: favoured by the dice, haunted by them, a maker of worlds, a teller of
	///	stories, a collector of heroes, a veteran, a tireless roller; else an adventurer.
	///	</summary>
	public static string Persona(int rolls, int twenties, int ones, int homebrew, int sessions, int characters, int levels)
	{
		if (rolls >= 20 && twenties * 20 >= rolls * 1.3)
		{
			return "lucky";
		}
		if (rolls >= 20 && ones > twenties * 1.5 && ones * 20 >= rolls * 1.3)
		{
			return "cursed";
		}
		if (homebrew >= 5)
		{
			return "worldbuilder";
		}
		if (sessions >= 10)
		{
			return "storyteller";
		}
		if (characters >= 4)
		{
			return "collector";
		}
		if (levels >= 10)
		{
			return "veteran";
		}
		if (rolls >= 500)
		{
			return "roller";
		}
		return "adventurer";
	}
}
