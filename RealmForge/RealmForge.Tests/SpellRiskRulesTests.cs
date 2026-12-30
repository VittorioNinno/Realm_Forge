using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Text;

namespace RealmForge.Tests;

///	<summary>Tests of the chances written in the spells, in the staffs that break and in the monsters that call others.</summary>
public class SpellRiskRulesTests
{
	[Theory]
	[InlineData("augury")]
	[InlineData("commune")]
	[InlineData("divination")]
	public void Each_casting_after_the_first_adds_a_quarter_until_a_long_rest(string key)
	{
		var sheet = new CharacterSheetState();
		var risk = SpellRiskRules.Of(key, RulesetVersion.Dnd5e_2024)!;
		Assert.Equal(new[] { 0, 25, 50, 75, 100, 100 }, Enumerable.Range(0, 6).Select(_ => SpellRiskRules.Cast(sheet, key, risk)));
		CharacterRests.LongRest(sheet, null, RulesetVersion.Dnd5e_2024);
		Assert.Equal(0, SpellRiskRules.Cast(sheet, key, risk));
		Assert.False(risk.Secret);
		Assert.True(SpellRiskRules.Of(key, RulesetVersion.Dnd5e_2014)!.Secret);
	}

	[Fact]
	public void A_lost_wish_stays_lost_after_a_rest()
	{
		var sheet = new CharacterSheetState();
		SpellRiskRules.SetLost(sheet, true);
		CharacterRests.LongRest(sheet, null, RulesetVersion.Dnd5e_2014);
		Assert.True(SpellRiskRules.Lost(sheet, "wish"));
		Assert.False(SpellRiskRules.Lost(sheet, "sending"));
		SpellRiskRules.SetLost(sheet, false);
		Assert.False(SpellRiskRules.Lost(sheet, "wish"));
	}

	[Fact]
	public void A_chest_is_safe_for_sixty_days_then_risks_more_each_day()
	{
		var campaign = Guid.NewGuid();
		var chest = SpellRiskRules.Hide(campaign, 480);
		Assert.Equal(60, SpellRiskRules.Days(chest, campaign, 480 + 60 * 1440));
		Assert.Null(SpellRiskRules.Advance(chest, 60, () => 1));
		Assert.Equal((63, 15, 100), SpellRiskRules.Advance(chest, 63, () => 100));
		Assert.Null(SpellRiskRules.Advance(chest, 63, () => 1));
		Assert.Equal((64, 20, 20), SpellRiskRules.Advance(chest, 70, () => 20));
		//	Another campaign's clock says nothing
		Assert.Equal(chest.Checked, SpellRiskRules.Days(chest, Guid.NewGuid(), 999999));
	}

	[Fact]
	public void Without_a_clock_the_long_rests_are_the_days()
	{
		var sheet = new CharacterSheetState { Chest = SpellRiskRules.Hide(null, null) };
		CharacterRests.LongRest(sheet, null, RulesetVersion.Dnd5e_2024);
		CharacterRests.LongRest(sheet, null, RulesetVersion.Dnd5e_2024);
		Assert.Equal(2, SpellRiskRules.Days(sheet.Chest!, null, null));
		var copy = new CharacterSheetState();
		SheetVitalsDto.From(sheet, 10, DateTimeOffset.UtcNow).ApplyTo(copy);
		Assert.Equal(2, copy.Chest!.Nights);
	}

	[Fact]
	public void A_spell_held_back_by_slow_is_completed_on_the_next_turn_or_wasted()
	{
		var caster = new EncounterCombatant { DelayedWhat = "Fireball", DelayedSpellId = Guid.NewGuid(), DelayedLevel = 3, DelayedRound = 2 };
		//	The turn it was cast in ends: it still waits, and a new turn does not lose it
		Assert.False(EncounterRules.EndTurn(caster, 2));
		EncounterRules.StartTurn(caster);
		Assert.False(EncounterRules.DelayedDue(caster, 2));
		Assert.True(EncounterRules.DelayedDue(caster, 3));
		//	Not completed in that turn: wasted
		Assert.True(EncounterRules.EndTurn(caster, 3));
		Assert.Null(caster.DelayedWhat);
		Assert.Null(caster.DelayedSpellId);
	}

	[Fact]
	public void The_staffs_explode_with_the_charges_left()
	{
		var template = SrdIds.Of(RulesetVersion.Dnd5e_2014, "magic-item", "staff-of-power");
		Assert.Contains(MagicItemSeeder.GetDefinitions(), i => i.Id == template);
		Assert.Contains(MagicItemSeeder.GetDefinitions(), i => i.Id == SrdIds.Of(RulesetVersion.Dnd5e_2014, "magic-item", "staff-of-the-magi"));
		var staff = new InventoryItem { Magic = new MagicItemProperties { Template = template.ToString(), Charges = 20, ChargesUsed = 15 } };
		Assert.True(SpellRiskRules.Breaks(staff));
		Assert.Equal((80, 40, 30, 20), SpellRiskRules.Explosion(staff));
		Assert.False(SpellRiskRules.Breaks(new InventoryItem { Magic = new MagicItemProperties() }));
	}

	[Fact]
	public void The_spells_and_the_monsters_are_in_the_compendium()
	{
		var spells = SpellSeeder.GetDefinitions().Select(s => s.Id).ToHashSet();
		foreach (var key in new[] { "augury", "commune", "divination", "sending", "wish", "secret-chest", "slow" })
		{
			Assert.Contains(SrdIds.Of(RulesetVersion.Dnd5e_2014, "spell", key), spells);
			Assert.Contains(SrdIds.Of(RulesetVersion.Dnd5e_2024, "spell", key), spells);
		}
		var monsters = MonsterSeeder.GetDefinitions().Select(m => m.Id).ToHashSet();
		foreach (var key in new[] { "drow-mage", "drow-priestess-of-lolth" })
		{
			var id = SrdIds.Of(RulesetVersion.Dnd5e_2014, "monster", key);
			Assert.Contains(id, monsters);
			Assert.All(SummonRules.OfMonster(id)!.Creatures, c => Assert.Contains(SrdIds.Of(RulesetVersion.Dnd5e_2014, "monster", c.Creature.MonsterKey!), monsters));
		}
	}
}
