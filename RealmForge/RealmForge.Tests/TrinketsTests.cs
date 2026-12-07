using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

public class TrinketsTests
{
	[Fact]
	public void A_rolled_trinket_joins_the_inventory_once()
	{
		var trinket = Trinkets.Roll(LanguageCode.It);
		Assert.Contains(Enumerable.Range(1, Trinkets.Count).Select(r => Trinkets.Entry(r, LanguageCode.It)), t => t == trinket);

		var inventory = new List<InventoryItem>();
		Trinkets.AddTo(inventory, trinket, LanguageCode.It);
		Trinkets.AddTo(inventory, trinket, LanguageCode.It);
		Trinkets.AddTo(inventory, "  ", LanguageCode.It);
		Assert.Equal("Monile", Assert.Single(inventory).Notes);
	}
}
