using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Characters;

namespace RealmForge.Infrastructure.Persistence.Seeding;

///	<summary>
///	The ready-made heroes of the code (HeroTemplates.Defaults): the missing ones are added, the ones no admin changed
///	follow the code's version; the ones an admin changed stay as they are.
///	</summary>
public static class HeroSeeder
{
	///	<summary>The id of a ready-made hero by its key.</summary>
	public static Guid IdOf(string key) => DeterministicGuid.Create($"hero:{key}");

	///	<summary>
	///	Inserts the missing Base ready-made heroes and updates the existing ones to match their definition; Homebrew
	///	is never touched.
	///	</summary>
	public static async Task SeedAsync(RealmForgeDbContext context, CancellationToken cancellationToken = default)
	{
		var existing = await context.HeroTemplates.ToDictionaryAsync(h => h.Key, cancellationToken);
		foreach (var hero in HeroTemplates.Defaults)
		{
			if (!existing.TryGetValue(hero.Key, out var row))
			{
				row = new HeroTemplate { Id = IdOf(hero.Key), Key = hero.Key };
				context.HeroTemplates.Add(row);
			}
			else if (row.Customized)
			{
				continue;
			}
			Apply(row, hero);
		}
		await context.SaveChangesAsync(cancellationToken);
	}

	///	<summary>The code's version of a hero on its row.</summary>
	public static void Apply(HeroTemplate row, HeroDefault hero)
	{
		var rules = Compact(hero.Rules);
		var it = JsonSerializer.Serialize(hero.It, HeroTemplates.Json);
		var en = JsonSerializer.Serialize(hero.En, HeroTemplates.Json);
		if (row.Ruleset == hero.Ruleset && row.Position == hero.Position && Same(row.Rules, rules) && Same(row.TextsIt, it) && Same(row.TextsEn, en))
		{
			return;
		}
		row.Ruleset = hero.Ruleset;
		row.Position = hero.Position;
		row.Rules = rules;
		row.TextsIt = it;
		row.TextsEn = en;
		row.Customized = false;
		row.UpdatedAt = DateTimeOffset.UtcNow;
		row.UpdatedById = null;
	}

	private static string Compact(string json)
	{
		using var document = JsonDocument.Parse(json);
		return JsonSerializer.Serialize(document.RootElement);
	}

	//	jsonb keeps its own order and spacing: compared as parsed documents
	private static bool Same(string a, string b)
	{
		try
		{
			using var x = JsonDocument.Parse(a);
			using var y = JsonDocument.Parse(b);
			return JsonElement.DeepEquals(x.RootElement, y.RootElement);
		}
		catch (JsonException)
		{
			return false;
		}
	}
}
