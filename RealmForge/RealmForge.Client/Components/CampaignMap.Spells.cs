using System.Text.RegularExpressions;
using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	Spells at the table: cast from the quick sheet with the part of the turn they take (an action, a bonus action, a
	///	reaction: the server keeps the rules of spells in a turn), the slot spent, Metamagic paid with Sorcery Points; an
	///	area placed on the map or a target aimed at; a character's spell or attack confirmed before it is made; the saving
	///	throws a spell asks for waiting on every screen until each target has rolled.
	///	</summary>
	public partial class CampaignMap
	{
		// ===== Choosing and casting =====

		///	<summary>A spell offered to a token in the cast menu, and whether casting it spends a spell slot.</summary>
		private sealed record CastChoice(Guid TokenId, SheetSpell Spell, bool UsesSlots);

		///	<summary>
		///	What a spell is, for what changes it (Potent Cantrip, Empowered Evocation, Agonizing Blast)
		///	</summary>
		private sealed record SpellInfo(int Level, bool Evocation, string? Key, Guid? Id = null);

		///	<summary>
		///	What an area spell asks of the creatures in it: the save, the damage, half on a success
		///	</summary>
		private sealed record SpellEffect(int Ability, int Dc, string? Damage, string? DamageType, bool Half);

		///	<summary>
		///	The area being placed: the caster, the spell, its shape, what it asks of those in it
		///	</summary>
		private sealed record Placing(Guid CasterId, string Spell, SpellArea Area, SpellEffect? Effect = null, SpellInfo? Info = null);

		private CastChoice? castChoice;
		private Placing? placing;
		private string? castNote;

		//	Metamagic chosen before casting (it changes the casting: Quickened, Distant), "ready" to ready it instead
		private readonly HashSet<string> preMeta = new();
		private string readyTrigger = string.Empty;

		private void ChooseCast(MapTokenDto t, SheetSpell spell, bool usesSlots)
		{
			castChoice = castChoice?.Spell.Id == spell.Id && castChoice.TokenId == t.Id ? null : new CastChoice(t.Id, spell, usesSlots);
			castNote = null;
			preMeta.Clear();
		}

		private void TogglePreMeta(string option)
		{
			if (preMeta.Remove(option))
			{
				return;
			}
			//	One Metamagic option a spell: another one chosen takes the place of the first (Empowered and Seeking add up)
			if (option is not ("ready" or "apotheosis") && castChoice is { } choice && tokens.FirstOrDefault(k => k.Id == choice.TokenId) is { } caster
				&& !OptionsOf(caster).Stacks(option))
			{
				preMeta.RemoveWhere(o => o is not ("ready" or "apotheosis") && !OptionsOf(caster).Stacks(o));
			}
			preMeta.Add(option);
		}

		//	The Metamagic used in the casting of each caster's last spell (the confirmation keeps to one option a spell)
		private readonly Dictionary<Guid, HashSet<string>> castMeta = new();

		//	Arcane Apotheosis: the turn (token, round) its free option was used; the caster it waits for when chosen
		private readonly HashSet<(Guid Token, int Round)> apotheosisUsed = new();
		private Guid? apotheosisFor;

		private int RoundNow => combat?.Round ?? 0;

		private bool ApotheosisReady(MapTokenDto t) => OptionsOf(t).Apotheosis && !apotheosisUsed.Contains((t.Id, RoundNow));

		//	What options cost a caster on a spell of a level, the dearest one free with Arcane Apotheosis
		private int MetaCost(MapTokenDto t, IEnumerable<string> meta, int spellLevel, bool free)
		{
			var costs = meta.Where(o => o is not ("ready" or "apotheosis")).Select(o => OptionsOf(t).Cost(o, spellLevel)).ToList();
			return costs.Sum() - (free && costs.Count > 0 ? costs.Max() : 0);
		}

		///	<summary>
		///	Twinned Spell: the second target it waits for (the caster, the first target chosen)
		///	</summary>
		private sealed record Twin(Guid CasterId, Guid? First);
		private Twin? twin;

		//	The slots that can cast it: its level or higher with one left, the pact slots of a high enough level
		private List<(int Level, int Left, bool Pact)> CastSlots(MapTokenDto t, SheetSpell spell)
		{
			var list = new List<(int, int, bool)>();
			if (StatsOf(t)?.Slots is not { } slots)
			{
				return list;
			}
			for (var level = Math.Max(1, spell.Level); level <= 9; level++)
			{
				if (slots.Left[level - 1] > 0)
				{
					list.Add((level, slots.Left[level - 1], false));
				}
			}
			if (slots.PactLeft > 0 && slots.PactLevel >= spell.Level)
			{
				list.Add((slots.PactLevel, slots.PactLeft, true));
			}
			return list;
		}

		// ----- Sorcery Points and the options of a caster -----

		private CastingOptions OptionsOf(MapTokenDto t) => StatsOf(t)?.Casting ?? CastingOptions.None;

		private int PointsLeft(MapTokenDto t)
		{
			var stats = StatsOf(t);
			if (OptionsOf(t).PointsKey is not { } key || stats?.Resources?.FirstOrDefault(r => r.Key == key) is not { } resource)
			{
				return 0;
			}
			return Math.Max(0, resource.Maximum - (stats.Spent?.GetValueOrDefault(key) ?? 0));
		}

		//	Sorcery Points spent on the sheet; false when there are not enough
		private async Task<bool> SpendPointsAsync(MapTokenDto t, int cost)
		{
			if (cost <= 0)
			{
				return true;
			}
			if (OptionsOf(t).PointsKey is not { } key || PointsLeft(t) < cost)
			{
				castNote = UiText.VttMetamagicNoPoints(Lang);
				return false;
			}
			var ok = false;
			await ChangeCharacterAsync(t, (sheet, _) =>
			{
				var max = StatsOf(t)?.Resources?.FirstOrDefault(r => r.Key == key)?.Maximum ?? 0;
				var used = sheet.ResourceUses.GetValueOrDefault(key);
				if (max - used >= cost)
				{
					sheet.ResourceUses[key] = used + cost;
					ok = true;
				}
			});
			if (!ok)
			{
				castNote = UiText.VttMetamagicNoPoints(Lang);
			}
			return ok;
		}

		//	The part of the turn a spell takes, from its casting time ("1 azione bonus", "1 bonus action", "1 reazione")
		private static string PartOf(string? castingTime)
		{
			var text = (castingTime ?? string.Empty).ToLowerInvariant();
			return text.Contains("bonus") ? "bonus" : text.Contains("reaz") || text.Contains("reaction") ? "reaction"
				: text.Contains("azion") || text.Contains("action") ? "action" : "other";
		}

		//	Whether a success on the save halves the damage ("half as much damage", "la metà di quei danni")
		private static bool HalfOnSave(string? description) =>
			Regex.IsMatch(description ?? string.Empty, @"half\s+as\s+much|metà\s+(?:di\s+quei\s+|dei\s+)?danni|dimezza", RegexOptions.IgnoreCase);

		//	The damage with what the caster adds to it: Empowered Evocation (an evocation of a wizard), Agonizing Blast
		private static string? DamageWith(string? damage, CastingOptions options, SpellInfo? info)
		{
			if (string.IsNullOrEmpty(damage) || info is null)
			{
				return damage;
			}
			var extra = (info.Evocation && options.EmpoweredEvocation > 0 ? options.EmpoweredEvocation : 0)
				+ (info.Key == "eldritch-blast" ? options.AgonizingBlast : 0);
			return extra > 0 ? $"{damage}+{extra}" : damage;
		}

		///	<summary>
		///	Cast: the part of the turn it takes is checked and marked (in a fight, on its own turn), the slot and the
		///	Metamagic chosen spent, then its area is placed or its target aimed at
		///	A spell with concentration cast while the caster already holds one: asked first (the other one ends)
		///	</summary>
		private sealed record ConcentrationAsk(MapTokenDto Token, SheetSpell Spell, int Level, bool Pact, string? Previous);

		private ConcentrationAsk? concentrationAsk;
		private bool concentrationConfirmed;

		private async Task ConfirmConcentrationAsync()
		{
			if (concentrationAsk is not { } ask)
			{
				return;
			}
			concentrationAsk = null;
			concentrationConfirmed = true;
			try
			{
				//	The aura of the spell let go goes with it
				if (ask.Previous is { } previous && ask.Token.Aura is { } aura && string.Equals(aura.Name, previous, StringComparison.OrdinalIgnoreCase) && map is not null)
				{
					await Campaigns.SaveAuraAsync(CampaignId, map.Id, ask.Token.Id, new SaveAuraDto { Radius = 0 });
				}
				await CastAsync(ask.Token, ask.Spell, ask.Level, ask.Pact);
			}
			finally
			{
				concentrationConfirmed = false;
			}
		}

		//	The name of the spell a character's token holds with concentration (its sheet, when read)
		private string? ConcentrationOf(MapTokenDto t) =>
			t.CharacterId is { } id && charVitals.TryGetValue(id, out var vitals) && vitals.Concentration is { } spellId
				? contexts.GetValueOrDefault(id)?.Spells.FirstOrDefault(s => s.Id == spellId)?.Name
				: null;

		// ----- The components of a spell -----

		///	<summary>
		///	A casting stopped by its components: why, and what the master can force (Meta: the options chosen)
		///	</summary>
		private sealed record ComponentStop(MapTokenDto Token, SheetSpell Spell, int Level, bool Pact, HashSet<string> Meta, bool Apotheosis, string Reason,
			string? Material = null, bool Consumed = false, List<(Guid Id, string Name)>? Items = null);

		private ComponentStop? componentStop;
		private Guid? componentItem;
		private bool componentsConfirmed;

		//	True when the casting waits: refused (the reason said, a master may force it) or asking for a costly component
		private async Task<bool> ComponentsAsync(MapTokenDto t, SheetSpell spell, int level, bool pact, SpellDetailResponseDto? detail, HashSet<string> meta, bool apotheosis)
		{
			componentStop = null;
			componentItem = null;
			if (t.Conditions?.FirstOrDefault(EncounterRules.Incapacitating.Contains) is { } down)
			{
				componentStop = new(t, spell, level, pact, meta, apotheosis, UiText.VttCastDown(t.Label, UiText.ConditionName(down, Lang), Lang));
				return true;
			}
			//	Inside the area of a Silence spell: no verbal components (Subtle Spell does without them)
			if (detail is { Verbal: true } && !meta.Contains("subtle") && SilenceAround(t) is { } silence)
			{
				componentStop = new(t, spell, level, pact, meta, apotheosis, UiText.VttCastSilenced(t.Label, silence, Lang));
				return true;
			}
			if (detail is null || t.CharacterId is not { } id || (!detail.Somatic && !detail.Material))
			{
				return false;
			}
			if (await ComputeCharacterAsync(id) is not { } loaded)
			{
				return false;
			}
			var context = contexts.GetValueOrDefault(id);
			ContextItem? Lookup(InventoryItem item) => item.EquipmentId is { } eid ? context?.Items.FirstOrDefault(x => x.Id == eid) : null;
			var inventory = loaded.Character.Sheet.Inventory;
			var kit = SpellComponents.KitOf(loaded.Computed, inventory, Lookup);
			var problem = SpellComponents.Check(detail.Somatic, detail.Material, detail.MaterialComponent, meta.Contains("subtle"), kit);
			if (problem != SpellComponents.Problem.None)
			{
				var reason = problem == SpellComponents.Problem.NoHand ? UiText.VttCastNoHand(Lang) : UiText.VttCastNoFocus(Lang);
				componentStop = new(t, spell, level, pact, meta, apotheosis, reason);
				return true;
			}
			//	A component with a price: the caster says which item of its pack it is (spent when the spell consumes it)
			if (detail.Material && SpellComponents.Price(detail.MaterialComponent) is not null)
			{
				var items = inventory.Where(i => i.Quantity > 0)
					.Select(i => (i.Id, Name: Lookup(i)?.Name ?? i.Name ?? string.Empty))
					.Where(x => x.Name.Length > 0)
					.OrderBy(x => x.Name)
					.ToList();
				componentStop = new(t, spell, level, pact, meta, apotheosis, UiText.VttCastMaterial(detail.MaterialComponent!, Lang),
					detail.MaterialComponent, SpellComponents.Consumed(detail.MaterialComponent), items);
				return true;
			}
			return false;
		}

		//	The Silence spell whose area covers a token (its name), placed at the table as a spell area
		private string? SilenceAround(MapTokenDto t)
		{
			if (map is null)
			{
				return null;
			}
			foreach (var s in shapes.Where(s => MapRules.IsArea(s.Kind) && s.Points.Count >= 4 && s.Text is { } name && Regex.IsMatch(name, @"\b(silence|silenzio)\b", RegexOptions.IgnoreCase)))
			{
				var cells = MapAreas.Cells(gridType, grid, offsetX, offsetY, s.Kind, s.Points[0], s.Points[1], s.Points[2], s.Points[3], s.Size, map.Width, map.Height).ToHashSet();
				if (Covered(t).Any(cells.Contains))
				{
					return s.Text;
				}
			}
			return null;
		}

		//	Cast all the same: a costly component confirmed (and spent when consumed), or the master's call over a refusal
		private async Task ConfirmComponentsAsync()
		{
			if (componentStop is not { } stop)
			{
				return;
			}
			componentStop = null;
			if (stop.Consumed && componentItem is { } itemId)
			{
				await ChangeCharacterAsync(stop.Token, (sheet, _) =>
				{
					if (sheet.Inventory.FirstOrDefault(i => i.Id == itemId) is { } item)
					{
						item.Quantity--;
						if (item.Quantity <= 0)
						{
							sheet.Inventory.Remove(item);
						}
					}
				});
			}
			componentItem = null;
			preMeta.Clear();
			preMeta.UnionWith(stop.Meta);
			if (stop.Apotheosis)
			{
				preMeta.Add("apotheosis");
			}
			componentsConfirmed = true;
			try
			{
				await CastAsync(stop.Token, stop.Spell, stop.Level, stop.Pact);
			}
			finally
			{
				componentsConfirmed = false;
			}
		}

		private void PickComponentItem(Microsoft.AspNetCore.Components.ChangeEventArgs e) => componentItem = Guid.TryParse(e.Value?.ToString(), out var id) ? id : null;

		private async Task CastAsync(MapTokenDto t, SheetSpell spell, int level, bool pact)
		{
			//	Already concentrating on another spell: the player confirms that it ends
			if ((spell.Concentration || preMeta.Contains("ready")) && !concentrationConfirmed
				&& t.Conditions?.Contains(EncounterRules.Concentrating) == true && ConcentrationOf(t) is var previous
				&& !string.Equals(previous, spell.Name, StringComparison.OrdinalIgnoreCase))
			{
				castChoice = null;
				concentrationAsk = new ConcentrationAsk(t, spell, level, pact, previous);
				UncoverMap();
				return;
			}

			//	Wish, after a stress that took it away
			if (spell.Key == "wish" && t.CharacterId is { } wisher && await ComputeCharacterAsync(wisher) is { } wishing && SpellRiskRules.Lost(wishing.Character.Sheet, spell.Key))
			{
				castChoice = null;
				castNote = UiText.WishLost(Lang);
				return;
			}

			//	Readied (in a fight, on its own turn): the slot spent now, the effect when the trigger comes
			var ready = preMeta.Contains("ready") && TurnOf(t) is not null && IsTurnOf(t);
			var trigger = readyTrigger.Trim();
			if (ready && trigger.Length == 0)
			{
				castNote = UiText.VttReadyNeedsTrigger(Lang);
				return;
			}
			castChoice = null;
			riskAsk = null;
			CancelAim();
			var detail = await SpellService.GetSpellDetailAsync(spell.Id, Lang);
			var options = OptionsOf(t);
			var meta = preMeta.Where(options.Has).ToHashSet();
			var apotheosis = preMeta.Contains("apotheosis");
			preMeta.Clear();

			//	What the casting asks: not incapacitated, a hand for the gestures, a focus or the components themselves
			if (!componentsConfirmed && await ComponentsAsync(t, spell, level, pact, detail, meta, apotheosis))
			{
				UncoverMap();
				StateHasChanged();
				return;
			}
			var part = PartOf(detail?.CastingTime);
			if (meta.Contains("quickened") && part == "action")
			{
				part = "bonus";
			}
			else
			{
				meta.Remove("quickened");
			}
			//	Twinned Spell only on a spell with one target that is not the caster (no area)
			if (meta.Contains("twinned") && (detail is null || TableCombat.AreaOf(detail.Range, detail.Description) is not null
				|| TableCombat.TargetOf(detail.Range, detail.Description, detail.HigherLevels, spell.Level, Math.Max(level, spell.Level), spell.CasterLevel) is null
				|| Regex.IsMatch(detail.Range ?? string.Empty, @"\b(self|personale|incantatore)\b", RegexOptions.IgnoreCase)))
			{
				castNote = UiText.VttTwinnedNo(Lang);
				return;
			}
			var free = apotheosis || apotheosisFor == t.Id;
			free = free && ApotheosisReady(t);
			var cost = MetaCost(t, meta, spell.Level, free && meta.Count > 0);
			if (cost > PointsLeft(t))
			{
				castNote = UiText.VttMetamagicNoPoints(Lang);
				return;
			}
			apotheosisFor = free && meta.Count == 0 ? t.Id : null;
			if (free && meta.Count > 0)
			{
				apotheosisUsed.Add((t.Id, RoundNow));
			}
			castMeta[t.Id] = meta.ToHashSet();
			twin = meta.Contains("twinned") ? new Twin(t.Id, null) : null;

			//	In a fight: the action, bonus action or reaction it takes (refused when already used, or when the spells of
			//	the turn do not allow it)
			if (TurnOf(t) is not null && (part != "other" || ready) && map is not null)
			{
				busy = true;
				localEdits++;
				var turnAction = ready
					? new TurnActionDto { Kind = "ready", Trigger = trigger.Length > 120 ? trigger[..120] : trigger, What = spell.Name.Length > 60 ? spell.Name[..60] : spell.Name, SpellId = spell.Id, Level = Math.Max(level, spell.Level) }
					: new TurnActionDto { Kind = "cast", Wield = part, Level = spell.Level };
				var (_, refused) = await Campaigns.TurnActionAsync(CampaignId, map.Id, t.Id, turnAction, Lang);
				busy = false;
				if (refused is not null)
				{
					castNote = refused.Length > 0 ? refused : UiText.MapSaveFailed(Lang);
					return;
				}
			}

			//	Slowed (2024): a spell with gestures can fail, its slot spent all the same
			var failed = detail is { Somatic: true } && !meta.Contains("subtle") && t.Timers?.Any(x => x.SpellId == SpellRiskRules.SlowId(RulesetVersion.Dnd5e_2024)) == true;
			if (failed)
			{
				var (fails, works) = UiText.SlowTold(Lang);
				var slow = RiskRolls.Percent($"{t.Label}: {spell.Name}", SpellRiskRules.SlowChance, fails, works, Lang);
				await ShowRiskAsync(slow.Result!, t.CharacterId);
				failed = slow.Face == CoinFace.Chaos;
			}
			//	Slowed (2014): a spell cast with the action can slip to the next turn, its slot spent now
			var delayed = false;
			if (!failed && !ready && part == "action" && TurnOf(t) is not null && t.Timers?.Any(x => x.SpellId == SpellRiskRules.SlowId(RulesetVersion.Dnd5e_2014)) == true)
			{
				var slip = RiskRolls.Delay($"{t.Label}: {spell.Name}", Lang);
				await ShowRiskAsync(slip.Result!, t.CharacterId);
				delayed = slip.Face == CoinFace.Chaos;
			}

			if (spell.Level > 0 && level > 0)
			{
				var ok = true;
				await ChangeCharacterAsync(t, (sheet, computed) =>
				{
					if (pact)
					{
						if (sheet.SpentPactSlots >= computed.PactSlots)
						{
							ok = false;
							return;
						}
						sheet.SpentPactSlots++;
					}
					else
					{
						while (sheet.SpentSlots.Count < 9)
						{
							sheet.SpentSlots.Add(0);
						}
						if (sheet.SpentSlots[level - 1] >= computed.SpellSlots[level - 1])
						{
							ok = false;
							return;
						}
						sheet.SpentSlots[level - 1]++;
					}
					//	A readied spell is held with concentration until it is let go
					if ((spell.Concentration || ready) && !failed && !delayed)
					{
						sheet.Concentration = spell.Id;
					}
				});
				if (!ok)
				{
					castNote = UiText.VttCastNoSlot(Lang);
					return;
				}
			}
			else if ((spell.Concentration || ready) && !failed && !delayed && t.CharacterId is not null)
			{
				await ChangeCharacterAsync(t, (sheet, _) => sheet.Concentration = spell.Id);
			}
			if (cost > 0 && !await SpendPointsAsync(t, cost))
			{
				return;
			}
			var used = meta.Count > 0 ? string.Join(", ", meta.Select(m => UiText.VttMetamagicName(m, Lang))) : null;
			castNote = UiText.VttCastDone(spell.Name, level > 0 ? pact ? UiText.CastPact(level, Lang) : UiText.CastSlot(level, Lang) : null, Lang)
				+ (used is null ? string.Empty : $" · {used}")
				+ (meta.Contains("extended") ? $" · {UiText.VttExtendedDone(detail?.Duration, Lang)}" : string.Empty)
				+ (meta.Contains("subtle") ? $" · {UiText.VttSubtleDone(Lang)}" : string.Empty);
			InvalidateStats(StatsKey(t));
			_ = LoadStatsAsync(t);
			if (failed)
			{
				readyTrigger = string.Empty;
				castNote = UiText.SlowFailed(spell.Name, Lang);
				UncoverMap();
				await RefreshAsync();
				return;
			}
			if (delayed)
			{
				await HoldBackAsync(t, spell, level, meta);
				return;
			}
			if (ready)
			{
				readyTrigger = string.Empty;
				castNote = UiText.VttReadied(spell.Name, trigger, Lang);
				await RefreshAsync();
				return;
			}
			await TakeSpellRiskAsync(t, spell, detail?.Ruleset);
			//	A spell that lasts some rounds (or a minute or two) counts them on its caster's turn
			await StartSpellTimerAsync(t, spell, detail?.Duration, meta.Contains("extended"));
			await CastEffectAsync(t, spell, level, detail, meta, options);
		}

		//	What a spell does once cast (or let go when readied): its area placed, or its target aimed at
		private async Task CastEffectAsync(MapTokenDto t, SheetSpell spell, int level, SpellDetailResponseDto? detail, HashSet<string> meta, CastingOptions options, bool placedSummons = false, (int Col, int Row)? summonedAt = null)
		{
			//	Its area, read from the range and the description; without one, the target of a spell attack or a save
			if (detail is null || !Table || map is null || !tokens.Any(k => k.Id == t.Id))
			{
				StateHasChanged();
				return;
			}
			if (!placedSummons && await SummonWithSpellAsync(t, spell, detail, level, at => CastEffectAsync(t, spell, level, detail, meta, options, placedSummons: true, summonedAt: at)))
			{
				return;
			}
			var info = new SpellInfo(spell.Level, spell.School == SpellSchool.Evocation, spell.Key, spell.Id);
			var slotLevel = Math.Max(level, spell.Level);
			var area = TableCombat.AreaOf(detail.Range, detail.Description);
			var target = TableCombat.TargetOf(detail.Range, detail.Description, detail.HigherLevels, spell.Level, slotLevel, spell.CasterLevel);
			//	Distant Spell: twice the range (a touch becomes 9 metres)
			var distant = meta.Contains("distant");
			if (area is null && target is null)
			{
				StateHasChanged();
				return;
			}
			if (PlayersStopped)
			{
				castNote = UiText.VttCastLocked(spell.Name, Lang);
				StateHasChanged();
				return;
			}
			var half = HalfOnSave(detail.Description) || (spell.Level == 0 && options.PotentCantrip);
			//	A lasting emanation around the caster (Spirit Guardians and the like): an aura that moves with it, asking its
			//	save of the creatures that enter it or start their turn in it
			if (area is { FromCaster: true, Kind: ShapeKind.Sphere } && spell.Concentration)
			{
				await SaveAuraAsync(t, new SaveAuraDto
				{
					Name = spell.Name.Length > 60 ? spell.Name[..60] : spell.Name,
					Radius = Math.Clamp(area.Size, 1, TokenAura.MaxRadius),
					Enemies = true,
					Ability = target?.SaveAbility is { } auraAbility ? MapSaveRules.AbilityOf(auraAbility) : 0,
					Dc = spell.SaveDc,
					Damage = DamageWith(target?.Damage, options, new SpellInfo(spell.Level, spell.School == SpellSchool.Evocation, spell.Key)),
					DamageType = target?.DamageType,
					Half = half
				});
				return;
			}
			if (area is not null)
			{
				if (distant && !area.FromCaster)
				{
					area = area with { Range = area.Range >= TableCombat.Unlimited ? area.Range : area.Range <= 1 ? 6 : area.Range * 2 };
				}
				var effect = target is { SaveAbility: { } ability } ? new SpellEffect(MapSaveRules.AbilityOf(ability), spell.SaveDc, target.Damage, target.DamageType, half) : null;
				//	Around what the spell has just called (a sphere of fire): no need to choose the point again
				if (summonedAt is { } at && area is { FromCaster: false, Kind: ShapeKind.Sphere })
				{
					placing = new Placing(t.Id, spell.Name, area, effect, info);
					var (x, y) = MapGeometry.Center(gridType, grid, offsetX, offsetY, at.Col, at.Row);
					await CastPlaced(nameof(ShapeKind.Sphere), x, y, x + grid, y, area.Size);
					return;
				}
				await StartPlacingAsync(t, spell.Name, area, effect, info);
				return;
			}
			var range = distant ? (target!.Range <= 1 ? 6 : target.Range * 2) : target!.Range;
			var reach = target.Melee && !distant ? new AttackReach(range, 0, 0) : new AttackReach(0, range, range);
			var line = new SheetLine(spell.Name, string.Empty, null, null, spell.AttackBonus, target.Damage, target.DamageType, reach, Spell: true);
			if (target.Attack)
			{
				await StartAimAsync(t, line, info: info);
			}
			else
			{
				await StartAimAsync(t, line, target.SaveAbility ?? "?", spell.SaveDc, half, info);
			}
		}

		private async Task StartPlacingAsync(MapTokenDto caster, string spell, SpellArea area, SpellEffect? effect = null, SpellInfo? info = null)
		{
			placing = new Placing(caster.Id, spell, area, effect, info);
			CloseToolbar();
			UncoverMap();
			var (cx, cy) = MapGeometry.Center(gridType, grid, offsetX, offsetY, caster.X, caster.Y, caster.Size);
			tool = "cast";
			if (!string.IsNullOrEmpty(stageElement.Id))
			{
				await JS.InvokeVoidAsync("rfVtt.tool", stageElement, "cast", new
				{
					color = drawColor,
					cast = new
					{
						kind = area.Kind.ToString().ToLowerInvariant(),
						size = area.Size,
						range = area.Range,
						fromCaster = area.FromCaster,
						x = cx,
						y = cy,
						col = caster.X,
						row = caster.Y,
						casterSize = caster.Size
					}
				});
			}
			StateHasChanged();
		}

		private void CancelCast()
		{
			castChoice = null;
			if (placing is not null)
			{
				placing = null;
				_ = SetToolAsync("select");
			}
		}

		//	The area placed: drawn for the table, the tokens in it named; when it asks for saves, the caster confirms the
		//	targets (and its options) and the table is asked for the saves
		[Microsoft.JSInterop.JSInvokable]
		public async Task CastPlaced(string kind, double ox, double oy, double tx, double ty, int size)
		{
			var cast = placing;
			var spell = cast?.Spell;
			placing = null;
			await SetToolAsync("select");
			if (!Enum.TryParse<ShapeKind>(kind, true, out var k) || !MapRules.IsArea(k) || map is null)
			{
				StateHasChanged();
				return;
			}
			await AddShapeAsync(new SaveShapeDto { Kind = k, Points = new() { ox, oy, tx, ty }, Size = size, Color = drawColorChoice, Text = spell });
			//	The cells the area reaches: not those behind a wall or a closed door, seen from where it spreads
			var spread = k == ShapeKind.Cube ? (ox + size * grid / 2.0, oy) : (ox, oy);
			var closed = ClosedDoors().ToHashSet();
			var cells = MapAreas.Cells(gridType, grid, offsetX, offsetY, k, ox, oy, tx, ty, size, map.Width, map.Height)
				.Where(c => MapTerrain.Visible(gridType, grid, offsetX, offsetY, terrainCells, closed, spread, c)).ToHashSet();
			var inside = tokens.Where(IsTarget).Where(t => Covered(t).Any(cells.Contains)).ToList();
			if (cast?.Effect is { } effect && inside.Count > 0)
			{
				pending = new Pending
				{
					Kind = "save",
					CasterId = cast.CasterId,
					Name = cast.Spell,
					Targets = inside.Select(t => t.Id).ToList(),
					Ability = effect.Ability,
					Dc = effect.Dc,
					Damage = effect.Damage,
					DamageType = effect.DamageType,
					Half = effect.Half,
					Info = cast.Info,
					Area = true
				};
				castNote = null;
				StateHasChanged();
				return;
			}
			var names = inside.Select(t => t.Label).ToList();
			castNote = names.Count > 0 ? UiText.VttCastInside(spell ?? string.Empty, string.Join(", ", names), Lang) : UiText.VttCastNobody(spell ?? string.Empty, Lang);
			StateHasChanged();
		}

		// ===== The confirmation of a character's attack or spell =====

		///	<summary>
		///	An attack or a spell of a character waiting for confirmation: who acts, with what, at which targets and how the dice are
		///	rolled, kept until the player confirms or cancels it.
		///	</summary>
		private sealed class Pending
		{
			//	"attack" or "spell"
			public required string Kind { get; init; }

			//	The token that acts
			public required Guid CasterId { get; init; }

			//	The name of the attack or spell
			public required string Name { get; init; }

			//	How it is aimed: its area or its targets
			public Aim? Aim { get; init; }

			//	How the dice are rolled: 1 advantage, -1 disadvantage, 0 plain
			public int Mode { get; set; }

			//	The condition a failed save puts on the target
			public string? Condition { get; init; }

			//	The tokens it reaches
			public List<Guid> Targets { get; init; } = new();

			//	The ability of the save (1 Strength … 6 Charisma; 0 none)
			public int Ability { get; init; }

			//	The DC of the save
			public int Dc { get; init; }

			//	The damage dice
			public string? Damage { get; set; }

			//	The damage type
			public string? DamageType { get; init; }

			//	Whether a success halves the damage
			public bool Half { get; init; }

			//	Whether it is a spell with an area
			public bool Area { get; init; }

			//	The data of the spell, when it is one
			public SpellInfo? Info { get; init; }

			//	The Metamagic chosen, the targets protected (Careful Spell, Sculpt Spells), the one with disadvantage, the
			//	new damage type
			public HashSet<string> Meta { get; } = new();

			//	The targets protected by Careful Spell or Sculpt Spells
			public HashSet<Guid> Careful { get; } = new();

			//	The target with disadvantage on the save (Heightened Spell)
			public Guid? Heightened { get; set; }

			//	The new damage type (Transmuted Spell)
			public string? Transmute { get; set; }

			//	The waivers of the line of fire preview (an attack): the target's cover, the long range disadvantage
			public bool IgnoreCover { get; set; }

			//	Whether the long range disadvantage is waived
			public bool IgnoreLong { get; set; }

			//	Whether Sculpt Spells is used instead of Careful Spell
			public bool Sculpt { get; set; }
		}

		private Pending? pending;

		private void CancelPending()
		{
			pending = null;
		}

		//	The options a confirmation offers: the Metamagic the caster knows that fits it (one a spell: none of those that do
		//	not add up when the casting already used one)
		private IEnumerable<string> MetaFor(Pending p, MapTokenDto caster)
		{
			var options = OptionsOf(caster);
			if (p.Info is null)
			{
				yield break;
			}
			var spent = castMeta.TryGetValue(caster.Id, out var before) && before.Any(o => !options.Stacks(o));
			foreach (var key in options.Metamagic.Where(k => !spent || options.Stacks(k)))
			{
				var fits = key switch
				{
					"careful" => p.Kind == "save",
					"heightened" => p.Kind == "save",
					"empowered" => !string.IsNullOrEmpty(p.Damage),
					"transmuted" => TransmutedTypes(Lang).Any(type => string.Equals(type, p.DamageType, StringComparison.OrdinalIgnoreCase)),
					"seeking" => p.Kind == "attack",
					_ => false
				};
				if (fits)
				{
					yield return key;
				}
			}
		}

		//	The damage types Transmuted Spell changes between
		private static string[] TransmutedTypes(LanguageCode lang) => lang == LanguageCode.En
			? new[] { "acid", "cold", "fire", "lightning", "poison", "thunder" }
			: new[] { "acido", "freddo", "fuoco", "fulmine", "veleno", "tuono" };

		private void TogglePendingMeta(string option)
		{
			if (pending is null)
			{
				return;
			}
			if (!pending.Meta.Remove(option))
			{
				if (tokens.FirstOrDefault(t => t.Id == pending.CasterId) is { } caster && !OptionsOf(caster).Stacks(option))
				{
					foreach (var other in pending.Meta.Where(o => !OptionsOf(caster).Stacks(o)).ToList())
					{
						pending.Meta.Remove(other);
					}
					pending.Careful.RemoveWhere(_ => !pending.Sculpt);
					pending.Heightened = null;
					pending.Transmute = null;
				}
				pending.Meta.Add(option);
			}
			if (option == "careful" && !pending.Meta.Contains("careful") && !pending.Sculpt)
			{
				pending.Careful.Clear();
			}
			if (option == "heightened" && !pending.Meta.Contains("heightened"))
			{
				pending.Heightened = null;
			}
		}

		private void ToggleSculpt()
		{
			if (pending is null)
			{
				return;
			}
			pending.Sculpt = !pending.Sculpt;
			if (!pending.Sculpt && !pending.Meta.Contains("careful"))
			{
				pending.Careful.Clear();
			}
		}

		//	How many targets can be protected: Careful Spell the Charisma modifier (at least one), Sculpt Spells one plus
		//	the spell's level
		private int ProtectMost(Pending p, MapTokenDto caster) =>
			(p.Meta.Contains("careful") ? Math.Max(1, OptionsOf(caster).Charisma) : 0) + (p.Sculpt ? 1 + (p.Info?.Level ?? 0) : 0);

		private void ToggleCareful(Guid id)
		{
			if (pending is null || tokens.FirstOrDefault(t => t.Id == pending.CasterId) is not { } caster)
			{
				return;
			}
			if (!pending.Careful.Remove(id) && pending.Careful.Count < ProtectMost(pending, caster))
			{
				pending.Careful.Add(id);
			}
		}

		private int PendingCost(Pending p) => tokens.FirstOrDefault(t => t.Id == p.CasterId) is { } caster
			? MetaCost(caster, p.Meta, p.Info?.Level ?? 0, apotheosisFor == caster.Id && ApotheosisReady(caster))
			: 0;

		private int PendingOptionCost(Pending p, string option) => tokens.FirstOrDefault(t => t.Id == p.CasterId) is { } caster
			? OptionsOf(caster).Cost(option, p.Info?.Level ?? 0)
			: CastingOptions.CostOf(option);

		private async Task ConfirmPendingAsync()
		{
			if (pending is not { } p || map is null || tokens.FirstOrDefault(t => t.Id == p.CasterId) is not { } caster)
			{
				pending = null;
				return;
			}
			if (PendingCost(p) > PointsLeft(caster))
			{
				castNote = UiText.VttMetamagicNoPoints(Lang);
				return;
			}
			var cost = PendingCost(p);
			if (apotheosisFor == caster.Id && p.Meta.Count > 0)
			{
				apotheosisUsed.Add((caster.Id, RoundNow));
				apotheosisFor = null;
			}
			pending = null;
			if (!await SpendPointsAsync(caster, cost))
			{
				return;
			}
			var damage = DamageWith(p.Damage, OptionsOf(caster), p.Info);
			if (p.Kind == "attack" && p.Aim is { } current)
			{
				//	Each target its own attack (two with Twinned Spell)
				p.Damage = damage;
				foreach (var target in p.Targets.Select(id => tokens.FirstOrDefault(t => t.Id == id)).OfType<MapTokenDto>().ToList())
				{
					await StrikeAsync(current, caster, target, p.Mode, p.Condition, p);
				}
				return;
			}
			busy = true;
			localEdits++;
			var (call, error) = await Campaigns.CallSavesAsync(CampaignId, map.Id, new CallSavesDto
			{
				CasterId = caster.Id,
				Spell = p.Name.Length > 60 ? p.Name[..60] : p.Name,
				SpellId = p.Info?.Id,
				Ability = Math.Clamp(p.Ability, 1, 6),
				Dc = Math.Clamp(p.Dc, 1, 40),
				Damage = damage,
				DamageType = p.Transmute ?? p.DamageType,
				Half = p.Half,
				TargetIds = p.Targets,
				Careful = p.Careful.ToList(),
				Heightened = p.Heightened,
				Empowered = p.Meta.Contains("empowered") ? Math.Max(1, OptionsOf(caster).Charisma) : 0
			}, Lang);
			busy = false;
			castNote = call is null
				? (string.IsNullOrEmpty(error) ? UiText.MapSaveFailed(Lang) : error)
				: UiText.VttSavesAsked(p.Name, UiText.VttSaveDc(UiText.AbilityShort((AbilityScore)call.Ability, Lang), call.Dc, Lang), call.Damage, Lang);
			await RefreshAsync();
		}

		// ===== Saving throws waiting at the table =====

		private List<MapSaveCallDto> saveCalls = new();
		private string? saveNote;

		//	Who rolls a target's save on this screen: a master any, a player the own characters and creatures
		private bool CanSave(MapSaveTargetDto target) => tokens.FirstOrDefault(t => t.Id == target.TokenId) is { } t
			&& (RunsTheTable || t.Controlled || CharacterOf(t)?.IsMine == true);

		//	The calls this screen has something to do with: all of them for a master, those with the viewer's targets for a player
		private List<MapSaveCallDto> MySaveCalls => saveCalls
			.Where(c => RunsTheTable || c.Targets.Any(t => t.Saved is null && CanSave(t)) || tokens.Any(t => t.Id == c.CasterTokenId && (t.Controlled || CharacterOf(t)?.IsMine == true)))
			.ToList();

		private int SaveBonusOf(MapTokenDto t, int ability) =>
			ability is >= 1 and <= 6 && StatsOf(t)?.SaveBonuses is { Length: 6 } bonuses ? bonuses[ability - 1] : 0;

		private async Task RollSaveAsync(MapSaveCallDto call, MapSaveTargetDto target, bool? saved = null)
		{
			if (map is null || tokens.FirstOrDefault(t => t.Id == target.TokenId) is not { } t)
			{
				return;
			}
			await LoadStatsAsync(t);
			busy = true;
			saveNote = null;
			localEdits++;
			var (_, error) = await Campaigns.ResolveSaveAsync(CampaignId, map.Id, call.Id, t.Id, new ResolveSaveDto { Bonus = SaveBonusOf(t, call.Ability), Saved = saved }, Lang);
			busy = false;
			if (error is not null)
			{
				saveNote = error.Length > 0 ? error : UiText.MapSaveFailed(Lang);
			}
			if (t.CharacterId is { } id)
			{
				InvalidateStats($"c:{id}");
				charVitals.Remove(id);
				hpAfterRest.Remove(id);
				_ = LoadStatsAsync(t);
			}
			await RefreshAsync();
		}

		//	A master rolls the saves of every creature it runs in one go (the players roll their characters')
		private async Task RollMySavesAsync(MapSaveCallDto call)
		{
			foreach (var target in call.Targets.Where(t => t.Saved is null && CanSave(t)).ToList())
			{
				if (RunsTheTable && tokens.FirstOrDefault(t => t.Id == target.TokenId) is { CharacterId: not null } character && CharacterOf(character)?.IsMine != true)
				{
					continue;
				}
				await RollSaveAsync(call, target);
			}
		}

		private async Task DismissSavesAsync(MapSaveCallDto call)
		{
			if (map is null)
			{
				return;
			}
			localEdits++;
			await Campaigns.DismissSavesAsync(CampaignId, map.Id, call.Id);
			saveCalls.RemoveAll(c => c.Id == call.Id);
			await RefreshAsync();
		}

		//	A monster's saves from its statblock line ("Des +5, Sag +3", "Dex +5, Wis +3"), the others its modifiers
		private static int[] MonsterSaves(string? line, IReadOnlyList<int> scores)
		{
			var saves = Enumerable.Range(0, 6).Select(i => (int)Math.Floor(((i < scores.Count ? scores[i] : 10) - 10) / 2.0)).ToArray();
			foreach (Match m in Regex.Matches(line ?? string.Empty, @"([A-Za-zÀ-ÿ]{3})[A-Za-zÀ-ÿ]*\.?\s*([+−-])\s*(\d+)"))
			{
				var ability = MapSaveRules.AbilityOf(m.Groups[1].Value);
				if (ability > 0 && int.TryParse(m.Groups[3].Value, out var value))
				{
					saves[ability - 1] = m.Groups[2].Value == "+" ? value : -value;
				}
			}
			return saves;
		}
	}
}
