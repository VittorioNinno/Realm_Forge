using Microsoft.AspNetCore.Components;
using RealmForge.Client.Components.Wizard;
using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Characters.Import;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Client.Pages
{
	///	<summary>What the wizard is doing: creating a character, editing its choices, or adding a level.</summary>
	public enum WizardMode
	{
		Create = 1,
		Edit = 2,
		LevelUp = 3
	}

	///	<summary>
	///	Character wizard: creation (/characters/new), edit and level up (/characters/{id}/edit). The steps follow the
	///	order of the Player's Handbook of the edition; every change recomputes the character with
	///	<see cref="CharacterCalculator"/>, and a step can be left only when its choices are complete.
	///	</summary>
	public partial class CharacterWizard : IDisposable
	{
		[Parameter] public Guid? Id { get; set; }

		//	Whether the wizard opened to level the character up
		[SupplyParameterFromQuery(Name = "levelup")]
		public bool LevelUpQuery { get; set; }

		//	Where the editing was started from (a campaign's characters): saved, the wizard goes back there
		[SupplyParameterFromQuery(Name = "back")]
		public string? BackQuery { get; set; }

		//	The safe place to go back to after saving, when the editing started in a campaign
		public string? ReturnTo => ReturnPath.Safe(BackQuery);

		[Inject] public LanguageStateService LanguageState { get; set; } = default!;
		[Inject] public CharacterDataService Characters { get; set; } = default!;
		[Inject] public SpeciesDataService SpeciesService { get; set; } = default!;
		[Inject] public BackgroundDataService BackgroundService { get; set; } = default!;
		[Inject] public ClassDataService ClassService { get; set; } = default!;
		[Inject] public GlossaryService Glossary { get; set; } = default!;
		[Inject] public CampaignDataService CampaignData { get; set; } = default!;

		//	A new character made for one of the account's campaigns: its Homebrew may take the place of Base entries in the choices,
		//	and the character joins it when saved
		[SupplyParameterFromQuery(Name = "campaign")]
		public Guid? CampaignQuery { get; set; }

		//	The campaign the character is created for, when there is one
		public Guid? CampaignId { get; private set; }

		//	The campaigns of the account, to bring the new character to
		public List<CampaignSummaryDto> MyCampaigns { get; private set; } = new();

		//	Editing one of the account's characters: the campaigns it is in (one alone is picked at once); one picked that it is not in, it joins on save
		public List<Guid> CharacterCampaigns { get; private set; } = new();
		[Inject] private NavigationManager Navigation { get; set; } = default!;

		//	The reader's language
		public LanguageCode Lang => LanguageState.CurrentLanguage;

		//	Creation, editing or level up
		public WizardMode Mode { get; private set; } = WizardMode.Create;

		//	The character being built
		public CharacterInput Input { get; private set; } = new();

		//	The compendium of the edition
		public CharacterContextDto? Context { get; private set; }

		//	The character as computed now
		public ComputedCharacter Computed { get; private set; } = null!;

		//	The state of the ability score step
		public WizardAbilityState Abilities { get; } = new();

		//	The edition of the character
		public RulesetVersion Ruleset => Input.Ruleset;

		//	Every rules choice of the character
		public CharacterBuild Build => Input.Build;

		//	Whether the edition is 2024
		public bool Is2024 => Input.Ruleset == RulesetVersion.Dnd5e_2024;

		private bool loading = true;
		private bool loadFailed;
		private bool saving;
		private string? saveError;
		private List<string> stepProblems = new();
		private int stepIndex;
		private int furthestIndex;

		//	Details loaded on demand (descriptions, traits, features)
		public Dictionary<Guid, SpeciesDetailResponseDto> SpeciesDetails { get; } = new();

		//	The details of the backgrounds opened, by id
		public Dictionary<Guid, BackgroundDetailResponseDto> BackgroundDetails { get; } = new();

		//	The details of the classes opened, by id
		public Dictionary<Guid, ClassDetailResponseDto> ClassDetails { get; } = new();

		//	The steps of the wizard in the order of the edition
		public List<WizardStep> Steps => (Is2024
				? new[] { WizardStep.Identity, WizardStep.Class, WizardStep.Background, WizardStep.Species, WizardStep.Abilities, WizardStep.Progression, WizardStep.Languages, WizardStep.Equipment, WizardStep.Spells, WizardStep.Details, WizardStep.Summary }
				: new[] { WizardStep.Identity, WizardStep.Species, WizardStep.Class, WizardStep.Abilities, WizardStep.Background, WizardStep.Progression, WizardStep.Languages, WizardStep.Equipment, WizardStep.Spells, WizardStep.Details, WizardStep.Summary })
			.Where(s => (Mode == WizardMode.Create && Imported is null) || s != WizardStep.Equipment)
			.ToList();

		//	The step shown
		public WizardStep CurrentStep => Steps[Math.Clamp(stepIndex, 0, Steps.Count - 1)];

		//	For the recap at the side: where the wizard is, how far it went, a step to go back to
		private bool ShowRecap => !loading && !loadFailed && Context is not null;

		//	The index of the step shown
		public int StepIndex => stepIndex;

		//	The furthest step reached
		public int FurthestIndex => furthestIndex;

		///	<summary>Shows a step.</summary>
		public void GoToStep(int index)
		{
			GoTo(index);
			StateHasChanged();
		}

		///	<summary>Loads what the wizard needs and follows the changes of language.</summary>
		protected override async Task OnInitializedAsync()
		{
			LanguageState.OnLanguageChanged += OnLanguageChanged;
			await LoadAsync();
		}

		private void OnLanguageChanged() => _ = InvokeAsync(async () =>
		{
			//	Same choices, names in the new language
			SpeciesDetails.Clear();
			BackgroundDetails.Clear();
			ClassDetails.Clear();
			Context = await ContextAsync(Ruleset);
			await Glossary.EnsureLoadedAsync(Lang);
			Update();
			await LoadDetailsAsync();
			StateHasChanged();
		});

		///	<summary>Stops following the changes of language.</summary>
		public void Dispose() => LanguageState.OnLanguageChanged -= OnLanguageChanged;

		//	A character of a campaign the account runs (edited as master): its rules come from the compendium its owner sees
		private Guid? ownerContextOf;

		private Task<CharacterContextDto?> ContextAsync(RulesetVersion ruleset) => ownerContextOf is { } characterId
			? Characters.GetCharacterContextAsync(characterId, ruleset, Lang, CampaignId)
			: Characters.GetContextAsync(ruleset, Lang, campaign: CampaignId);

		//	The campaign the character is made or edited for: the choices are read again with its Homebrew; for a new one,
		//	what is no longer among them goes back to the first option
		public async Task SetCampaignAsync(Guid? id)
		{
			if (Mode == WizardMode.LevelUp || id == CampaignId)
			{
				return;
			}
			CampaignId = id;
			if (id is { } c && MyCampaigns.FirstOrDefault(x => x.Id == c)?.Ruleset is { } ruleset && ruleset != Ruleset)
			{
				await ChangeRulesetAsync(ruleset);
				return;
			}
			loading = true;
			StateHasChanged();
			var context = await ContextAsync(Ruleset);
			if (context is not null)
			{
				Context = context;
				//	Editing, the choices it was saved with stay among the options: nothing is reset
				var missing = Mode == WizardMode.Create && (context.Species.All(s => s.Id != Input.SpeciesId) || context.Backgrounds.All(b => b.Id != Input.BackgroundId)
					|| Build.Classes.Any(e => context.Classes.All(c => c.Id != e.ClassId)));
				if (missing)
				{
					ApplyDefaults();
				}
				Update();
				await LoadDetailsAsync();
			}
			loading = false;
			StateHasChanged();
		}

		private async Task LoadAsync(bool useDraft = true)
		{
			loading = true;
			draftReady = false;
			await Glossary.EnsureLoadedAsync(Lang);

			if (Id is { } id)
			{
				var character = await Characters.GetCharacterAsync(id);
				if (character is null)
				{
					loadFailed = true;
					loading = false;
					return;
				}

				Mode = LevelUpQuery ? WizardMode.LevelUp : WizardMode.Edit;
				Input = new CharacterInput
				{
					Name = character.Name,
					Ruleset = character.Ruleset,
					SpeciesId = character.SpeciesId,
					SubspeciesId = character.SubspeciesId,
					BackgroundId = character.BackgroundId,
					Build = character.Build,
					Sheet = character.Sheet,
					CampaignModuleIds = character.CampaignModuleIds ?? new()
				};
				Abilities.LoadFrom(Build);
				SavedLevels = Build.Levels.Count;
				//	Its rules: the compendium its owner sees, with the Homebrew of its campaigns
				ownerContextOf = character.Id;
				CharacterCampaigns = character.Campaigns ?? new();
				CampaignId = null;
				MyCampaigns = new();
				if (Mode == WizardMode.Edit && character.IsOwner)
				{
					//	Only those of its edition: editing does not change it
					MyCampaigns = (await CampaignData.GetCampaignsAsync() ?? new())
						.Where(c => c.Ruleset is null || c.Ruleset == character.Ruleset)
						.OrderBy(c => c.Name).ToList();
					if (CharacterCampaigns.Count == 1 && MyCampaigns.Any(c => c.Id == CharacterCampaigns[0]))
					{
						CampaignId = CharacterCampaigns[0];
					}
				}
			}

			else
			{
				MyCampaigns = (await CampaignData.GetCampaignsAsync() ?? new()).OrderBy(c => c.Name).ToList();
				if (CampaignQuery is { } wanted && MyCampaigns.Any(c => c.Id == wanted))
				{
					CampaignId = wanted;
					if (MyCampaigns.First(c => c.Id == wanted).Ruleset is { } campaignRuleset)
					{
						Input.Ruleset = campaignRuleset;
					}
				}
			}

			Context = await ContextAsync(Ruleset);
			if (Context is null)
			{
				loadFailed = true;
				loading = false;
				return;
			}

			var restored = useDraft && await TryRestoreDraftAsync();
			if (restored)
			{
				//	The draft may be of the other edition
				if (Context.Ruleset != Ruleset)
				{
					Context = await ContextAsync(Ruleset);
					if (Context is null)
					{
						loadFailed = true;
						loading = false;
						return;
					}
				}
			}
			else if (Mode == WizardMode.Create)
			{
				ApplyDefaults();
			}
			else if (Mode == WizardMode.LevelUp && Build.Levels.Count < 20)
			{
				AddLevel(Build.Levels[^1].ClassId);
				stepIndex = furthestIndex = Steps.IndexOf(WizardStep.Progression);
			}
			else
			{
				furthestIndex = Steps.Count - 1;
			}

			draftReady = true;
			Update();
			await LoadDetailsAsync();
			loading = false;
		}

		///	<summary>
		///	A new character of the edition: the first class, species and background, level 1.
		///	</summary>
		private void ApplyDefaults()
		{
			var context = Context!;
			Input.SpeciesId = context.Species.FirstOrDefault(s => s.Key is not null)?.Id ?? context.Species.FirstOrDefault()?.Id ?? Guid.Empty;
			Input.BackgroundId = context.Backgrounds.FirstOrDefault(b => b.Key is not null)?.Id ?? context.Backgrounds.FirstOrDefault()?.Id ?? Guid.Empty;
			var cls = context.Classes.FirstOrDefault(c => c.Key == "fighter") ?? context.Classes.FirstOrDefault();
			Build.Classes = cls is null ? new() : new() { new CharacterClassBuild { ClassId = cls.Id } };
			Build.Levels = cls is null ? new() : new() { new CharacterLevelBuild { ClassId = cls.Id } };
			Build.BaseScores = new();
			Build.Languages = new();
			Build.BonusChoices = new();
			Build.BonusMode = AbilityBonusMode.TwoAndOne;
			FixSpecies();
			FixBackground();
			FixClassEquipment();
		}

		///	<summary>Switches the edition of a new character, keeping what still fits.</summary>
		public async Task ChangeRulesetAsync(RulesetVersion ruleset)
		{
			if (Mode != WizardMode.Create || ruleset == Input.Ruleset)
			{
				return;
			}

			var name = Input.Name;
			var advancement = Input.Sheet.Advancement;
			Input = new CharacterInput { Name = name, Ruleset = ruleset };
			Input.Sheet.Advancement = advancement;
			Abilities.Reset();
			loading = true;
			StateHasChanged();
			Context = await ContextAsync(ruleset);
			if (Context is null)
			{
				loadFailed = true;
			}
			else
			{
				ApplyDefaults();
				Update();
				await LoadDetailsAsync();
			}
			loading = false;
			StateHasChanged();
		}

		//	The ready-made hero the new character started from (its choices can all be changed)
		public string? HeroKey { get; private set; }

		///	<summary>
		///	A new character made from a ready-made hero of the edition: every choice filled in, its name and story on the
		///	sheet, and the wizard on the summary, every step open to change.
		///	</summary>
		public bool StartFromHero(HeroDto hero)
		{
			if (Mode != WizardMode.Create || Context is null || hero.Ruleset != Ruleset)
			{
				return false;
			}
			var input = HeroTemplates.FromPortable(hero.Rules, Context, out var missing);
			if (input is null || missing.Count > 0)
			{
				return false;
			}
			input.Sheet.Advancement = Input.Sheet.Advancement;
			HeroTemplates.ApplyTexts(input, hero.Texts);
			Input = input;
			Imported = null;
			Abilities.LoadFrom(Build);
			RolledHitPoints = new();
			HeroKey = hero.Key;
			Update();
			furthestIndex = Steps.Count - 1;
			stepIndex = Steps.IndexOf(WizardStep.Summary);
			stepProblems = new();
			_ = LoadDetailsAsync();
			StateHasChanged();
			return true;
		}

		//	The sheet imported from another site (its inventory kept, what to check and what was left out shown above the
		//	steps); null for a character made here
		public CharacterImportResult? Imported { get; private set; }

		//	The step where an imported sheet's part to check is chosen
		private WizardStep ImportStep(string area) => area switch
		{
			"species" => WizardStep.Species,
			"class" or "skills" => WizardStep.Class,
			"progression" => WizardStep.Progression,
			"abilities" => WizardStep.Abilities,
			"spells" => WizardStep.Spells,
			_ => WizardStep.Summary
		};

		///	<summary>
		///	A new character from a sheet imported from another site: the edition of the sheet, every choice it gave, its
		///	inventory and story; the wizard opens on the summary with what to check.
		///	</summary>
		public async Task<bool> StartFromImportAsync(CharacterImportResult imported)
		{
			if (Mode != WizardMode.Create)
			{
				return false;
			}
			if (imported.Ruleset != Ruleset)
			{
				await ChangeRulesetAsync(imported.Ruleset);
			}
			if (Context is null || Context.Ruleset != imported.Ruleset)
			{
				return false;
			}
			var input = imported.Input;
			input.Ruleset = imported.Ruleset;
			input.Sheet.Advancement = Input.Sheet.Advancement;
			Input = input;
			Imported = imported;
			HeroKey = null;
			Abilities.LoadFrom(Build);
			RolledHitPoints = new();
			Update();
			furthestIndex = Steps.Count - 1;
			stepIndex = Steps.IndexOf(WizardStep.Summary);
			stepProblems = new();
			await LoadDetailsAsync();
			StateHasChanged();
			return true;
		}

		// ===== Recompute =====

		///	<summary>
		///	Recomputes the character after a change and re-renders the wizard.
		///	</summary>
		public void Update()
		{
			if (Context is null)
			{
				return;
			}

			Normalize();
			ResolveSkillOverlaps();
			RefreshPreview();
			Computed = CharacterCalculator.Compute(Input, Context, checkEquipment: Mode == WizardMode.Create && Imported is null);

			//	A module added or removed an ability: its slot joins the method, and the character is computed again
			if (Abilities.SyncExtras(Computed.ExtraAbilities.Select(e => e.Definition).ToList(), Build))
			{
				var keys = Abilities.Extras.Select(e => e.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
				foreach (var level in Build.Levels)
				{
					level.ExtraIncreases.RemoveAll(k => !keys.Contains(k));
					level.Feat.ExtraIncreases.RemoveAll(k => !keys.Contains(k));
				}
				Abilities.WriteTo(Build);
				Computed = CharacterCalculator.Compute(Input, Context, checkEquipment: Mode == WizardMode.Create && Imported is null);
			}
			ScheduleDraftSave();
			stepProblems = stepProblems.Count > 0 ? ProblemsOf(CurrentStep) : stepProblems;
			StateHasChanged();
		}

		///	<summary>Recomputes the character and loads the details of its choices.</summary>
		public async Task UpdateAsync()
		{
			Update();
			await LoadDetailsAsync();
			StateHasChanged();
		}

		///	<summary>
		///	Keeps the build consistent: the first class is the one of level 1, classes without levels disappear,
		///	choices that the levels no longer allow are dropped.
		///	</summary>
		private void Normalize()
		{
			var build = Build;
			if (build.Levels.Count == 0)
			{
				return;
			}

			//	Wizard with a spellbook: a spell prepared here (level up) is written in the book
			foreach (var entry in build.Classes.Where(e => e.Spellbook.Count > 0))
			{
				entry.Spellbook.AddRange(entry.Spells.Where(id => !entry.Spellbook.Contains(id)).ToList());
			}

			var startingId = build.Levels[0].ClassId;
			var withLevels = build.Levels.Select(l => l.ClassId).Distinct().ToHashSet();
			build.Classes.RemoveAll(c => !withLevels.Contains(c.ClassId));
			foreach (var id in withLevels.Where(id => build.Classes.All(c => c.ClassId != id)))
			{
				build.Classes.Add(new CharacterClassBuild { ClassId = id });
			}
			var starting = build.Classes.First(c => c.ClassId == startingId);
			build.Classes.Remove(starting);
			build.Classes.Insert(0, starting);

			build.Levels[0].HitPointRoll = null;
			var counts = new Dictionary<Guid, int>();
			foreach (var level in build.Levels)
			{
				counts[level.ClassId] = counts.GetValueOrDefault(level.ClassId) + 1;
				var cls = Class(level.ClassId);
				if (cls is null)
				{
					continue;
				}

				var classLevel = counts[level.ClassId];
				var improvement = CharacterRules.ImprovementLevels(cls, Ruleset).Contains(classLevel) || CharacterRules.EpicBoonLevel(Ruleset) == classLevel;
				if (!improvement)
				{
					level.FeatId = null;
					level.Feat = new FeatChoice();
					level.Increases.Clear();
					level.ExtraIncreases.Clear();
				}
				if (level.HitPointRoll is { } roll && (roll < 1 || roll > cls.HitDie))
				{
					level.HitPointRoll = null;
				}
			}

			foreach (var entry in build.Classes)
			{
				var cls = Class(entry.ClassId);
				var level = counts.GetValueOrDefault(entry.ClassId);
				if (cls is null)
				{
					continue;
				}
				if (entry.SubclassId is not null && (level < cls.SubclassLevel || cls.Subclasses.All(s => s.Id != entry.SubclassId)))
				{
					entry.SubclassId = null;
				}
				if (CharacterRules.FightingStyleLevel(cls) is not { } styleLevel || level < styleLevel)
				{
					entry.FightingStyle = null;
					entry.FightingStyleFeatId = null;
					entry.StyleCantrips.Clear();
				}
				if (!Is2024 || CharacterRules.Orders2024(cls).Count == 0)
				{
					entry.Order = null;
				}
				var masteries = CharacterRules.WeaponMasteries(cls, Ruleset, level);
				if (entry.WeaponMasteries.Count > masteries)
				{
					entry.WeaponMasteries.RemoveRange(masteries, entry.WeaponMasteries.Count - masteries);
				}
				var expertise = CharacterRules.ExpertiseCount(cls, Ruleset, level);
				if (entry.Expertise.Count > expertise)
				{
					entry.Expertise.RemoveRange(expertise, entry.Expertise.Count - expertise);
				}
			}
		}

		// ===== Lookups =====

		///	<summary>A class of the compendium by id.</summary>
		public ContextClass? Class(Guid id) => Context?.Classes.FirstOrDefault(c => c.Id == id);

		//	The species chosen
		public ContextSpecies? Species => Context?.Species.FirstOrDefault(s => s.Id == Input.SpeciesId);

		//	The subspecies chosen
		public ContextSubspecies? Subspecies => Species?.Subspecies.FirstOrDefault(s => s.Id == Input.SubspeciesId);

		//	The background chosen
		public ContextBackground? Background => Context?.Backgrounds.FirstOrDefault(b => b.Id == Input.BackgroundId);

		//	The starting class
		public ContextClass? StartingClass => Build.Levels.Count > 0 ? Class(Build.Levels[0].ClassId) : null;

		//	The choices of the starting class
		public CharacterClassBuild? StartingClassBuild => Build.Classes.FirstOrDefault();

		///	<summary>A feat of the compendium by id.</summary>
		public ContextFeat? Feat(Guid? id) => id is null ? null : Context?.Feats.FirstOrDefault(f => f.Id == id);

		///	<summary>A spell of the compendium by id.</summary>
		public ContextSpell? Spell(Guid id) => Context?.Spells.FirstOrDefault(s => s.Id == id);

		///	<summary>Loads the details of the species, background and classes chosen that are not loaded yet.</summary>
		public async Task LoadDetailsAsync()
		{
			var tasks = new List<Task>();
			if (Input.SpeciesId != Guid.Empty && !SpeciesDetails.ContainsKey(Input.SpeciesId))
			{
				var id = Input.SpeciesId;
				tasks.Add(Run(async () =>
				{
					if (await SpeciesService.GetSpeciesDetailAsync(id, Lang) is { } detail)
					{
						SpeciesDetails[id] = detail;
					}
				}));
			}
			if (Input.BackgroundId != Guid.Empty && !BackgroundDetails.ContainsKey(Input.BackgroundId))
			{
				var id = Input.BackgroundId;
				tasks.Add(Run(async () =>
				{
					if (await BackgroundService.GetBackgroundAsync(id, Lang) is { } detail)
					{
						BackgroundDetails[id] = detail;
					}
				}));
			}
			foreach (var id in Build.Classes.Select(c => c.ClassId).Where(id => !ClassDetails.ContainsKey(id)).ToList())
			{
				tasks.Add(Run(async () =>
				{
					if (await ClassService.GetClassDetailAsync(id, Lang) is { } detail)
					{
						ClassDetails[id] = detail;
					}
				}));
			}

			if (tasks.Count > 0)
			{
				await Task.WhenAll(tasks);
				StateHasChanged();
			}

			static Task Run(Func<Task> load) => load();
		}

		// ===== Changes =====

		///	<summary>Chooses a species, clearing the choices that came from the previous one.</summary>
		public async Task SetSpeciesAsync(Guid id)
		{
			Input.SpeciesId = id;
			Input.SubspeciesId = null;
			Build.SpeciesSkills.Clear();
			Build.SpeciesTools.Clear();
			Build.SpeciesFeatId = null;
			Build.SpeciesFeat = new FeatChoice();
			Build.SpeciesCantrips.Clear();
			Build.SpeciesOption = null;
			Build.SpeciesSpellAbility = null;
			if (!Is2024)
			{
				Build.BonusChoices.Clear();
			}
			FixSpecies();
			await UpdateAsync();
		}

		///	<summary>Chooses a subspecies, clearing the choices that came from the previous one.</summary>
		public void SetSubspecies(Guid? id)
		{
			Input.SubspeciesId = id;
			Build.SpeciesCantrips.Clear();

			//	A Homebrew lineage brings its own choices: those of the previous one go
			if (Species?.Key is null)
			{
				Build.SpeciesSkills.Clear();
				Build.SpeciesTools.Clear();
				if (!CharacterRules.SpeciesGrantsFeat(Ruleset, Species, Subspecies))
				{
					Build.SpeciesFeatId = null;
					Build.SpeciesFeat = new FeatChoice();
				}
				if (!CharacterTraits.SpeciesSpellAbilityChoice(Ruleset, Species, Subspecies))
				{
					Build.SpeciesSpellAbility = null;
				}
			}
			if (!Is2024)
			{
				Build.BonusChoices.Clear();
				Build.SpeciesSkills.Clear();
				Build.SpeciesFeatId = null;
				Build.SpeciesFeat = new FeatChoice();
			}
			Update();
		}

		private void FixSpecies()
		{
			var species = Species;
			if (species is null)
			{
				return;
			}
			if (Input.SubspeciesId is null && species.Subspecies.Count > 0 && species.Key is not null)
			{
				Input.SubspeciesId = species.Subspecies[0].Id;
			}
			if (!species.Sizes.Contains(Build.Size))
			{
				Build.Size = species.Sizes.Contains(CreatureSize.Medium) ? CreatureSize.Medium : species.Sizes.FirstOrDefault();
			}
		}

		///	<summary>Chooses a background, clearing the choices that came from the previous one.</summary>
		public async Task SetBackgroundAsync(Guid id)
		{
			Input.BackgroundId = id;
			Build.OriginFeat = new FeatChoice();
			if (Is2024)
			{
				Build.BonusChoices.Clear();
			}
			Build.BackgroundEquipment = null;
			Build.BackgroundTools.Clear();
			Build.EquipmentPicks.RemoveAll(p => p.Slot.StartsWith("background/"));
			FixBackground();
			await UpdateAsync();
		}

		private void FixBackground()
		{
			var background = Background;
			if (background is null)
			{
				return;
			}

			Build.BackgroundEquipment = background.Equipment.Kits.Count > 0 ? background.Equipment.Kits[0].Letter : null;

			//	The skills of the background cannot be chosen again elsewhere
			foreach (var entry in Build.Classes)
			{
				entry.Skills.RemoveAll(background.Skills.Contains);
			}
			Build.SpeciesSkills.RemoveAll(background.Skills.Contains);

			//	2024: start from +2/+1 on the first two abilities of the background
			if (Is2024 && Build.BonusChoices.Count == 0 && background.AbilityOptions.Count >= 2)
			{
				Build.BonusMode = AbilityBonusMode.TwoAndOne;
				Build.BonusChoices = background.AbilityOptions.Take(2).ToList();
			}
		}

		///	<summary>Changes the starting class, clearing the choices that came from the previous one.</summary>
		public async Task SetStartingClassAsync(Guid id)
		{
			if (Build.Levels.Count == 0 || Build.Levels[0].ClassId == id)
			{
				return;
			}

			var old = Build.Levels[0].ClassId;
			foreach (var level in Build.Levels.Where(l => l.ClassId == old))
			{
				level.ClassId = id;
				level.FeatId = null;
				level.Feat = new FeatChoice();
				level.Increases.Clear();
				level.ExtraIncreases.Clear();
				level.HitPointRoll = null;
			}
			Build.Classes.RemoveAll(c => c.ClassId == old || c.ClassId == id);
			Build.Classes.Insert(0, new CharacterClassBuild { ClassId = id });
			Build.ClassEquipment.Clear();
			Build.EquipmentPicks.RemoveAll(p => p.Slot.StartsWith("class/"));
			FixClassEquipment();
			await UpdateAsync();
		}

		///	<summary>Clears the class equipment choices that no longer fit the starting class.</summary>
		public void FixClassEquipment()
		{
			var loadout = StartingClass?.Equipment ?? ContextLoadout.Empty;
			var valid = loadout.IsEmpty
				? Build.ClassEquipment.Count == 0
				: loadout.Kits.Count > 0
					? Build.ClassEquipment.Count == 1 && loadout.Kits.Any(k => k.Letter == Build.ClassEquipment[0])
					: Build.ClassEquipment.Count == loadout.Rows.Count;
			if (!valid)
			{
				Build.ClassEquipment = loadout.Kits.Count > 0
					? new List<string> { loadout.Kits[0].Letter }
					: loadout.Rows.Select(r => r.Options.Count == 1 ? string.Empty : r.Options[0].Letter).ToList();
			}
		}

		///	<summary>Sets how many levels the character has, adding or removing them at the end.</summary>
		public void SetLevelCount(int count)
		{
			count = Math.Clamp(count, 1, 20);
			while (Build.Levels.Count < count)
			{
				Build.Levels.Add(new CharacterLevelBuild { ClassId = Build.Levels[0].ClassId });
			}
			while (Build.Levels.Count > count)
			{
				Build.Levels.RemoveAt(Build.Levels.Count - 1);
			}
			Update();
		}

		//	The hit dice rolled, by level and die ("5:8"): a roll is for good, the same level and die never rolls again (not
		//	after removing the level and adding it back, nor after reloading the page: the draft keeps them)
		public Dictionary<string, int> RolledHitPoints { get; private set; } = new();

		//	A roll already made for that level with that die stays
		private int? KeptRoll(int index, Guid classId) =>
			Class(classId) is { } cls && RolledHitPoints.TryGetValue($"{index + 1}:{cls.HitDie}", out var roll) ? roll : null;

		///	<summary>The hit points rolled for a level, rolled once and kept.</summary>
		public int RollHitPoints(int index, int die)
		{
			var key = $"{index + 1}:{die}";
			if (!RolledHitPoints.TryGetValue(key, out var roll))
			{
				roll = Build.Levels[index].HitPointRoll is { } kept && kept <= die ? kept : RealmForge.Shared.Rules.DiceRandom.Roll(die);
				RolledHitPoints[key] = roll;
			}
			Build.Levels[index].HitPointRoll = roll;
			Update();
			return roll;
		}

		///	<summary>Adds a level in a class.</summary>
		public void AddLevel(Guid classId)
		{
			if (Build.Levels.Count >= 20)
			{
				return;
			}
			Build.Levels.Add(new CharacterLevelBuild { ClassId = classId, HitPointRoll = KeptRoll(Build.Levels.Count, classId) });
			Update();
		}

		///	<summary>Removes the last level.</summary>
		public void RemoveLastLevel()
		{
			if (Build.Levels.Count > 1)
			{
				Build.Levels.RemoveAt(Build.Levels.Count - 1);
				Update();
			}
		}

		///	<summary>Changes the class of a level after the first.</summary>
		public async Task SetLevelClassAsync(int index, Guid classId)
		{
			if (index <= 0 || index >= Build.Levels.Count)
			{
				return;
			}
			var level = Build.Levels[index];
			level.ClassId = classId;
			level.HitPointRoll = KeptRoll(index, classId);
			level.FeatId = null;
			level.Feat = new FeatChoice();
			level.Increases.Clear();
			level.ExtraIncreases.Clear();
			await UpdateAsync();
		}

		///	<summary>The choices made in a class.</summary>
		public CharacterClassBuild ClassBuild(Guid classId) => Build.Classes.First(c => c.ClassId == classId);

		// ===== Navigation =====

		private List<string> ProblemsOf(WizardStep step)
		{
			var area = AreaOf(step);
			if (area is null || Computed is null)
			{
				return new List<string>();
			}

			//	Scores are needed by the later steps: the ability step must have all six
			var issues = Computed.Issues.Where(i => i.Area == area).ToList();

			//	A character made before tools could be picked levels up all the same (the edit asks for them)
			if (Mode == WizardMode.LevelUp)
			{
				issues.RemoveAll(i => i.Code == IssueCodes.ToolsMissing);
			}

			if (step == WizardStep.Class && (!Reached(WizardStep.Background) || !Reached(WizardStep.Species)) && StartingClassSkillsFine())
			{
				issues.RemoveAll(i => i.Code == IssueCodes.Skills);
			}

			//	A class skill given back by this step is picked again here
			if ((step == WizardStep.Background || step == WizardStep.Species) && step == CurrentStep && ClassSkillsShort)
			{
				issues.AddRange(Computed.Issues.Where(i => i.Area == AreaOf(WizardStep.Class) && i.Code == IssueCodes.SkillsMissing));
			}
			if (step == WizardStep.Abilities && Build.BaseScores.Count != 6 && issues.All(i => i.Code != IssueCodes.BaseScores))
			{
				issues.Add(new CharacterIssue(IssueCodes.BaseScores, true, IssueAreas.Abilities, Array.Empty<string>()));
			}

			return issues.Select(i => UiText.Issue(i, Ruleset, Lang)).Distinct().ToList();
		}

		private async Task NextAsync()
		{
			stepProblems = ProblemsOf(CurrentStep);
			if (stepProblems.Count > 0 || stepIndex >= Steps.Count - 1)
			{
				return;
			}

			stepIndex++;
			furthestIndex = Math.Max(furthestIndex, stepIndex);
			Update();
			await LoadDetailsAsync();
		}

		private void Back()
		{
			stepProblems.Clear();
			if (stepIndex > 0)
			{
				stepIndex--;
			}
		}

		private void GoTo(int index)
		{
			if (index == stepIndex || index > furthestIndex)
			{
				return;
			}
			for (var i = stepIndex; i < index; i++)
			{
				var problems = ProblemsOf(Steps[i]);
				if (problems.Count > 0)
				{
					stepIndex = i;
					stepProblems = problems;
					return;
				}
			}

			stepProblems.Clear();
			stepIndex = index;
		}

		private async Task SaveAsync()
		{
			for (var i = 0; i < Steps.Count - 1; i++)
			{
				var problems = ProblemsOf(Steps[i]);
				if (problems.Count > 0)
				{
					stepIndex = i;
					stepProblems = problems;
					return;
				}
			}

			saving = true;
			saveError = null;
			var dto = new SaveCharacterDto
			{
				Name = Input.Name.Trim(),
				Ruleset = Input.Ruleset,
				SpeciesId = Input.SpeciesId,
				SubspeciesId = Input.SubspeciesId,
				BackgroundId = Input.BackgroundId,
				Language = Lang,
				Build = Build,
				Sheet = Mode == WizardMode.Create ? Input.Sheet : null,
				Advancement = Input.Sheet.Advancement,
				KeepInventory = Mode == WizardMode.Create && Imported is not null
			};

			var (saved, error) = await Characters.SaveCharacterAsync(Mode == WizardMode.Create ? null : Id, dto);
			saving = false;
			if (saved is not null)
			{
				//	Made for a campaign: it joins it (a reason it cannot is shown in the campaign, where it can be brought later)
				if (CampaignId is { } campaignId && !CharacterCampaigns.Contains(campaignId))
				{
					await CampaignData.AddCharacterAsync(campaignId, saved.Id, Lang);
				}
				await ClearDraftAsync();
				Navigation.NavigateTo(ReturnTo ?? $"characters/{saved.Id}");
				return;
			}

			saveError = error;
		}

		private string Title => Mode switch
		{
			WizardMode.Edit => UiText.WizardEditTitle(Lang),
			WizardMode.LevelUp => UiText.WizardLevelUpTitle(Lang),
			_ => UiText.WizardTitle(Lang)
		};
	}

	///	<summary>
	///	State of the ability score step that outlives it: the values to assign, the dice rolled and the attempts left.
	///	</summary>
	public sealed class WizardAbilityState
	{
		//	How the base scores are generated
		public AbilityMethod Method { get; set; } = AbilityMethod.StandardArray;

		//	One slot per ability: the six, then the ones added by rule modules (index 6 + i of Extras)
		public List<int?> Assigned { get; } = Enumerable.Repeat<int?>(null, 6).ToList();

		//	The point buy values of each ability
		public List<int> PointBuy { get; } = Enumerable.Repeat(8, 6).ToList();

		//	The standard array values not assigned yet
		public List<int> Pool { get; set; } = CharacterMath.StandardArray.ToList();

		//	The value of the array picked, waiting for an ability
		public int? SelectedPool { get; set; }

		//	The scores rolled
		public List<int> Rolled { get; set; } = new();

		//	The rolled score given to each ability (index among the rolled)
		public List<int?> RolledAssigned { get; } = Enumerable.Repeat<int?>(null, 6).ToList();

		//	The rolls left
		public int RollsLeft { get; set; } = 3;

		//	Whether the dice are rolling
		public bool Rolling { get; set; }

		//	The dice of each rolled score
		public List<DiceRow> DiceRows { get; set; } = new();

		//	Definitions of the abilities added by the active rule modules (Fortuna…), in the calculator's order
		public List<RuleEffect> Extras { get; private set; } = new();

		//	How many abilities there are: the six and the added ones
		public int Count => 6 + Extras.Count;

		//	The standard array with one more value per added ability, and the point buy budget with their points
		public List<int> ArrayValues => CharacterMath.StandardArray.Concat(Extras.Select(RuleModules.ArrayValue)).OrderByDescending(v => v).ToList();

		//	The point buy budget, with the points of the added abilities
		public int PointBudget => CharacterMath.PointBuyBudget + Extras.Sum(e => Math.Max(0, e.Points));

		///	<summary>One rolled ability score: four d6 and the one dropped, the total being the sum of the other three.</summary>
		public sealed class DiceRow
		{
			//	The four d6
			public int[] Dice { get; } = new int[4];

			//	The die dropped; -1 before the roll
			public int Dropped { get; set; } = -1;

			//	The sum of the three dice kept
			public int Total => Dropped < 0 ? 0 : Dice.Where((_, i) => i != Dropped).Sum();
		}

		private static void Fill<T>(List<T> list, int count, T value)
		{
			list.Clear();
			list.AddRange(Enumerable.Repeat(value, count));
		}

		///	<summary>Starts the step over with the standard array.</summary>
		public void Reset()
		{
			Method = AbilityMethod.StandardArray;
			Fill(Assigned, Count, null);
			Fill(PointBuy, Count, 8);
			Pool = ArrayValues;
			SelectedPool = null;
			Rolled = new();
			Fill(RolledAssigned, Count, null);
			RollsLeft = 3;
			DiceRows = new();
		}

		//	Edit mode: the saved scores, already assigned (no new rolls); the added abilities follow in SyncExtras
		public void LoadFrom(CharacterBuild build)
		{
			Extras = new();
			Reset();
			Method = build.AbilityMethod;
			if (build.BaseScores.Count != 6)
			{
				return;
			}

			for (var i = 0; i < 6; i++)
			{
				switch (Method)
				{
					case AbilityMethod.PointBuy: PointBuy[i] = build.BaseScores[i]; break;
					case AbilityMethod.Roll: RolledAssigned[i] = build.BaseScores[i]; break;
					default: Assigned[i] = build.BaseScores[i]; break;
				}
			}
			if (Method == AbilityMethod.Roll)
			{
				Rolled = build.BaseScores.OrderByDescending(v => v).ToList();
				RollsLeft = 0;
			}
			Pool = Method == AbilityMethod.StandardArray ? new List<int>() : CharacterMath.StandardArray.ToList();
		}

		///	<summary>
		///	Follows the abilities the active modules add (a module chosen or removed): their slots appear or go, the saved
		///	values of the build fill the new ones, the pool of the array and the rolls follow. True when something changed.
		///	</summary>
		public bool SyncExtras(List<RuleEffect> definitions, CharacterBuild build)
		{
			var oldKeys = Extras.Select(e => e.Key).ToList();
			var newKeys = definitions.Select(e => e.Key).ToList();
			if (oldKeys.SequenceEqual(newKeys, StringComparer.OrdinalIgnoreCase))
			{
				Extras = definitions;
				return false;
			}

			int? Saved(string? key) => build.ExtraScores.FirstOrDefault(kv => string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase)) is { Key: not null } kv ? kv.Value : null;
			int? Old<T>(List<T> list, string? key, Func<T, int?> value)
			{
				var index = oldKeys.FindIndex(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase));
				return index >= 0 && 6 + index < list.Count ? value(list[6 + index]) : null;
			}

			var assigned = newKeys.Select(k => Old(Assigned, k, v => v) ?? (Method == AbilityMethod.StandardArray ? Saved(k) : null)).ToList();
			var points = newKeys.Select(k => Old(PointBuy, k, v => v) ?? Math.Clamp(Saved(k) ?? 8, 8, 15)).ToList();
			var rolled = newKeys.Select(k => Old(RolledAssigned, k, v => v) ?? (Method == AbilityMethod.Roll ? Saved(k) : null)).ToList();
			var hadRolls = Rolled.Count;

			Extras = definitions;
			Resize(Assigned, assigned);
			Resize(PointBuy, points);
			Resize(RolledAssigned, rolled);

			//	The array: its values minus the assigned ones (a value no longer in the array leaves its ability)
			if (Method == AbilityMethod.StandardArray)
			{
				var left = ArrayValues;
				for (var i = 0; i < Count; i++)
				{
					if (Assigned[i] is { } value && !left.Remove(value))
					{
						Assigned[i] = null;
					}
				}
				Pool = left;
			}

			//	Rolls: the saved values of an edited character join them; new rolls otherwise (one row per ability)
			if (Method == AbilityMethod.Roll && hadRolls > 0)
			{
				if (RollsLeft == 0 && rolled.All(v => v is not null) && hadRolls == 6)
				{
					Rolled = Rolled.Concat(rolled.Select(v => v!.Value)).OrderByDescending(v => v).ToList();
				}
				else if (hadRolls != Count)
				{
					Rolled = new();
					Fill(RolledAssigned, Count, null);
					DiceRows = new();
					RollsLeft = Math.Max(RollsLeft, 1);
				}
			}
			SelectedPool = null;
			return true;
		}

		private static void Resize<T>(List<T> list, List<T> extras)
		{
			if (list.Count > 6)
			{
				list.RemoveRange(6, list.Count - 6);
			}
			list.AddRange(extras);
		}

		///	<summary>The state of the ability score step in a form that can be saved with the draft and restored.</summary>
		public sealed class Snapshot
		{
			//	How the base scores are generated
			public AbilityMethod Method { get; set; } = AbilityMethod.StandardArray;

			//	The array value given to each ability
			public List<int?> Assigned { get; set; } = new();

			//	The point buy values
			public List<int> PointBuy { get; set; } = new();

			//	The array values not assigned yet
			public List<int> Pool { get; set; } = new();

			//	The scores rolled
			public List<int> Rolled { get; set; } = new();

			//	The rolled score given to each ability
			public List<int?> RolledAssigned { get; set; } = new();

			//	The rolls left
			public int RollsLeft { get; set; } = 3;

			//	The keys of the added abilities, in order
			public List<string> ExtraKeys { get; set; } = new();
		}

		///	<summary>The state as a snapshot to save.</summary>
		public Snapshot ToSnapshot() => new()
		{
			Method = Method,
			Assigned = Assigned.ToList(),
			PointBuy = PointBuy.ToList(),
			Pool = Pool.ToList(),
			Rolled = Rolled.ToList(),
			RolledAssigned = RolledAssigned.ToList(),
			RollsLeft = RollsLeft,
			ExtraKeys = Extras.Select(e => e.Key ?? string.Empty).ToList()
		};

		//	A draft: the added abilities come back as keys, SyncExtras puts their definitions back
		public void Restore(Snapshot snapshot)
		{
			Extras = snapshot.ExtraKeys.Take(RuleEffectRules.MaxExtraAbilities * 4).Select(k => new RuleEffect { Kind = RuleEffectKind.ExtraAbility, Key = k, Value = 10 }).ToList();
			Reset();
			Method = snapshot.Method;
			for (var i = 0; i < Count; i++)
			{
				Assigned[i] = i < snapshot.Assigned.Count ? snapshot.Assigned[i] : null;
				PointBuy[i] = i < snapshot.PointBuy.Count ? Math.Clamp(snapshot.PointBuy[i], 8, 15) : 8;
				RolledAssigned[i] = i < snapshot.RolledAssigned.Count ? snapshot.RolledAssigned[i] : null;
			}
			Pool = snapshot.Pool.ToList();
			Rolled = snapshot.Rolled.ToList();
			RollsLeft = Math.Clamp(snapshot.RollsLeft, 0, 3);
		}

		///	<summary>The base score of an ability by the method chosen; null when not assigned.</summary>
		public int? Base(int index) => Method switch
		{
			AbilityMethod.PointBuy => PointBuy[index],
			AbilityMethod.Roll => RolledAssigned[index],
			_ => Assigned[index]
		};

		//	Writes the scores into the build when all of them are set (otherwise none)
		public void WriteTo(CharacterBuild build)
		{
			build.AbilityMethod = Method;
			var values = Enumerable.Range(0, Count).Select(Base).ToList();
			var complete = values.All(v => v is not null);
			build.BaseScores = complete ? values.Take(6).Select(v => v!.Value).ToList() : new List<int>();
			build.ExtraScores = complete
				? Extras.Select((e, i) => (e.Key, Value: values[6 + i]!.Value)).Where(x => x.Key is not null).ToDictionary(x => x.Key!, x => x.Value)
				: new Dictionary<string, int>();
		}
	}
}
