using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Pages
{
	///	<summary>
	///	Draft of the wizard kept in the browser (localStorage): leaving the page, following a link or reloading does
	///	not lose the choices. One draft for the new character and one per character being edited; cleared on save.
	///	</summary>
	public partial class CharacterWizard
	{
		private static readonly JsonSerializerOptions DraftJson = new(JsonSerializerDefaults.Web);

		[Inject] private IJSRuntime JS { get; set; } = default!;

		private CancellationTokenSource? draftDelay;
		private bool draftReady;

		//	Whether a draft was restored when the wizard opened
		public bool DraftRestored { get; private set; }

		private string DraftKey => Id is { } id ? $"realmforge.character-draft.{id}" : "realmforge.character-draft";

		///	<summary>
		///	The wizard's work in progress, saved in the browser at every change so that a reload or a lost connection does not lose
		///	it: the mode, the choices, the ability scores, the step reached and the hit points rolled.
		///	</summary>
		public sealed class WizardDraft
		{
			//	The version of the draft format
			public int Version { get; set; } = 1;

			//	Creation, editing or level up
			public WizardMode Mode { get; set; }

			//	The character as it was being built
			public CharacterInput Input { get; set; } = new();

			//	The ability score step
			public WizardAbilityState.Snapshot Abilities { get; set; } = new();

			//	The step reached
			public int StepIndex { get; set; }

			//	The furthest step reached
			public int FurthestIndex { get; set; }

			//	The levels the character had when saved
			public int SavedLevels { get; set; }

			//	The hit points rolled, by level and die
			public Dictionary<string, int> RolledHitPoints { get; set; } = new();

			//	When it was saved
			public DateTimeOffset SavedAt { get; set; }
		}

		private async Task<WizardDraft?> ReadDraftAsync()
		{
			try
			{
				var json = await JS.InvokeAsync<string?>("localStorage.getItem", DraftKey);
				var draft = string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<WizardDraft>(json, DraftJson);
				return draft is { Version: 1 } && draft.Mode == Mode && draft.Input.Build.Levels.Count > 0 ? draft : null;
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>
		///	Restores a draft of the same mode (and, when editing, of the same edition).
		///	</summary>
		private async Task<bool> TryRestoreDraftAsync()
		{
			var draft = await ReadDraftAsync();
			if (draft is null || (Mode != WizardMode.Create && draft.Input.Ruleset != Input.Ruleset))
			{
				return false;
			}

			Input = draft.Input;
			Abilities.Restore(draft.Abilities);
			stepIndex = draft.StepIndex;
			furthestIndex = Math.Max(draft.FurthestIndex, draft.StepIndex);
			if (Mode == WizardMode.LevelUp)
			{
				SavedLevels = draft.SavedLevels;
			}
			RolledHitPoints = draft.RolledHitPoints ?? new();
			DraftRestored = true;
			return true;
		}

		//	Saved a moment after the last change
		private void ScheduleDraftSave()
		{
			if (!draftReady || saving)
			{
				return;
			}

			draftDelay?.Cancel();
			var delay = draftDelay = new CancellationTokenSource();
			_ = SaveDraftAsync(delay.Token);
		}

		private async Task SaveDraftAsync(CancellationToken token)
		{
			try
			{
				await Task.Delay(400, token);
				var draft = new WizardDraft
				{
					Mode = Mode,
					Input = Input,
					Abilities = Abilities.ToSnapshot(),
					StepIndex = stepIndex,
					FurthestIndex = furthestIndex,
					SavedLevels = SavedLevels,
					RolledHitPoints = RolledHitPoints,
					SavedAt = DateTimeOffset.UtcNow
				};
				await JS.InvokeVoidAsync("localStorage.setItem", DraftKey, JsonSerializer.Serialize(draft, DraftJson));
			}
			catch (Exception)
			{
				//	Private windows or full storage: the wizard still works, only without a draft
			}
		}

		private async Task ClearDraftAsync()
		{
			draftDelay?.Cancel();
			try
			{
				await JS.InvokeVoidAsync("localStorage.removeItem", DraftKey);
			}
			catch (Exception)
			{
			}
		}

		///	<summary>
		///	Drops the draft and starts again from the saved character (or a new one).
		///	</summary>
		public async Task DiscardDraftAsync()
		{
			await ClearDraftAsync();
			DraftRestored = false;
			draftReady = false;
			Input = new CharacterInput { Ruleset = RulesetVersion.Dnd5e_2024 };
			Abilities.Reset();
			stepIndex = furthestIndex = 0;
			stepProblems.Clear();
			await LoadAsync(useDraft: false);
			StateHasChanged();
		}
	}
}
