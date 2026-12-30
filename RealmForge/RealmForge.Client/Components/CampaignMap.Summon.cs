using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;
using RealmForge.Shared.Text;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	What spells and magic items call at the table: the creature is chosen when there is more than one, then the cells it
	///	can stand on light up and a click puts it there; with a single free cell it goes there by itself. What was called
	///	with a spell leaves when its caster lets go of it.
	///	</summary>
	public partial class CampaignMap
	{
		///	<summary>One thing to call: a monster of the compendium, or something only the spell describes.</summary>
		private sealed record SummonChoice(string Name, string Detail, Guid? MonsterId, int Size, string Count, int? ArmorClass, int? HitPoints, bool Thing);

		///	<summary>
		///	A call in progress: who calls, with what, how far, the choices, then the cells taken so far. Then: what the spell
		///	does once they are placed, told the first cell taken.
		///	</summary>
		private sealed class Summoning
		{
			public required Guid CallerId { get; init; }
			public required string With { get; init; }
			public required int Cells { get; init; }
			public required bool SharesTurn { get; init; }
			public bool Stays { get; init; }

			//	From a magic item: with no room for what it calls, it is not used
			public bool Item { get; init; }
			public required List<SummonChoice> Choices { get; init; }
			public Func<(int Col, int Row)?, Task>? Then { get; init; }

			//	The one chosen, how many come, where they go and where the next can
			public SummonChoice? Chosen { get; set; }
			public int Count { get; set; }
			public List<(int Col, int Row)> Placed { get; } = new();
			public List<(int Col, int Row)> Free { get; set; } = new();
		}

		private Summoning? summoning;
		private int summonPick;

		//	The compendium creatures a plan can bring, in the caller's edition when it has them, else in the other
		private async Task<List<SummonChoice>> ChoicesAsync(SummonPlan plan, RulesetVersion ruleset)
		{
			if (plan.Types is not null || plan.Options.Any(o => o.MonsterKey is not null))
			{
				await LoadSummonIndexAsync();
			}
			var index = summonIndex ?? new();
			var editions = new[] { ruleset, ruleset == RulesetVersion.Dnd5e_2014 ? RulesetVersion.Dnd5e_2024 : RulesetVersion.Dnd5e_2014 };
			var byId = index.GroupBy(m => m.Id).ToDictionary(g => g.Key, g => g.First());
			var list = new List<SummonChoice>();
			foreach (var option in plan.Options)
			{
				if (option.MonsterKey is not { } key)
				{
					list.Add(new SummonChoice(option.Name(Lang), string.Empty, null, option.Size, option.Count, option.ArmorClass, option.HitPoints, option.Thing));
				}
				else if (editions.Select(e => byId.GetValueOrDefault(SrdIds.Of(e, "monster", key))).FirstOrDefault(m => m is not null) is { } monster)
				{
					list.Add(Creature(monster, option.Count));
				}
			}
			if (plan.Types is { } types)
			{
				var fitting = index.Where(m => !m.IsNpc && types.Contains(m.Type) && SummonRules.CountOf(plan, m.ChallengeRating) > 0).ToList();
				var edition = editions.FirstOrDefault(e => fitting.Any(m => m.Ruleset == e));
				list.AddRange(fitting.Where(m => m.Ruleset == edition).OrderBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase)
					.Select(m => Creature(m, SummonRules.CountOf(plan, m.ChallengeRating).ToString(System.Globalization.CultureInfo.InvariantCulture))));
			}
			return list;

			SummonChoice Creature(MonsterResponseDto m, string count) =>
				new(m.Name, UiText.VttSummonRating(m.ChallengeRating, Lang), m.Id, Math.Clamp((int)m.Size - 2, 1, MapRules.MaxTokenSize), count, null, null, false);
		}

		//	A spell that calls something: true when the call started (the rest of the spell waits for it)
		private async Task<bool> SummonWithSpellAsync(MapTokenDto caster, SheetSpell spell, SpellDetailResponseDto detail, int level, Func<(int Col, int Row)?, Task>? then)
		{
			if (SummonRules.OfSpell(spell.Key, detail.Ruleset, Math.Max(level, spell.Level)) is not { } plan)
			{
				return false;
			}
			if (PlayersStopped)
			{
				castNote = UiText.VttCastLocked(spell.Name, Lang);
				StateHasChanged();
				return true;
			}
			//	The same spell cast again: what it had called before leaves
			if (!plan.Stays)
			{
				await DismissCalledAsync(caster, spell.Name);
			}
			//	A creature acts by itself; a floating weapon or a sphere of fire goes on with its attack or its area
			return await StartSummonAsync(caster, plan, spell.Name, detail.Ruleset, plan.OnlyThings ? then : null);
		}

		private async Task<bool> StartSummonAsync(MapTokenDto caller, SummonPlan plan, string with, RulesetVersion ruleset, Func<(int Col, int Row)?, Task>? then = null, bool item = false)
		{
			var choices = await ChoicesAsync(plan, ruleset);
			if (choices.Count == 0)
			{
				return false;
			}
			if (plan.Random)
			{
				//	The bag decides
				choices = new() { choices[DiceRandom.Roll(choices.Count) - 1] };
			}
			CloseToolbar();
			UncoverMap();
			summonPick = 0;
			summoning = new Summoning
			{
				CallerId = caller.Id, With = with, Cells = TableCombat.FeetToCells(plan.Range), SharesTurn = plan.SharesTurn, Stays = plan.Stays, Item = item, Choices = choices, Then = then
			};
			if (choices.Count == 1)
			{
				await ChooseSummonAsync(choices[0]);
			}
			StateHasChanged();
			return true;
		}

		//	The creature chosen: how many come ("2d4+2" is rolled), then where
		private async Task ChooseSummonAsync(SummonChoice choice)
		{
			if (summoning is not { } call)
			{
				return;
			}
			call.Chosen = choice;
			call.Count = Math.Clamp(int.TryParse(choice.Count, out var fixedCount) ? fixedCount : RollTotal(choice.Count) ?? 1, 1, SummonRules.Most);
			call.Placed.Clear();
			await NextPlaceAsync();
		}

		private void FindPlaces(Summoning call)
		{
			if (map is null || call.Chosen is not { } chosen || tokens.FirstOrDefault(t => t.Id == call.CallerId) is not { } caller)
			{
				call.Free = new();
				return;
			}
			var size = gridType == GridType.Square ? chosen.Size : 1;
			var taken = tokens.Where(t => t.Kind != TokenKind.Prop).SelectMany(Covered)
				.Concat(call.Placed.SelectMany(p => MapTerrain.Footprint(gridType, p.Col, p.Row, size))).ToHashSet();
			call.Free = SummonRules.Places(gridType, grid, offsetX, offsetY, map.Width, map.Height, (caller.X, caller.Y, caller.Size), call.Cells, size,
				terrainCells, ClosedDoors().ToHashSet(), taken);
			//	For a player, not under the fog; under dynamic vision, only where the players see
			if (fogEnabled && !RunsTheTable)
			{
				call.Free.RemoveAll(p =>
				{
					var (x, y) = MapGeometry.Center(gridType, grid, offsetX, offsetY, p.Col, p.Row, size);
					return MapFog.Covered(fog, x, y);
				});
			}
			if (VisionShown)
			{
				call.Free.RemoveAll(p => !MapTerrain.Footprint(gridType, p.Col, p.Row, size).Any(c => visionBright!.Contains(c) || visionDim!.Contains(c)));
			}
		}

		//	The next one: placed by itself when it has a single cell to go to, or from
		//	a phone used as a controller, which has no map; none left, they come
		private async Task NextPlaceAsync()
		{
			while (summoning is { Chosen: not null } call)
			{
				if (call.Placed.Count >= call.Count)
				{
					await FinishSummonAsync();
					return;
				}
				FindPlaces(call);
				if (call.Free.Count == 0)
				{
					if (call.Placed.Count == 0)
					{
						summoning = null;
						await SetToolAsync("select");
						castNote = UiText.VttSummonNoRoom(call.With, Lang);
						StateHasChanged();
						if (!call.Item)
						{
							await RunThenAsync(call);
						}
						return;
					}
					//	No room for the others: the ones placed come
					await FinishSummonAsync();
					return;
				}
				if (call.Free.Count > 1 && !ControllerShown)
				{
					if (tool != "summon")
					{
						await SetToolAsync("summon");
					}
					StateHasChanged();
					return;
				}
				call.Placed.Add(call.Free[0]);
			}
		}

		//	A click on the map while placing: the free cell under the pointer
		[JSInvokable]
		public async Task SummonAt(double x, double y)
		{
			if (busy || summoning is not { Chosen: { } chosen } call)
			{
				return;
			}
			var size = gridType == GridType.Square ? chosen.Size : 1;
			var under = MapGeometry.Nearest(gridType, grid, offsetX, offsetY, x, y);
			//	A big creature: the cell clicked can be any of those it covers, the one closest to its middle first
			var place = call.Free.Where(c => MapTerrain.Footprint(gridType, c.Col, c.Row, size).Contains(under))
				.OrderBy(c =>
				{
					var (cx, cy) = MapGeometry.Center(gridType, grid, offsetX, offsetY, c.Col, c.Row, size);
					return Math.Pow(cx - x, 2) + Math.Pow(cy - y, 2);
				})
				.Select(c => ((int Col, int Row)?)c).FirstOrDefault();
			if (place is not { } cell)
			{
				return;
			}
			call.Placed.Add(cell);
			await NextPlaceAsync();
		}

		//	The others as near as they can be
		private async Task PlaceOthersAsync()
		{
			if (summoning is not { } call)
			{
				return;
			}
			while (call.Placed.Count < call.Count)
			{
				FindPlaces(call);
				if (call.Free.Count == 0)
				{
					break;
				}
				call.Placed.Add(call.Free[0]);
			}
			await FinishSummonAsync();
		}

		private async Task FinishSummonAsync()
		{
			if (map is null || summoning is not { Chosen: { } chosen } call)
			{
				return;
			}
			summoning = null;
			await SetToolAsync("select");
			busy = true;
			localEdits++;
			var (called, error) = await Campaigns.SummonAsync(CampaignId, map.Id, call.CallerId, new SummonDto
			{
				MonsterId = chosen.MonsterId, Label = chosen.Name, Places = call.Placed.Select(p => new CellDto { X = p.Col, Y = p.Row }).ToList(),
				Size = chosen.Size, ArmorClass = chosen.ArmorClass, HitPoints = chosen.HitPoints, Thing = chosen.Thing, ShareTurn = call.SharesTurn, With = call.Stays ? null : call.With
			});
			busy = false;
			castNote = called is null
				? (string.IsNullOrEmpty(error) ? UiText.MapSaveFailed(Lang) : error)
				: UiText.VttSummonDone(chosen.Name, called.Count, call.Count, Lang);
			await RefreshAsync();
			StateHasChanged();
			await RunThenAsync(call);
		}

		private static Task RunThenAsync(Summoning call) => call.Then?.Invoke(call.Placed.Count > 0 ? call.Placed[0] : null) ?? Task.CompletedTask;

		//	Nothing comes (the spell stays cast); the ones already placed do
		private async Task StopSummonAsync()
		{
			if (summoning is not { } call)
			{
				return;
			}
			if (call.Placed.Count > 0)
			{
				await FinishSummonAsync();
				return;
			}
			summoning = null;
			await SetToolAsync("select");
			StateHasChanged();
		}

		//	What a caster had called with a spell leaves the map
		private async Task DismissCalledAsync(MapTokenDto caster, string? with)
		{
			if (map is null || string.IsNullOrEmpty(with))
			{
				return;
			}
			foreach (var old in tokens.Where(k => k.SummonedBy == caster.Id && string.Equals(k.SummonedWith, with, StringComparison.OrdinalIgnoreCase)).ToList())
			{
				localEdits++;
				await Campaigns.DismissAsync(CampaignId, map.Id, old.Id);
				tokens.RemoveAll(k => k.Id == old.Id);
			}
		}

		// ===== Magic items =====

		//	A figurine, a horn, a bag: what it calls, then its risk, and the item gone when it is spent
		private async Task SummonWithItemAsync(MapTokenDto t, InventoryItem item)
		{
			if (busy || SummonRules.OfItem(item.Magic?.Template) is not { } plan)
			{
				return;
			}
			castNote = null;
			var name = item.Name ?? UiText.VttSummon(Lang);
			await StartSummonAsync(t, plan, name, RulesetVersion.Dnd5e_2014, _ => AfterItemAsync(t, item, name, plan.Consumes), item: true);
		}

		private async Task AfterItemAsync(MapTokenDto t, InventoryItem item, string name, bool consumed)
		{
			var results = new List<DiceRollResult>();
			var risks = ItemRiskRules.At(item, ItemRiskMoment.Use).ToList();
			if (risks.Count > 0 || consumed)
			{
				await ChangeCharacterAsync(t, (sheet, _) =>
				{
					if (sheet.Inventory.FirstOrDefault(i => i.Id == item.Id) is not { } mine)
					{
						return;
					}
					foreach (var risk in risks)
					{
						var (face, result) = RiskRolls.Roll(sheet, mine, risk, name, Lang);
						if (result is not null)
						{
							results.Add(face == CoinFace.Chaos && risk.Effect != ItemRiskEffect.None ? result with { Note = $"{result.Note} · {UiText.RiskOnSheet(Lang)}" } : result);
						}
					}
					if (consumed)
					{
						ItemRiskRules.Apply(sheet, mine, ItemRiskEffect.Destroyed);
					}
				});
				InvalidateStats(StatsKey(t));
				_ = LoadStatsAsync(t);
			}
			foreach (var result in results)
			{
				await ShowRiskAsync(result, t.CharacterId!.Value);
			}
		}

		//	The coin of a risk: in the log of the table and on this screen
		private async Task ShowRiskAsync(DiceRollResult result, Guid? characterId)
		{
			var (logged, _) = await Campaigns.RollAsync(CampaignId, RiskRolls.ToDto(result, characterId));
			if (logged is not null)
			{
				rollLog?.Add(logged);
			}
			if (tray is not null)
			{
				await tray.ShowAsync(result);
			}
		}
	}
}
