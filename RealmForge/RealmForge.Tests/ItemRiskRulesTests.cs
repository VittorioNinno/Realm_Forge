using System.Text.Json;
using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>Tests of the risks of the magic items: how likely they are, what a roll means, what is left of the item.</summary>
public class ItemRiskRulesTests
{
	private static InventoryItem Item(params ItemRisk[] risks) => new() { Name = "Horn", Quantity = 1, Equipped = true, Magic = new MagicItemProperties { Risks = risks.ToList() } };

	[Theory]
	[InlineData(20, 1, 1, CoinFace.Chaos)]
	[InlineData(20, 1, 2, CoinFace.Calm)]
	[InlineData(20, 1, 20, CoinFace.Calm)]
	[InlineData(100, 20, 20, CoinFace.Chaos)]
	[InlineData(100, 20, 21, CoinFace.Calm)]
	public void A_low_roll_makes_the_risk_true(int die, int chance, int roll, CoinFace face) =>
		Assert.Equal(face, ItemRiskRules.Judge(new ItemRisk { Die = die, Chance = chance }, chance, roll));

	[Fact]
	public void The_highest_roll_is_lucky_only_for_the_items_that_say_so()
	{
		Assert.Equal(CoinFace.Boon, ItemRiskRules.Judge(new ItemRisk { Die = 20, Chance = 1, BoonDice = "1d8+2" }, 1, 20));
		Assert.Equal(CoinFace.Calm, ItemRiskRules.Judge(new ItemRisk { Die = 20, Chance = 1 }, 1, 20));
	}

	[Fact]
	public void Nothing_is_rolled_when_it_cannot_happen_or_always_does()
	{
		var risk = new ItemRisk { Die = 100 };
		Assert.False(ItemRiskRules.Rolls(risk, 0));
		Assert.True(ItemRiskRules.Rolls(risk, 5));
		Assert.False(ItemRiskRules.Rolls(risk, 100));
		Assert.True(ItemRiskRules.Rolls(new ItemRisk { Die = 20, BoonDice = "1d12+1" }, 0));
	}

	[Fact]
	public void A_growing_risk_starts_over_at_dawn_unless_it_lasts()
	{
		var sheet = new CharacterSheetState();
		var fan = new ItemRisk { Step = 20 };
		var potion = new ItemRisk { Step = 10, Lasting = true };
		var item = Item(fan, potion);
		foreach (var expected in new[] { 0, 20, 40 })
		{
			Assert.Equal(expected, ItemRiskRules.ChanceNow(sheet, item, fan));
			Assert.Equal(expected / 2, ItemRiskRules.ChanceNow(sheet, item, potion));
			ItemRiskRules.Count(sheet, item, fan);
			ItemRiskRules.Count(sheet, item, potion);
		}
		CharacterRests.LongRest(sheet, null, RulesetVersion.Dnd5e_2014);
		Assert.Equal(0, ItemRiskRules.ChanceNow(sheet, item, fan));
		Assert.Equal(30, ItemRiskRules.ChanceNow(sheet, item, potion));
	}

	[Fact]
	public void The_item_is_lost_made_ordinary_or_left_with_its_bonus()
	{
		var sheet = new CharacterSheetState();
		var pile = Item();
		pile.Quantity = 2;
		sheet.Inventory.Add(pile);
		ItemRiskRules.Apply(sheet, pile, ItemRiskEffect.Destroyed);
		Assert.Equal(1, Assert.Single(sheet.Inventory).Quantity);
		ItemRiskRules.Apply(sheet, pile, ItemRiskEffect.Destroyed);
		Assert.Empty(sheet.Inventory);

		var staff = Item(new ItemRisk());
		staff.Magic!.Charges = 20;
		staff.Magic.Effects = new() { new() { Kind = MagicEffectKind.AttackAndDamage, Value = 2 }, new() { Kind = MagicEffectKind.ArmorClass, Value = 2 } };
		ItemRiskRules.Apply(sheet, staff, ItemRiskEffect.Weakened);
		Assert.Equal(MagicEffectKind.AttackAndDamage, Assert.Single(staff.Magic.Effects).Kind);
		Assert.Equal(0, staff.Magic.Charges);
		ItemRiskRules.Apply(sheet, staff, ItemRiskEffect.Mundane);
		Assert.Null(staff.Magic);
	}

	[Fact]
	public void A_rest_brings_the_risks_of_the_items_recharged_and_of_the_dawn()
	{
		var sheet = new CharacterSheetState();
		var wand = Item(new ItemRisk { When = ItemRiskMoment.Recharge, Chance = 10 });
		var belt = Item(new ItemRisk { When = ItemRiskMoment.Dawn, Chance = 50 });
		(wand.Magic!.Charges, wand.Magic.ChargesUsed, wand.Magic.Recharge) = (3, 2, ItemRecharge.LongRest);
		sheet.Inventory.AddRange(new[] { wand, belt });
		Assert.Empty(ItemRiskRules.AfterRest(sheet, CharacterRests.RechargeItems(sheet, false, (_, _) => null), false));
		Assert.Equal(new[] { wand, belt }, ItemRiskRules.AfterRest(sheet, CharacterRests.RechargeItems(sheet, true, (_, _) => null), true).Select(r => r.Item));
	}

	[Fact]
	public void What_is_kept_is_bounded()
	{
		var clean = Assert.Single(ItemRiskRules.Clean(new() { new() { Die = 7, Chance = 900, Step = -3, TextIt = new string('x', 900), BoonDice = "tanto" }, new() { When = (ItemRiskMoment)9 } })!);
		Assert.Equal((100, 100, 0, ItemRiskRules.MaxText), (clean.Die, clean.Chance, clean.Step, clean.TextIt!.Length));
		Assert.Null(clean.BoonDice);
		Assert.Null(ItemRiskRules.Clean(null));
	}

	///	<summary>Every Base item whose text speaks of its last charge has the risk the sheet rolls, and has charges to spend.</summary>
	[Fact]
	public void The_base_items_that_risk_something_with_the_last_charge_say_so_to_the_sheet()
	{
		var items = MagicItemSeeder.GetDefinitions();
		foreach (var item in items)
		{
			var text = item.Translations.Single(t => t.Language == LanguageCode.En).Description;
			var rules = item.Mechanics is null ? null : JsonSerializer.Deserialize<MagicItemProperties>(item.Mechanics, MagicItemSeeder.MechanicsJson);
			var atLast = rules?.Risks?.Where(r => r.When == ItemRiskMoment.LastCharge).ToList() ?? new();
			Assert.Equal(text.Contains("last charge", StringComparison.OrdinalIgnoreCase), atLast.Count == 1);
			if (atLast.Count == 1)
			{
				Assert.True(rules!.Charges > 0, item.Translations.First().Name);
				Assert.Equal(text.Contains("roll a d20"), atLast[0].Chance < 20);
				Assert.Equal(text.Contains("On a 20") || text.Contains("on a 20"), atLast[0].BoonDice is not null);
			}
		}
		Assert.Equal(MagicItemSeeder.ItemRisks.Count, items.Count(i => i.Mechanics?.Contains("\"when\"") == true));
	}
}
