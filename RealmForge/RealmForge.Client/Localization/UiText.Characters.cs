using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;
using RealmForge.Shared.Localization;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	The steps of the character wizard, in the order of the Player's Handbook; the number is also the step shown to the player.
	///	</summary>
	public enum WizardStep
	{
		Identity = 1,
		Species = 2,
		Class = 3,
		Background = 4,
		Abilities = 5,
		Progression = 6,
		Languages = 7,
		Equipment = 8,
		Spells = 9,
		Details = 10,
		Summary = 11
	}

	///	<summary>
	///	Texts of the characters: list, creation wizard, sheet and PDF. The 2014 rules use the terms of the 2014
	///	Manuale del Giocatore (razza, linguaggi), the 2024 rules those of the 2024 one (specie, lingue).
	///	</summary>
	public static partial class UiText
	{
		private static string T(LanguageCode lang, string it, string en) => lang == LanguageCode.It ? it : en;

		private static bool Is2014(RulesetVersion ruleset) => ruleset == RulesetVersion.Dnd5e_2014;

		// ===== List =====

		///	<summary>The text "Characters", in the reader's language.</summary>
		public static string NavCharacters(LanguageCode lang) => T(lang, "Personaggi", "Characters");

		///	<summary>The title "Your characters", in the reader's language.</summary>
		public static string CharactersTitle(LanguageCode lang) => T(lang, "I tuoi personaggi", "Your characters");

		///	<summary>
		///	The subtitle "The heroes you have forged. They are private: only you can see them.", in the reader's
		///	language.
		///	</summary>
		public static string CharactersSubtitle(LanguageCode lang) => T(lang,
			"Gli eroi che hai forgiato. Sono privati: li vedi soltanto tu.",
			"The heroes you have forged. They are private: only you can see them.");

		///	<summary>The text "Sign in to forge and keep your characters.", in the reader's language.</summary>
		public static string CharactersSignIn(LanguageCode lang) => T(lang,
			"Accedi per forgiare e conservare i tuoi personaggi.",
			"Sign in to forge and keep your characters.");

		///	<summary>
		///	The text of an empty list "You have not forged any character yet.", in the reader's language.
		///	</summary>
		public static string CharactersEmpty(LanguageCode lang) => T(lang, "Non hai ancora forgiato nessun personaggio.", "You have not forged any character yet.");

		///	<summary>The label of the button "Forge a character", in the reader's language.</summary>
		public static string BtnNewCharacter(LanguageCode lang) => T(lang, "Forgia un personaggio", "Forge a character");

		///	<summary>The loading message "Opening the hall of heroes...", in the reader's language.</summary>
		public static string LoadingCharacters(LanguageCode lang) => T(lang, "Apertura degli archivi degli eroi...", "Opening the hall of heroes...");

		///	<summary>The text "Level {level}", with level, in the reader's language.</summary>
		public static string CharacterLevel(int level, LanguageCode lang) => T(lang, $"Livello {level}", $"Level {level}");

		///	<summary>
		///	The warning "Do you want to delete the character “{name}”? You can restore it from the…", with name, in
		///	the reader's language.
		///	</summary>
		public static string DeleteCharacterWarning(string name, LanguageCode lang) => T(lang,
			$"Vuoi eliminare il personaggio \"{name}\"? Potrai recuperarlo dal cestino per 3 giorni.",
			$"Do you want to delete the character \"{name}\"? You can restore it from the bin for 3 days.");

		///	<summary>The label of the button "All characters", in the reader's language.</summary>
		public static string BtnBackToCharacters(LanguageCode lang) => T(lang, "Tutti i personaggi", "All characters");

		///	<summary>The label of the button "Back to the campaign", in the reader's language.</summary>
		public static string BtnBackToCampaign(LanguageCode lang) => T(lang, "Torna alla campagna", "Back to the campaign");

		///	<summary>The label of the button "Back to the sheet", in the reader's language.</summary>
		public static string BtnBackToSheet(LanguageCode lang) => T(lang, "Torna alla scheda", "Back to the sheet");

		///	<summary>
		///	The message when it is not found "Character not found: it may have been deleted, or it belongs to another
		///	account.", in the reader's language.
		///	</summary>
		public static string CharacterNotFound(LanguageCode lang) => T(lang,
			"Personaggio non trovato: forse è stato eliminato, oppure appartiene a un altro account.",
			"Character not found: it may have been deleted, or it belongs to another account.");

		///	<summary>
		///	The text "The rules of the edition could not be loaded. Try again in a moment.", in the reader's
		///	language.
		///	</summary>
		public static string RulesUnavailable(LanguageCode lang) => T(lang,
			"Non è stato possibile caricare le regole dell'edizione. Riprova tra poco.",
			"The rules of the edition could not be loaded. Try again in a moment.");

		// ===== Wizard =====

		///	<summary>The title "Character creation", in the reader's language.</summary>
		public static string WizardTitle(LanguageCode lang) => T(lang, "Creazione del personaggio", "Character creation");

		///	<summary>The title "Edit character", in the reader's language.</summary>
		public static string WizardEditTitle(LanguageCode lang) => T(lang, "Modifica del personaggio", "Edit character");

		///	<summary>The title "Level up", in the reader's language.</summary>
		public static string WizardLevelUpTitle(LanguageCode lang) => T(lang, "Avanzamento di livello", "Level up");

		///	<summary>The name of each wizard step, in the reader's language.</summary>
		public static string WizardStepName(WizardStep step, RulesetVersion ruleset, LanguageCode lang) => step switch
		{
			WizardStep.Identity => T(lang, "Edizione e identità", "Edition and identity"),
			WizardStep.Species => Is2014(ruleset) ? T(lang, "Razza", "Race") : T(lang, "Specie", "Species"),
			WizardStep.Class => T(lang, "Classe", "Class"),
			WizardStep.Background => T(lang, "Background", "Background"),
			WizardStep.Abilities => T(lang, "Punteggi di caratteristica", "Ability scores"),
			WizardStep.Progression => T(lang, "Livelli e multiclasse", "Levels and multiclassing"),
			WizardStep.Languages => Is2014(ruleset) ? T(lang, "Linguaggi", "Languages") : T(lang, "Lingue", "Languages"),
			WizardStep.Equipment => T(lang, "Equipaggiamento", "Equipment"),
			WizardStep.Spells => T(lang, "Incantesimi", "Spells"),
			WizardStep.Details => T(lang, "Allineamento e dettagli", "Alignment and details"),
			_ => T(lang, "Riepilogo", "Summary")
		};

		///	<summary>The title "Hero recap", in the reader's language.</summary>
		public static string RecapTitle(LanguageCode lang) => T(lang, "Resoconto eroe", "Hero recap");

		///	<summary>The text "Nameless hero", in the reader's language.</summary>
		public static string RecapNoName(LanguageCode lang) => T(lang, "Eroe senza nome", "Nameless hero");

		///	<summary>
		///	The text "Race, class and background to choose" when Is2014(ruleset), else "Class, species and background
		///	to choose", with ruleset, in the reader's language.
		///	</summary>
		public static string RecapToChoose(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang, "Razza, classe e background da scegliere", "Race, class and background to choose")
			: T(lang, "Classe, specie e background da scegliere", "Class, species and background to choose");

		///	<summary>The text "Level {level}", with level, in the reader's language.</summary>
		public static string RecapLevel(int level, LanguageCode lang) => T(lang, $"Livello {level}", $"Level {level}");

		///	<summary>
		///	The text "Story advancement" when type == AdvancementType.Milestone, else "Advancement: XP", with type,
		///	in the reader's language.
		///	</summary>
		public static string RecapAdvancement(AdvancementType type, LanguageCode lang) => type == AdvancementType.Milestone
			? T(lang, "Avanzamento narrativo", "Story advancement")
			: T(lang, "Avanzamento: PE", "Advancement: XP");

		///	<summary>The text "AC", in the reader's language.</summary>
		public static string RecapArmor(LanguageCode lang) => T(lang, "CA", "AC");

		///	<summary>The text "HP", in the reader's language.</summary>
		public static string RecapHitPoints(LanguageCode lang) => T(lang, "PF", "HP");

		///	<summary>The text "Init", in the reader's language.</summary>
		public static string RecapInitiative(LanguageCode lang) => T(lang, "Iniz", "Init");

		///	<summary>The text "Prof", in the reader's language.</summary>
		public static string RecapProficiency(LanguageCode lang) => T(lang, "Comp", "Prof");

		///	<summary>The text "Steps", in the reader's language.</summary>
		public static string RecapSteps(LanguageCode lang) => T(lang, "Riepilogo passaggi", "Steps");

		///	<summary>The text "Now", in the reader's language.</summary>
		public static string RecapNow(LanguageCode lang) => T(lang, "In corso", "Now");

		///	<summary>The text "Edit", in the reader's language.</summary>
		public static string RecapEdit(LanguageCode lang) => T(lang, "Modifica", "Edit");

		///	<summary>The text "Saves", in the reader's language.</summary>
		public static string RecapSaves(LanguageCode lang) => T(lang, "TS", "Saves");

		///	<summary>The text "Darkvision", in the reader's language.</summary>
		public static string RecapDarkvision(LanguageCode lang) => T(lang, "Scurovisione", "Darkvision");

		///	<summary>The text "{count} items", with count, in the reader's language.</summary>
		public static string RecapItems(int count, LanguageCode lang) => T(lang, count == 1 ? "1 oggetto" : $"{count} oggetti", count == 1 ? "1 item" : $"{count} items");

		///	<summary>
		///	The text "No spells" when count == 0, else "{count} spells", with count, in the reader's language.
		///	</summary>
		public static string RecapSpells(int count, LanguageCode lang) => count == 0 ? T(lang, "Nessun incantesimo", "No spells") : T(lang, count == 1 ? "1 incantesimo" : $"{count} incantesimi", count == 1 ? "1 spell" : $"{count} spells");

		///	<summary>The text "Ready to forge", in the reader's language.</summary>
		public static string RecapReady(LanguageCode lang) => T(lang, "Pronto da forgiare", "Ready to forge");

		///	<summary>The text "Some choices are missing", in the reader's language.</summary>
		public static string RecapNotReady(LanguageCode lang) => T(lang, "Ci sono scelte da completare", "Some choices are missing");

		///	<summary>The hint of each wizard step, in the reader's language.</summary>
		public static string RecapStepHint(WizardStep step, RulesetVersion ruleset, LanguageCode lang) => step switch
		{
			WizardStep.Identity => T(lang, "Edizione, nome, livello", "Edition, name, level"),
			WizardStep.Class => T(lang, "Classe di partenza e abilità", "Starting class and skills"),
			WizardStep.Background => Is2014(ruleset) ? T(lang, "Competenze e privilegio", "Proficiencies and feature") : T(lang, "Incrementi e talento di origine", "Increases and origin feat"),
			WizardStep.Species => T(lang, "Taglia, velocità e tratti", "Size, speed and traits"),
			WizardStep.Abilities => T(lang, "Serie standard, acquisto a punti o tiri", "Standard array, point buy or rolls"),
			WizardStep.Progression => T(lang, "Livelli, sottoclassi e scelte di classe", "Levels, subclasses and class choices"),
			WizardStep.Languages => T(lang, "Lingue conosciute", "Known languages"),
			WizardStep.Equipment => T(lang, "Dotazione, oro e cosa indossare", "Gear, gold and what to wear"),
			WizardStep.Spells => T(lang, "Trucchetti e incantesimi", "Cantrips and spells"),
			WizardStep.Details => T(lang, "Allineamento, tratti e storia", "Alignment, traits and story"),
			_ => T(lang, "Controllo e creazione della scheda", "Check and create the sheet")
		};

		///	<summary>The text "Step {step} of {total} ·", with step and total, in the reader's language.</summary>
		public static string WizardStepOf(int step, int total, LanguageCode lang) => T(lang, $"Passo {step} di {total} · ", $"Step {step} of {total} · ");

		///	<summary>The label of the button "Next", in the reader's language.</summary>
		public static string BtnWizardNext(LanguageCode lang) => T(lang, "Avanti", "Next");

		///	<summary>The label of the button "Back", in the reader's language.</summary>
		public static string BtnWizardBack(LanguageCode lang) => T(lang, "Indietro", "Back");

		///	<summary>The label of the button "Forge the character", in the reader's language.</summary>
		public static string BtnWizardForge(LanguageCode lang) => T(lang, "Forgia il personaggio", "Forge the character");

		///	<summary>The label of the button "Save the changes", in the reader's language.</summary>
		public static string BtnWizardSave(LanguageCode lang) => T(lang, "Salva le modifiche", "Save the changes");

		///	<summary>The text "Forging...", in the reader's language.</summary>
		public static string WizardSaving(LanguageCode lang) => T(lang, "Forgiatura in corso...", "Forging...");

		///	<summary>The loading message "Preparing the forge...", in the reader's language.</summary>
		public static string WizardLoading(LanguageCode lang) => T(lang, "Preparazione della forgia...", "Preparing the forge...");

		///	<summary>The error "The character could not be saved:", in the reader's language.</summary>
		public static string ErrSave(LanguageCode lang) => T(lang, "Non è stato possibile salvare il personaggio:", "The character could not be saved:");

		///	<summary>The text "Complete this step to go on:", in the reader's language.</summary>
		public static string WizardStepIncomplete(LanguageCode lang) => T(lang, "Completa questo passo per proseguire:", "Complete this step to go on:");

		///	<summary>
		///	The introduction "2014 rules: you choose the race (which gives the ability increases and the…" when
		///	Is2014(ruleset), else "2024 rules: you choose the class, then the origin (the background gives the…",
		///	with ruleset, in the reader's language.
		///	</summary>
		public static string EditionIntro(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang,
				"Regole del 2014: si sceglie la razza (che dà gli incrementi di caratteristica e i linguaggi), poi la classe, i punteggi e infine il background, con i suoi tratti di personalità.",
				"2014 rules: you choose the race (which gives the ability increases and the languages), then the class, the scores and finally the background with its personality traits.")
			: T(lang,
				"Regole del 2024: si sceglie la classe, poi l'origine (il background dà gli incrementi di caratteristica e un talento di origine; la specie dà i tratti), i punteggi e l'allineamento.",
				"2024 rules: you choose the class, then the origin (the background gives the ability increases and an Origin feat; the species gives its traits), the scores and the alignment.");

		///	<summary>The label "Edition", in the reader's language.</summary>
		public static string LabelEdition(LanguageCode lang) => T(lang, "Edizione", "Edition");

		///	<summary>The label "Name", in the reader's language.</summary>
		public static string LabelCharacterName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The placeholder "Your hero's name", in the reader's language.</summary>
		public static string PlaceholderCharacterName(LanguageCode lang) => T(lang, "Il nome del tuo eroe", "Your hero's name");

		///	<summary>The label "Starting level", in the reader's language.</summary>
		public static string LabelStartingLevel(LanguageCode lang) => T(lang, "Livello di partenza", "Starting level");

		///	<summary>The label "Alignment", in the reader's language.</summary>
		public static string LabelAlignment(LanguageCode lang) => T(lang, "Allineamento", "Alignment");

		///	<summary>The label "Suggested personality traits", in the reader's language.</summary>
		public static string LabelSuggestedTraits(LanguageCode lang) => T(lang, "Tratti caratteriali suggeriti", "Suggested personality traits");

		// Species / race
		public static string LabelSpecies(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset) ? T(lang, "Razza", "Race") : T(lang, "Specie", "Species");

		///	<summary>
		///	The label "Subrace" when Is2014(ruleset), else "Lineage", with ruleset, in the reader's language.
		///	</summary>
		public static string LabelSubspecies(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset) ? T(lang, "Sottorazza", "Subrace") : T(lang, "Discendenza", "Lineage");

		///	<summary>The label "Size", in the reader's language.</summary>
		public static string LabelSize(LanguageCode lang) => T(lang, "Taglia", "Size");

		///	<summary>
		///	The label "Racial traits" when Is2014(ruleset), else "Species traits", with ruleset, in the reader's
		///	language.
		///	</summary>
		public static string LabelSpeciesTraits(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset) ? T(lang, "Tratti razziali", "Racial traits") : T(lang, "Tratti della specie", "Species traits");

		///	<summary>The label "Racial increases", in the reader's language.</summary>
		public static string LabelRacialIncreases(LanguageCode lang) => T(lang, "Incrementi razziali", "Racial increases");

		///	<summary>
		///	The label "Choose {count} abilities to increase by 1", with count, in the reader's language.
		///	</summary>
		public static string LabelChooseIncreases(int count, LanguageCode lang) => T(lang, $"Scegli {count} caratteristiche da aumentare di 1", $"Choose {count} abilities to increase by 1");

		///	<summary>The label "Trait skills (choose {count})", with count, in the reader's language.</summary>
		public static string LabelSpeciesSkills(int count, LanguageCode lang) => T(lang, $"Abilità dei tratti (scegline {count})", $"Trait skills (choose {count})");

		///	<summary>The label "Trait proficiencies", in the reader's language.</summary>
		public static string LabelFixedSkills(LanguageCode lang) => T(lang, "Competenze dei tratti", "Trait proficiencies");

		///	<summary>
		///	The label "Feat (variant human)" when Is2014(ruleset), else "Origin feat (Versatile)", with ruleset, in
		///	the reader's language.
		///	</summary>
		public static string LabelSpeciesFeat(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang, "Talento (umano variante)", "Feat (variant human)")
			: T(lang, "Talento di origine (Versatile)", "Origin feat (Versatile)");

		///	<summary>The label "Wizard cantrip (high elf)", in the reader's language.</summary>
		public static string LabelSpeciesCantrip(LanguageCode lang) => T(lang, "Trucchetto del mago (alto elfo)", "Wizard cantrip (high elf)");

		// Class
		public static string LabelClass(LanguageCode lang) => T(lang, "Classe", "Class");

		///	<summary>The label "Starting class", in the reader's language.</summary>
		public static string LabelStartingClass(LanguageCode lang) => T(lang, "Classe iniziale", "Starting class");

		///	<summary>The label "Subclass", in the reader's language.</summary>
		public static string LabelSubclassChoice(LanguageCode lang) => T(lang, "Sottoclasse", "Subclass");

		///	<summary>The text "Chosen at level {level}", with level, in the reader's language.</summary>
		public static string NoSubclassYet(int level, LanguageCode lang) => T(lang, $"Si sceglie al {level}° livello", $"Chosen at level {level}");

		///	<summary>The label "Class skills (choose {count})", with count, in the reader's language.</summary>
		public static string LabelClassSkills(int count, LanguageCode lang) => T(lang, $"Abilità di classe (scegline {count})", $"Class skills (choose {count})");

		///	<summary>
		///	The hint "Dashed skills are already proficiencies of the character.", in the reader's language.
		///	</summary>
		public static string HintBackgroundSkills(LanguageCode lang) => T(lang, "Le abilità tratteggiate sono già competenze del personaggio.", "Dashed skills are already proficiencies of the character.");

		///	<summary>The label "Features up to level {level}", with level, in the reader's language.</summary>
		public static string LabelFeaturesUpToLevel(int level, LanguageCode lang) => T(lang, $"Privilegi fino al {level}° livello", $"Features up to level {level}");

		// Background and origin increases
		public static string LabelBackground(LanguageCode lang) => T(lang, "Background", "Background");

		///	<summary>The label "Distribution", in the reader's language.</summary>
		public static string LabelBonusMode(LanguageCode lang) => T(lang, "Distribuzione", "Distribution");

		///	<summary>The name of each ability bonus mode, in the reader's language.</summary>
		public static string BonusModeName(AbilityBonusMode mode, LanguageCode lang) => mode switch
		{
			AbilityBonusMode.TwoAndOne => T(lang, "+2 e +1", "+2 and +1"),
			AbilityBonusMode.ThreeOnes => T(lang, "+1 a tre caratteristiche", "+1 to three scores"),
			_ => T(lang, "+1 a tutte le caratteristiche", "+1 to every score")
		};

		///	<summary>The label "+2 to", in the reader's language.</summary>
		public static string LabelPlusTwo(LanguageCode lang) => T(lang, "+2 a", "+2 to");

		///	<summary>The label "+1 to", in the reader's language.</summary>
		public static string LabelPlusOne(LanguageCode lang) => T(lang, "+1 a", "+1 to");

		///	<summary>The text "+1 to two scores", in the reader's language.</summary>
		public static string AsiSplit(LanguageCode lang) => T(lang, "+1 a due caratteristiche", "+1 to two scores");

		///	<summary>The text "+2 to one score", in the reader's language.</summary>
		public static string AsiDouble(LanguageCode lang) => T(lang, "+2 a una caratteristica", "+2 to one score");

		///	<summary>The text "already at the maximum (20)", in the reader's language.</summary>
		public static string AsiCapped(LanguageCode lang) => T(lang, "già al massimo (20)", "already at the maximum (20)");

		///	<summary>
		///	The text "{count} feats are not available: prerequisites not met at this level, or…", with count, in the
		///	reader's language.
		///	</summary>
		public static string FeatsHidden(int count, LanguageCode lang) => T(lang,
			$"{count} talenti non sono disponibili: prerequisiti non soddisfatti a questo livello o già presi.",
			$"{count} feats are not available: prerequisites not met at this level, or already taken.");

		///	<summary>The label "Ability score increases", in the reader's language.</summary>
		public static string LabelAbilityIncreases(LanguageCode lang) => T(lang, "Incrementi dei punteggi di caratteristica", "Ability score increases");

		///	<summary>
		///	The hint "The background lists three abilities: increase one by 2 and another by 1, or…", in the reader's
		///	language.
		///	</summary>
		public static string HintIncreases2024(LanguageCode lang) => T(lang,
			"Il background indica tre caratteristiche: aumentane una di 2 e un'altra di 1, oppure tutte e tre di 1. Nessun punteggio può superare 20.",
			"The background lists three abilities: increase one by 2 and another by 1, or all three by 1. No score can exceed 20.");

		///	<summary>
		///	The hint "Homebrew race: apply the increases listed in its traits.", in the reader's language.
		///	</summary>
		public static string HintIncreasesHomebrew2014(LanguageCode lang) => T(lang,
			"Razza Homebrew: applica gli incrementi indicati nei suoi tratti.",
			"Homebrew race: apply the increases listed in its traits.");

		///	<summary>The title "Origin feat", in the reader's language.</summary>
		public static string LabelOriginFeatTitle(LanguageCode lang) => T(lang, "Talento di origine", "Origin feat");

		///	<summary>The label "Background feature", in the reader's language.</summary>
		public static string LabelBackgroundFeature(LanguageCode lang) => T(lang, "Privilegio del background", "Background feature");

		///	<summary>The label "{count} of your choice", with count, in the reader's language.</summary>
		public static string LabelLanguageChoices(int count, LanguageCode lang) => T(lang, $"{count} a scelta", $"{count} of your choice");

		// Ability scores
		public static string LabelMethod(LanguageCode lang) => T(lang, "Metodo", "Method");

		///	<summary>The name of each ability method, in the reader's language.</summary>
		public static string AbilityMethodName(AbilityMethod method, LanguageCode lang) => method switch
		{
			AbilityMethod.StandardArray => T(lang, "Serie standard", "Standard array"),
			AbilityMethod.PointBuy => T(lang, "Acquisto a punti", "Point buy"),
			_ => T(lang, "Tiro dei dadi (4d6)", "Dice roll (4d6)")
		};

		///	<summary>The hint of each ability method, in the reader's language.</summary>
		public static string AbilityMethodHint(AbilityMethod method, LanguageCode lang) => method switch
		{
			AbilityMethod.StandardArray => T(lang,
				"Assegna i valori 15, 14, 13, 12, 10 e 8: scegli un valore e poi la caratteristica. Puoi partire dalla disposizione consigliata per la classe.",
				"Assign 15, 14, 13, 12, 10 and 8: pick a value, then the ability. You can start from the arrangement suggested for the class."),
			AbilityMethod.PointBuy => T(lang,
				"Ogni caratteristica parte da 8 e arriva al massimo a 15: hai 27 punti da spendere (14 costa 7, 15 costa 9).",
				"Every score starts at 8 and goes up to 15: you have 27 points to spend (14 costs 7, 15 costs 9)."),
			_ => T(lang,
				"Tira 4d6 sei volte e scarta il dado più basso di ogni tiro; poi assegna i risultati. Hai tre tentativi.",
				"Roll 4d6 six times and drop the lowest die of each roll, then assign the results. You have three attempts.")
		};

		///	<summary>The label of the button "Suggested arrangement", in the reader's language.</summary>
		public static string BtnSuggestedArray(LanguageCode lang) => T(lang, "Disposizione consigliata", "Suggested arrangement");

		///	<summary>The label of the button "Assign", in the reader's language.</summary>
		public static string BtnAssign(LanguageCode lang) => T(lang, "Assegna", "Assign");

		///	<summary>The text "Points left: {points}", with points, in the reader's language.</summary>
		public static string PointsLeft(int points, LanguageCode lang) => T(lang, $"Punti rimanenti: {points}", $"Points left: {points}");

		///	<summary>
		///	The label of the button "Roll the dice [{left}/3]", with left, in the reader's language.
		///	</summary>
		public static string BtnRollDice(int left, LanguageCode lang) => T(lang, $"Tira i dadi [{left}/3]", $"Roll the dice [{left}/3]");

		///	<summary>The text "No rolls left", in the reader's language.</summary>
		public static string NoRollsLeft(LanguageCode lang) => T(lang, "Tentativi esauriti", "No rolls left");

		///	<summary>The title "Reroll the dice?", in the reader's language.</summary>
		public static string RerollTitle(LanguageCode lang) => T(lang, "Ritirare i dadi?", "Reroll the dice?");

		///	<summary>
		///	The text "The current scores will be lost for good. Rolls left: {left}.", with left, in the reader's
		///	language.
		///	</summary>
		public static string RerollText(int left, LanguageCode lang) => T(lang,
			$"I punteggi ottenuti andranno persi e non potrai tornare indietro. Tentativi rimasti: {left}.",
			$"The current scores will be lost for good. Rolls left: {left}.");

		///	<summary>The label of the button "Reroll", in the reader's language.</summary>
		public static string BtnReroll(LanguageCode lang) => T(lang, "Ritira", "Reroll");

		///	<summary>The label "Final scores", in the reader's language.</summary>
		public static string LabelFinalScores(LanguageCode lang) => T(lang, "Punteggi finali", "Final scores");

		///	<summary>The label "Base", in the reader's language.</summary>
		public static string LabelBaseScore(LanguageCode lang) => T(lang, "Base", "Base");

		///	<summary>The label "Origin", in the reader's language.</summary>
		public static string LabelOriginBonus(LanguageCode lang) => T(lang, "Origine", "Origin");

		///	<summary>The label "Levels and feats", in the reader's language.</summary>
		public static string LabelLevelBonus(LanguageCode lang) => T(lang, "Livelli e talenti", "Levels and feats");

		// Progression
		public static string HintProgression(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang,
				"Ogni livello si prende in una classe: per una nuova classe servono 13 nelle caratteristiche primarie di tutte le classi. Ai livelli di classe 4, 8, 12, 16 e 19 (anche 6 e 14 per il guerriero, 10 per il ladro) aumenti i punteggi (+2 a uno o +1 a due) oppure scegli un talento.",
				"Each level is taken in a class: a new class needs 13 in the primary abilities of every class. At class levels 4, 8, 12, 16 and 19 (also 6 and 14 for the fighter, 10 for the rogue) you raise your scores (+2 to one or +1 to two) or take a feat.")
			: T(lang,
				"Ogni livello si prende in una classe: per una nuova classe servono 13 nelle caratteristiche primarie di tutte le classi. Ai livelli di classe 4, 8, 12 e 16 (anche 6 e 14 per il guerriero, 10 per il ladro) scegli il talento Aumento dei Punteggi di Caratteristica o un altro talento; al 19° un Dono Epico.",
				"Each level is taken in a class: a new class needs 13 in the primary abilities of every class. At class levels 4, 8, 12 and 16 (also 6 and 14 for the fighter, 10 for the rogue) you take the Ability Score Improvement feat or another feat; at 19 an Epic Boon.");

		///	<summary>The label "Level {level}", with level, in the reader's language.</summary>
		public static string LabelLevelRow(int level, LanguageCode lang) => T(lang, $"{level}° livello", $"Level {level}");

		///	<summary>The label "{className} {level}", with className and level, the same in both languages.</summary>
		public static string LabelClassLevel(string className, int level, LanguageCode lang) => $"{className} {level}";

		///	<summary>The label "Hit points", in the reader's language.</summary>
		public static string LabelHitPointsGain(LanguageCode lang) => T(lang, "Punti ferita", "Hit points");

		///	<summary>The text "Maximum of the d{die}", with die, in the reader's language.</summary>
		public static string HitPointsMaximum(int die, LanguageCode lang) => T(lang, $"Massimo del d{die}", $"Maximum of the d{die}");

		///	<summary>The text "Fixed ({value})", with value, in the reader's language.</summary>
		public static string HitPointsFixed(int value, LanguageCode lang) => T(lang, $"Fisso ({value})", $"Fixed ({value})");

		///	<summary>The text "{value} HP", with value, in the reader's language.</summary>
		public static string HitPointsShort(int value, LanguageCode lang) => T(lang, $"{value} PF", $"{value} HP");

		///	<summary>The text "+{value} HP", with value, in the reader's language.</summary>
		public static string HitPointsGainShort(int value, LanguageCode lang) => T(lang, $"+{value} PF", $"+{value} HP");

		///	<summary>The text "The die was rolled: the result stays", in the reader's language.</summary>
		public static string HitPointsRollFinal(LanguageCode lang) => T(lang, "Il dado è stato tirato: il risultato resta", "The die was rolled: the result stays");

		///	<summary>The text "Total level", in the reader's language.</summary>
		public static string LevelUpTotalLevel(LanguageCode lang) => T(lang, "Livello totale", "Total level");

		///	<summary>The text "Total hit points", in the reader's language.</summary>
		public static string LevelUpTotalHp(LanguageCode lang) => T(lang, "Punti ferita totali", "Total hit points");

		///	<summary>The text "Constitution {mod} per level", with mod, in the reader's language.</summary>
		public static string LevelUpConPerLevel(string mod, LanguageCode lang) => T(lang, $"Costituzione {mod} per livello", $"Constitution {mod} per level");

		///	<summary>The text "Hit dice and proficiency", in the reader's language.</summary>
		public static string LevelUpHitDice(LanguageCode lang) => T(lang, "Dadi vita e competenza", "Hit dice and proficiency");

		///	<summary>The text "Proficiency bonus", in the reader's language.</summary>
		public static string LevelUpProficiency(LanguageCode lang) => T(lang, "Bonus di competenza", "Proficiency bonus");

		///	<summary>The text "Class of the next level (multiclass)", in the reader's language.</summary>
		public static string LevelUpNextClass(LanguageCode lang) => T(lang, "Classe del prossimo livello (multiclasse)", "Class of the next level (multiclass)");

		///	<summary>The text "Open or close the level", in the reader's language.</summary>
		public static string LevelUpToggle(LanguageCode lang) => T(lang, "Apri o chiudi il livello", "Open or close the level");

		///	<summary>The text "Class of the level", in the reader's language.</summary>
		public static string LevelUpLevelClass(LanguageCode lang) => T(lang, "Classe del livello", "Class of the level");

		///	<summary>The hint "Another class to multiclass", in the reader's language.</summary>
		public static string LevelUpLevelClassHint(LanguageCode lang) => T(lang, "Un'altra classe per il multiclasse", "Another class to multiclass");

		///	<summary>The text "Features at this level:", in the reader's language.</summary>
		public static string LevelUpFeatures(LanguageCode lang) => T(lang, "Privilegi a questo livello:", "Features at this level:");

		///	<summary>The text "Subclass to choose", in the reader's language.</summary>
		public static string LevelUpPendingSubclass(LanguageCode lang) => T(lang, "Sottoclasse da scegliere", "Subclass to choose");

		///	<summary>The text "Epic Boon to choose", in the reader's language.</summary>
		public static string LevelUpPendingBoon(LanguageCode lang) => T(lang, "Dono epico da scegliere", "Epic Boon to choose");

		///	<summary>
		///	The text "Feat to choose" when ruleset == RulesetVersion.Dnd5e_2024, else "Improvement or feat to
		///	choose", with ruleset, in the reader's language.
		///	</summary>
		public static string LevelUpPendingImprovement(RulesetVersion ruleset, LanguageCode lang) => ruleset == RulesetVersion.Dnd5e_2024
			? T(lang, "Talento da scegliere", "Feat to choose")
			: T(lang, "Aumento o talento da scegliere", "Improvement or feat to choose");

		///	<summary>The text "Complete", in the reader's language.</summary>
		public static string LevelUpDone(LanguageCode lang) => T(lang, "Completo", "Complete");

		///	<summary>The text "Rolled: {value}", with value, in the reader's language.</summary>
		public static string HitPointsRolled(int value, LanguageCode lang) => T(lang, $"Tirato: {value}", $"Rolled: {value}");

		///	<summary>The label of the button "Roll d{die}", with die, in the reader's language.</summary>
		public static string BtnRollHitDie(int die, LanguageCode lang) => T(lang, $"Tira d{die}", $"Roll d{die}");

		///	<summary>
		///	The label "Ability Score Improvement or feat" when Is2014(ruleset), else "Feat", with ruleset, in the
		///	reader's language.
		///	</summary>
		public static string LabelImprovement(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang, "Aumento dei punteggi di caratteristica o talento", "Ability Score Improvement or feat")
			: T(lang, "Talento", "Feat");

		///	<summary>The label "Epic Boon (or another feat)", in the reader's language.</summary>
		public static string LabelEpicBoon(LanguageCode lang) => T(lang, "Dono Epico (o un altro talento)", "Epic Boon (or another feat)");

		///	<summary>The text "Ability score increase", in the reader's language.</summary>
		public static string OptionPlainImprovement(LanguageCode lang) => T(lang, "Aumento dei punteggi", "Ability score increase");

		///	<summary>The text "Feat", in the reader's language.</summary>
		public static string OptionTakeFeat(LanguageCode lang) => T(lang, "Talento", "Feat");

		///	<summary>The label "Feat", in the reader's language.</summary>
		public static string LabelFeat(LanguageCode lang) => T(lang, "Talento", "Feat");

		///	<summary>The text "— choose a feat —", in the reader's language.</summary>
		public static string NoFeatChosen(LanguageCode lang) => T(lang, "— scegli un talento —", "— choose a feat —");

		///	<summary>The label of the button "+ Add a level", in the reader's language.</summary>
		public static string BtnAddLevel(LanguageCode lang) => T(lang, "+ Aggiungi un livello", "+ Add a level");

		///	<summary>The label of the button "Remove the last level", in the reader's language.</summary>
		public static string BtnRemoveLevel(LanguageCode lang) => T(lang, "Rimuovi l'ultimo livello", "Remove the last level");

		///	<summary>
		///	The label "{className} choices (level {level})", with className and level, in the reader's language.
		///	</summary>
		public static string LabelClassChoices(string className, int level, LanguageCode lang) => T(lang, $"Scelte di {className} ({level}° livello)", $"{className} choices (level {level})");

		///	<summary>The label "Multiclass skill", in the reader's language.</summary>
		public static string LabelMulticlassSkill(LanguageCode lang) => T(lang, "Abilità della multiclasse", "Multiclass skill");

		///	<summary>
		///	The label "Expertise (choose {count} proficient skills)", with count, in the reader's language.
		///	</summary>
		public static string LabelExpertise(int count, LanguageCode lang) => T(lang, $"Maestria (scegli {count} abilità con competenza)", $"Expertise (choose {count} proficient skills)");

		///	<summary>The label "Fighting Style", in the reader's language.</summary>
		public static string LabelFightingStyle(LanguageCode lang) => T(lang, "Stile di combattimento", "Fighting Style");

		///	<summary>
		///	The label "Primal Order" when classKey == "druid", else "Divine Order", with classKey, in the reader's
		///	language.
		///	</summary>
		public static string LabelOrder(string? classKey, LanguageCode lang) => classKey == "druid" ? T(lang, "Ordine primordiale", "Primal Order") : T(lang, "Ordine divino", "Divine Order");

		///	<summary>The label "Quantity", in the reader's language.</summary>
		public static string LabelQuantity(LanguageCode lang) => T(lang, "Quantità", "Quantity");

		///	<summary>The text "Failed automatically ({causes})", with causes, in the reader's language.</summary>
		public static string RollAutoFail(string causes, LanguageCode lang) => T(lang, $"Fallito in automatico ({causes})", $"Failed automatically ({causes})");

		///	<summary>
		///	The text "{causes}: −{penalty}" when penalty &gt; 0, else "from {causes}", with causes and penalty, in
		///	the reader's language.
		///	</summary>
		public static string RollConditions(string causes, int penalty, LanguageCode lang) => penalty > 0
			? T(lang, $"{causes}: −{penalty}", $"{causes}: −{penalty}")
			: T(lang, $"per {causes}", $"from {causes}");

		///	<summary>The text "Ready", in the reader's language.</summary>
		public static string WeaponReserve(LanguageCode lang) => T(lang, "Scorta", "Ready");

		///	<summary>
		///	The hint "Equipped but not in hand: drawn with a bonus action", in the reader's language.
		///	</summary>
		public static string WeaponReserveHint(LanguageCode lang) => T(lang, "Equipaggiata ma non in mano: si impugna con un'azione bonus", "Equipped but not in hand: drawn with a bonus action");

		///	<summary>The label of the button "Draw (bonus action)", in the reader's language.</summary>
		public static string BtnSwapWeapons(LanguageCode lang) => T(lang, "Impugna (azione bonus)", "Draw (bonus action)");

		///	<summary>The text "Weapons swapped: bonus action used", in the reader's language.</summary>
		public static string SwapDone(LanguageCode lang) => T(lang, "Armi scambiate: azione bonus usata", "Weapons swapped: bonus action used");

		///	<summary>
		///	The text "No ammunition for “{weapon}”: add some to the inventory before shooting.", with weapon, in the
		///	reader's language.
		///	</summary>
		public static string AmmoNone(string weapon, LanguageCode lang) => T(lang, $"Nessuna munizione per «{weapon}»: aggiungila all'inventario prima di tirare.", $"No ammunition for “{weapon}”: add some to the inventory before shooting.");

		///	<summary>The text "Last shot: no “{ammo}” left.", with ammo, in the reader's language.</summary>
		public static string AmmoLast(string ammo, LanguageCode lang) => T(lang, $"Ultimo colpo: «{ammo}» finite.", $"Last shot: no “{ammo}” left.");

		///	<summary>The text "{left} “{ammo}” left.", with ammo and left, in the reader's language.</summary>
		public static string AmmoLow(string ammo, int left, LanguageCode lang) => T(lang, $"Restano {left} «{ammo}».", $"{left} “{ammo}” left.");

		///	<summary>
		///	The text "Used: {item} (none left)" when left == 0, else "Used: {item} ({left} left)", with item and
		///	left, in the reader's language.
		///	</summary>
		public static string ItemUsed(string item, int left, LanguageCode lang) => left == 0
			? T(lang, $"Usato: {item} (finito)", $"Used: {item} (none left)")
			: T(lang, $"Usato: {item} (ne restano {left})", $"Used: {item} ({left} left)");

		///	<summary>The text "+{amount} HP", with amount, in the reader's language.</summary>
		public static string FeatureHealed(int amount, LanguageCode lang) => T(lang, $"+{amount} PF", $"+{amount} HP");

		///	<summary>The text "List price: {price} each", with price, in the reader's language.</summary>
		public static string PurchaseListPrice(string price, LanguageCode lang) => T(lang, $"Prezzo di listino: {price} l'uno", $"List price: {price} each");

		///	<summary>The text "Buy (pay from the coins)", in the reader's language.</summary>
		public static string PurchaseBuy(LanguageCode lang) => T(lang, "Acquista (paga dalle monete)", "Buy (pay from the coins)");

		///	<summary>The text "Total price (gp)", in the reader's language.</summary>
		public static string PurchasePrice(LanguageCode lang) => T(lang, "Prezzo totale (mo)", "Total price (gp)");

		///	<summary>The text "Buy", in the reader's language.</summary>
		public static string PurchaseConfirmBuy(LanguageCode lang) => T(lang, "Acquista", "Buy");

		///	<summary>The text "Add", in the reader's language.</summary>
		public static string PurchaseConfirmAdd(LanguageCode lang) => T(lang, "Aggiungi", "Add");

		///	<summary>The text "Not enough coins for this price.", in the reader's language.</summary>
		public static string PurchaseNoMoney(LanguageCode lang) => T(lang, "Monete insufficienti per questo prezzo.", "Not enough coins for this price.");

		///	<summary>
		///	The text "Bought: {item} ×{quantity} for {price} gp", with item, quantity and price, in the reader's
		///	language.
		///	</summary>
		public static string PurchaseDone(string item, int quantity, string price, LanguageCode lang) => T(lang, $"Acquistato: {item} ×{quantity} per {price} mo", $"Bought: {item} ×{quantity} for {price} gp");

		///	<summary>The text "Class lists:", in the reader's language.</summary>
		public static string SpellClassLists(LanguageCode lang) => T(lang, "Liste delle classi:", "Class lists:");

		///	<summary>The text "Spell details", in the reader's language.</summary>
		public static string SpellFootNote(LanguageCode lang) => T(lang, "Dettaglio dell'incantesimo", "Spell details");

		///	<summary>
		///	The hint "Choose what to wear and hold: one armour, one shield and two hands (a…", in the reader's
		///	language.
		///	</summary>
		public static string HintEquipStart(LanguageCode lang) => T(lang, "Scegli cosa indossare e impugnare: una sola armatura, uno scudo e due mani (un'arma a due mani le occupa entrambe). Il resto va nello zaino.", "Choose what to wear and hold: one armour, one shield and two hands (a two-handed weapon takes both). The rest goes in the backpack.");

		///	<summary>The label "Hands", in the reader's language.</summary>
		public static string LabelHands(LanguageCode lang) => T(lang, "Mani", "Hands");

		///	<summary>The label of the button "Wear", in the reader's language.</summary>
		public static string BtnWear(LanguageCode lang) => T(lang, "Indossa", "Wear");

		///	<summary>The label of the button "Hold", in the reader's language.</summary>
		public static string BtnHold(LanguageCode lang) => T(lang, "Impugna", "Hold");

		///	<summary>The text "Chosen: {have} / {max}", with have and max, in the reader's language.</summary>
		public static string MasteryChosen(int have, int max, LanguageCode lang) => T(lang, $"Scelte: {have} / {max}", $"Chosen: {have} / {max}");

		///	<summary>The text "All", in the reader's language.</summary>
		public static string MasteryAll(LanguageCode lang) => T(lang, "Tutte", "All");

		///	<summary>
		///	The short name of each weapon group (simple or martial, melee or ranged), in the reader's language.
		///	</summary>
		public static string MasteryGroupShort(WeaponCategory category, WeaponRange range, LanguageCode lang) => (category, range) switch
		{
			(WeaponCategory.Simple, WeaponRange.Melee) => T(lang, "Semplici mischia", "Simple melee"),
			(WeaponCategory.Simple, _) => T(lang, "Semplici distanza", "Simple ranged"),
			(_, WeaponRange.Melee) => T(lang, "Guerra mischia", "Martial melee"),
			_ => T(lang, "Guerra distanza", "Martial ranged")
		};

		///	<summary>
		///	The text "Melee" when range == WeaponRange.Melee, else "Ranged", with range, in the reader's language.
		///	</summary>
		public static string MasteryRangeShort(WeaponRange range, LanguageCode lang) => range == WeaponRange.Melee ? T(lang, "Mischia", "Melee") : T(lang, "Distanza", "Ranged");

		///	<summary>The text "Compare weapons (A/B)", in the reader's language.</summary>
		public static string MasteryShowCompare(LanguageCode lang) => T(lang, "Compara armi (A/B)", "Compare weapons (A/B)");

		///	<summary>The text "Hide the comparator", in the reader's language.</summary>
		public static string MasteryHideCompare(LanguageCode lang) => T(lang, "Nascondi comparatore", "Hide the comparator");

		///	<summary>The text "Weapon comparator", in the reader's language.</summary>
		public static string MasteryComparator(LanguageCode lang) => T(lang, "Comparatore armi", "Weapon comparator");

		///	<summary>
		///	The text "Put in the comparator as weapon {slot}", with slot, in the reader's language.
		///	</summary>
		public static string MasterySlot(string slot, LanguageCode lang) => T(lang, $"Metti nel comparatore come arma {slot}", $"Put in the comparator as weapon {slot}");

		///	<summary>The text "Weapon {slot}", with slot, in the reader's language.</summary>
		public static string MasteryWeaponSlot(string slot, LanguageCode lang) => T(lang, $"Arma {slot}", $"Weapon {slot}");

		///	<summary>The text "Details", in the reader's language.</summary>
		public static string MasteryDetails(LanguageCode lang) => T(lang, "Dettagli", "Details");

		///	<summary>The text "Swap A/B", in the reader's language.</summary>
		public static string MasterySwap(LanguageCode lang) => T(lang, "Inverti A/B", "Swap A/B");

		///	<summary>The text "Damage", in the reader's language.</summary>
		public static string MasteryDamage(LanguageCode lang) => T(lang, "Danni", "Damage");

		///	<summary>The text "Average {average}", with average, in the reader's language.</summary>
		public static string MasteryAverage(string average, LanguageCode lang) => T(lang, $"Media {average}", $"Average {average}");

		///	<summary>The text "Category", in the reader's language.</summary>
		public static string MasteryCategory(LanguageCode lang) => T(lang, "Categoria", "Category");

		///	<summary>The text "Grip", in the reader's language.</summary>
		public static string MasteryHands(LanguageCode lang) => T(lang, "Impugnatura", "Grip");

		///	<summary>The text "Reach / range", in the reader's language.</summary>
		public static string MasteryReach(LanguageCode lang) => T(lang, "Portata / gittata", "Reach / range");

		///	<summary>The text "Weight", in the reader's language.</summary>
		public static string MasteryWeight(LanguageCode lang) => T(lang, "Peso", "Weight");

		///	<summary>The text "Cost", in the reader's language.</summary>
		public static string MasteryCost(LanguageCode lang) => T(lang, "Costo", "Cost");

		///	<summary>The text "One hand", in the reader's language.</summary>
		public static string MasteryOneHand(LanguageCode lang) => T(lang, "Una mano", "One hand");

		///	<summary>The text "Two hands", in the reader's language.</summary>
		public static string MasteryTwoHands(LanguageCode lang) => T(lang, "Due mani", "Two hands");

		///	<summary>The text "One hand (versatile)", in the reader's language.</summary>
		public static string MasteryVersatile(LanguageCode lang) => T(lang, "Una mano (versatile)", "One hand (versatile)");

		///	<summary>The text "Properties {side}", with side, in the reader's language.</summary>
		public static string MasteryProperties(string side, LanguageCode lang) => T(lang, $"Proprietà {side}", $"Properties {side}");

		///	<summary>The label "Properties:", in the reader's language.</summary>
		public static string MasteryPropertiesLabel(LanguageCode lang) => T(lang, "Proprietà:", "Properties:");

		///	<summary>The text "Mastery compared", in the reader's language.</summary>
		public static string MasteryRuleCompare(LanguageCode lang) => T(lang, "Confronto maestria", "Mastery compared");

		///	<summary>The text "+ Choose {name}", with name, in the reader's language.</summary>
		public static string MasteryPick(string name, LanguageCode lang) => T(lang, $"+ Scegli {name}", $"+ Choose {name}");

		///	<summary>The text "✓ {name} chosen", with name, in the reader's language.</summary>
		public static string MasteryPicked(string name, LanguageCode lang) => T(lang, $"✓ {name} scelta", $"✓ {name} chosen");

		///	<summary>The text "Mastery", in the reader's language.</summary>
		public static string MasteryTag(LanguageCode lang) => T(lang, "Maestria", "Mastery");

		///	<summary>The text "Feat details", in the reader's language.</summary>
		public static string FeatFootNote(LanguageCode lang) => T(lang, "Dettaglio del talento", "Feat details");

		///	<summary>The text "Feat details", in the reader's language.</summary>
		public static string FeatDetails(LanguageCode lang) => T(lang, "Dettagli del talento", "Feat details");

		///	<summary>The text "Tool details", in the reader's language.</summary>
		public static string ToolFootNote(LanguageCode lang) => T(lang, "Dettaglio dello strumento", "Tool details");

		///	<summary>The text "Tool details", in the reader's language.</summary>
		public static string ToolDetails(LanguageCode lang) => T(lang, "Dettagli dello strumento", "Tool details");

		///	<summary>The text "Weapon details", in the reader's language.</summary>
		public static string MasteryFootNote(LanguageCode lang) => T(lang, "Dettaglio dell'arma", "Weapon details");

		///	<summary>The text "Open the weapon's page", in the reader's language.</summary>
		public static string MasteryOpenCard(LanguageCode lang) => T(lang, "Apri la scheda dell'arma", "Open the weapon's page");

		///	<summary>The label "Weapon Mastery (choose {count})", with count, in the reader's language.</summary>
		public static string LabelWeaponMastery(int count, LanguageCode lang) => T(lang, $"Maestria nelle armi (scegline {count})", $"Weapon Mastery (choose {count})");

		///	<summary>The label "Style cantrips", in the reader's language.</summary>
		public static string LabelStyleCantrips(LanguageCode lang) => T(lang, "Trucchetti dello stile", "Style cantrips");

		///	<summary>The text "Requires 13 in {abilities}", with abilities, in the reader's language.</summary>
		public static string MulticlassNeeds(string abilities, LanguageCode lang) => T(lang, $"Richiede 13 in {abilities}", $"Requires 13 in {abilities}");

		///	<summary>The text "Already chosen: {source}", with source, in the reader's language.</summary>
		public static string SpellTakenBy(string source, LanguageCode lang) => T(lang, $"Già scelto: {source}", $"Already chosen: {source}");
		// ===== Traits: choices and what the sheet applies on its own =====

		///	<summary>
		///	The label "Giant ancestry" when species == "goliath", else "Draconic ancestry", with species, in the
		///	reader's language.
		///	</summary>
		public static string LabelSpeciesOption(string? species, LanguageCode lang) => species == "goliath"
			? T(lang, "Retaggio gigante", "Giant ancestry")
			: T(lang, "Retaggio draconico", "Draconic ancestry");

		///	<summary>The name of a species option (an ancestry) with its damage type, in the reader's language.</summary>
		public static string SpeciesOptionName(SpeciesOption option, LanguageCode lang) =>
			option.Damage is { } damage ? $"{(lang == LanguageCode.It ? option.It : option.En)} ({Shared.Localization.EquipmentTerms.DamageTypeName(damage, lang)})" : lang == LanguageCode.It ? option.It : option.En;

		///	<summary>The label "Spellcasting ability", in the reader's language.</summary>
		public static string LabelSpeciesSpellAbility(LanguageCode lang) => T(lang, "Caratteristica degli incantesimi", "Spellcasting ability");

		///	<summary>
		///	The label "{subclass}: {count} skills with Expertise" when expertise, else "{subclass}: {count}
		///	skill{s}", with subclass, count and expertise, in the reader's language.
		///	</summary>
		public static string LabelSubclassSkills(string subclass, int count, bool expertise, LanguageCode lang) => expertise
			? T(lang, $"{subclass}: {count} abilità con maestria", $"{subclass}: {count} skills with Expertise")
			: T(lang, $"{subclass}: {(count == 1 ? "1 abilità" : $"{count} abilità")}", $"{subclass}: {count} skill{(count == 1 ? string.Empty : "s")}");

		///	<summary>The label "Land", in the reader's language.</summary>
		public static string LabelLand(LanguageCode lang) => T(lang, "Terra", "Land");

		///	<summary>The name of each value of key, in the reader's language.</summary>
		public static string LandName(string key, LanguageCode lang) => (key, lang == LanguageCode.It) switch
		{
			("arctic", true) => "Artico", ("arctic", false) => "Arctic",
			("coast", true) => "Costa", ("coast", false) => "Coast",
			("desert", true) => "Deserto", ("desert", false) => "Desert",
			("forest", true) => "Foresta", ("forest", false) => "Forest",
			("grassland", true) => "Prateria", ("grassland", false) => "Grassland",
			("mountain", true) => "Montagna", ("mountain", false) => "Mountain",
			("swamp", true) => "Palude", ("swamp", false) => "Swamp",
			("arid", true) => "Terra arida", ("arid", false) => "Arid land",
			("polar", true) => "Terra polare", ("polar", false) => "Polar land",
			("temperate", true) => "Terra temperata", ("temperate", false) => "Temperate land",
			("tropical", true) => "Terra tropicale", ("tropical", false) => "Tropical land",
			_ => key
		};

		///	<summary>
		///	The hint "In 2024 the land can change after every long rest: change it here when needed.", in the
		///	reader's language.
		///	</summary>
		public static string HintLand2024(LanguageCode lang) => T(lang, "Nel 2024 la terra si può cambiare dopo ogni riposo lungo: modificala qui quando serve.",
			"In 2024 the land can change after every long rest: change it here when needed.");

		///	<summary>The label "{subclass}: cantrip", with subclass, in the reader's language.</summary>
		public static string LabelSubclassCantrips(string subclass, LanguageCode lang) => T(lang, $"{subclass}: trucchetto", $"{subclass}: cantrip");

		///	<summary>The text "Always", in the reader's language.</summary>
		public static string SpellAlwaysShort(LanguageCode lang) => T(lang, "Sempre", "Always");

		///	<summary>The title "Always prepared", in the reader's language.</summary>
		public static string SpellAlwaysPreparedTitle(LanguageCode lang) => T(lang, "Sempre preparati", "Always prepared");

		///	<summary>The text "Always prepared ({source})", with source, in the reader's language.</summary>
		public static string SpellAlwaysPrepared(string source, LanguageCode lang) => T(lang, $"Sempre preparato ({source})", $"Always prepared ({source})");

		///	<summary>The title "Spells of the traits", in the reader's language.</summary>
		public static string SpellInnateTitle(LanguageCode lang) => T(lang, "Incantesimi dei tratti", "Spells of the traits");

		///	<summary>
		///	The hint "Granted by the species, subclass or feats: cantrips are always available,…", in the reader's
		///	language.
		///	</summary>
		public static string SpellInnateHint(LanguageCode lang) =>
			T(lang, "Li concedono specie, sottoclasse o talenti: i trucchetti sono sempre disponibili, gli altri si lanciano una volta per riposo lungo senza slot.",
				"Granted by the species, subclass or feats: cantrips are always available, the others are cast once per long rest without a slot.");

		///	<summary>The text "Subclass", in the reader's language.</summary>
		public static string SpellSourceSubclass(LanguageCode lang) => T(lang, "Sottoclasse", "Subclass");

		///	<summary>The text "Spells granted: {spells}.", with spells, in the reader's language.</summary>
		public static string FeatFixedSpells(string spells, LanguageCode lang) => T(lang, $"Incantesimi concessi: {spells}.", $"Spells granted: {spells}.");

		///	<summary>The text "Level 1 spell ({schools})", with schools, in the reader's language.</summary>
		public static string FeatSchoolSpell(string schools, LanguageCode lang) => T(lang, $"Incantesimo di 1° livello ({schools})", $"Level 1 spell ({schools})");

		///	<summary>The text "Senses and movement", in the reader's language.</summary>
		public static string SheetSenses(LanguageCode lang) => T(lang, "Sensi e movimento", "Senses and movement");

		///	<summary>The text "Defenses", in the reader's language.</summary>
		public static string SheetDefenses(LanguageCode lang) => T(lang, "Difese", "Defenses");

		///	<summary>The text "Breath Weapon", in the reader's language.</summary>
		public static string SheetBreath(LanguageCode lang) => T(lang, "Arma a soffio", "Breath Weapon");

		///	<summary>The text "Weapon training", in the reader's language.</summary>
		public static string SheetWeaponTraining(LanguageCode lang) => T(lang, "Addestramento nelle armi", "Weapon training");

		//	"Scurovisione 18 m · Vista cieca 3 m · Scalare 9 m"
		public static string SensesText(ComputedCharacter c, LanguageCode lang)
		{
			var parts = new List<string>();
			void Add(int feet, string it, string en)
			{
				if (feet > 0)
				{
					parts.Add($"{T(lang, it, en)} {FormatSpeed(feet, lang)}");
				}
			}
			Add(c.Darkvision, "Scurovisione", "Darkvision");
			Add(c.Blindsight, "Vista cieca", "Blindsight");
			Add(c.Truesight, "Vista pura", "Truesight");
			Add(c.ClimbSpeed, "Scalare", "Climb");
			Add(c.SwimSpeed, "Nuotare", "Swim");
			Add(c.FlySpeed, "Volare", "Fly");
			return string.Join(" · ", parts);
		}

		//	"Resistenza ai danni da veleno, da fuoco · Immunità ai danni da veleno · danni contundenti, perforanti e taglienti ridotti di 3"
		public static string DefensesText(ComputedCharacter c, LanguageCode lang)
		{
			var parts = new List<string>();
			if (c.Resistances.Count > 0)
			{
				parts.Add($"{T(lang, "Resistenza ai danni", "Resistance:")} {string.Join(", ", c.Resistances.Select(d => Shared.Localization.EquipmentTerms.DamageTypeName(d, lang).ToLowerInvariant()))}");
			}
			if (c.Immunities.Count > 0)
			{
				parts.Add($"{T(lang, "Immunità ai danni", "Immunity:")} {string.Join(", ", c.Immunities.Select(d => Shared.Localization.EquipmentTerms.DamageTypeName(d, lang).ToLowerInvariant()))}");
			}
			if (c.DamageReduction > 0)
			{
				parts.Add(T(lang, $"danni contundenti, perforanti e taglienti ridotti di {c.DamageReduction}", $"bludgeoning, piercing and slashing damage reduced by {c.DamageReduction}"));
			}
			return string.Join(" · ", parts);
		}

		///	<summary>
		///	The text "{b.Damage} {b.Type} · {b.AreaEn} · {b.Save} save DC {b.Dc}", with b, in the reader's language.
		///	</summary>
		public static string BreathText(BreathWeapon b, LanguageCode lang) => T(lang,
			$"{b.Damage} {Shared.Localization.EquipmentTerms.DamageTypeName(b.Type, lang).ToLowerInvariant()} · {b.AreaIt} · TS {AbilityShort(b.Save, lang)} CD {b.Dc}",
			$"{b.Damage} {Shared.Localization.EquipmentTerms.DamageTypeName(b.Type, lang).ToLowerInvariant()} · {b.AreaEn} · {AbilityShort(b.Save, lang)} save DC {b.Dc}");

		///	<summary>
		///	The text "Hit points and conditions updated by the encounter." when string.IsNullOrWhiteSpace(master),
		///	else "Hit points and conditions updated by the encounter ({master}).", with master, in the reader's
		///	language.
		///	</summary>
		public static string SheetVitalsFromEncounter(string? master, LanguageCode lang) => string.IsNullOrWhiteSpace(master)
			? T(lang, "Punti ferita e condizioni aggiornati dall'incontro.", "Hit points and conditions updated by the encounter.")
			: T(lang, $"Punti ferita e condizioni aggiornati dall'incontro ({master}).", $"Hit points and conditions updated by the encounter ({master}).");

		///	<summary>The text "Multiclass: 13 in {abilities}", with abilities, in the reader's language.</summary>
		public static string MulticlassRequires(string abilities, LanguageCode lang) => T(lang, $"Multiclasse: 13 in {abilities}", $"Multiclass: 13 in {abilities}");

		///	<summary>
		///	The text "Multiclassing also needs the requirements of the classes you already have:…", with classes, in
		///	the reader's language.
		///	</summary>
		public static string MulticlassCurrentNeeds(string classes, LanguageCode lang) => T(lang,
			$"Per multiclassare servono anche i requisiti delle classi che hai già: {classes}",
			$"Multiclassing also needs the requirements of the classes you already have: {classes}");

		///	<summary>
		///	The text "A new class grants only some of its starting proficiencies (see the class…", in the reader's
		///	language.
		///	</summary>
		public static string MulticlassProficiencies(LanguageCode lang) => T(lang,
			"Con una nuova classe ottieni solo una parte delle sue competenze iniziali (vedi la descrizione della classe); tiri salvezza e abilità di classe restano quelli della classe iniziale.",
			"A new class grants only some of its starting proficiencies (see the class description); saving throws and class skills stay those of the starting class.");

		// Feat choices
		public static string LabelFeatIncrease(LanguageCode lang) => T(lang, "Incremento", "Increase");

		///	<summary>The label "+2 to one score or +1 to two", in the reader's language.</summary>
		public static string LabelAsiIncrease(LanguageCode lang) => T(lang, "+2 a una caratteristica oppure +1 a due", "+2 to one score or +1 to two");

		///	<summary>The label "Feat skills (choose {count})", with count, in the reader's language.</summary>
		public static string LabelFeatSkills(int count, LanguageCode lang) => T(lang, $"Abilità del talento (scegline {count})", $"Feat skills (choose {count})");

		///	<summary>The label "Feat Expertise", in the reader's language.</summary>
		public static string LabelFeatExpertise(LanguageCode lang) => T(lang, "Maestria del talento", "Feat Expertise");

		///	<summary>The label "Spell list", in the reader's language.</summary>
		public static string LabelSpellList(LanguageCode lang) => T(lang, "Lista degli incantesimi", "Spell list");

		///	<summary>
		///	The hint "The spells of the feat are chosen in the Spells step.", in the reader's language.
		///	</summary>
		public static string HintFeatSpells(LanguageCode lang) => T(lang, "Gli incantesimi del talento si scelgono nel passo Incantesimi.", "The spells of the feat are chosen in the Spells step.");

		// Languages
		public static string LabelLanguages(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset) ? T(lang, "Linguaggi", "Languages") : T(lang, "Lingue", "Languages");

		///	<summary>
		///	The label "Known languages" when Is2014(ruleset), else "Known languages", with ruleset, in the reader's
		///	language.
		///	</summary>
		public static string LabelKnownLanguages(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset) ? T(lang, "Linguaggi conosciuti", "Known languages") : T(lang, "Lingue conosciute", "Known languages");

		///	<summary>
		///	The label "Choose {count} languages" when Is2014(ruleset), else "Choose {count} languages", with count
		///	and ruleset, in the reader's language.
		///	</summary>
		public static string LabelChooseLanguages(int count, RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang, $"Scegli {count} linguaggi", $"Choose {count} languages")
			: T(lang, $"Scegli {count} lingue", $"Choose {count} languages");

		///	<summary>The name of each language group, as the edition calls it, in the reader's language.</summary>
		public static string LanguageGroupName(LanguageGroup group, RulesetVersion ruleset, LanguageCode lang) => (group, Is2014(ruleset)) switch
		{
			(LanguageGroup.Standard, true) => T(lang, "Linguaggi standard", "Standard languages"),
			(LanguageGroup.Standard, false) => T(lang, "Lingue standard", "Standard languages"),
			(LanguageGroup.Exotic, true) => T(lang, "Linguaggi esotici", "Exotic languages"),
			(LanguageGroup.Exotic, false) => T(lang, "Lingue rare", "Rare languages"),
			_ => T(lang, "Linguaggi segreti", "Secret languages")
		};

		///	<summary>
		///	The hint "The race gives Common and its own language; more languages come from race,…" when
		///	Is2014(ruleset), else "Every character knows Common and two languages of the Standard Languages…", with
		///	ruleset, in the reader's language.
		///	</summary>
		public static string HintLanguages(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang,
				"La razza dà il Comune e il proprio linguaggio; altri linguaggi vengono da razza, background, classe e talenti. Gli esotici richiedono di solito il permesso del DM.",
				"The race gives Common and its own language; more languages come from race, background, class and feats. Exotic ones usually need the DM's permission.")
			: T(lang,
				"Ogni personaggio conosce il Comune e due lingue della tabella Lingue standard; privilegi come Esploratore Abile del ranger aggiungono altre lingue, anche rare.",
				"Every character knows Common and two languages of the Standard Languages table; features such as the ranger's Deft Explorer add more, rare ones included.");

		///	<summary>The text "No languages to choose.", in the reader's language.</summary>
		public static string NoLanguagesToChoose(LanguageCode lang) => T(lang, "Nessuna lingua da scegliere.", "No languages to choose.");

		// Equipment
		public static string LabelBackgroundEquipment(LanguageCode lang) => T(lang, "Equip. del background", "Background equipment");

		///	<summary>The label "Class equipment", in the reader's language.</summary>
		public static string LabelClassEquipment(LanguageCode lang) => T(lang, "Equip. della classe", "Class equipment");

		///	<summary>The label "Choice {index}", with index, in the reader's language.</summary>
		public static string LabelEquipmentLine(int index, LanguageCode lang) => T(lang, $"Scelta {index}", $"Choice {index}");

		///	<summary>The label "Your equipment", in the reader's language.</summary>
		public static string LabelYourEquipment(LanguageCode lang) => T(lang, "Il tuo equipaggiamento", "Your equipment");

		///	<summary>The text "Option {letter}", with letter, in the reader's language.</summary>
		public static string OptionLetter(string letter, LanguageCode lang) => T(lang, $"Opzione {letter}", $"Option {letter}");

		///	<summary>The label of each kind of generic pick of the starting equipment, in the reader's language.</summary>
		public static string PickLabel(LoadoutPickKind kind, bool melee, LanguageCode lang) => (kind, melee) switch
		{
			(LoadoutPickKind.SimpleWeapon, true) => T(lang, "Arma semplice da mischia", "Simple melee weapon"),
			(LoadoutPickKind.SimpleWeapon, false) => T(lang, "Arma semplice", "Simple weapon"),
			(LoadoutPickKind.MartialWeapon, true) => T(lang, "Arma da guerra da mischia", "Martial melee weapon"),
			(LoadoutPickKind.MartialWeapon, false) => T(lang, "Arma da guerra", "Martial weapon"),
			(LoadoutPickKind.GamingSet, _) => T(lang, "Set da gioco", "Gaming set"),
			(LoadoutPickKind.ArtisansTools, _) => T(lang, "Strumenti da artigiano", "Artisan's tools"),
			_ => T(lang, "Strumento musicale", "Musical instrument")
		};

		///	<summary>
		///	The label "Tool proficiency: choose the tool" when count == 1, else "Tool proficiency: choose {count}
		///	tools", with count, in the reader's language.
		///	</summary>
		public static string LabelToolChoice(int count, LanguageCode lang) => count == 1
			? T(lang, "Competenza negli strumenti: scegli lo strumento", "Tool proficiency: choose the tool")
			: T(lang, $"Competenza negli strumenti: scegli {count} strumenti", $"Tool proficiency: choose {count} tools");

		///	<summary>The label "Coins", in the reader's language.</summary>
		public static string LabelCoins(LanguageCode lang) => T(lang, "Monete", "Coins");

		///	<summary>
		///	The hint "The starting equipment became the inventory: manage it from the sheet.", in the reader's
		///	language.
		///	</summary>
		public static string HintEquipmentLater(LanguageCode lang) => T(lang,
			"L'equipaggiamento iniziale è diventato l'inventario: gestiscilo dalla scheda.",
			"The starting equipment became the inventory: manage it from the sheet.");

		// Spells
		public static string LabelCantrips(LanguageCode lang) => T(lang, "Trucchetti", "Cantrips");

		///	<summary>The label "Spells (up to level {maxLevel})", with maxLevel, in the reader's language.</summary>
		public static string LabelLeveledSpells(int maxLevel, LanguageCode lang) => T(lang, $"Incantesimi (fino al {maxLevel}° livello)", $"Spells (up to level {maxLevel})");

		///	<summary>The text "Selected: {count} / {max}", with count and max, in the reader's language.</summary>
		public static string SpellsSelected(int count, int max, LanguageCode lang) => T(lang, $"Selezionati: {count} / {max}", $"Selected: {count} / {max}");

		///	<summary>
		///	The text "Chosen before but no longer available (level or list changed): remove them…", in the reader's
		///	language.
		///	</summary>
		public static string SpellsNoLongerAvailable(LanguageCode lang) => T(lang, "Scelti prima ma non più disponibili (livello o lista cambiati): toglili per continuare", "Chosen before but no longer available (level or list changed): remove them to continue");

		///	<summary>The text "No cantrips or spells to choose at this level.", in the reader's language.</summary>
		public static string NoSpellsForClass(LanguageCode lang) => T(lang, "Nessun trucchetto o incantesimo da scegliere a questo livello.", "No cantrips or spells to choose at this level.");

		///	<summary>The placeholder "Search a spell", in the reader's language.</summary>
		public static string PlaceholderSearchSpell(LanguageCode lang) => T(lang, "Cerca un incantesimo", "Search a spell");

		///	<summary>The text "Recommended", in the reader's language.</summary>
		public static string SpellRecommended(LanguageCode lang) => T(lang, "Consigliato", "Recommended");

		///	<summary>
		///	The text "Race" when Is2014(ruleset), else "Species", with ruleset, in the reader's language.
		///	</summary>
		public static string SpellSourceSpecies(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset) ? T(lang, "Razza", "Race") : T(lang, "Specie", "Species");

		// Details
		public static string LabelAppearance(LanguageCode lang) => T(lang, "Aspetto", "Appearance");

		///	<summary>The label "Campaign", in the reader's language.</summary>
		public static string LabelWizardCampaign(LanguageCode lang) => T(lang, "Campagna", "Campaign");

		///	<summary>The text "None", in the reader's language.</summary>
		public static string WizardNoCampaign(LanguageCode lang) => T(lang, "Nessuna", "None");
		//	The mark of a Homebrew entry in the wizard's lists (Base entries have a key, Homebrew none)
		public static string? HomebrewTag(string? key, LanguageCode lang) => key is null ? T(lang, "Homebrew", "Homebrew") : null;

		///	<summary>The text "The campaigns it plays in", in the reader's language.</summary>
		public static string WizardItsCampaigns(LanguageCode lang) => T(lang, "Le campagne in cui gioca", "The campaigns it plays in");

		///	<summary>
		///	The hint "The choices follow the Homebrew of the character's campaigns and of the one…", in the reader's
		///	language.
		///	</summary>
		public static string HintWizardCampaignEdit(LanguageCode lang) => T(lang,
			"Le scelte seguono i contenuti Homebrew delle campagne del personaggio e di quella scelta qui (anche quelli che sostituiscono i contenuti base). Se il personaggio non fa ancora parte della campagna scelta, ci entra al salvataggio. Le scelte già salvate restano disponibili.",
			"The choices follow the Homebrew of the character's campaigns and of the one picked here (including the entries that replace Base content). If the character is not in the picked campaign yet, it joins it when saved. The choices already saved stay available.");

		///	<summary>
		///	The hint "Made for a campaign, the choices follow its Homebrew (including the entries…", in the reader's
		///	language.
		///	</summary>
		public static string HintWizardCampaign(LanguageCode lang) => T(lang,
			"Se crei il personaggio per una campagna, le scelte seguono i suoi contenuti Homebrew (anche quelli che sostituiscono i contenuti base) e al salvataggio il personaggio entra nella campagna.",
			"Made for a campaign, the choices follow its Homebrew (including the entries that replace Base content) and the character joins it when saved.");

		///	<summary>The label "Backstory", in the reader's language.</summary>
		public static string LabelBackstory(LanguageCode lang) => T(lang, "Storia", "Backstory");

		///	<summary>The label "Trinket", in the reader's language.</summary>
		public static string LabelTrinket(LanguageCode lang) => T(lang, "Monile", "Trinket");

		///	<summary>
		///	The hint "A small curious object the character carries: write it or roll (1d20). It…", in the reader's
		///	language.
		///	</summary>
		public static string HintTrinket(LanguageCode lang) => T(lang,
			"Un piccolo oggetto curioso che il personaggio porta con sé: scrivilo o tira (1d20). Finisce nell'inventario.",
			"A small curious object the character carries: write it or roll (1d20). It goes into the inventory.");

		///	<summary>The label "Allies and organizations", in the reader's language.</summary>
		public static string LabelAllies(LanguageCode lang) => T(lang, "Alleati e organizzazioni", "Allies and organizations");

		///	<summary>The label "Notes", in the reader's language.</summary>
		public static string LabelNotes(LanguageCode lang) => T(lang, "Note", "Notes");

		///	<summary>The label of the button "Roll", in the reader's language.</summary>
		public static string BtnRollTable(LanguageCode lang) => T(lang, "Tira", "Roll");

		///	<summary>
		///	The hint "Roll or pick from the background's tables, or write your own.", in the reader's language.
		///	</summary>
		public static string HintPersonality2014(LanguageCode lang) => T(lang,
			"Tira o scegli dalle tabelle del background, oppure scrivi i tuoi.",
			"Roll or pick from the background's tables, or write your own.");

		// Summary and issues
		public static string LabelToComplete(LanguageCode lang) => T(lang, "Scelte da completare", "Choices to complete");

		///	<summary>The text "Every choice is complete.", in the reader's language.</summary>
		public static string AllChoicesDone(LanguageCode lang) => T(lang, "Tutte le scelte sono complete.", "Every choice is complete.");

		///	<summary>A problem of a character in words, with its arguments, in the reader's language.</summary>
		public static string Issue(CharacterIssue issue, RulesetVersion ruleset, LanguageCode lang)
		{
			string A(int i) => i < issue.Args.Count ? issue.Args[i] : string.Empty;
			return issue.Code switch
			{
				IssueCodes.Name => T(lang, "Dai un nome al personaggio (al massimo 100 caratteri).", "Give the character a name (at most 100 characters)."),
				IssueCodes.Level => T(lang, "Il livello deve essere tra 1 e 20.", "The level must be between 1 and 20."),
				IssueCodes.Species => Is2014(ruleset) ? T(lang, "Scegli una razza.", "Choose a race.") : T(lang, "Scegli una specie.", "Choose a species."),
				IssueCodes.Subspecies or IssueCodes.SubspeciesMissing => Is2014(ruleset) ? T(lang, "Scegli una sottorazza.", "Choose a subrace.") : T(lang, "Scegli una discendenza.", "Choose a lineage."),
				IssueCodes.Size => T(lang, "Taglia non ammessa.", "Size not allowed."),
				IssueCodes.Background => T(lang, "Scegli un background.", "Choose a background."),
				IssueCodes.Class => T(lang, "Scegli la classe.", "Choose the class."),
				IssueCodes.Multiclass => T(lang, $"Multiclasse non permessa: servono 13 nelle caratteristiche primarie di {A(0)}.", $"Multiclassing not allowed: {A(0)} needs 13 in its primary abilities."),
				IssueCodes.Subclass => T(lang, $"Sottoclasse non valida per {A(0)}.", $"Invalid subclass for {A(0)}."),
				IssueCodes.SubclassMissing => T(lang, $"Scegli la sottoclasse di {A(0)}.", $"Choose the {A(0)} subclass."),
				IssueCodes.BaseScores => T(lang, "Assegna tutti e sei i punteggi secondo il metodo scelto.", "Assign all six scores following the chosen method."),
				IssueCodes.Bonuses => T(lang, "Incrementi di caratteristica non validi.", "Invalid ability increases."),
				IssueCodes.BonusesMissing => T(lang, "Scegli le caratteristiche da aumentare.", "Choose the abilities to increase."),
				IssueCodes.Improvement => T(lang, $"Scelta non valida al {A(0)}° livello.", $"Invalid choice at level {A(0)}."),
				IssueCodes.ImprovementMissing => Is2014(ruleset)
					? T(lang, $"Al {A(0)}° livello aumenta i punteggi o scegli un talento.", $"At level {A(0)} raise your scores or choose a feat.")
					: T(lang, $"Al {A(0)}° livello scegli un talento.", $"At level {A(0)} choose a feat."),
				IssueCodes.Feat => T(lang, "Talento sconosciuto.", "Unknown feat."),
				IssueCodes.FeatPrerequisite => T(lang, $"Non soddisfi i prerequisiti di {A(0)}.", $"You do not meet the prerequisites of {A(0)}."),
				IssueCodes.FeatDuplicate => T(lang, $"Il talento {A(0)} si può prendere una volta sola.", $"The {A(0)} feat can be taken only once."),
				IssueCodes.FeatChoice => T(lang, $"Scelte non valide per {A(0)}.", $"Invalid choices for {A(0)}."),
				IssueCodes.FeatChoiceMissing => T(lang, $"Completa le scelte di {A(0)}.", $"Complete the choices of {A(0)}."),
				IssueCodes.SpeciesFeatMissing => T(lang, "Scegli il talento dei tratti.", "Choose the feat of the traits."),
				IssueCodes.ScoreCap => T(lang, "Un punteggio supererebbe il massimo.", "A score would go over the maximum."),
				IssueCodes.Skills => T(lang, "Abilità non valide o ripetute.", "Invalid or repeated skills."),
				IssueCodes.SkillsMissing => T(lang, $"Scegli ancora {A(1)} abilità.", $"Choose {A(1)} more skills."),
				IssueCodes.Expertise => T(lang, $"Maestria non valida ({A(0)}).", $"Invalid Expertise ({A(0)})."),
				IssueCodes.ExpertiseMissing => T(lang, $"Scegli ancora {A(1)} abilità per la Maestria di {A(0)}.", $"Choose {A(1)} more skills for the {A(0)} Expertise."),
				IssueCodes.Languages => Is2014(ruleset) ? T(lang, "Linguaggi non validi o troppi.", "Invalid or too many languages.") : T(lang, "Lingue non valide o troppe.", "Invalid or too many languages."),
				IssueCodes.Tools => T(lang, "Gli strumenti scelti non sono validi.", "The chosen tools are not valid."),
				IssueCodes.ToolsRepeated => T(lang, "Lo stesso strumento è scelto sia per il background sia per la classe: scegline un altro.", "The same tool is picked for both the background and the class: choose another."),
				IssueCodes.ToolsMissing => A(0) == "1" ? T(lang, "Scegli lo strumento della competenza.", "Choose the tool of the proficiency.") : T(lang, $"Scegli ancora {A(0)} strumenti.", $"Choose {A(0)} more tools."),
				IssueCodes.LanguagesMissing => Is2014(ruleset) ? T(lang, $"Scegli ancora {A(0)} linguaggi.", $"Choose {A(0)} more languages.") : T(lang, $"Scegli ancora {A(0)} lingue.", $"Choose {A(0)} more languages."),
				IssueCodes.Spells => T(lang, $"Incantesimi non validi ({A(0)}).", $"Invalid spells ({A(0)})."),
				IssueCodes.CantripsMissing => T(lang, $"Scegli ancora {A(1)} trucchetti ({A(0)}).", $"Choose {A(1)} more cantrips ({A(0)})."),
				IssueCodes.SpellsMissing => T(lang, $"Scegli ancora {A(1)} incantesimi ({A(0)}).", $"Choose {A(1)} more spells ({A(0)})."),
				IssueCodes.HitPointRoll => T(lang, $"Tiro dei punti ferita non valido al {A(0)}° livello.", $"Invalid hit point roll at level {A(0)}."),
				IssueCodes.FightingStyle => T(lang, $"Stile di combattimento non valido ({A(0)}).", $"Invalid Fighting Style ({A(0)})."),
				IssueCodes.FightingStyleMissing => T(lang, $"Scegli lo stile di combattimento di {A(0)}.", $"Choose the {A(0)} Fighting Style."),
				IssueCodes.Order => T(lang, $"Ordine non valido ({A(0)}).", $"Invalid order ({A(0)})."),
				IssueCodes.OrderMissing => T(lang, $"Scegli l'ordine di {A(0)}.", $"Choose the {A(0)} order."),
				IssueCodes.SpeciesOption => T(lang, "La scelta della specie (retaggio o caratteristica degli incantesimi) non è valida.", "The species choice (ancestry or spellcasting ability) is not valid."),
				IssueCodes.SpeciesOptionMissing => T(lang, "Completa le scelte della specie: retaggio o caratteristica per gli incantesimi.", "Complete the species choices: ancestry or spellcasting ability."),
				IssueCodes.SubclassOption => T(lang, $"La terra scelta per {A(0)} non è valida.", $"The land chosen for {A(0)} is not valid."),
				IssueCodes.SubclassOptionMissing => T(lang, $"Scegli la terra di {A(0)}.", $"Choose the land of {A(0)}."),
				IssueCodes.WeaponMastery => T(lang, $"Maestria nelle armi non valida ({A(0)}).", $"Invalid Weapon Mastery ({A(0)})."),
				IssueCodes.Invocations => T(lang, $"Suppliche occulte non valide per {A(0)}.", $"Invalid Eldritch Invocations for {A(0)}."),
				IssueCodes.InvocationsMissing => T(lang, $"Scegli ancora {A(1)} suppliche occulte ({A(0)}).", $"Choose {A(1)} more Eldritch Invocations ({A(0)})."),
				IssueCodes.WeaponMasteryMissing => T(lang, $"Scegli ancora {A(1)} armi per la Maestria di {A(0)}.", $"Choose {A(1)} more weapons for the {A(0)} Weapon Mastery."),
				IssueCodes.Equipment => T(lang, "Completa le scelte dell'equipaggiamento.", "Complete the equipment choices."),
				_ => issue.ToString()
			};
		}

		// ===== Sheet =====

		///	<summary>The text "AC", in the reader's language.</summary>
		public static string SheetArmorClass(LanguageCode lang) => T(lang, "CA", "AC");

		///	<summary>The text "Armor Class", in the reader's language.</summary>
		public static string SheetArmorClassLong(LanguageCode lang) => T(lang, "Classe Armatura", "Armor Class");

		///	<summary>The text "Hit points", in the reader's language.</summary>
		public static string SheetHitPoints(LanguageCode lang) => T(lang, "Punti ferita", "Hit points");

		///	<summary>The text "Temporary HP", in the reader's language.</summary>
		public static string SheetTempHitPoints(LanguageCode lang) => T(lang, "PF temporanei", "Temporary HP");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string SheetInitiative(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "Speed", in the reader's language.</summary>
		public static string SheetSpeed(LanguageCode lang) => T(lang, "Velocità", "Speed");

		///	<summary>The text "Proficiency", in the reader's language.</summary>
		public static string SheetProficiency(LanguageCode lang) => T(lang, "Competenza", "Proficiency");

		///	<summary>The text "Passive Perception", in the reader's language.</summary>
		public static string SheetPassivePerception(LanguageCode lang) => T(lang, "Percezione passiva", "Passive Perception");

		///	<summary>The text "Hit dice", in the reader's language.</summary>
		public static string SheetHitDice(LanguageCode lang) => T(lang, "Dadi vita", "Hit dice");

		///	<summary>The text "Saving throws", in the reader's language.</summary>
		public static string SheetSaves(LanguageCode lang) => T(lang, "Tiri salvezza", "Saving throws");

		///	<summary>The text "Skills", in the reader's language.</summary>
		public static string SheetSkills(LanguageCode lang) => T(lang, "Abilità", "Skills");

		///	<summary>The text "Equipment", in the reader's language.</summary>
		public static string SheetEquipment(LanguageCode lang) => T(lang, "Equipaggiamento", "Equipment");

		///	<summary>The text "Spells", in the reader's language.</summary>
		public static string SheetSpells(LanguageCode lang) => T(lang, "Incantesimi", "Spells");

		///	<summary>The text "Origin", in the reader's language.</summary>
		public static string SheetOrigin(LanguageCode lang) => T(lang, "Origine", "Origin");

		///	<summary>The text "Feats", in the reader's language.</summary>
		public static string SheetFeats(LanguageCode lang) => T(lang, "Talenti", "Feats");

		///	<summary>The text "Proficiencies", in the reader's language.</summary>
		public static string SheetProficiencies(LanguageCode lang) => T(lang, "Competenze", "Proficiencies");

		///	<summary>The text "Armor", in the reader's language.</summary>
		public static string SheetArmorTraining(LanguageCode lang) => T(lang, "Armature", "Armor");

		///	<summary>The text "Attacks", in the reader's language.</summary>
		public static string SheetAttacks(LanguageCode lang) => T(lang, "Attacchi", "Attacks");

		///	<summary>The text "Spell slots", in the reader's language.</summary>
		public static string SheetSpellSlots(LanguageCode lang) => T(lang, "Slot incantesimo", "Spell slots");

		///	<summary>The text "Pact slots (level {level})", with level, in the reader's language.</summary>
		public static string SheetPactSlots(int level, LanguageCode lang) => T(lang, $"Slot del patto ({level}° livello)", $"Pact slots (level {level})");

		///	<summary>
		///	The text "{ability} · DC {dc} · attack {attack}", with ability, dc and attack, in the reader's language.
		///	</summary>
		public static string SheetSpellcasting(AbilityScore ability, int dc, int attack, LanguageCode lang) => T(lang,
			$"{Shared.Localization.FeatPrerequisiteFormatter.AbilityName(ability, lang)} · CD {dc} · attacco {Shared.Rules.CharacterMath.FormatModifier(attack)}",
			$"{Shared.Localization.FeatPrerequisiteFormatter.AbilityName(ability, lang)} · DC {dc} · attack {Shared.Rules.CharacterMath.FormatModifier(attack)}");

		///	<summary>The text "Expertise", in the reader's language.</summary>
		public static string SheetExpertiseMark(LanguageCode lang) => T(lang, "Maestria", "Expertise");

		///	<summary>The text "Overview", in the reader's language.</summary>
		public static string TabOverview(LanguageCode lang) => T(lang, "Panoramica", "Overview");

		///	<summary>The text "Abilities", in the reader's language.</summary>
		public static string TabAbilities(LanguageCode lang) => T(lang, "Caratteristiche", "Abilities");

		///	<summary>The text "Spells", in the reader's language.</summary>
		public static string TabSpells(LanguageCode lang) => T(lang, "Incantesimi", "Spells");

		///	<summary>The text "Inventory", in the reader's language.</summary>
		public static string TabInventory(LanguageCode lang) => T(lang, "Inventario", "Inventory");

		///	<summary>The text "Features", in the reader's language.</summary>
		public static string TabFeatures(LanguageCode lang) => T(lang, "Privilegi", "Features");

		///	<summary>The text "Notes", in the reader's language.</summary>
		public static string TabNotes(LanguageCode lang) => T(lang, "Note", "Notes");

		///	<summary>The label of the button "Damage", in the reader's language.</summary>
		public static string BtnDamage(LanguageCode lang) => T(lang, "Danno", "Damage");

		///	<summary>The label of the button "Heal", in the reader's language.</summary>
		public static string BtnHeal(LanguageCode lang) => T(lang, "Cura", "Heal");

		///	<summary>The label of the button "Temp HP", in the reader's language.</summary>
		public static string BtnTempHp(LanguageCode lang) => T(lang, "PF temp.", "Temp HP");

		///	<summary>The placeholder "Amount", in the reader's language.</summary>
		public static string PlaceholderAmount(LanguageCode lang) => T(lang, "Quantità", "Amount");

		///	<summary>The text "Death saving throws", in the reader's language.</summary>
		public static string SheetDeathSaves(LanguageCode lang) => T(lang, "Tiri salvezza contro morte", "Death saving throws");

		///	<summary>The text "Successes", in the reader's language.</summary>
		public static string SheetSuccesses(LanguageCode lang) => T(lang, "Successi", "Successes");

		///	<summary>The text "Failures", in the reader's language.</summary>
		public static string SheetFailures(LanguageCode lang) => T(lang, "Fallimenti", "Failures");

		///	<summary>The text "Conditions", in the reader's language.</summary>
		public static string SheetConditions(LanguageCode lang) => T(lang, "Condizioni", "Conditions");

		///	<summary>The text "Exhaustion", in the reader's language.</summary>
		public static string SheetExhaustion(LanguageCode lang) => T(lang, "Indebolimento", "Exhaustion");

		///	<summary>
		///	The text "Inspiration" when Is2014(ruleset), else "Heroic Inspiration", with ruleset, in the reader's
		///	language.
		///	</summary>
		public static string SheetInspiration(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset) ? T(lang, "Ispirazione", "Inspiration") : T(lang, "Ispirazione eroica", "Heroic Inspiration");

		///	<summary>The label of the button "Short rest", in the reader's language.</summary>
		public static string BtnShortRest(LanguageCode lang) => T(lang, "Riposo breve", "Short rest");

		///	<summary>The label of the button "Long rest", in the reader's language.</summary>
		public static string BtnLongRest(LanguageCode lang) => T(lang, "Riposo lungo", "Long rest");

		///	<summary>
		///	The text "You regain all hit points, the spell slots and half the spent hit dice (at…" when
		///	Is2014(ruleset), else "You regain all hit points, the spell slots and every spent hit die;…", with
		///	ruleset, in the reader's language.
		///	</summary>
		public static string LongRestText(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang, "Recuperi tutti i punti ferita, gli slot e metà dei dadi vita spesi (almeno uno); l'indebolimento scende di 1.",
				"You regain all hit points, the spell slots and half the spent hit dice (at least one); exhaustion drops by 1.")
			: T(lang, "Recuperi tutti i punti ferita, gli slot e tutti i dadi vita spesi; l'indebolimento scende di 1.",
				"You regain all hit points, the spell slots and every spent hit die; exhaustion drops by 1.");

		///	<summary>
		///	The text "Spend hit dice to regain hit points (die roll + Constitution modifier); Pact…", in the reader's
		///	language.
		///	</summary>
		public static string ShortRestText(LanguageCode lang) => T(lang,
			"Spendi dadi vita per recuperare punti ferita (tiro del dado + modificatore di Costituzione); si ripristinano gli slot del patto e i contatori a riposo breve.",
			"Spend hit dice to regain hit points (die roll + Constitution modifier); Pact slots and short-rest counters come back.");

		///	<summary>The label of the button "Spend a d{die}", with die, in the reader's language.</summary>
		public static string BtnSpendHitDie(int die, LanguageCode lang) => T(lang, $"Spendi un d{die}", $"Spend a d{die}");

		///	<summary>The label of the button "Confirm", in the reader's language.</summary>
		public static string BtnConfirm(LanguageCode lang) => T(lang, "Conferma", "Confirm");

		///	<summary>The text "Resources", in the reader's language.</summary>
		public static string SheetResources(LanguageCode lang) => T(lang, "Risorse", "Resources");

		///	<summary>The placeholder "Rage, Ki points, Channel Divinity...", in the reader's language.</summary>
		public static string PlaceholderResource(LanguageCode lang) => T(lang, "Ira, Punti Ki, Incanalare Divinità...", "Rage, Ki points, Channel Divinity...");

		///	<summary>The label "Resets on a short rest", in the reader's language.</summary>
		public static string LabelShortRestReset(LanguageCode lang) => T(lang, "Si ripristina con il riposo breve", "Resets on a short rest");

		///	<summary>The label of the button "Add", in the reader's language.</summary>
		public static string BtnAdd(LanguageCode lang) => T(lang, "Aggiungi", "Add");

		///	<summary>The label of the button "Remove", in the reader's language.</summary>
		public static string BtnRemove(LanguageCode lang) => T(lang, "Rimuovi", "Remove");

		///	<summary>The text "Equipped", in the reader's language.</summary>
		public static string SheetEquipped(LanguageCode lang) => T(lang, "Indossato", "Equipped");

		///	<summary>The text "Attuned", in the reader's language.</summary>
		public static string SheetAttuned(LanguageCode lang) => T(lang, "Sintonia", "Attuned");

		///	<summary>The text "Qty", in the reader's language.</summary>
		public static string SheetQuantity(LanguageCode lang) => T(lang, "Qtà", "Qty");

		///	<summary>The text "Weight", in the reader's language.</summary>
		public static string SheetWeight(LanguageCode lang) => T(lang, "Peso", "Weight");

		///	<summary>The title "Overloaded", in the reader's language.</summary>
		public static string EncumbranceTitle(LanguageCode lang) => T(lang, "Sovraccarico", "Overloaded");

		///	<summary>
		///	The text "You carry {total}, over your carrying capacity of {capacity} (Strength × 15…", with total and
		///	capacity, in the reader's language.
		///	</summary>
		public static string EncumbranceWeight(string total, string capacity, LanguageCode lang) => T(lang,
			$"Stai trasportando {total}, oltre la tua capacità di carico di {capacity} (Forza × 7,5 kg, raddoppiata per le creature Grandi e dimezzata per le Minuscole).",
			$"You carry {total}, over your carrying capacity of {capacity} (Strength × 15 lb., doubled for Large creatures and halved for Tiny ones).");

		///	<summary>What each level of encumbrance does, in the reader's language.</summary>
		public static string[] EncumbranceEffects(string twice, LanguageCode lang) => lang == LanguageCode.It
			? new[]
			{
				"La tua velocità scende a 1,5 metri: puoi solo spingere, trascinare o sollevare il carico, non viaggiare normalmente.",
				$"Oltre il doppio della capacità ({twice}) non riesci più a spostarlo affatto.",
				"Con la regola facoltativa dell'ingombro, già sopra un terzo della capacità la velocità cala di 3 m, e sopra due terzi di 6 m con svantaggio alle prove di caratteristica, ai tiri per colpire e ai tiri salvezza basati su Forza, Destrezza o Costituzione."
			}
			: new[]
			{
				"Your speed drops to 5 feet: you can only push, drag or lift the load, not travel normally.",
				$"Beyond twice your capacity ({twice}) you cannot move it at all.",
				"With the optional encumbrance rule, already above a third of the capacity your speed drops by 10 feet, and above two thirds by 20 feet with disadvantage on ability checks, attack rolls and saving throws that use Strength, Dexterity or Constitution."
			};

		///	<summary>
		///	The hint "Leave what you do not need with the party, on a mount or in a cart, or sell it.", in the
		///	reader's language.
		///	</summary>
		public static string EncumbranceHint(LanguageCode lang) => T(lang,
			"Lascia nello zaino del gruppo, su una cavalcatura o in un carro ciò che non ti serve, oppure vendilo.",
			"Leave what you do not need with the party, on a mount or in a cart, or sell it.");

		///	<summary>
		///	The text "Carried weight: {total} of {capacity}", with total and capacity, in the reader's language.
		///	</summary>
		public static string SheetCarrying(string total, string capacity, LanguageCode lang) => T(lang, $"Peso trasportato: {total} su {capacity}", $"Carried weight: {total} of {capacity}");

		///	<summary>The placeholder "Search the compendium or type an item", in the reader's language.</summary>
		public static string PlaceholderSearchItem(LanguageCode lang) => T(lang, "Cerca nel compendio o scrivi un oggetto", "Search the compendium or type an item");

		///	<summary>The label of the button "Add “{name}”", with name, in the reader's language.</summary>
		public static string BtnAddFreeItem(string name, LanguageCode lang) => T(lang, $"Aggiungi \"{name}\"", $"Add \"{name}\"");

		///	<summary>The text "Attack", in the reader's language.</summary>
		public static string SheetAttackBonus(LanguageCode lang) => T(lang, "Tiro per colpire", "Attack");

		///	<summary>The text "Damage", in the reader's language.</summary>
		public static string SheetDamage(LanguageCode lang) => T(lang, "Danni", "Damage");

		///	<summary>The text "not proficient", in the reader's language.</summary>
		public static string SheetNotProficient(LanguageCode lang) => T(lang, "senza competenza", "not proficient");

		///	<summary>
		///	The text "Equip a weapon in the inventory to see its attack.", in the reader's language.
		///	</summary>
		public static string NoAttacks(LanguageCode lang) => T(lang, "Indossa un'arma dall'inventario per vederne l'attacco.", "Equip a weapon in the inventory to see its attack.");

		///	<summary>The text "Saved", in the reader's language.</summary>
		public static string SheetSaved(LanguageCode lang) => T(lang, "Salvato", "Saved");

		///	<summary>The text "Saving...", in the reader's language.</summary>
		public static string SheetSaving(LanguageCode lang) => T(lang, "Salvataggio...", "Saving...");

		///	<summary>The error "Save failed", in the reader's language.</summary>
		public static string SheetSaveFailed(LanguageCode lang) => T(lang, "Salvataggio non riuscito", "Save failed");

		///	<summary>The label of the button "Level up", in the reader's language.</summary>
		public static string BtnLevelUp(LanguageCode lang) => T(lang, "Sali di livello", "Level up");

		///	<summary>The label of the button "Edit", in the reader's language.</summary>
		public static string BtnEditCharacter(LanguageCode lang) => T(lang, "Modifica", "Edit");

		///	<summary>The label of the button "Download PDF", in the reader's language.</summary>
		public static string BtnDownloadPdf(LanguageCode lang) => T(lang, "Scarica PDF", "Download PDF");

		///	<summary>The text "Some choices are still to make:", in the reader's language.</summary>
		public static string SheetTodoBanner(LanguageCode lang) => T(lang, "Ci sono scelte da completare:", "Some choices are still to make:");

		///	<summary>The text "Normal", in the reader's language.</summary>
		public static string RollNormal(LanguageCode lang) => T(lang, "Normale", "Normal");

		///	<summary>The text "Advantage", in the reader's language.</summary>
		public static string RollAdvantage(LanguageCode lang) => T(lang, "Vantaggio", "Advantage");

		///	<summary>The text "Disadvantage", in the reader's language.</summary>
		public static string RollDisadvantage(LanguageCode lang) => T(lang, "Svantaggio", "Disadvantage");

		///	<summary>The hint "Tap a value to roll the d20.", in the reader's language.</summary>
		public static string HintClickToRoll(LanguageCode lang) => T(lang, "Tocca un valore per tirare il d20.", "Tap a value to roll the d20.");

		///	<summary>The text "Experience points", in the reader's language.</summary>
		public static string SheetExperience(LanguageCode lang) => T(lang, "Punti esperienza", "Experience points");

		///	<summary>The text "Manual adjustments", in the reader's language.</summary>
		public static string SheetAdjustments(LanguageCode lang) => T(lang, "Modificatori manuali", "Manual adjustments");

		///	<summary>
		///	The hint "The sheet works out AC, HP, speed, initiative and proficiencies from the…", in the reader's
		///	language.
		///	</summary>
		public static string HintAdjustments(LanguageCode lang) => T(lang,
			"La scheda calcola da sola CA, PF, velocità, iniziativa e competenze dalle regole. Usa questa sezione solo per ciò che non può conoscere: un oggetto magico (es. Anello di protezione +1 alla CA), un dono del master, una regola della casa. I valori si sommano a quelli calcolati.",
			"The sheet works out AC, HP, speed, initiative and proficiencies from the rules on its own. Use this section only for what it cannot know: a magic item (e.g. Ring of Protection +1 AC), a gift from the game master, a house rule. The values add to the computed ones.");

		///	<summary>The label "Max HP", in the reader's language.</summary>
		public static string LabelMaxHpAdjustment(LanguageCode lang) => T(lang, "PF massimi", "Max HP");

		///	<summary>The label "Other skill proficiencies", in the reader's language.</summary>
		public static string LabelExtraSkills(LanguageCode lang) => T(lang, "Altre competenze nelle abilità", "Other skill proficiencies");

		///	<summary>The label "Other Expertise", in the reader's language.</summary>
		public static string LabelExtraExpertise(LanguageCode lang) => T(lang, "Altre maestrie", "Other Expertise");

		///	<summary>The label "Other saving throws", in the reader's language.</summary>
		public static string LabelExtraSaves(LanguageCode lang) => T(lang, "Altri tiri salvezza", "Other saving throws");

		///	<summary>The label "Tools and other proficiencies", in the reader's language.</summary>
		public static string LabelOtherProficiencies(LanguageCode lang) => T(lang, "Strumenti e altre competenze", "Tools and other proficiencies");

		///	<summary>The label "Eldritch Invocations ({count})", with count, in the reader's language.</summary>
		public static string LabelInvocations(int count, LanguageCode lang) => T(lang, $"Suppliche occulte ({count})", $"Eldritch Invocations ({count})");

		///	<summary>The text "Eldritch Invocations", in the reader's language.</summary>
		public static string SheetInvocations(LanguageCode lang) => T(lang, "Suppliche occulte", "Eldritch Invocations");

		///	<summary>The text "Level {level}+", with level, in the reader's language.</summary>
		public static string InvocationLevel(int level, LanguageCode lang) => T(lang, $"Liv. {level}+", $"Level {level}+");

		///	<summary>
		///	The label "Feature options (invocations, metamagic, maneuvers...)", in the reader's language.
		///	</summary>
		public static string LabelFeatureNotes(LanguageCode lang) => T(lang, "Opzioni dei privilegi (suppliche, metamagia, manovre...)", "Feature options (invocations, metamagic, maneuvers...)");

		///	<summary>The text "{name} · level {level}", with name and level, in the reader's language.</summary>
		public static string SheetFeaturesOf(string name, int level, LanguageCode lang) => T(lang, $"{name} · {level}° livello", $"{name} · level {level}");

		///	<summary>The text "Passive senses", in the reader's language.</summary>
		public static string PdfPassives(LanguageCode lang) => T(lang, "Sensi passivi", "Passive senses");

		///	<summary>The text "Campaign notes", in the reader's language.</summary>
		public static string PdfHandNotes(LanguageCode lang) => T(lang, "Appunti di campagna e annotazioni", "Campaign notes");

		///	<summary>The text "Page {0} / {1}", in the reader's language.</summary>
		public static string PdfPage(LanguageCode lang) => T(lang, "Pagina {0} / {1}", "Page {0} / {1}");

		///	<summary>The text "Passive Perc.", in the reader's language.</summary>
		public static string PdfPassivePerception(LanguageCode lang) => T(lang, "Perc. passiva", "Passive Perc.");

		///	<summary>The text "Weapon", in the reader's language.</summary>
		public static string PdfWeapon(LanguageCode lang) => T(lang, "Arma", "Weapon");

		///	<summary>The text "Attack bonus", in the reader's language.</summary>
		public static string PdfAttackBonus(LanguageCode lang) => T(lang, "Bonus attacco", "Attack bonus");

		///	<summary>The text "Damage and type", in the reader's language.</summary>
		public static string PdfDamage(LanguageCode lang) => T(lang, "Danni e tipo", "Damage and type");

		///	<summary>The text "Slots", in the reader's language.</summary>
		public static string PdfSlots(LanguageCode lang) => T(lang, "Slot", "Slots");

		///	<summary>The text "DC", in the reader's language.</summary>
		public static string PdfDc(LanguageCode lang) => T(lang, "CD", "DC");

		///	<summary>The text "Other", in the reader's language.</summary>
		public static string PdfOtherProficiencies(LanguageCode lang) => T(lang, "Altro", "Other");

		///	<summary>The title "Proficiencies and languages", in the reader's language.</summary>
		public static string PdfProficienciesTitle(LanguageCode lang) => T(lang, "Competenze e lingue", "Proficiencies and languages");

		///	<summary>The title "Features and feats", in the reader's language.</summary>
		public static string PdfFeaturesTitle(LanguageCode lang) => T(lang, "Privilegi e talenti", "Features and feats");

		///	<summary>The text "Resources", in the reader's language.</summary>
		public static string PdfResources(LanguageCode lang) => T(lang, "Risorse", "Resources");

		///	<summary>The subtitle "Notes, background and characterization", in the reader's language.</summary>
		public static string PdfNotesSubtitle(LanguageCode lang) => T(lang, "Note, background e caratterizzazione", "Notes, background and characterization");

		///	<summary>The text "Sheet generated by RealmForge", in the reader's language.</summary>
		public static string PdfFooter(LanguageCode lang) => T(lang, "Scheda generata da RealmForge", "Sheet generated by RealmForge");

		///	<summary>
		///	The hint "Levels after the first can be spread over several classes in the Levels and…", in the reader's
		///	language.
		///	</summary>
		public static string HintStartingLevel(LanguageCode lang) => T(lang,
			"I livelli oltre il primo si possono distribuire fra più classi nel passo Livelli e multiclasse.",
			"Levels after the first can be spread over several classes in the Levels and multiclassing step.");

		///	<summary>The text "This feat needs no choices.", in the reader's language.</summary>
		public static string FeatNoChoices(LanguageCode lang) => T(lang, "Questo talento non richiede scelte.", "This feat needs no choices.");

		///	<summary>
		///	The hint "Base score + racial and level increases = final score." when Is2014(ruleset), else "Base score
		///	+ background and feat increases = final score.", with ruleset, in the reader's language.
		///	</summary>
		public static string HintScoreBreakdown(RulesetVersion ruleset, LanguageCode lang) => Is2014(ruleset)
			? T(lang, "Punteggio base + incrementi razziali e dei livelli = punteggio finale.", "Base score + racial and level increases = final score.")
			: T(lang, "Punteggio base + incrementi del background e dei talenti = punteggio finale.", "Base score + background and feat increases = final score.");

		///	<summary>The text "Suggested", in the reader's language.</summary>
		public static string AbilityPrimaryBadge(LanguageCode lang) => T(lang, "Consigliata", "Suggested");

		///	<summary>
		///	The hint "Tip ({className}): it is usually worth putting your highest score in…", with className and
		///	abilities, in the reader's language.
		///	</summary>
		public static string AbilityPrimaryHint(string className, string abilities, LanguageCode lang) => T(lang,
			$"Consiglio ({className}): di solito conviene mettere il punteggio più alto in {abilities}.",
			$"Tip ({className}): it is usually worth putting your highest score in {abilities}.");

		///	<summary>The text "or", in the reader's language.</summary>
		public static string WordOr(LanguageCode lang) => T(lang, " o ", " or ");

		///	<summary>The text "and", in the reader's language.</summary>
		public static string WordAnd(LanguageCode lang) => T(lang, " e ", " and ");

		///	<summary>The label "Option", in the reader's language.</summary>
		public static string LabelOption(LanguageCode lang) => T(lang, "Opzione", "Option");

		///	<summary>The hint "The two cantrips are chosen in the Spells step.", in the reader's language.</summary>
		public static string HintStyleCantrips(LanguageCode lang) => T(lang, "I due trucchetti si scelgono nel passo Incantesimi.", "The two cantrips are chosen in the Spells step.");

		///	<summary>The text "Level {level}", with level, in the reader's language.</summary>
		public static string SlotLevel(int level, LanguageCode lang) => T(lang, $"{level}° livello", $"Level {level}");

		///	<summary>The text "concentration", in the reader's language.</summary>
		public static string ConcentrationShort(LanguageCode lang) => T(lang, "concentrazione", "concentration");

		///	<summary>The text "Save", in the reader's language.</summary>
		public static string SheetSaveShort(LanguageCode lang) => T(lang, "TS", "Save");

		///	<summary>
		///	The hint "You can forge the character now and complete these choices later from the sheet.", in the
		///	reader's language.
		///	</summary>
		public static string HintSaveIncomplete(LanguageCode lang) => T(lang,
			"Puoi forgiare il personaggio anche ora e completare queste scelte in seguito dalla scheda.",
			"You can forge the character now and complete these choices later from the sheet.");

		///	<summary>The text "HP", in the reader's language.</summary>
		public static string SheetHitPointsShort(LanguageCode lang) => T(lang, "PF", "HP");

		///	<summary>The text "Spell attack", in the reader's language.</summary>
		public static string SheetSpellAttack(LanguageCode lang) => T(lang, "Attacco con incantesimo", "Spell attack");

		///	<summary>
		///	The armour training of a character in words ("light, medium armour and shields"), in the reader's
		///	language.
		///	</summary>
		public static string ArmorTrainingText(ArmorTraining training, LanguageCode lang)
		{
			var parts = new List<string>();
			if (training.HasFlag(ArmorTraining.Light)) parts.Add(T(lang, "leggere", "light"));
			if (training.HasFlag(ArmorTraining.Medium)) parts.Add(T(lang, "medie", "medium"));
			if (training.HasFlag(ArmorTraining.Heavy)) parts.Add(T(lang, "pesanti", "heavy"));
			if (training.HasFlag(ArmorTraining.Shield)) parts.Add(T(lang, "scudi", "shields"));
			return parts.Count == 0 ? T(lang, "nessuna", "none") : string.Join(", ", parts);
		}

		///	<summary>The name of each ability score, in the reader's language.</summary>
		public static string AbilityShort(AbilityScore ability, LanguageCode lang) => (ability, lang == LanguageCode.It) switch
		{
			(AbilityScore.Strength, true) => "FOR",
			(AbilityScore.Dexterity, true) => "DES",
			(AbilityScore.Constitution, true) => "COS",
			(AbilityScore.Intelligence, true) => "INT",
			(AbilityScore.Wisdom, true) => "SAG",
			(AbilityScore.Charisma, true) => "CAR",
			(AbilityScore.Strength, false) => "STR",
			(AbilityScore.Dexterity, false) => "DEX",
			(AbilityScore.Constitution, false) => "CON",
			(AbilityScore.Intelligence, false) => "INT",
			(AbilityScore.Wisdom, false) => "WIS",
			_ => "CHA"
		};

		///	<summary>The name of each alignment, in the reader's language.</summary>
		public static string AlignmentName(Alignment alignment, LanguageCode lang) => (alignment, lang == LanguageCode.It) switch
		{
			(Alignment.LawfulGood, true) => "Legale buono",
			(Alignment.NeutralGood, true) => "Neutrale buono",
			(Alignment.ChaoticGood, true) => "Caotico buono",
			(Alignment.LawfulNeutral, true) => "Legale neutrale",
			(Alignment.Neutral, true) => "Neutrale",
			(Alignment.ChaoticNeutral, true) => "Caotico neutrale",
			(Alignment.LawfulEvil, true) => "Legale malvagio",
			(Alignment.NeutralEvil, true) => "Neutrale malvagio",
			(Alignment.ChaoticEvil, true) => "Caotico malvagio",
			(Alignment.LawfulGood, false) => "Lawful Good",
			(Alignment.NeutralGood, false) => "Neutral Good",
			(Alignment.ChaoticGood, false) => "Chaotic Good",
			(Alignment.LawfulNeutral, false) => "Lawful Neutral",
			(Alignment.Neutral, false) => "Neutral",
			(Alignment.ChaoticNeutral, false) => "Chaotic Neutral",
			(Alignment.LawfulEvil, false) => "Lawful Evil",
			(Alignment.NeutralEvil, false) => "Neutral Evil",
			_ => "Chaotic Evil"
		};

		//	Short descriptions written for RealmForge
		public static string AlignmentDescription(Alignment alignment, LanguageCode lang) => alignment switch
		{
			Alignment.LawfulGood => T(lang,
				"Agisce come ci si aspetta da una persona giusta: rispetta la parola data, protegge i deboli e crede che leggi eque rendano il mondo migliore.",
				"Acts as a just person is expected to: keeps their word, protects the weak and believes fair laws make the world better."),
			Alignment.NeutralGood => T(lang,
				"Fa del suo meglio per aiutare gli altri secondo i propri mezzi, senza sentirsi legato né alle regole né alla loro assenza.",
				"Does their best to help others as they can, bound neither to rules nor to their absence."),
			Alignment.ChaoticGood => T(lang,
				"Segue la propria coscienza e il proprio cuore, poco curandosi di ciò che gli altri si aspettano: libertà e gentilezza prima di tutto.",
				"Follows conscience and heart with little regard for what others expect: freedom and kindness come first."),
			Alignment.LawfulNeutral => T(lang,
				"Si affida alla legge, alla tradizione o a un codice personale: l'ordine e la disciplina guidano ogni sua scelta.",
				"Relies on law, tradition or a personal code: order and discipline guide every choice."),
			Alignment.Neutral => T(lang,
				"Preferisce non schierarsi e agisce secondo ciò che appare più sensato nel momento, evitando gli estremi morali.",
				"Prefers not to take sides and does what seems most sensible at the moment, avoiding moral extremes."),
			Alignment.ChaoticNeutral => T(lang,
				"Segue i propri capricci e tiene alla propria libertà più di ogni altra cosa, diffidando di qualsiasi vincolo.",
				"Follows their whims and values personal freedom above everything, wary of any constraint."),
			Alignment.LawfulEvil => T(lang,
				"Prende ciò che vuole in modo metodico, dentro i limiti di un codice, di una gerarchia o di una tradizione.",
				"Methodically takes what they want, within the limits of a code, a hierarchy or a tradition."),
			Alignment.NeutralEvil => T(lang,
				"Fa tutto ciò che gli conviene senza compassione né scrupoli, purché non ne paghi il prezzo.",
				"Does whatever serves them, without compassion or scruples, as long as they do not pay for it."),
			_ => T(lang,
				"Agisce con violenza arbitraria, spinto da avidità, odio o sete di sangue.",
				"Acts with arbitrary violence, driven by greed, hatred or bloodlust.")
		};

		///	<summary>The traits suggested by an alignment, in the reader's language.</summary>
		public static IReadOnlyList<string> AlignmentTraits(Alignment alignment, LanguageCode lang)
		{
			var traits = new List<string>();
			var name = alignment.ToString();
			if (name.StartsWith("Lawful")) traits.AddRange(lang == LanguageCode.It ? new[] { "Onorevole", "Disciplinato", "Affidabile" } : new[] { "Honorable", "Disciplined", "Reliable" });
			if (name.StartsWith("Chaotic")) traits.AddRange(lang == LanguageCode.It ? new[] { "Indipendente", "Imprevedibile", "Spontaneo" } : new[] { "Independent", "Unpredictable", "Spontaneous" });
			if (name.EndsWith("Good")) traits.AddRange(lang == LanguageCode.It ? new[] { "Altruista", "Compassionevole", "Leale" } : new[] { "Selfless", "Compassionate", "Loyal" });
			if (name.EndsWith("Evil")) traits.AddRange(lang == LanguageCode.It ? new[] { "Spietato", "Egoista", "Ambizioso" } : new[] { "Ruthless", "Selfish", "Ambitious" });
			if (alignment is Alignment.Neutral or Alignment.LawfulNeutral or Alignment.ChaoticNeutral or Alignment.NeutralGood or Alignment.NeutralEvil)
			{
				traits.AddRange(lang == LanguageCode.It ? new[] { "Pragmatico", "Equilibrato" } : new[] { "Pragmatic", "Balanced" });
			}

			return traits;
		}

		///	<summary>The name of a rule option in the reader's language.</summary>
		public static string OptionName(RuleOption option, LanguageCode lang) => lang == LanguageCode.It ? option.NameIt : option.NameEn;

		///	<summary>The name of each coin type, in the reader's language.</summary>
		public static string CoinName(CoinType coin, LanguageCode lang) => (coin, lang == LanguageCode.It) switch
		{
			(CoinType.Cp, true) => "mr",
			(CoinType.Sp, true) => "ma",
			(CoinType.Ep, true) => "me",
			(CoinType.Gp, true) => "mo",
			(CoinType.Pp, true) => "mp",
			(CoinType.Cp, false) => "CP",
			(CoinType.Sp, false) => "SP",
			(CoinType.Ep, false) => "EP",
			(CoinType.Gp, false) => "GP",
			_ => "PP"
		};

		///	<summary>The text "{pounds} lb.", with pounds, in the reader's language.</summary>
		public static string FormatWeight(decimal pounds, LanguageCode lang) => lang == LanguageCode.It
			? $"{pounds / 2m:0.#} kg"
			: $"{pounds:0.#} lb.";
			// ===== Wizard: clearer choices =====

		///	<summary>The placeholder "Choose…", in the reader's language.</summary>
		public static string SelectorPlaceholder(LanguageCode lang) => T(lang, "Scegli…", "Choose…");

		///	<summary>The text "Already known from: {source}", with source, in the reader's language.</summary>
		public static string SkillAlreadyKnown(string source, LanguageCode lang) => T(lang, $"Già nota grazie a: {source}", $"Already known from: {source}");

		///	<summary>The text "sheet", in the reader's language.</summary>
		public static string SourceSheet(LanguageCode lang) => T(lang, "scheda", "sheet");

		///	<summary>The text "already expertise", in the reader's language.</summary>
		public static string AlreadyExpertise(LanguageCode lang) => T(lang, "già con maestria", "already expertise");

		///	<summary>The text "needs proficiency", in the reader's language.</summary>
		public static string NotProficient(LanguageCode lang) => T(lang, "serve la competenza", "needs proficiency");

		///	<summary>
		///	The hint "Skills with a check mark are already known (from the background, species or…", in the reader's
		///	language.
		///	</summary>
		public static string HintKnownSkills(LanguageCode lang) => T(lang,
			"Le abilità con la spunta sono già note (dal background, dalla specie o da un'altra classe): non si possono scegliere due volte, quindi non contano tra quelle da scegliere.",
			"Skills with a check mark are already known (from the background, species or another class): they cannot be picked twice, so they do not count toward your picks.");

		///	<summary>
		///	The text "HP at level 1: {die} + Con mod · then {die} + Con mod per level", with die, in the reader's
		///	language.
		///	</summary>
		public static string HitPointsSummary(int die, LanguageCode lang) => T(lang,
			$"PF al 1° livello: {die} + mod. Cos · poi {die / 2 + 1} + mod. Cos per livello",
			$"HP at level 1: {die} + Con mod · then {die / 2 + 1} + Con mod per level");

		///	<summary>The text "{className} list", with className, in the reader's language.</summary>
		public static string SpellListOf(string className, LanguageCode lang) => T(lang, $"lista del {className}", $"{className} list");

		///	<summary>The label "About: {name}", with name, in the reader's language.</summary>
		public static string LabelSpeciesDescription(string name, LanguageCode lang) => T(lang, $"Descrizione: {name}", $"About: {name}");

		///	<summary>The label "Description", in the reader's language.</summary>
		public static string LabelClassDescription(LanguageCode lang) => T(lang, "Descrizione", "Description");

		///	<summary>The label "Final", in the reader's language.</summary>
		public static string LabelFinalShort(LanguageCode lang) => T(lang, "Finale", "Final");

		///	<summary>The label "mod", in the reader's language.</summary>
		public static string LabelModifierShort(LanguageCode lang) => T(lang, "mod.", "mod");

		///	<summary>The label "Not assigned", in the reader's language.</summary>
		public static string LabelNotAssigned(LanguageCode lang) => T(lang, "Da assegnare", "Not assigned");

		///	<summary>The text "We picked up the creation where you left it.", in the reader's language.</summary>
		public static string DraftRestored(LanguageCode lang) => T(lang, "Abbiamo ripreso la creazione da dove l'avevi lasciata.", "We picked up the creation where you left it.");

		///	<summary>The label of the button "Start over", in the reader's language.</summary>
		public static string BtnStartOver(LanguageCode lang) => T(lang, "Ricomincia da capo", "Start over");

		///	<summary>The label of the button "Spell details", in the reader's language.</summary>
		public static string BtnSpellDetails(LanguageCode lang) => T(lang, "Dettagli dell'incantesimo", "Spell details");

		///	<summary>The text "Open in the compendium", in the reader's language.</summary>
		public static string OpenInCompendium(LanguageCode lang) => T(lang, "Apri nel compendio", "Open in the compendium");

		///	<summary>The loading message "Loading traits…", in the reader's language.</summary>
		public static string LoadingTraits(LanguageCode lang) => T(lang, "Caricamento dei tratti…", "Loading traits…");

		///	<summary>
		///	The hint "Need an idea? Suggestions start from class, origin and alignment: change…", in the reader's
		///	language.
		///	</summary>
		public static string HintSuggest(LanguageCode lang) => T(lang,
			"Serve un'idea? I suggerimenti partono da classe, origine e allineamento: modificali come preferisci.",
			"Need an idea? Suggestions start from class, origin and alignment: change them as you like.");

		///	<summary>The label of the button "Suggest empty fields", in the reader's language.</summary>
		public static string BtnSuggestAll(LanguageCode lang) => T(lang, "Suggerisci i campi vuoti", "Suggest empty fields");

		///	<summary>The label of the button "Suggest", in the reader's language.</summary>
		public static string BtnSuggest(LanguageCode lang) => T(lang, "Suggerisci", "Suggest");

		// ===== Sheet: play helpers =====

		///	<summary>The text "Combat", in the reader's language.</summary>
		public static string TabCombat(LanguageCode lang) => T(lang, "Combattimento", "Combat");

		///	<summary>The text "The image is not valid or too large.", in the reader's language.</summary>
		public static string PortraitTooLarge(LanguageCode lang) => T(lang, "Immagine non valida o troppo grande.", "The image is not valid or too large.");

		///	<summary>The label of the button "Portrait", in the reader's language.</summary>
		public static string BtnPortrait(LanguageCode lang) => T(lang, "Ritratto", "Portrait");

		///	<summary>The label "Age", in the reader's language.</summary>
		public static string LabelAge(LanguageCode lang) => T(lang, "Età", "Age");

		///	<summary>The label "Gender", in the reader's language.</summary>
		public static string LabelGender(LanguageCode lang) => T(lang, "Genere", "Gender");

		///	<summary>The label "Faith", in the reader's language.</summary>
		public static string LabelFaith(LanguageCode lang) => T(lang, "Fede", "Faith");

		///	<summary>The label "Height", in the reader's language.</summary>
		public static string LabelHeight(LanguageCode lang) => T(lang, "Altezza", "Height");

		///	<summary>The text "Senses and traits", in the reader's language.</summary>
		public static string SheetSensesAndTraits(LanguageCode lang) => T(lang, "Sensi e tratti", "Senses and traits");

		///	<summary>The text "Passive {skill}", with skill, in the reader's language.</summary>
		public static string PassiveShort(string skill, LanguageCode lang) => T(lang, $"{skill} pass.", $"Passive {skill}");

		///	<summary>The text "temp", in the reader's language.</summary>
		public static string SheetTempShort(LanguageCode lang) => T(lang, "temp.", "temp");

		///	<summary>The label of the button "Add XP", in the reader's language.</summary>
		public static string BtnAddExperience(LanguageCode lang) => T(lang, "Aggiungi PE", "Add XP");

		///	<summary>The text "You have enough experience to level up!", in the reader's language.</summary>
		public static string ReadyToLevelUp(LanguageCode lang) => T(lang, "Hai abbastanza esperienza per salire di livello!", "You have enough experience to level up!");

		///	<summary>The title "Conditions and effects", in the reader's language.</summary>
		public static string SheetConditionsTitle(LanguageCode lang) => T(lang, "Condizioni ed effetti", "Conditions and effects");

		///	<summary>The text "lvl", in the reader's language.</summary>
		public static string LevelShort(LanguageCode lang) => T(lang, "liv.", "lvl");

		///	<summary>The label of the button "Reset", in the reader's language.</summary>
		public static string BtnReset(LanguageCode lang) => T(lang, "Azzera", "Reset");

		///	<summary>The text "(effect)", in the reader's language.</summary>
		public static string ConditionEffect(LanguageCode lang) => T(lang, "(effetto)", "(effect)");

		///	<summary>The text "(cause)", in the reader's language.</summary>
		public static string ConditionCause(LanguageCode lang) => T(lang, "(causa)", "(cause)");

		//	Exhaustion summary in RealmForge's own words: 2024 is a flat penalty per level, 2014 a cumulative table
		public static string ExhaustionEffect(RulesetVersion ruleset, int level, LanguageCode lang)
		{
			if (level >= 6)
			{
				return T(lang, "il personaggio muore.", "the character dies.");
			}
			if (!Is2014(ruleset))
			{
				return T(lang,
					$"−{level * 2} alle prove con il d20 e velocità ridotta di {UiText.FormatSpeed(level * 5, lang)}. Un riposo lungo toglie un livello.",
					$"−{level * 2} to d20 tests and speed reduced by {UiText.FormatSpeed(level * 5, lang)}. A long rest removes one level.");
			}
			var effects = new List<string>();
			if (level >= 1) effects.Add(T(lang, "svantaggio alle prove di caratteristica", "disadvantage on ability checks"));
			if (level >= 2) effects.Add(T(lang, "velocità dimezzata", "speed halved"));
			if (level >= 3) effects.Add(T(lang, "svantaggio a tiri per colpire e tiri salvezza", "disadvantage on attack rolls and saving throws"));
			if (level >= 4) effects.Add(T(lang, "punti ferita massimi dimezzati", "hit point maximum halved"));
			if (level >= 5) effects.Add(T(lang, "velocità 0", "speed 0"));
			return string.Join("; ", effects) + ".";
		}

		///	<summary>The label of the button "Use", in the reader's language.</summary>
		public static string BtnUse(LanguageCode lang) => T(lang, "Usa", "Use");

		///	<summary>The text "Spells", in the reader's language.</summary>
		public static string SheetSpellsPrepared(LanguageCode lang) => T(lang, "Incantesimi", "Spells");

		///	<summary>The text "ritual", in the reader's language.</summary>
		public static string RitualShort(LanguageCode lang) => T(lang, "rituale", "ritual");

		///	<summary>The name of each coin type, in the reader's language.</summary>
		public static string CoinLongName(CoinType type, LanguageCode lang) => (type, lang == LanguageCode.It) switch
		{
			(CoinType.Cp, true) => "Rame",
			(CoinType.Sp, true) => "Argento",
			(CoinType.Ep, true) => "Electrum",
			(CoinType.Gp, true) => "Oro",
			(CoinType.Pp, true) => "Platino",
			(CoinType.Cp, false) => "Copper",
			(CoinType.Sp, false) => "Silver",
			(CoinType.Ep, false) => "Electrum",
			(CoinType.Gp, false) => "Gold",
			_ => "Platinum"
		};

		///	<summary>The text "Equipped", in the reader's language.</summary>
		public static string SheetEquippedGroup(LanguageCode lang) => T(lang, "Equipaggiato", "Equipped");

		///	<summary>The text "Backpack", in the reader's language.</summary>
		public static string SheetBackpack(LanguageCode lang) => T(lang, "Zaino", "Backpack");

		///	<summary>The label of the button "Equip", in the reader's language.</summary>
		public static string BtnEquip(LanguageCode lang) => T(lang, "Equipaggia", "Equip");

		///	<summary>The label of the button "Unequip", in the reader's language.</summary>
		public static string BtnUnequip(LanguageCode lang) => T(lang, "Rimuovi", "Unequip");
			// ===== Advancement type =====

		///	<summary>The label "Advancement type", in the reader's language.</summary>
		public static string LabelAdvancement(LanguageCode lang) => T(lang, "Tipo di avanzamento", "Advancement type");

		///	<summary>
		///	The text "Story-based progression" when type == AdvancementType.Milestone, else "XP-based progression",
		///	with type, in the reader's language.
		///	</summary>
		public static string AdvancementName(AdvancementType type, LanguageCode lang) => type == AdvancementType.Milestone
			? T(lang, "Progressione narrativa", "Story-based progression")
			: T(lang, "Progressione a punti esperienza", "XP-based progression");

		///	<summary>
		///	The hint "You level up when the game master decides, at milestones of the story: the…" when type ==
		///	AdvancementType.Milestone, else "You level up by earning experience points: the sheet tracks XP and tells
		///	you…", with type, in the reader's language.
		///	</summary>
		public static string AdvancementHint(AdvancementType type, LanguageCode lang) => type == AdvancementType.Milestone
			? T(lang, "Si sale di livello quando il master lo decide, al raggiungimento di tappe della storia: la scheda non tiene il conto dei PE.",
				"You level up when the game master decides, at milestones of the story: the sheet does not track XP.")
			: T(lang, "Si sale di livello accumulando punti esperienza: la scheda mostra i PE e avvisa quando bastano per il livello successivo.",
				"You level up by earning experience points: the sheet tracks XP and tells you when you have enough for the next level.");

		///	<summary>
		///	The text "Story-based progression: level up when the game master announces a story…", in the reader's
		///	language.
		///	</summary>
		public static string MilestoneSheetText(LanguageCode lang) => T(lang,
			"Progressione narrativa: sali di livello quando il master annuncia una tappa della storia.",
			"Story-based progression: level up when the game master announces a story milestone.");
			// ===== Class resources and skill overlaps =====

		///	<summary>The text "Class resources", in the reader's language.</summary>
		public static string SheetClassResources(LanguageCode lang) => T(lang, "Risorse di classe", "Class resources");

		///	<summary>The text "Other resources", in the reader's language.</summary>
		public static string SheetOtherResources(LanguageCode lang) => T(lang, "Altre risorse", "Other resources");

		///	<summary>
		///	The hint "Class resources (Rage, Channel Divinity, Ki Points…) are computed on their…", in the reader's
		///	language.
		///	</summary>
		public static string HintOtherResources(LanguageCode lang) => T(lang,
			"Le risorse delle classi (Ira, Incanalare Divinità, Punti ki…) si calcolano da sole e sono nella scheda Combattimento. Qui puoi aggiungere usi limitati che la scheda non conosce: cariche di un oggetto magico, un talento o una regola homebrew.",
			"Class resources (Rage, Channel Divinity, Ki Points…) are computed on their own and live in the Combat tab. Here you can add limited uses the sheet does not know: charges of a magic item, a feat or a homebrew rule.");

		///	<summary>The label "advanced", in the reader's language.</summary>
		public static string LabelAdvanced(LanguageCode lang) => T(lang, "avanzate", "advanced");

		///	<summary>The text "long rest", in the reader's language.</summary>
		public static string ResetLongRest(LanguageCode lang) => T(lang, "riposo lungo", "long rest");

		///	<summary>The text "short or long rest", in the reader's language.</summary>
		public static string ResetShortRest(LanguageCode lang) => T(lang, "riposo breve o lungo", "short or long rest");

		///	<summary>The text "1 on a short rest, all on a long rest", in the reader's language.</summary>
		public static string ResetOneOnShortRest(LanguageCode lang) => T(lang, "1 col riposo breve, tutti col lungo", "1 on a short rest, all on a long rest");

		///	<summary>The title "Pick another {className} skill", with className, in the reader's language.</summary>
		public static string ClassSkillReplaceTitle(string className, LanguageCode lang) => T(lang, $"Scegli un'altra abilità del {className}", $"Pick another {className} skill");

		///	<summary>
		///	The text "A skill you picked for your class is now granted by this choice: there is no…", in the reader's
		///	language.
		///	</summary>
		public static string ClassSkillReplaceText(LanguageCode lang) => T(lang,
			"Un'abilità che avevi scelto per la classe ora te la dà già questa scelta: non serve averla due volte, quindi scegline un'altra tra quelle della classe.",
			"A skill you picked for your class is now granted by this choice: there is no point having it twice, so pick another one from the class list.");
			// ===== Sheet: play (dice, death saves, turn, casting) =====

		///	<summary>The label of the button "Edit", in the reader's language.</summary>
		public static string BtnEditShort(LanguageCode lang) => T(lang, "Modifica", "Edit");

		///	<summary>The label of the button "Delete from the inventory", in the reader's language.</summary>
		public static string BtnDeleteItem(LanguageCode lang) => T(lang, "Elimina dall'inventario", "Delete from the inventory");

		///	<summary>The label "Uses", in the reader's language.</summary>
		public static string LabelUses(LanguageCode lang) => T(lang, "Usi", "Uses");

		///	<summary>The text "Natural 20!", in the reader's language.</summary>
		public static string RollCritical(LanguageCode lang) => T(lang, "20 naturale!", "Natural 20!");

		///	<summary>The text "Natural 1", in the reader's language.</summary>
		public static string RollFumble(LanguageCode lang) => T(lang, "1 naturale", "Natural 1");

		///	<summary>The label of the button "Roll the d20", in the reader's language.</summary>
		public static string BtnRollDeathSave(LanguageCode lang) => T(lang, "Tira il d20", "Roll the d20");

		///	<summary>The text "Success", in the reader's language.</summary>
		public static string DeathSaveSuccess(LanguageCode lang) => T(lang, "Successo", "Success");

		///	<summary>The text "Failure", in the reader's language.</summary>
		public static string DeathSaveFailure(LanguageCode lang) => T(lang, "Fallimento", "Failure");

		///	<summary>The text "Natural 1: two failures", in the reader's language.</summary>
		public static string DeathSaveOne(LanguageCode lang) => T(lang, "1 naturale: due fallimenti", "Natural 1: two failures");

		///	<summary>The text "Natural 20: you regain 1 hit point", in the reader's language.</summary>
		public static string DeathSaveTwenty(LanguageCode lang) => T(lang, "20 naturale: torni in piedi con 1 punto ferita", "Natural 20: you regain 1 hit point");

		///	<summary>The text "Stable", in the reader's language.</summary>
		public static string DeathSaveStable(LanguageCode lang) => T(lang, "Stabile", "Stable");

		///	<summary>The text "Dead", in the reader's language.</summary>
		public static string DeathSaveDead(LanguageCode lang) => T(lang, "Morto", "Dead");

		///	<summary>The title "On your turn", in the reader's language.</summary>
		public static string TurnTitle(LanguageCode lang) => T(lang, "Nel tuo turno", "On your turn");

		///	<summary>The text "Movement {speed}", with speed, in the reader's language.</summary>
		public static string TurnMovement(string speed, LanguageCode lang) => T(lang, $"Movimento {speed}", $"Movement {speed}");

		///	<summary>
		///	The placeholder "E.g. Thieves' Tools, Navigator's Tools, Land Vehicles…", in the reader's language.
		///	</summary>
		public static string PlaceholderOtherProficiencies(LanguageCode lang) => T(lang, "Es. Arnesi da scasso, Strumenti da navigatore, Veicoli terrestri…", "E.g. Thieves' Tools, Navigator's Tools, Land Vehicles…");

		///	<summary>The text "Ability", in the reader's language.</summary>
		public static string SheetCastingAbility(LanguageCode lang) => T(lang, "Caratteristica", "Ability");

		///	<summary>The text "Save DC", in the reader's language.</summary>
		public static string SheetSaveDc(LanguageCode lang) => T(lang, "CD salvezza", "Save DC");

		///	<summary>The text "Attack", in the reader's language.</summary>
		public static string SheetAttackShort(LanguageCode lang) => T(lang, "Attacco", "Attack");

		///	<summary>
		///	The text "{chosen} / {total} prepared", with chosen and total, in the reader's language.
		///	</summary>
		public static string SheetPreparedCounter(int chosen, int total, LanguageCode lang) => T(lang, $"{chosen} / {total} preparati", $"{chosen} / {total} prepared");

		///	<summary>The text "No spells chosen.", in the reader's language.</summary>
		public static string SheetNoSpellsChosen(LanguageCode lang) => T(lang, "Nessun incantesimo scelto.", "No spells chosen.");

		///	<summary>The label "Movement", in the reader's language.</summary>
		public static string TurnMovementLabel(LanguageCode lang) => T(lang, "Movimento", "Movement");

		///	<summary>The text "Cantrips", in the reader's language.</summary>
		public static string TurnCantrips(LanguageCode lang) => T(lang, "Trucchetti", "Cantrips");

		///	<summary>The text "Action", in the reader's language.</summary>
		public static string TurnAction(LanguageCode lang) => T(lang, "Azione", "Action");

		///	<summary>The text "Bonus action", in the reader's language.</summary>
		public static string TurnBonusAction(LanguageCode lang) => T(lang, "Azione bonus", "Bonus action");

		///	<summary>The text "Reaction", in the reader's language.</summary>
		public static string TurnReaction(LanguageCode lang) => T(lang, "Reazione", "Reaction");

		///	<summary>The text "rule", in the reader's language.</summary>
		public static string TurnRule(LanguageCode lang) => T(lang, "regola", "rule");

		///	<summary>The text "Last spell:", in the reader's language.</summary>
		public static string LastCast(LanguageCode lang) => T(lang, "Ultimo incantesimo:", "Last spell:");

		///	<summary>The text "Concentrating on", in the reader's language.</summary>
		public static string ConcentratingOn(LanguageCode lang) => T(lang, "Concentrazione su", "Concentrating on");

		///	<summary>The label of the button "End", in the reader's language.</summary>
		public static string BtnEndConcentration(LanguageCode lang) => T(lang, "Termina", "End");

		///	<summary>
		///	The hint "Tap a spell to read and cast it: pick the slot, the free use or the ritual…", in the reader's
		///	language.
		///	</summary>
		public static string HintCastFromSpell(LanguageCode lang) => T(lang,
			"Tocca un incantesimo per leggerlo e lanciarlo: scegli lo slot, l'uso gratuito o il rituale e la scheda aggiorna slot e concentrazione.",
			"Tap a spell to read and cast it: pick the slot, the free use or the ritual and the sheet updates slots and concentration.");

		///	<summary>The label of the button "Cast", in the reader's language.</summary>
		public static string BtnCast(LanguageCode lang) => T(lang, "Lancia", "Cast");

		///	<summary>The text "Cast with", in the reader's language.</summary>
		public static string CastWith(LanguageCode lang) => T(lang, "Lancia con", "Cast with");

		///	<summary>
		///	The text "{condition}: you cannot cast spells now.", with condition, in the reader's language.
		///	</summary>
		public static string CastBlockedBy(string condition, LanguageCode lang) => T(lang, $"{condition}: ora non puoi lanciare incantesimi.", $"{condition}: you cannot cast spells now.");

		///	<summary>
		///	The text "You cannot cast spells now: you are incapacitated or at 0 hit points.", in the reader's
		///	language.
		///	</summary>
		public static string CastBlocked(LanguageCode lang) => T(lang, "Ora non puoi lanciare incantesimi: sei incapacitato o a 0 punti ferita.", "You cannot cast spells now: you are incapacitated or at 0 hit points.");

		///	<summary>
		///	The text "Casting it ends your concentration on {spell}.", with spell, in the reader's language.
		///	</summary>
		public static string CastEndsConcentration(string spell, LanguageCode lang) => T(lang, $"Lanciarlo termina la concentrazione su {spell}.", $"Casting it ends your concentration on {spell}.");

		///	<summary>The text "Free use", in the reader's language.</summary>
		public static string CastFree(LanguageCode lang) => T(lang, "Uso gratuito", "Free use");

		///	<summary>The hint "no slot, once per long rest", in the reader's language.</summary>
		public static string CastFreeHint(LanguageCode lang) => T(lang, "senza slot, 1 per riposo lungo", "no slot, once per long rest");

		///	<summary>The text "already used: back after a long rest", in the reader's language.</summary>
		public static string CastFreeUsed(LanguageCode lang) => T(lang, "già usato: torna col riposo lungo", "already used: back after a long rest");

		///	<summary>The text "As a ritual", in the reader's language.</summary>
		public static string CastRitual(LanguageCode lang) => T(lang, "Come rituale", "As a ritual");

		///	<summary>The hint "no slot, +10 minutes", in the reader's language.</summary>
		public static string CastRitualHint(LanguageCode lang) => T(lang, "nessuno slot, +10 minuti", "no slot, +10 minutes");

		///	<summary>The text "upcast", in the reader's language.</summary>
		public static string CastUpcast(LanguageCode lang) => T(lang, "potenziato", "upcast");

		///	<summary>The text "{left} of {total} left", with left and total, in the reader's language.</summary>
		public static string SlotsLeft(int left, int total, LanguageCode lang) => T(lang, $"{left} su {total} liberi", $"{left} of {total} left");

		///	<summary>The text "level {level} slot", with level, in the reader's language.</summary>
		public static string CastSlot(int level, LanguageCode lang) => T(lang, $"slot di {level}° livello", $"level {level} slot");

		///	<summary>The text "Pact slot (level {level})", with level, in the reader's language.</summary>
		public static string CastPact(int level, LanguageCode lang) => T(lang, $"Slot del patto ({level}°)", $"Pact slot (level {level})");
			// ===== Attacks and the full turn summary =====

		///	<summary>The label "To hit", in the reader's language.</summary>
		public static string LabelToHit(LanguageCode lang) => T(lang, "Colpire", "To hit");

		///	<summary>The label "Damage", in the reader's language.</summary>
		public static string LabelDamage(LanguageCode lang) => T(lang, "Danni", "Damage");

		///	<summary>The label "Two hands", in the reader's language.</summary>
		public static string LabelTwoHands(LanguageCode lang) => T(lang, "A due mani", "Two hands");

		///	<summary>The text "Unarmed Strike", in the reader's language.</summary>
		public static string UnarmedStrike(LanguageCode lang) => T(lang, "Colpo senz'armi", "Unarmed Strike");

		///	<summary>The text "Melee · always proficient", in the reader's language.</summary>
		public static string UnarmedDetail(LanguageCode lang) => T(lang, "Mischia · sempre competente", "Melee · always proficient");

		///	<summary>The text "Features", in the reader's language.</summary>
		public static string TurnFeatures(LanguageCode lang) => T(lang, "Privilegi", "Features");

		///	<summary>The text "Other actions", in the reader's language.</summary>
		public static string TurnOtherActions(LanguageCode lang) => T(lang, "Altre azioni", "Other actions");

		///	<summary>The text "no spell can be cast now", in the reader's language.</summary>
		public static string TurnNoSpells(LanguageCode lang) => T(lang, "nessun incantesimo lanciabile ora", "no spell can be cast now");

		///	<summary>The text "none", in the reader's language.</summary>
		public static string TurnNothing(LanguageCode lang) => T(lang, "nessuna", "none");

		///	<summary>The text "off hand", in the reader's language.</summary>
		public static string TurnOffHand(LanguageCode lang) => T(lang, "seconda arma", "off hand");

		///	<summary>The text "Free", in the reader's language.</summary>
		public static string TurnFree(LanguageCode lang) => T(lang, "Senza azione", "Free");

		///	<summary>The text "Interact with an object", in the reader's language.</summary>
		public static string TurnInteract(LanguageCode lang) => T(lang, "Interagire con un oggetto", "Interact with an object");

		///	<summary>The text "Speak briefly", in the reader's language.</summary>
		public static string TurnTalk(LanguageCode lang) => T(lang, "Parlare brevemente", "Speak briefly");

		///	<summary>
		///	The text "Incapacitated or at 0 hit points: no actions or reactions.", in the reader's language.
		///	</summary>
		public static string TurnBlocked(LanguageCode lang) => T(lang, "Incapacitato o a 0 punti ferita: nessuna azione né reazione.", "Incapacitated or at 0 hit points: no actions or reactions.");
			// ===== Death and concentration =====

		///	<summary>
		///	The text "Instant death: the damage left over reached the hit point maximum.", in the reader's language.
		///	</summary>
		public static string InstantDeath(LanguageCode lang) => T(lang,
			"Morte istantanea: i danni rimasti hanno raggiunto i punti ferita massimi.",
			"Instant death: the damage left over reached the hit point maximum.");

		///	<summary>
		///	The text "Hit at 0 hit points by a critical hit: two failures." when critical, else "Hit at 0 hit points:
		///	one failure.", with critical, in the reader's language.
		///	</summary>
		public static string DamageAtZero(bool critical, LanguageCode lang) => critical
			? T(lang, "Colpito a 0 punti ferita da un critico: due fallimenti.", "Hit at 0 hit points by a critical hit: two failures.")
			: T(lang, "Colpito a 0 punti ferita: un fallimento.", "Hit at 0 hit points: one failure.");

		///	<summary>The text "The next damage is a critical hit", in the reader's language.</summary>
		public static string CriticalHitToggle(LanguageCode lang) => T(lang, "Il prossimo danno è un colpo critico", "The next damage is a critical hit");

		///	<summary>The text "Constitution save DC {dc}", with dc, in the reader's language.</summary>
		public static string ConcentrationSave(int dc, LanguageCode lang) => T(lang, $"TS Costituzione CD {dc}", $"Constitution save DC {dc}");

		///	<summary>The text "Concentration kept", in the reader's language.</summary>
		public static string ConcentrationKept(LanguageCode lang) => T(lang, "Concentrazione mantenuta", "Concentration kept");

		///	<summary>The text "Concentration lost", in the reader's language.</summary>
		public static string ConcentrationLost(LanguageCode lang) => T(lang, "Concentrazione persa", "Concentration lost");

		// ===== Magic items =====

		///	<summary>The name of each item rarity, in the reader's language.</summary>
		public static string RarityName(ItemRarity rarity, LanguageCode lang) => (rarity, lang == LanguageCode.It) switch
		{
			(ItemRarity.Common, true) => "Comune",
			(ItemRarity.Uncommon, true) => "Non comune",
			(ItemRarity.Rare, true) => "Raro",
			(ItemRarity.VeryRare, true) => "Molto raro",
			(ItemRarity.Legendary, true) => "Leggendario",
			(ItemRarity.Artifact, true) => "Artefatto",
			(ItemRarity.Common, false) => "Common",
			(ItemRarity.Uncommon, false) => "Uncommon",
			(ItemRarity.Rare, false) => "Rare",
			(ItemRarity.VeryRare, false) => "Very rare",
			(ItemRarity.Legendary, false) => "Legendary",
			_ => "Artifact"
		};

		///	<summary>The name of each item recharge, in the reader's language.</summary>
		public static string RechargeName(ItemRecharge recharge, LanguageCode lang) => recharge switch
		{
			ItemRecharge.LongRest => T(lang, "All'alba (riposo lungo)", "At dawn (long rest)"),
			ItemRecharge.ShortRest => T(lang, "Riposo breve o lungo", "Short or long rest"),
			_ => T(lang, "Non si ricarica", "Does not recharge")
		};

		///	<summary>The name of each magic effect kind, in the reader's language.</summary>
		public static string MagicEffectName(MagicEffectKind kind, LanguageCode lang) => kind switch
		{
			MagicEffectKind.ArmorClass => T(lang, "Bonus alla CA", "AC bonus"),
			MagicEffectKind.UnarmoredArmorClass => T(lang, "CA senza armatura né scudo", "AC without armor or shield"),
			MagicEffectKind.AttackAndDamage => T(lang, "Colpire e danni (quest'arma)", "Attack and damage (this weapon)"),
			MagicEffectKind.SavingThrows => T(lang, "Tutti i tiri salvezza", "All saving throws"),
			MagicEffectKind.AbilityChecks => T(lang, "Tutte le prove di caratteristica", "All ability checks"),
			MagicEffectKind.SetAbilityScore => T(lang, "Imposta un punteggio", "Set an ability score"),
			MagicEffectKind.AbilityScoreBonus => T(lang, "Aumenta un punteggio", "Raise an ability score"),
			MagicEffectKind.Speed => T(lang, "Velocità (piedi)", "Speed (feet)"),
			MagicEffectKind.SpellAttack => T(lang, "Attacco con incantesimi", "Spell attack"),
			MagicEffectKind.SpellSaveDc => T(lang, "CD degli incantesimi", "Spell save DC"),
			MagicEffectKind.MaxHitPoints => T(lang, "Punti ferita massimi", "Hit point maximum"),
			MagicEffectKind.Initiative => T(lang, "Iniziativa", "Initiative"),
			_ => T(lang, "Resistenza", "Resistance")
		};

		///	<summary>A rule effect of a magic item in words, in the reader's language.</summary>
		public static string MagicEffectText(MagicEffect effect, LanguageCode lang)
		{
			var v = CharacterMath.FormatModifier(effect.Value);
			var ability = effect.Ability is { } a ? FeatPrerequisiteFormatter.AbilityName(a, lang) : string.Empty;
			return effect.Kind switch
			{
				MagicEffectKind.ArmorClass => T(lang, $"{v} CA", $"{v} AC"),
				MagicEffectKind.UnarmoredArmorClass => T(lang, $"{v} CA senza armatura né scudo", $"{v} AC without armor or shield"),
				MagicEffectKind.AttackAndDamage => T(lang, $"{v} a colpire e ai danni", $"{v} to attack and damage"),
				MagicEffectKind.SavingThrows => T(lang, $"{v} ai tiri salvezza", $"{v} to saving throws"),
				MagicEffectKind.AbilityChecks => T(lang, $"{v} alle prove", $"{v} to ability checks"),
				MagicEffectKind.SetAbilityScore => $"{ability} {effect.Value}",
				MagicEffectKind.AbilityScoreBonus => $"{v} {ability}",
				MagicEffectKind.Speed => T(lang, $"+{FormatSpeed(effect.Value, lang)} velocità", $"+{FormatSpeed(effect.Value, lang)} speed"),
				MagicEffectKind.SpellAttack => T(lang, $"{v} attacco con incantesimi", $"{v} spell attack"),
				MagicEffectKind.SpellSaveDc => T(lang, $"{v} CD incantesimi", $"{v} spell save DC"),
				MagicEffectKind.MaxHitPoints => T(lang, $"{v} PF massimi", $"{v} hit point maximum"),
				MagicEffectKind.Initiative => T(lang, $"{v} iniziativa", $"{v} initiative"),
				_ => T(lang, $"resistenza: {(effect.DamageType is { } d ? EquipmentTerms.DamageTypeName(d, lang) : "?")}", $"resistance: {(effect.DamageType is { } d2 ? EquipmentTerms.DamageTypeName(d2, lang) : "?")}")
			};
		}

		///	<summary>The rules of a magic item in one line (bonuses, charges, spells), in the reader's language.</summary>
		public static string MagicSummary(MagicItemProperties magic, LanguageCode lang) =>
			string.Join(", ", new[] { RarityName(magic.Rarity, lang) }.Concat(magic.Effects.Select(e => MagicEffectText(e, lang))));

		///	<summary>The text "heals {dice} HP", with dice, in the reader's language.</summary>
		public static string MagicHeals(string dice, LanguageCode lang) => T(lang, $"cura {dice} PF", $"heals {dice} HP");

		///	<summary>The text "Recharge", in the reader's language.</summary>
		public static string MagicRecharged(LanguageCode lang) => T(lang, "Ricarica", "Recharge");

		///	<summary>The text "charges {left}/{total}", with left and total, in the reader's language.</summary>
		public static string ChargesLeft(int left, int total, LanguageCode lang) => T(lang, $"cariche {left}/{total}", $"charges {left}/{total}");

		///	<summary>
		///	The text "You can be attuned to at most {max} items: end the attunement to another one…", with max, in
		///	the reader's language.
		///	</summary>
		public static string AttunementLimit(int max, LanguageCode lang) => T(lang,
			$"Puoi essere in sintonia con al massimo {max} oggetti: termina prima la sintonia con un altro.",
			$"You can be attuned to at most {max} items: end the attunement to another one first.");

		///	<summary>The text "Attunement {count}/{max}", with count and max, in the reader's language.</summary>
		public static string AttunementCount(int count, int max, LanguageCode lang) => T(lang, $"Sintonia {count}/{max}", $"Attunement {count}/{max}");

		///	<summary>The label of the button "Add magic item", in the reader's language.</summary>
		public static string BtnAddMagicItem(LanguageCode lang) => T(lang, "Aggiungi oggetto magico", "Add magic item");

		///	<summary>The label of the button "Magic properties", in the reader's language.</summary>
		public static string BtnMagicProperties(LanguageCode lang) => T(lang, "Proprietà magiche", "Magic properties");

		///	<summary>The label of the button "Attune (short rest)", in the reader's language.</summary>
		public static string BtnAttune(LanguageCode lang) => T(lang, "Entra in sintonia (riposo breve)", "Attune (short rest)");

		///	<summary>The label of the button "End attunement", in the reader's language.</summary>
		public static string BtnEndAttunement(LanguageCode lang) => T(lang, "Termina la sintonia", "End attunement");

		///	<summary>The label of the button "Drink", in the reader's language.</summary>
		public static string BtnDrink(LanguageCode lang) => T(lang, "Bevi", "Drink");

		///	<summary>The text "needs attunement", in the reader's language.</summary>
		public static string NeedsAttunement(LanguageCode lang) => T(lang, "serve la sintonia", "needs attunement");

		///	<summary>The text "works when equipped", in the reader's language.</summary>
		public static string NeedsEquip(LanguageCode lang) => T(lang, "funziona se equipaggiato", "works when equipped");

		//	Why an item cannot be equipped next to what the character wears and holds
		public static string EquipBlocked(Shared.Characters.EquipmentRules.Problem problem, string item, string other, LanguageCode lang) => problem switch
		{
			Shared.Characters.EquipmentRules.Problem.SecondArmor => T(lang,
				$"Non puoi indossare «{item}»: hai già addosso «{other}». Si indossa una sola armatura alla volta: togli prima quella.",
				$"You cannot wear “{item}”: you already wear “{other}”. Only one armor at a time: take that off first."),
			Shared.Characters.EquipmentRules.Problem.SecondShield => T(lang,
				$"Non puoi imbracciare «{item}»: hai già «{other}». Si usa un solo scudo alla volta.",
				$"You cannot hold “{item}”: you already hold “{other}”. Only one shield at a time."),
			Shared.Characters.EquipmentRules.Problem.HandsFull => T(lang,
				$"Non hai mani libere per «{item}»: le mani sono occupate da {other}. Un'arma a due mani le occupa entrambe, un'arma a una mano o uno scudo una sola: rimetti nello zaino qualcosa prima.",
				$"You have no free hand for “{item}”: your hands hold {other}. A two-handed weapon takes both hands, a one-handed weapon or a shield one: put something back in the backpack first."),
			Shared.Characters.EquipmentRules.Problem.NotLight => T(lang,
				$"Non puoi impugnare «{item}» nell'altra mano insieme a «{other}»: per combattere con due armi entrambe devono essere leggere (con il talento Combattente a Due Armi basta che siano a una mano).",
				$"You cannot hold “{item}” in your other hand with “{other}”: to fight with two weapons both must be Light (with the Dual Wielder feat any one-handed weapons will do)."),
			_ => string.Empty
		};

		///	<summary>The title "New magic item", in the reader's language.</summary>
		public static string MagicNewTitle(LanguageCode lang) => T(lang, "Nuovo oggetto magico", "New magic item");

		///	<summary>The title "Magic properties: {name}", with name, in the reader's language.</summary>
		public static string MagicEditTitle(string name, LanguageCode lang) => T(lang, $"Proprietà magiche: {name}", $"Magic properties: {name}");

		///	<summary>The text "Item from the rules", in the reader's language.</summary>
		public static string MagicTemplate(LanguageCode lang) => T(lang, "Oggetto del manuale", "Item from the rules");

		///	<summary>The text "Custom", in the reader's language.</summary>
		public static string MagicCustom(LanguageCode lang) => T(lang, "Personalizzato", "Custom");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string MagicName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The text "Give the item a name.", in the reader's language.</summary>
		public static string MagicNameMissing(LanguageCode lang) => T(lang, "Dai un nome all'oggetto.", "Give the item a name.");

		///	<summary>The text "Rarity", in the reader's language.</summary>
		public static string MagicRarity(LanguageCode lang) => T(lang, "Rarità", "Rarity");

		///	<summary>The text "Requires attunement", in the reader's language.</summary>
		public static string MagicRequiresAttunement(LanguageCode lang) => T(lang, "Richiede sintonia", "Requires attunement");

		///	<summary>The text "Effects the sheet applies", in the reader's language.</summary>
		public static string MagicEffects(LanguageCode lang) => T(lang, "Effetti applicati dalla scheda", "Effects the sheet applies");

		///	<summary>The text "Value", in the reader's language.</summary>
		public static string MagicValue(LanguageCode lang) => T(lang, "Valore", "Value");

		///	<summary>The text "Add effect", in the reader's language.</summary>
		public static string MagicAddEffect(LanguageCode lang) => T(lang, "Aggiungi effetto", "Add effect");

		///	<summary>The text "Charges", in the reader's language.</summary>
		public static string MagicCharges(LanguageCode lang) => T(lang, "Cariche", "Charges");

		///	<summary>The text "Maximum charges", in the reader's language.</summary>
		public static string MagicChargesMax(LanguageCode lang) => T(lang, "Cariche massime", "Maximum charges");

		///	<summary>The text "Recharges", in the reader's language.</summary>
		public static string MagicRecharge(LanguageCode lang) => T(lang, "Si ricarica", "Recharges");

		///	<summary>The text "Charges regained (empty: all)", in the reader's language.</summary>
		public static string MagicRechargeDice(LanguageCode lang) => T(lang, "Cariche recuperate (vuoto: tutte)", "Charges regained (empty: all)");

		///	<summary>The text "Spells of the item", in the reader's language.</summary>
		public static string MagicSpells(LanguageCode lang) => T(lang, "Incantesimi dell'oggetto", "Spells of the item");

		///	<summary>The text "Charges", in the reader's language.</summary>
		public static string MagicSpellCharges(LanguageCode lang) => T(lang, "Cariche", "Charges");

		///	<summary>The text "Level", in the reader's language.</summary>
		public static string MagicSpellLevel(LanguageCode lang) => T(lang, "Livello", "Level");

		///	<summary>The text "DC", in the reader's language.</summary>
		public static string MagicSpellDc(LanguageCode lang) => T(lang, "CD", "DC");

		///	<summary>The text "Add a spell (e.g. Fireball)…", in the reader's language.</summary>
		public static string MagicSpellSearch(LanguageCode lang) => T(lang, "Aggiungi un incantesimo (es. Palla di fuoco)…", "Add a spell (e.g. Fireball)…");

		///	<summary>
		///	The text "cantrip" when level == 0, else "level {level}", with level, in the reader's language.
		///	</summary>
		public static string SpellLevelShort(int level, LanguageCode lang) => level == 0 ? T(lang, "trucchetto", "cantrip") : T(lang, $"{level}° liv.", $"level {level}");

		///	<summary>The text "From magic items", in the reader's language.</summary>
		public static string SheetItemSpells(LanguageCode lang) => T(lang, "Dagli oggetti magici", "From magic items");

		///	<summary>The text "no charge", in the reader's language.</summary>
		public static string ItemSpellNoCharge(LanguageCode lang) => T(lang, "senza cariche", "no charge");

		///	<summary>
		///	The text "1 charge" when charges == 1, else "{charges} charges", with charges, in the reader's language.
		///	</summary>
		public static string ItemSpellCharges(int charges, LanguageCode lang) => charges == 1 ? T(lang, "1 carica", "1 charge") : T(lang, $"{charges} cariche", $"{charges} charges");

		///	<summary>
		///	The hint of a spell cast from an item: charges it costs and left, level and DC, in the reader's
		///	language.
		///	</summary>
		public static string ItemSpellCastHint(int cost, int left, int? level, int? dc, LanguageCode lang)
		{
			var parts = new List<string>();
			if (cost > 0)
			{
				parts.Add(T(lang, $"{ItemSpellCharges(cost, lang)} (ne restano {left})", $"{ItemSpellCharges(cost, lang)} ({left} left)"));
			}
			else
			{
				parts.Add(ItemSpellNoCharge(lang));
			}
			if (level is { } l)
			{
				parts.Add(T(lang, $"{l}° livello", $"level {l}"));
			}
			if (dc is { } d)
			{
				parts.Add(T(lang, $"CD {d}", $"DC {d}"));
			}
			return string.Join(" · ", parts);
		}

		///	<summary>The text "Consumable that heals (e.g. 2d4+2)", in the reader's language.</summary>
		public static string MagicHealDice(LanguageCode lang) => T(lang, "Consumabile che cura (es. 2d4+2)", "Consumable that heals (e.g. 2d4+2)");

		///	<summary>The text "Remove the magic", in the reader's language.</summary>
		public static string MagicRemove(LanguageCode lang) => T(lang, "Togli la magia", "Remove the magic");
			// ===== Changing spells and the spellbook =====

		///	<summary>
		///	The label of the button "Spellbook and prepared spells" when spellbook, else "Manage spells", with
		///	spellbook, in the reader's language.
		///	</summary>
		public static string BtnManageSpells(bool spellbook, LanguageCode lang) => spellbook
			? T(lang, "Libro e incantesimi preparati", "Spellbook and prepared spells")
			: T(lang, "Gestisci incantesimi", "Manage spells");

		///	<summary>
		///	The title "Spellbook · {className}" when spellbook, else "Spells · {className}", with className and
		///	spellbook, in the reader's language.
		///	</summary>
		public static string BookTitle(string className, bool spellbook, LanguageCode lang) => spellbook
			? T(lang, $"Libro degli incantesimi · {className}", $"Spellbook · {className}")
			: T(lang, $"Incantesimi · {className}", $"Spells · {className}");

		///	<summary>What a spell change allows in words, in the reader's language.</summary>
		public static string SpellChangeRuleText(SpellChangeRule rule, LanguageCode lang)
		{
			var parts = new List<string>();
			if (rule.Spellbook)
			{
				parts.Add(T(lang, "Prepari gli incantesimi dal libro; a ogni livello ne scrivi 2 gratis, gli altri si copiano (50 mo e 2 ore per livello dell'incantesimo).",
					"You prepare spells from your book; each level you write 2 for free, others are copied (50 gp and 2 hours per spell level)."));
			}
			if (rule.LongRest == SpellChangeKind.All)
			{
				parts.Add(T(lang, "Dopo un riposo lungo puoi cambiare tutti gli incantesimi preparati.", "After a long rest you can change all your prepared spells."));
			}
			else if (rule.LongRest == SpellChangeKind.Spell)
			{
				parts.Add(T(lang, "Dopo un riposo lungo puoi sostituire un incantesimo preparato.", "After a long rest you can replace one prepared spell."));
			}
			if (rule.LevelUpSpell)
			{
				parts.Add(T(lang, "A ogni livello nella classe puoi sostituire un incantesimo con un altro.", "Each level in the class you can replace one spell with another."));
			}
			if (rule.LevelUpCantrip)
			{
				parts.Add(T(lang, "A ogni livello puoi sostituire un trucchetto.", "Each level you can replace one cantrip."));
			}
			else if (rule.LongRestCantrip)
			{
				parts.Add(T(lang, "Dopo un riposo lungo puoi sostituire un trucchetto.", "After a long rest you can replace one cantrip."));
			}
			else
			{
				parts.Add(T(lang, "I trucchetti non cambiano.", "Cantrips do not change."));
			}
			return string.Join(" ", parts);
		}

		///	<summary>The text "Right now:", in the reader's language.</summary>
		public static string BookNow(LanguageCode lang) => T(lang, "Ora puoi:", "Right now:");

		///	<summary>The text "change all prepared spells", in the reader's language.</summary>
		public static string ChangesAll(LanguageCode lang) => T(lang, "cambiare tutti gli incantesimi preparati", "change all prepared spells");

		///	<summary>The text "replace {count} spells", with count, in the reader's language.</summary>
		public static string ChangesSpells(int count, LanguageCode lang) => T(lang, count == 1 ? "sostituire 1 incantesimo" : $"sostituire {count} incantesimi", count == 1 ? "replace 1 spell" : $"replace {count} spells");

		///	<summary>The text "replace {count} cantrips", with count, in the reader's language.</summary>
		public static string ChangesCantrips(int count, LanguageCode lang) => T(lang, count == 1 ? "sostituire 1 trucchetto" : $"sostituire {count} trucchetti", count == 1 ? "replace 1 cantrip" : $"replace {count} cantrips");

		///	<summary>
		///	The text "no changes (they open with a long rest or a level)", in the reader's language.
		///	</summary>
		public static string ChangesNone(LanguageCode lang) => T(lang, "nessun cambio (si aprono con il riposo lungo o il livello)", "no changes (they open with a long rest or a level)");

		///	<summary>The text "Free correction (with the game master)", in the reader's language.</summary>
		public static string BookFreeCorrection(LanguageCode lang) => T(lang, "Correzione libera (d'accordo col master)", "Free correction (with the game master)");

		///	<summary>The text "Prepared", in the reader's language.</summary>
		public static string BookPrepared(LanguageCode lang) => T(lang, "Preparati", "Prepared");

		///	<summary>The text "Spellbook", in the reader's language.</summary>
		public static string BookSpellbook(LanguageCode lang) => T(lang, "Libro", "Spellbook");

		///	<summary>The text "Spellbook", in the reader's language.</summary>
		public static string PdfSpellbook(LanguageCode lang) => T(lang, "Libro degli incantesimi", "Spellbook");

		///	<summary>The text "* = prepared", in the reader's language.</summary>
		public static string PdfSpellbookLegend(LanguageCode lang) => T(lang, "* = preparato", "* = prepared");

		///	<summary>The text "Weapon Mastery", in the reader's language.</summary>
		public static string PdfWeaponMasteries(LanguageCode lang) => T(lang, "Padronanze nelle armi", "Weapon Mastery");

		///	<summary>The text "no slot, long rest", in the reader's language.</summary>
		public static string PdfFreeCast(LanguageCode lang) => T(lang, "senza slot, riposo lungo", "no slot, long rest");

		///	<summary>
		///	The label of the button "PDF after a long rest: hit points, slots, hit dice and resources full, to…", in
		///	the reader's language.
		///	</summary>
		public static string BtnDownloadPdfRested(LanguageCode lang) => T(lang, "PDF a riposo completo: PF, slot, dadi vita e risorse pieni, da spuntare a mano", "PDF after a long rest: hit points, slots, hit dice and resources full, to tick by hand");

		///	<summary>The text "Proficient", in the reader's language.</summary>
		public static string PdfSkillProficient(LanguageCode lang) => T(lang, "Competenza", "Proficient");

		///	<summary>The text "Expertise", in the reader's language.</summary>
		public static string PdfSkillExpertise(LanguageCode lang) => T(lang, "Maestria", "Expertise");

		///	<summary>The text "Free spells to write: {count}", with count, in the reader's language.</summary>
		public static string BookFreeLeft(int count, LanguageCode lang) => T(lang, $"Incantesimi gratis da scrivere: {count}", $"Free spells to write: {count}");

		///	<summary>The text "copies: {gold} gp", with gold, in the reader's language.</summary>
		public static string BookCopyCost(int gold, LanguageCode lang) => T(lang, $"copie: {gold} mo", $"copies: {gold} gp");

		///	<summary>The text "in the book", in the reader's language.</summary>
		public static string BookLearned(LanguageCode lang) => T(lang, "nel libro", "in the book");

		///	<summary>The text "copied", in the reader's language.</summary>
		public static string BookCopied(LanguageCode lang) => T(lang, "copiato", "copied");

		///	<summary>The text "Write", in the reader's language.</summary>
		public static string BookWrite(LanguageCode lang) => T(lang, "Scrivi", "Write");

		///	<summary>The text "Copy ({gold} gp)", with gold, in the reader's language.</summary>
		public static string BookCopy(int gold, LanguageCode lang) => T(lang, $"Copia ({gold} mo)", $"Copy ({gold} gp)");

		///	<summary>The text "Copying these spells costs {gold} gp.", with gold, in the reader's language.</summary>
		public static string CopyNotEnoughGold(int gold, LanguageCode lang) => T(lang, $"Servono {gold} mo per copiare questi incantesimi.", $"Copying these spells costs {gold} gp.");
			// ===== Sheet: critical hits at 0 HP, roll mode, short rest, custom resources =====

		///	<summary>The label of the button "Critical", in the reader's language.</summary>
		public static string BtnCriticalDamage(LanguageCode lang) => T(lang, "Critico", "Critical");

		///	<summary>
		///	The hint "Damage from a critical hit: at 0 hit points it counts as two failed death saves.", in the
		///	reader's language.
		///	</summary>
		public static string CriticalHitHint(LanguageCode lang) => T(lang,
			"Danno da colpo critico: a 0 punti ferita conta come due fallimenti ai tiri contro la morte.",
			"Damage from a critical hit: at 0 hit points it counts as two failed death saves.");

		///	<summary>The title "Abilities and saving throws", in the reader's language.</summary>
		public static string SheetAbilitiesTitle(LanguageCode lang) => T(lang, "Caratteristiche e tiri salvezza", "Abilities and saving throws");

		///	<summary>The label "How to roll the d20", in the reader's language.</summary>
		public static string RollModeLabel(LanguageCode lang) => T(lang, "Come tirare il d20", "How to roll the d20");

		///	<summary>
		///	The introduction "During a short rest you can spend hit dice: each die you choose to spend is…", in the
		///	reader's language.
		///	</summary>
		public static string ShortRestIntro(LanguageCode lang) => T(lang,
			"Durante il riposo breve puoi spendere dadi vita: ogni dado che scegli di spendere si tira e cura il risultato più il modificatore di Costituzione. Non se ne spende nessuno da solo.",
			"During a short rest you can spend hit dice: each die you choose to spend is rolled and heals the result plus your Constitution modifier. None is spent on its own.");

		///	<summary>
		///	The text "You are at full hit points: no need to spend hit dice.", in the reader's language.
		///	</summary>
		public static string ShortRestFull(LanguageCode lang) => T(lang, "Hai già tutti i punti ferita: non serve spendere dadi vita.", "You are at full hit points: no need to spend hit dice.");

		///	<summary>
		///	The text "Hit dice d{die}: {left} of {total}", with die, left and total, in the reader's language.
		///	</summary>
		public static string HitDiceLeft(int die, int left, int total, LanguageCode lang) => T(lang, $"Dadi vita d{die}: {left} su {total}", $"Hit dice d{die}: {left} of {total}");

		///	<summary>The label of the button "Spend 1d{die}", with die, in the reader's language.</summary>
		public static string BtnSpendOne(int die, LanguageCode lang) => T(lang, $"Spendi 1d{die}", $"Spend 1d{die}");

		///	<summary>
		///	The text "d{die}: {roll} {modifier} → +{healed} HP", with die, roll, modifier and healed, in the reader's
		///	language.
		///	</summary>
		public static string HitDieSpentLine(int die, int roll, int modifier, int healed, LanguageCode lang) =>
			T(lang, $"d{die}: {roll} {CharacterMath.FormatModifier(modifier)} → +{healed} PF", $"d{die}: {roll} {CharacterMath.FormatModifier(modifier)} → +{healed} HP");

		///	<summary>The text "At the end of the rest you regain:", in the reader's language.</summary>
		public static string ShortRestRecovers(LanguageCode lang) => T(lang, "Alla fine del riposo tornano:", "At the end of the rest you regain:");

		///	<summary>The text "New resource", in the reader's language.</summary>
		public static string NewResource(LanguageCode lang) => T(lang, "Nuova risorsa", "New resource");

		///	<summary>The text "Long rest", in the reader's language.</summary>
		public static string ResetLongShort(LanguageCode lang) => T(lang, "Riposo lungo", "Long rest");

		///	<summary>The text "Short rest", in the reader's language.</summary>
		public static string ResetShortShort(LanguageCode lang) => T(lang, "Riposo breve", "Short rest");
			// ===== Sharing =====

		///	<summary>The label of the button "Share", in the reader's language.</summary>
		public static string BtnShare(LanguageCode lang) => T(lang, "Condividi", "Share");

		///	<summary>The label of the button "Share the character", in the reader's language.</summary>
		public static string BtnShareCharacter(LanguageCode lang) => T(lang, "Condividi il personaggio", "Share the character");

		///	<summary>The title "Who can see the sheet", in the reader's language.</summary>
		public static string ShareCharacterTitle(LanguageCode lang) => T(lang, "Chi può vedere la scheda", "Who can see the sheet");

		///	<summary>
		///	The hint "The game master (or whoever you pick) sees the up-to-date sheet read-only:…", in the reader's
		///	language.
		///	</summary>
		public static string ShareCharacterHint(LanguageCode lang) => T(lang,
			"Il master (o chi scegli) vede la scheda aggiornata in sola lettura: tira i dadi e la consulta, ma non può modificarla.",
			"The game master (or whoever you pick) sees the up-to-date sheet read-only: they can roll and look, not change it.");

		///	<summary>The title "Shared with", in the reader's language.</summary>
		public static string SharePeopleTitle(LanguageCode lang) => T(lang, "Condiviso con", "Shared with");

		///	<summary>
		///	The hint "The people you pick see it in the lists and can use it in character…", in the reader's
		///	language.
		///	</summary>
		public static string SharePeopleHint(LanguageCode lang) => T(lang,
			"Le persone scelte lo vedono negli elenchi e lo possono usare nella creazione del personaggio, qualunque sia la visibilità.",
			"The people you pick see it in the lists and can use it in character creation, whatever the visibility.");

		///	<summary>The placeholder "Account e-mail", in the reader's language.</summary>
		public static string PlaceholderShareEmail(LanguageCode lang) => T(lang, "E-mail dell'account", "Account e-mail");

		///	<summary>The loading message "Loading…", in the reader's language.</summary>
		public static string LoadingShares(LanguageCode lang) => T(lang, "Caricamento…", "Loading…");

		///	<summary>The label of the button "Stop sharing", in the reader's language.</summary>
		public static string BtnStopSharing(LanguageCode lang) => T(lang, "Smetti di condividere", "Stop sharing");

		///	<summary>The text "No RealmForge account with this e-mail.", in the reader's language.</summary>
		public static string ShareNoAccount(LanguageCode lang) => T(lang, "Nessun account RealmForge con questa e-mail.", "No RealmForge account with this e-mail.");

		///	<summary>
		///	The text "Invalid address, your own, or the limit of people was reached.", in the reader's language.
		///	</summary>
		public static string ShareInvalid(LanguageCode lang) => T(lang, "Indirizzo non valido, è il tuo o il limite di persone è stato raggiunto.", "Invalid address, your own, or the limit of people was reached.");

		///	<summary>The error "Sharing failed, try again.", in the reader's language.</summary>
		public static string ShareFailed(LanguageCode lang) => T(lang, "Condivisione non riuscita, riprova.", "Sharing failed, try again.");

		///	<summary>
		///	The text "The author shared it with you: you find it in the lists and in character…", in the reader's
		///	language.
		///	</summary>
		public static string SharedWithYou(LanguageCode lang) => T(lang, "L'autore lo ha condiviso con te: lo trovi negli elenchi e nella creazione del personaggio.", "The author shared it with you: you find it in the lists and in character creation.");

		///	<summary>
		///	The text "It is in your collection: you find it in the lists and in character creation.", in the reader's
		///	language.
		///	</summary>
		public static string InYourCollection(LanguageCode lang) => T(lang, "È nella tua raccolta: lo trovi negli elenchi e nella creazione del personaggio.", "It is in your collection: you find it in the lists and in character creation.");

		///	<summary>
		///	The hint "Add it to your collection to use it in character creation.", in the reader's language.
		///	</summary>
		public static string CollectHint(LanguageCode lang) => T(lang, "Aggiungilo alla tua raccolta per usarlo nella creazione del personaggio.", "Add it to your collection to use it in character creation.");

		///	<summary>The label of the button "Add to collection", in the reader's language.</summary>
		public static string BtnAddToCollection(LanguageCode lang) => T(lang, "Aggiungi alla raccolta", "Add to collection");

		///	<summary>The label of the button "Remove from collection", in the reader's language.</summary>
		public static string BtnRemoveFromCollection(LanguageCode lang) => T(lang, "Togli dalla raccolta", "Remove from collection");

		///	<summary>The label of the button "Stop showing it", in the reader's language.</summary>
		public static string BtnHideShared(LanguageCode lang) => T(lang, "Non mostrarlo più", "Stop showing it");

		///	<summary>The title "Shared with you", in the reader's language.</summary>
		public static string SharedCharactersTitle(LanguageCode lang) => T(lang, "Condivisi con te", "Shared with you");

		///	<summary>The hint "Sheets other players shared with you, read-only.", in the reader's language.</summary>
		public static string SharedCharactersHint(LanguageCode lang) => T(lang, "Schede che altri giocatori ti hanno condiviso, in sola lettura.", "Sheets other players shared with you, read-only.");

		///	<summary>The text "by {owner}", with owner, in the reader's language.</summary>
		public static string SharedBy(string owner, LanguageCode lang) => T(lang, $"di {owner}", $"by {owner}");

		///	<summary>
		///	The text "Sheet shared with you, read-only: you can look and roll, changes are not saved.", in the
		///	reader's language.
		///	</summary>
		public static string ReadOnlySheet(LanguageCode lang) => T(lang,
			"Scheda condivisa con te in sola lettura: puoi consultarla e tirare i dadi, ma le modifiche non vengono salvate.",
			"Sheet shared with you, read-only: you can look and roll, changes are not saved.");

		///	<summary>The label of the button "Refresh", in the reader's language.</summary>
		public static string BtnRefresh(LanguageCode lang) => T(lang, "Aggiorna", "Refresh");

		///	<summary>The label of the button "Stop following", in the reader's language.</summary>
		public static string BtnStopFollowing(LanguageCode lang) => T(lang, "Non seguire più", "Stop following");
	}
}
