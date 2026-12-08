using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

public class NameGeneratorTests
{
	[Theory]
	[InlineData("dwarf", null, "dwarf")]
	[InlineData(null, "Elfo marino", "elf")]
	[InlineData(null, "Nano delle profondità", "dwarf")]
	[InlineData(null, "Lucertoloide", "any")]
	[InlineData("tiefling", "whatever", "tiefling")]
	public void CultureFromKeyOrName(string? key, string? name, string expected)
	{
		Assert.Equal(expected, NameGenerator.CultureOf(key, name));
	}

	[Fact]
	public void EveryCultureGivesDifferentReadableNames()
	{
		var random = new Random(7);
		foreach (var culture in NameGenerator.Cultures)
		{
			foreach (var lang in new[] { LanguageCode.It, LanguageCode.En })
			{
				var names = NameGenerator.Many(culture, NameGender.Any, lang, 6, random);
				Assert.Equal(6, names.Count);
				Assert.Equal(6, names.Distinct().Count());
				Assert.All(names, n =>
				{
					Assert.InRange(n.Length, 3, 40);
					Assert.True(char.IsUpper(n[0]), n);
					Assert.DoesNotContain("  ", n);
				});
			}
		}
	}

	[Fact]
	public void GenderPicksTheEndings()
	{
		var random = new Random(3);
		var feminine = NameGenerator.Many("human", NameGender.Feminine, LanguageCode.It, 20, random);
		var endings = new[] { "a", "ina", "elle", "issa", "wen", "eth", "ora", "ia", "ana", "ys" };
		Assert.All(feminine, n => Assert.Contains(endings, e => n.Split(' ')[0].EndsWith(e, StringComparison.Ordinal)));
	}
}
