using Microsoft.AspNetCore.Components;
using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Pages
{
	///	<summary>
	///	The risks of the magic items on the sheet: rolled by themselves when the item is used, spends its last charge, gets
	///	its charges back or meets the dawn, shown with a coin and sent to the table like any other roll. What happens to the
	///	item is asked, never done alone: the master may rule otherwise.
	///	</summary>
	public partial class CharacterSheet
	{
		[Inject] private MagicItemDataService MagicItemService { get; set; } = default!;

		//	The risks that came true, one after the other
		private readonly List<(InventoryItem Item, ItemRisk Risk, string Name)> trouble = new();

		//	The rolls of the risks wait for each other
		private Task risksRolling = Task.CompletedTask;

		private static ItemRisk? UseRisk(InventoryItem item) => ItemRiskRules.At(item, ItemRiskMoment.Use).FirstOrDefault();

		private string RiskText(InventoryItem item, ItemRisk risk) => UiText.RiskLine(risk, ItemRiskRules.ChanceNow(Sheet, item, risk), Lang);

		//	Items taken before the risks were known: read once from the compendium item they were made from
		private async Task LearnRisksAsync(LanguageCode lang)
		{
			var unknown = Sheet.Inventory.Where(i => i.Magic is { Risks: null, Template: not null }).ToList();
			if (unknown.Count == 0 || character is null)
			{
				return;
			}
			var known = (await MagicItemService.GetMagicItemsAsync(lang, character.Ruleset)).ToDictionary(i => i.Id.ToString());
			foreach (var item in unknown)
			{
				if (item.Magic is { Template: { } template } magic && known.TryGetValue(template, out var source))
				{
					magic.Risks = source.Mechanics?.Risks ?? new();
				}
			}
			await InvokeAsync(StateHasChanged);
		}

		//	A use without charges (a horn, a fan)
		private void UseRisky(InventoryItem item) => _ = TakeRisksAsync(item, false);

		private Task TakeRisksAsync(InventoryItem item, bool spent)
		{
			var risks = ItemRiskRules.At(item, ItemRiskMoment.Use);
			if (spent && item.Magic is { Charges: > 0 } magic && magic.ChargesUsed >= magic.Charges)
			{
				risks = risks.Concat(ItemRiskRules.At(item, ItemRiskMoment.LastCharge));
			}
			return TakeRisksAsync(risks.Select(r => (item, r)).ToList());
		}

		private Task TakeRisksAsync(List<(InventoryItem Item, ItemRisk Risk)> risks) =>
			risks.Count == 0 ? Task.CompletedTask : risksRolling = RollRisksAsync(risksRolling, risks);

		private async Task RollRisksAsync(Task before, List<(InventoryItem Item, ItemRisk Risk)> risks)
		{
			await before;
			foreach (var (item, risk) in risks)
			{
				//	After the dice of the recharge, or of the spell cast from the item
				await DiceActivity.WhenIdleAsync(TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(8));
				var name = ItemName(item);
				var (face, result) = RiskRolls.Roll(Sheet, item, risk, name, Lang);
				if (risk.Step > 0)
				{
					Changed();
				}
				if (result is not null)
				{
					lastRoll = result.Text;
					if (diceTray is not null)
					{
						await diceTray.ShowAsync(result);
					}
				}
				if (face == CoinFace.Chaos)
				{
					if (result is not null)
					{
						//	The broken coin is seen first
						await Task.Delay(1900);
					}
					trouble.Add((item, risk, name));
				}
				else if (face == CoinFace.Boon && item.Magic is { } magic && RollFormula(risk.BoonDice!) is { } back)
				{
					ShowRoll(back with { Label = $"{UiText.MagicRecharged(Lang)} · {name}" });
					magic.ChargesUsed = Math.Max(0, magic.ChargesUsed - back.Total);
					Changed();
				}
				await InvokeAsync(StateHasChanged);
			}
		}

		//	What happened is accepted (the item changes) or only read
		private void EndTrouble(bool accept)
		{
			if (trouble.Count == 0)
			{
				return;
			}
			var (item, risk, _) = trouble[0];
			trouble.RemoveAt(0);
			if (accept && risk.Effect != ItemRiskEffect.None && Sheet.Inventory.Contains(item))
			{
				//	An ordinary object keeps its name
				ItemRiskRules.Apply(Sheet, item, risk.Effect);
				Changed();
			}
		}
	}
}
