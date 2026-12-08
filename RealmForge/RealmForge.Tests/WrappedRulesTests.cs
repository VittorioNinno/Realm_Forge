using RealmForge.Shared.Wrapped;

namespace RealmForge.Tests;

public class WrappedRulesTests
{
	[Fact]
	public void CountersBumpAndTop()
	{
		var json = WrappedRules.Bump(null, "d20");
		json = WrappedRules.Bump(json, "d6", 3);
		json = WrappedRules.Bump(json, "d20");
		Assert.Equal(("d6", 3), WrappedRules.Top(json));
		Assert.Equal((null, 0), WrappedRules.Top("{}"));
		Assert.Equal((null, 0), WrappedRules.Top("not json"));
	}

	[Fact]
	public void TopBreaksTiesInOrder() => Assert.Equal(("a", 2), WrappedRules.Top(WrappedRules.Bump(WrappedRules.Bump("{\"b\":2}", "a"), "a")));

	[Theory]
	[InlineData(100, 9, 2, 0, 0, 0, 0, "lucky")]
	[InlineData(100, 2, 9, 0, 0, 0, 0, "cursed")]
	[InlineData(10, 0, 0, 6, 0, 0, 0, "worldbuilder")]
	[InlineData(10, 0, 0, 0, 12, 0, 0, "storyteller")]
	[InlineData(10, 0, 0, 0, 0, 4, 0, "collector")]
	[InlineData(10, 0, 0, 0, 0, 0, 12, "veteran")]
	[InlineData(600, 30, 30, 0, 0, 0, 0, "roller")]
	[InlineData(3, 0, 0, 0, 0, 0, 0, "adventurer")]
	public void PersonaOfAYear(int rolls, int twenties, int ones, int homebrew, int sessions, int characters, int levels, string expected) =>
		Assert.Equal(expected, WrappedRules.Persona(rolls, twenties, ones, homebrew, sessions, characters, levels));
}
