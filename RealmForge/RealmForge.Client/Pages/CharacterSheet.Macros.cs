using RealmForge.Client.Components;
using RealmForge.Client.Localization;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Localization;
using RealmForge.Shared.Rules;

namespace RealmForge.Client.Pages
{
	///	<summary>
	///	The roll macros of the sheet: buttons made by the player that roll their steps one after the other (each one shown on
	///	the dice tray and sent to the dice log like any other roll of the sheet), and the editor of a macro.
	///	</summary>
	public partial class CharacterSheet
	{
		//	The macro being edited: a copy, saved on the sheet only when confirmed; null when the editor is closed
		private RollMacro? macroDraft;

		//	Whether the macro being edited is already on the sheet (else it is a new one)
		private bool macroEditing;

		//	The problem of the macro being edited, shown in the editor
		private string? macroError;

		//	The macro rolling now: its button waits until the last step has landed
		private Guid? macroRunning;

		//	The macro waiting for the confirmation of its deletion
		private RollMacro? macroDeleting;

		//	The time between two steps, so that each one is seen on the tray
		private const int MacroStepDelayMs = 1200;

		private List<RollMacro> Macros => Sheet.Macros ??= new List<RollMacro>();

		private void NewMacro()
		{
			if (Macros.Count >= RollMacros.MaxMacros)
			{
				lastRoll = UiText.MacroTooMany(RollMacros.MaxMacros, Lang);
				return;
			}
			macroDraft = new RollMacro { Steps = new List<MacroStep> { new() { Kind = MacroStepKind.Dice } } };
			macroEditing = false;
			macroError = null;
		}

		private void EditMacro(RollMacro macro)
		{
			macroDraft = new RollMacro
			{
				Id = macro.Id,
				Name = macro.Name,
				Steps = macro.Steps.Select(s => new MacroStep { Kind = s.Kind, Key = s.Key, Dice = s.Dice, Mode = s.Mode, Label = s.Label, WithDamage = s.WithDamage }).ToList()
			};
			macroEditing = true;
			macroError = null;
		}

		private void AddMacroStep()
		{
			if (macroDraft is { } draft && draft.Steps.Count < RollMacros.MaxSteps)
			{
				draft.Steps.Add(new MacroStep { Kind = MacroStepKind.Dice });
			}
		}

		//	A new kind clears the key and dice of the old one
		private static void SetStepKind(MacroStep step, MacroStepKind kind)
		{
			step.Kind = kind;
			step.Key = null;
			step.Dice = null;
			step.Mode = 0;
		}

		private void SaveMacro()
		{
			if (macroDraft is not { } draft)
			{
				return;
			}
			var cleaned = RollMacros.Clean(new List<RollMacro> { draft });
			if (cleaned.Count == 0 || cleaned[0].Steps.Count < draft.Steps.Count)
			{
				macroError = draft.Steps.Any(s => s.Kind == MacroStepKind.Dice && !RollMacros.ValidDice(s.Dice))
					? UiText.MacroDiceInvalid(Lang)
					: UiText.MacroInvalid(Lang);
				return;
			}
			var index = Macros.FindIndex(m => m.Id == draft.Id);
			if (index >= 0)
			{
				Macros[index] = cleaned[0];
			}
			else
			{
				Macros.Add(cleaned[0]);
			}
			macroDraft = null;
			Changed();
		}

		private void DeleteMacro()
		{
			if (macroDeleting is { } macro)
			{
				Macros.RemoveAll(m => m.Id == macro.Id);
				macroDeleting = null;
				macroDraft = null;
				Changed();
			}
		}

		//	Rolls the steps of a macro in order, waiting between them so that each one lands on the tray
		private async Task RunMacroAsync(RollMacro macro)
		{
			if (computed is not { } c || macroRunning is not null)
			{
				return;
			}
			macroRunning = macro.Id;
			try
			{
				for (var i = 0; i < macro.Steps.Count; i++)
				{
					if (i > 0)
					{
						await Task.Delay(MacroStepDelayMs);
						StateHasChanged();
					}
					RunMacroStep(macro, macro.Steps[i], c);
				}
			}
			finally
			{
				macroRunning = null;
				StateHasChanged();
			}
		}

		private void RunMacroStep(RollMacro macro, MacroStep step, ComputedCharacter c)
		{
			string Label(string what) => string.IsNullOrWhiteSpace(step.Label) ? $"{macro.Name} · {what}" : $"{macro.Name} · {step.Label}";
			var mode = rollMode;
			if (step.Mode != 0)
			{
				rollMode = step.Mode > 0 ? RollMode.Advantage : RollMode.Disadvantage;
			}
			try
			{
				switch (step.Kind)
				{
					case MacroStepKind.Check when Enum.TryParse<AbilityScore>(step.Key, out var ability):
						RollTest(Label(FeatPrerequisiteFormatter.AbilityName(ability, Lang)), c.AbilityCheck(ability), ConditionRules.Test.Check, ability);
						break;
					case MacroStepKind.Save when Enum.TryParse<AbilityScore>(step.Key, out var ability):
						RollTest(Label(UiText.MacroStepKindName(MacroStepKind.Save, Lang) + " " + FeatPrerequisiteFormatter.AbilityName(ability, Lang)), c.SaveBonus(ability), ConditionRules.Test.Save, ability);
						break;
					case MacroStepKind.Skill when Enum.TryParse<Skill>(step.Key, out var skill):
						RollTest(Label(GameTerms.SkillName(skill, Lang)), c.SkillBonus(skill), ConditionRules.Test.Check, GameTerms.SkillAbility(skill));
						break;
					case MacroStepKind.Initiative:
						RollTest(Label(UiText.SheetInitiative(Lang)), c.Initiative, ConditionRules.Test.Initiative);
						break;
					case MacroStepKind.Attack:
						RunMacroAttack(step, c, Label);
						break;
					case MacroStepKind.Dice:
						RunMacroDice(step, c, Label);
						break;
				}
			}
			finally
			{
				rollMode = mode;
			}
		}

		//	The attack roll of the weapon (its ammunition spent first), then its damage with the features that always join it
		private void RunMacroAttack(MacroStep step, ComputedCharacter c, Func<string, string> label)
		{
			var attack = Guid.TryParse(step.Key, out var id) ? c.Attacks.FirstOrDefault(a => a.InventoryId == id) : null;
			if (attack is null)
			{
				lastRoll = UiText.MacroWeaponMissing(Lang);
				return;
			}
			if (!SpendAmmunition(attack.Item))
			{
				return;
			}
			RollTest(label(attack.Item.Name), attack.AttackBonus, ConditionRules.Test.Attack);
			if (step.WithDamage)
			{
				RollAttackDamage(label(attack.Item.Name), attack.Damage, RidersFor(attack.Item).Where(r => r.Automatic).ToList(), 0, false, false);
			}
		}

		private void RunMacroDice(MacroStep step, ComputedCharacter c, Func<string, string> label)
		{
			var resolved = RollMacros.Resolve(step.Dice, c.Modifier, c.ProficiencyBonus, c.Level);
			if (resolved is null || !DiceNotation.TryParse(resolved, out var parsed))
			{
				lastRoll = UiText.MacroDiceInvalid(Lang);
				return;
			}
			var (dice, total) = DiceNotation.Roll(parsed, DiceRandom.Roll);
			ShowRoll(new DiceRollResult(label(step.Dice!), dice.Select(d => new DieFace(d.Sides, d.Value, d.Dropped)).ToList(), parsed.Modifier, total));
		}

		//	The choices of the key of a step, by its kind
		private List<ForgeSelector<string>.Option> MacroKeyOptions(MacroStep step, ComputedCharacter c) => step.Kind switch
		{
			MacroStepKind.Check or MacroStepKind.Save => CharacterMath.Abilities
				.Select(a => new ForgeSelector<string>.Option(a.ToString(), FeatPrerequisiteFormatter.AbilityName(a, Lang))).ToList(),
			MacroStepKind.Skill => Enum.GetValues<Skill>().OrderBy(s => GameTerms.SkillName(s, Lang))
				.Select(s => new ForgeSelector<string>.Option(s.ToString(), GameTerms.SkillName(s, Lang))).ToList(),
			MacroStepKind.Attack => c.Attacks
				.Select(a => new ForgeSelector<string>.Option(a.InventoryId.ToString(), a.Item.Name)).ToList(),
			_ => new()
		};

		private List<ForgeSelector<MacroStepKind>.Option> MacroKindOptions => Enum.GetValues<MacroStepKind>()
			.Select(k => new ForgeSelector<MacroStepKind>.Option(k, UiText.MacroStepKindName(k, Lang))).ToList();

		private List<ForgeSelector<int>.Option> MacroModeOptions => new[] { 0, 1, -1 }
			.Select(m => new ForgeSelector<int>.Option(m, UiText.MacroModeName(m, Lang))).ToList();
	}
}
