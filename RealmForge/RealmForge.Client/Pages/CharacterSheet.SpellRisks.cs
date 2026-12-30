using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Rules;

namespace RealmForge.Client.Pages
{
	///	<summary>
	///	The chances written in the text of the spells, rolled by the sheet with the same coin as the magic items: an augury
	///	cast twice in a day, a message to another plane, the stress of a Wish, a chest hidden for too long; and the staffs
	///	that can be broken.
	///	</summary>
	public partial class CharacterSheet
	{
		///	<summary>A question or an outcome of a risk: its text and what each button does.</summary>
		private sealed record RiskPrompt(string Title, string Text, CoinFace? Face, string? Hint, string No, string? Yes = null, bool Danger = false, Func<Task>? Then = null);

		private RiskPrompt? riskPrompt;

		private async Task AnswerRiskAsync(bool yes)
		{
			var prompt = riskPrompt;
			riskPrompt = null;
			if (yes && prompt?.Then is { } then)
			{
				await then();
			}
		}

		//	After a casting, whatever it was cast with
		private async Task TakeSpellRiskAsync(string? key, string name)
		{
			if (character is null || key is null)
			{
				return;
			}
			if (key == "secret-chest")
			{
				Sheet.Chest = SpellRiskRules.Hide(character.ClockCampaignId, character.GameMinutes);
				Changed();
				return;
			}
			if (SpellRiskRules.Of(key, Ruleset) is not { } risk)
			{
				return;
			}
			if (risk.Kind != SpellRiskKind.Repeat)
			{
				riskPrompt = new RiskPrompt(name, UiText.SpellRiskQuestion(risk.Kind, Lang), null, null, UiText.SpellRiskNo(Lang), UiText.SpellRiskYes(risk.Chance, Lang),
					Then: () => RollSpellRiskAsync(key, name, risk, risk.Chance));
				StateHasChanged();
				return;
			}
			var chance = SpellRiskRules.Cast(Sheet, key, risk);
			Changed();
			if (chance > 0)
			{
				await RollSpellRiskAsync(key, name, risk, chance);
			}
		}

		private async Task RollSpellRiskAsync(string key, string name, SpellRisk risk, int chance)
		{
			var (broken, calm) = UiText.SpellRiskTold(key, risk, Lang);
			//	At a table the master alone knows whether the answer is true
			if (risk.Secret && SharesRolls && (character!.ClockCampaignId ?? character.Campaigns!.FirstOrDefault()) is var campaign && campaign != Guid.Empty
				&& await Campaigns.SecretRiskAsync(campaign, new NewSecretRiskDto { Label = $"{name} · {UiText.RiskWord(Lang)}", CharacterId = character.Id, Chance = chance, Broken = broken, Calm = calm }))
			{
				riskPrompt = new RiskPrompt(name, UiText.SpellRiskSecret(name, Lang), null, null, UiText.BtnClose(Lang));
				StateHasChanged();
				return;
			}
			var face = await ShowCoinAsync(RiskRolls.Percent(name, chance, broken, calm, Lang));
			if (face == CoinFace.Chaos && risk.Kind == SpellRiskKind.Stress)
			{
				riskPrompt = new RiskPrompt(name, UiText.WishLost(Lang), CoinFace.Chaos, UiText.WishHint(Lang), UiText.WishKeep(Lang), UiText.WishLose(Lang), true, () => SetWishAsync(true));
			}
			StateHasChanged();
		}

		private Task SetWishAsync(bool lost)
		{
			SpellRiskRules.SetLost(Sheet, lost);
			Changed();
			return Task.CompletedTask;
		}

		//	The coin on the screen (and at the table); the broken one is seen before anything else is said
		private async Task<CoinFace?> ShowCoinAsync(RiskRolls.Outcome outcome)
		{
			if (outcome.Result is { } result)
			{
				lastRoll = result.Text;
				if (diceTray is not null)
				{
					await diceTray.ShowAsync(result);
				}
				if (outcome.Face == CoinFace.Chaos)
				{
					await Task.Delay(1900);
				}
			}
			return outcome.Face;
		}

		// ===== The hidden chest =====

		private int ChestDays => Sheet.Chest is { } chest ? SpellRiskRules.Days(chest, character?.ClockCampaignId, character?.GameMinutes) : 0;

		//	The days that went by since the last look, rolled by whoever owns the chest
		private async Task WatchChestAsync()
		{
			if (Sheet.Chest is not { } chest || character is null || ReadOnly || !character.IsOwner
				|| SpellRiskRules.Advance(chest, ChestDays, () => DiceRandom.Roll(100)) is not { } last)
			{
				return;
			}
			var ended = last.Roll <= last.Chance;
			if (ended)
			{
				Sheet.Chest = null;
			}
			Changed();
			var (broken, calm) = UiText.ChestTold(Ruleset == RealmForge.Shared.Enums.RulesetVersion.Dnd5e_2014, Lang);
			await ShowCoinAsync(RiskRolls.Percent(UiText.ChestName(Lang), last.Chance, broken, calm, Lang, last.Roll));
			if (ended)
			{
				riskPrompt = new RiskPrompt(UiText.ChestName(Lang), broken, CoinFace.Chaos, null, UiText.BtnClose(Lang));
			}
			await InvokeAsync(StateHasChanged);
		}

		private void EndChest()
		{
			Sheet.Chest = null;
			Changed();
		}

		// ===== A staff broken =====

		private void AskBreak(InventoryItem item) =>
			riskPrompt = new RiskPrompt(ItemName(item), UiText.StaffAsk(SpellRiskRules.Explosion(item).Self, Lang), null, null, UiText.BtnCancel(Lang), UiText.StaffBreak(Lang), true, () => BreakAsync(item));

		private async Task BreakAsync(InventoryItem item)
		{
			if (!Sheet.Inventory.Contains(item))
			{
				return;
			}
			var (self, near, middle, far) = SpellRiskRules.Explosion(item);
			var name = ItemName(item);
			ItemRiskRules.Apply(Sheet, item, ItemRiskEffect.Destroyed);
			Changed();
			var (broken, calm) = UiText.StaffTold(self, Lang);
			var face = await ShowCoinAsync(RiskRolls.Percent($"{name} · {UiText.StaffStrike(Lang)}", SpellRiskRules.BreakChance, broken, calm, Lang));
			riskPrompt = new RiskPrompt(name, $"{(face == CoinFace.Chaos ? broken : calm)}.", face, UiText.StaffOthers(near, middle, far, Lang), UiText.BtnClose(Lang));
			StateHasChanged();
		}
	}
}
