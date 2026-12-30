using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The chances written in the text of the spells and of some monsters, rolled at the table with the coin of the risks:
	///	the same rules as on the sheet, asked in the bar over the map when the spell depends on the case.
	///	</summary>
	public partial class CampaignMap
	{
		///	<summary>A question about a spell just cast; Lose: the stress took Wish away, the player accepts it or not.</summary>
		private sealed record SpellRiskAsk(MapTokenDto Token, string Key, string Name, SpellRisk Risk, bool Lose = false);

		private SpellRiskAsk? riskAsk;

		private async Task TakeSpellRiskAsync(MapTokenDto t, SheetSpell spell, RulesetVersion? ruleset)
		{
			if (t.CharacterId is not { } id || spell.Key is not { } key)
			{
				return;
			}
			if (key == "secret-chest")
			{
				var clock = await ComputeCharacterAsync(id);
				await ChangeCharacterAsync(t, (sheet, _) => sheet.Chest = SpellRiskRules.Hide(clock?.Character.ClockCampaignId, clock?.Character.GameMinutes));
				return;
			}
			if (SpellRiskRules.Of(key, ruleset ?? RulesetVersion.Dnd5e_2024) is not { } risk)
			{
				return;
			}
			if (risk.Kind != SpellRiskKind.Repeat)
			{
				riskAsk = new SpellRiskAsk(t, key, spell.Name, risk);
				UncoverMap();
				return;
			}
			var chance = 0;
			await ChangeCharacterAsync(t, (sheet, _) => chance = SpellRiskRules.Cast(sheet, key, risk));
			if (chance <= 0)
			{
				return;
			}
			var (broken, calm) = UiText.SpellRiskTold(key, risk, Lang);
			if (risk.Secret)
			{
				if (await Campaigns.SecretRiskAsync(CampaignId, new NewSecretRiskDto { Label = $"{spell.Name} · {UiText.RiskWord(Lang)}", CharacterId = id, Chance = chance, Broken = broken, Calm = calm }))
				{
					castNote = UiText.SpellRiskSecret(spell.Name, Lang);
					UncoverMap();
				}
				return;
			}
			await ShowRiskAsync(RiskRolls.Percent(spell.Name, chance, broken, calm, Lang).Result!, id);
		}

		private async Task AnswerRiskAsync(bool yes)
		{
			if (riskAsk is not { } ask)
			{
				return;
			}
			riskAsk = null;
			if (!yes)
			{
				return;
			}
			if (ask.Lose)
			{
				await ChangeCharacterAsync(ask.Token, (sheet, _) => SpellRiskRules.SetLost(sheet, true));
				castNote = UiText.WishLost(Lang);
				return;
			}
			var (broken, calm) = UiText.SpellRiskTold(ask.Key, ask.Risk, Lang);
			var outcome = RiskRolls.Percent(ask.Name, ask.Risk.Chance, broken, calm, Lang);
			await ShowRiskAsync(outcome.Result!, ask.Token.CharacterId);
			if (outcome.Face == CoinFace.Chaos && ask.Risk.Kind == SpellRiskKind.Stress)
			{
				riskAsk = ask with { Lose = true };
			}
			else
			{
				castNote = $"{ask.Name}: {(outcome.Face == CoinFace.Chaos ? broken : calm)}";
			}
			StateHasChanged();
		}

		// ===== The spells held back by Slow (2014) =====

		//	The slot is spent, the effect waits for the action of the next turn
		private async Task HoldBackAsync(MapTokenDto t, SheetSpell spell, int level, HashSet<string> meta)
		{
			if (map is null)
			{
				return;
			}
			localEdits++;
			var (_, error) = await Campaigns.TurnActionAsync(CampaignId, map.Id, t.Id, new TurnActionDto
			{
				Kind = "delay", What = spell.Name.Length > 60 ? spell.Name[..60] : spell.Name, SpellId = spell.Id, Level = Math.Max(level, spell.Level), Trigger = string.Join(',', meta)
			}, Lang);
			castNote = error is null ? UiText.SlowHeld(spell.Name, Lang) : error.Length > 0 ? error : UiText.MapSaveFailed(Lang);
			UncoverMap();
			await RefreshAsync();
		}

		//	The spells to complete now, of the creatures this account plays
		private List<MapTokenDto> DelayedAlerts => combat is null || combat.Round <= 0 ? new()
			: tokens.Where(t => t.Turn?.Delayed is { Due: true } && t.ActionSpent is null && IsTurnOf(t) && CanRoll(t)).ToList();

		//	The action completes it: from here on it is cast as any other (its concentration, its rounds, its effect)
		private async Task CompleteDelayedAsync(MapTokenDto t)
		{
			if (busy || map is null || t.Turn?.Delayed is not { } held)
			{
				return;
			}
			await LoadStatsAsync(t);
			busy = true;
			turnNote = null;
			localEdits++;
			var (_, error) = await Campaigns.TurnActionAsync(CampaignId, map.Id, t.Id, new TurnActionDto { Kind = "complete" }, Lang);
			busy = false;
			await RefreshAsync();
			if (error is not null)
			{
				turnNote = error.Length > 0 ? error : UiText.MapSaveFailed(Lang);
				return;
			}
			castNote = UiText.SlowCompleted(held.What, Lang);
			if (held.SpellId is not { } id || StatsOf(t)?.Sheet?.Casting?.SelectMany(c => c.Spells).FirstOrDefault(s => s.Id == id) is not { } spell)
			{
				return;
			}
			var meta = (held.Meta ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
			castMeta[t.Id] = meta.ToHashSet();
			twin = meta.Contains("twinned") ? new Twin(t.Id, null) : null;
			var detail = await SpellService.GetSpellDetailAsync(id, Lang);
			if (spell.Concentration && t.CharacterId is not null)
			{
				await ChangeCharacterAsync(t, (sheet, _) => sheet.Concentration = id);
			}
			await TakeSpellRiskAsync(t, spell, detail?.Ruleset);
			await StartSpellTimerAsync(t, spell, detail?.Duration, meta.Contains("extended"));
			UncoverMap();
			await CastEffectAsync(t, spell, held.Level, detail, meta, OptionsOf(t));
			await RefreshAsync();
		}

		// ===== The monsters that call others =====

		//	A drow that calls a demon: the coin tells whether it answers, then it is placed; a failure can hurt the caller
		private async Task CallDemonAsync(MapTokenDto t, SummonOption creature, int chance, string? backlash)
		{
			if (busy || summoning is not null)
			{
				return;
			}
			castNote = null;
			UncoverMap();
			if (chance < 100)
			{
				var hurt = backlash is null ? null : RollTotal(backlash);
				var (broken, calm) = UiText.DemonTold(hurt?.ToString(System.Globalization.CultureInfo.InvariantCulture), Lang);
				var outcome = RiskRolls.Percent($"{t.Label}: {UiText.DemonCall(Lang)}", 100 - chance, broken, calm, Lang);
				await ShowRiskAsync(outcome.Result!, null);
				if (outcome.Face == CoinFace.Chaos)
				{
					castNote = broken;
					if (hurt is > 0)
					{
						hpAmount = hurt;
						await HealAsync(t, -1);
					}
					StateHasChanged();
					return;
				}
			}
			await StartSummonAsync(t, new SummonPlan(60, false, new[] { creature }), UiText.DemonCall(Lang), RulesetVersion.Dnd5e_2014);
		}

		//	The creatures a monster can call, with their names in the reader's language
		private List<(SummonOption Creature, int Chance, string Name)> CallsOf(MapTokenDto t)
		{
			if (!CanMoveIt(t) || SummonRules.OfMonster(t.MonsterId) is not { } call)
			{
				return new();
			}
			if (summonIndex is null)
			{
				_ = LoadCallNamesAsync();
				return new();
			}
			return call.Creatures.Select(c => (c.Creature, c.Chance,
				summonIndex.FirstOrDefault(m => m.Id == RealmForge.Shared.Text.SrdIds.Of(RulesetVersion.Dnd5e_2014, "monster", c.Creature.MonsterKey!))?.Name ?? string.Empty))
				.Where(c => c.Item3.Length > 0).ToList();
		}

		private bool callNamesAsked;

		private async Task LoadCallNamesAsync()
		{
			if (callNamesAsked)
			{
				return;
			}
			callNamesAsked = true;
			await LoadSummonIndexAsync();
			await InvokeAsync(StateHasChanged);
		}

		private bool CanMoveIt(MapTokenDto t) => RunsTheTable || t.Controlled;
	}
}
