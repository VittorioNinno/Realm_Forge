using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Monsters;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the monsters compendium, of the statblock and of the campaign encounters.
	///	</summary>
	public static partial class UiText
	{
		// ===== Compendium =====

		///	<summary>The title "Monsters", in the reader's language.</summary>
		public static string MonstersTitle(LanguageCode lang) => T(lang, "Mostri", "Monsters");

		///	<summary>
		///	The subtitle "Statblocks ready for encounters, variants and Homebrew creatures", in the reader's
		///	language.
		///	</summary>
		public static string MonstersSubtitle(LanguageCode lang) =>
			T(lang, "Statistiche pronte per gli incontri, varianti e creature Homebrew", "Statblocks ready for encounters, variants and Homebrew creatures");

		///	<summary>The loading message "Loading monsters...", in the reader's language.</summary>
		public static string LoadingMonsters(LanguageCode lang) => T(lang, "Caricamento mostri...", "Loading monsters...");

		///	<summary>The text "No monsters found.", in the reader's language.</summary>
		public static string NoMonstersFound(LanguageCode lang) => T(lang, "Nessun mostro trovato.", "No monsters found.");

		///	<summary>How many monsters, singular or plural, in the reader's language.</summary>
		public static string MonsterCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 mostro" : $"{count} mostri")
			: (count == 1 ? "1 monster" : $"{count} monsters");

		///	<summary>The placeholder "Name or type...", in the reader's language.</summary>
		public static string PlaceholderSearchMonsters(LanguageCode lang) => T(lang, "Nome o tipo...", "Name or type...");

		///	<summary>The label of the button "New monster", in the reader's language.</summary>
		public static string BtnNewMonster(LanguageCode lang) => T(lang, "Nuovo mostro", "New monster");

		///	<summary>The label of the button "Create variant", in the reader's language.</summary>
		public static string BtnCreateVariant(LanguageCode lang) => T(lang, "Crea variante", "Create variant");

		///	<summary>
		///	The label of the button "Show more ({remaining})", with remaining, in the reader's language.
		///	</summary>
		public static string BtnShowMore(int remaining, LanguageCode lang) => T(lang, $"Mostra altri ({remaining})", $"Show more ({remaining})");

		///	<summary>The text "By name", in the reader's language.</summary>
		public static string SortByName(LanguageCode lang) => T(lang, "Per nome", "By name");

		///	<summary>The text "By challenge", in the reader's language.</summary>
		public static string SortByChallenge(LanguageCode lang) => T(lang, "Per grado di sfida", "By challenge");

		///	<summary>The text "All types", in the reader's language.</summary>
		public static string FilterAllTypes(LanguageCode lang) => T(lang, "Tutti i tipi", "All types");

		///	<summary>The text "All sizes", in the reader's language.</summary>
		public static string FilterAllSizes(LanguageCode lang) => T(lang, "Tutte le taglie", "All sizes");

		///	<summary>The text "Challenge from", in the reader's language.</summary>
		public static string MonsterChallengeFrom(LanguageCode lang) => T(lang, "Sfida da", "Challenge from");

		///	<summary>The text "Challenge up to", in the reader's language.</summary>
		public static string MonsterChallengeTo(LanguageCode lang) => T(lang, "Sfida fino a", "Challenge up to");

		///	<summary>The text "Variant", in the reader's language.</summary>
		public static string MonsterVariant(LanguageCode lang) => T(lang, "Variante", "Variant");

		///	<summary>The text "Made by {name}", with name, in the reader's language.</summary>
		public static string MonsterAuthor(string name, LanguageCode lang) => T(lang, $"Creato da {name}", $"Made by {name}");

		///	<summary>
		///	The warning "Delete “{name}”? The variants made from this monster stay, without the link;…", with name,
		///	in the reader's language.
		///	</summary>
		public static string MonsterDeleteWarning(string name, LanguageCode lang) =>
			T(lang, $"Eliminare «{name}»? Le varianti create da questo mostro restano, senza il collegamento; potrai recuperarlo dal cestino per 3 giorni.",
				$"Delete “{name}”? The variants made from this monster stay, without the link; you can restore it from the bin for 3 days.");

		///	<summary>The text "{name} (variant)", with name, in the reader's language.</summary>
		public static string MonsterVariantName(string name, LanguageCode lang) => T(lang, $"{name} (variante)", $"{name} (variant)");

		///	<summary>
		///	The hint "Variant of “{original}”: a Homebrew copy you can change freely, the original…", with original,
		///	in the reader's language.
		///	</summary>
		public static string MonsterVariantHint(string original, LanguageCode lang) =>
			T(lang, $"Variante di «{original}»: una copia Homebrew da modificare liberamente, l'originale resta com'è.",
				$"Variant of “{original}”: a Homebrew copy you can change freely, the original stays as it is.");

		// ===== Statblock =====

		///	<summary>The text "Size", in the reader's language.</summary>
		public static string MonsterSize(LanguageCode lang) => T(lang, "Taglia", "Size");

		///	<summary>The text "Type", in the reader's language.</summary>
		public static string MonsterType(LanguageCode lang) => T(lang, "Tipo", "Type");

		///	<summary>The text "Armor Class", in the reader's language.</summary>
		public static string MonsterArmorClass(LanguageCode lang) => T(lang, "Classe Armatura", "Armor Class");

		///	<summary>The text "AC", in the reader's language.</summary>
		public static string MonsterArmorClassShort(LanguageCode lang) => T(lang, "CA", "AC");

		///	<summary>The text "Hit Points", in the reader's language.</summary>
		public static string MonsterHitPoints(LanguageCode lang) => T(lang, "Punti Ferita", "Hit Points");

		///	<summary>The text "HP", in the reader's language.</summary>
		public static string MonsterHitPointsShort(LanguageCode lang) => T(lang, "PF", "HP");

		///	<summary>The text "Hit dice", in the reader's language.</summary>
		public static string MonsterHitDice(LanguageCode lang) => T(lang, "Dadi Vita", "Hit dice");

		///	<summary>The text "Speed", in the reader's language.</summary>
		public static string MonsterSpeed(LanguageCode lang) => T(lang, "Velocità", "Speed");

		///	<summary>The text "Speed (feet)", in the reader's language.</summary>
		public static string MonsterSpeedFeet(LanguageCode lang) => T(lang, "Velocità (piedi)", "Speed (feet)");

		///	<summary>The text "Saving Throws", in the reader's language.</summary>
		public static string MonsterSavingThrows(LanguageCode lang) => T(lang, "Tiri Salvezza", "Saving Throws");

		///	<summary>The text "Skills", in the reader's language.</summary>
		public static string MonsterSkills(LanguageCode lang) => T(lang, "Abilità", "Skills");

		///	<summary>The text "Damage Vulnerabilities", in the reader's language.</summary>
		public static string MonsterVulnerabilities(LanguageCode lang) => T(lang, "Vulnerabilità ai Danni", "Damage Vulnerabilities");

		///	<summary>The text "Damage Resistances", in the reader's language.</summary>
		public static string MonsterResistances(LanguageCode lang) => T(lang, "Resistenze ai Danni", "Damage Resistances");

		///	<summary>The text "Damage Immunities", in the reader's language.</summary>
		public static string MonsterImmunities(LanguageCode lang) => T(lang, "Immunità ai Danni", "Damage Immunities");

		///	<summary>The text "Condition Immunities", in the reader's language.</summary>
		public static string MonsterConditionImmunities(LanguageCode lang) => T(lang, "Immunità alle Condizioni", "Condition Immunities");

		///	<summary>The text "Senses", in the reader's language.</summary>
		public static string MonsterSenses(LanguageCode lang) => T(lang, "Sensi", "Senses");

		///	<summary>The text "Languages", in the reader's language.</summary>
		public static string MonsterLanguages(LanguageCode lang) => T(lang, "Linguaggi", "Languages");

		///	<summary>The text "Challenge", in the reader's language.</summary>
		public static string MonsterChallenge(LanguageCode lang) => T(lang, "Sfida", "Challenge");

		///	<summary>The text "CR", in the reader's language.</summary>
		public static string MonsterChallengeShort(LanguageCode lang) => T(lang, "GS", "CR");

		///	<summary>The text "Proficiency Bonus", in the reader's language.</summary>
		public static string MonsterProficiency(LanguageCode lang) => T(lang, "Bonus di competenza", "Proficiency Bonus");

		///	<summary>The text "Prof.", in the reader's language.</summary>
		public static string MonsterProficiencyShort(LanguageCode lang) => T(lang, "Comp.", "Prof.");

		///	<summary>The text "XP", in the reader's language.</summary>
		public static string MonsterXpShort(LanguageCode lang) => T(lang, "PE", "XP");

		///	<summary>The label "XP", in the reader's language.</summary>
		public static string XpLabel(LanguageCode lang) => T(lang, "PE", "XP");

		///	<summary>The text "Passive Perception", in the reader's language.</summary>
		public static string MonsterPassivePerception(LanguageCode lang) => T(lang, "Percezione passiva", "Passive Perception");

		///	<summary>The text "Passive", in the reader's language.</summary>
		public static string MonsterPassiveShort(LanguageCode lang) => T(lang, "Perc. pass.", "Passive");

		///	<summary>The text "Traits", in the reader's language.</summary>
		public static string MonsterTraits(LanguageCode lang) => T(lang, "Tratti", "Traits");

		///	<summary>The text "Actions", in the reader's language.</summary>
		public static string MonsterActions(LanguageCode lang) => T(lang, "Azioni", "Actions");

		///	<summary>The text "Bonus Actions", in the reader's language.</summary>
		public static string MonsterBonusActions(LanguageCode lang) => T(lang, "Azioni bonus", "Bonus Actions");

		///	<summary>The text "Reactions", in the reader's language.</summary>
		public static string MonsterReactions(LanguageCode lang) => T(lang, "Reazioni", "Reactions");

		///	<summary>The text "Legendary Actions", in the reader's language.</summary>
		public static string MonsterLegendaryActions(LanguageCode lang) => T(lang, "Azioni leggendarie", "Legendary Actions");

		///	<summary>The text "Save", in the reader's language.</summary>
		public static string MonsterSaveShort(LanguageCode lang) => T(lang, "TS", "Save");

		///	<summary>The text "{bonus} to hit", with bonus, in the reader's language.</summary>
		public static string MonsterToHit(string bonus, LanguageCode lang) => T(lang, $"{bonus} a colpire", $"{bonus} to hit");

		///	<summary>The text "{uses}/day", with uses, in the reader's language.</summary>
		public static string MonsterPerDay(int uses, LanguageCode lang) => T(lang, $"{uses}/giorno", $"{uses}/day");

		///	<summary>The hint "Mark the uses spent (only on this card)", in the reader's language.</summary>
		public static string MonsterUsesHint(LanguageCode lang) => T(lang, "Segna gli usi spesi (solo in questa scheda)", "Mark the uses spent (only on this card)");

		///	<summary>The text "Per round", in the reader's language.</summary>
		public static string MonsterLegendaryLeft(LanguageCode lang) => T(lang, "Per round", "Per round");

		///	<summary>
		///	The text "1 action" when cost == 1, else "{cost} actions", with cost, in the reader's language.
		///	</summary>
		public static string MonsterLegendaryCost(int cost, LanguageCode lang) => cost == 1 ? T(lang, "1 azione", "1 action") : T(lang, $"{cost} azioni", $"{cost} actions");

		///	<summary>The text "Description", in the reader's language.</summary>
		public static string MonsterDescription(LanguageCode lang) => T(lang, "Descrizione", "Description");

		// ===== Editor =====

		///	<summary>The text "Other name (optional)", in the reader's language.</summary>
		public static string MonsterAlias(LanguageCode lang) => T(lang, "Altro nome (facoltativo)", "Other name (optional)");

		///	<summary>The subtitle "Size, type and alignment", in the reader's language.</summary>
		public static string MonsterSubtitle(LanguageCode lang) => T(lang, "Taglia, tipo e allineamento", "Size, type and alignment");

		///	<summary>The hint "Medium humanoid (goblinoid), neutral evil", in the reader's language.</summary>
		public static string MonsterSubtitleHint(LanguageCode lang) => T(lang, "Umanoide Medio (goblinoide), neutrale malvagio", "Medium humanoid (goblinoid), neutral evil");

		///	<summary>The hint "15 (leather armor, shield)", in the reader's language.</summary>
		public static string MonsterArmorHint(LanguageCode lang) => T(lang, "15 (armatura di cuoio, scudo)", "15 (leather armor, shield)");

		///	<summary>The hint "30 ft., climb 20 ft.", in the reader's language.</summary>
		public static string MonsterSpeedHint(LanguageCode lang) => T(lang, "9 m, scalare 6 m", "30 ft., climb 20 ft.");

		///	<summary>
		///	The hint "One entry per paragraph, written as “***Name.*** text” (a blank line between…", in the reader's
		///	language.
		///	</summary>
		public static string MonsterEntriesHint(LanguageCode lang) =>
			T(lang, "Una voce per paragrafo, nella forma «***Nome.*** testo» (riga vuota tra le voci). Markdown ammesso.",
				"One entry per paragraph, written as “***Name.*** text” (a blank line between entries). Markdown allowed.");

		///	<summary>
		///	The text "At least one name is needed (Italian or English).", in the reader's language.
		///	</summary>
		public static string MonsterNameMissing(LanguageCode lang) => T(lang, "Serve almeno un nome (in italiano o in inglese).", "At least one name is needed (Italian or English).");

		///	<summary>
		///	The text "Some values are not valid: check abilities (1-30), AC, hit points and the…", in the reader's
		///	language.
		///	</summary>
		public static string MonsterInvalid(LanguageCode lang) =>
			T(lang, "Alcuni valori non sono validi: controlla caratteristiche (1-30), CA, punti ferita e lunghezza dei testi.",
				"Some values are not valid: check abilities (1-30), AC, hit points and the length of the texts.");

		// ===== Encounters =====

		///	<summary>The text "Encounters", in the reader's language.</summary>
		public static string CampaignTabEncounters(LanguageCode lang) => T(lang, "Incontri", "Encounters");

		///	<summary>
		///	The text "Prepare encounters with the compendium's monsters and the campaign's…", in the reader's
		///	language.
		///	</summary>
		public static string EncountersHintMaster(LanguageCode lang) =>
			T(lang, "Prepara gli incontri con i mostri del compendio e i personaggi della campagna, controlla la difficoltà e gestisci iniziativa, punti ferita e condizioni. Mostra un incontro in corso per farlo seguire ai giocatori.",
				"Prepare encounters with the compendium's monsters and the campaign's characters, check their difficulty and run initiative, hit points and conditions. Show an encounter under way to let the players follow it.");

		///	<summary>
		///	The text "The encounters under way that the masters made visible show up here.", in the reader's
		///	language.
		///	</summary>
		public static string EncountersHintPlayer(LanguageCode lang) =>
			T(lang, "Qui compaiono gli incontri in corso che i master hanno reso visibili.", "The encounters under way that the masters made visible show up here.");

		///	<summary>The text of an empty list "No encounters.", in the reader's language.</summary>
		public static string EncountersEmpty(LanguageCode lang) => T(lang, "Nessun incontro.", "No encounters.");

		///	<summary>The text "New encounter", in the reader's language.</summary>
		public static string EncounterNew(LanguageCode lang) => T(lang, "Nuovo incontro", "New encounter");

		///	<summary>The placeholder "Ambush at the bridge", in the reader's language.</summary>
		public static string EncounterNamePlaceholder(LanguageCode lang) => T(lang, "Imboscata al ponte", "Ambush at the bridge");

		///	<summary>The label of the button "Create", in the reader's language.</summary>
		public static string BtnCreate(LanguageCode lang) => T(lang, "Crea", "Create");

		///	<summary>The text "Prepare a new fight", in the reader's language.</summary>
		public static string EncounterNewKicker(LanguageCode lang) => T(lang, "Prepara un nuovo scontro", "Prepare a new fight");

		///	<summary>The text "Linked map", in the reader's language.</summary>
		public static string EncounterLinkedMap(LanguageCode lang) => T(lang, "Mappa collegata", "Linked map");

		///	<summary>The text of an empty list "Create empty", in the reader's language.</summary>
		public static string EncounterCreateEmpty(LanguageCode lang) => T(lang, "Crea vuoto", "Create empty");

		///	<summary>The text "Create and fill", in the reader's language.</summary>
		public static string EncounterCreateFilled(LanguageCode lang) => T(lang, "Crea e popola", "Create and fill");

		///	<summary>The text "Map: {map}", with map, in the reader's language.</summary>
		public static string EncounterOnMap(string map, LanguageCode lang) => T(lang, $"Mappa: {map}", $"Map: {map}");

		///	<summary>
		///	The text "{characters} characters against {monsters} {enemies}", with characters and monsters, in the
		///	reader's language.
		///	</summary>
		public static string EncounterSides(int characters, int monsters, LanguageCode lang) => T(lang,
			$"{characters} PG contro {monsters} {(monsters == 1 ? "nemico" : "nemici")}", $"{characters} characters against {monsters} {(monsters == 1 ? "enemy" : "enemies")}");

		///	<summary>The text "Open", in the reader's language.</summary>
		public static string EncounterOpen(LanguageCode lang) => T(lang, "Apri", "Open");

		///	<summary>The text "Start on the table", in the reader's language.</summary>
		public static string EncounterOnTableShort(LanguageCode lang) => T(lang, "Avvia sul tavolo", "Start on the table");

		///	<summary>The text "Start on the virtual table", in the reader's language.</summary>
		public static string EncounterOnTable(LanguageCode lang) => T(lang, "Avvia sul tavolo virtuale", "Start on the virtual table");

		///	<summary>The text "Masters and co-masters only", in the reader's language.</summary>
		public static string EncounterMastersOnly(LanguageCode lang) => T(lang, "Solo master e co-master", "Masters and co-masters only");

		///	<summary>The text "Changes saved", in the reader's language.</summary>
		public static string EncounterSaved(LanguageCode lang) => T(lang, "Modifiche salvate", "Changes saved");

		///	<summary>The text "Danger and XP budget ({ruleset})", with ruleset, in the reader's language.</summary>
		public static string EncounterBudgetKicker(RulesetVersion ruleset, LanguageCode lang) => T(lang, $"Stima del pericolo e budget PE ({FormatRuleset(ruleset, lang)})", $"Danger and XP budget ({FormatRuleset(ruleset, lang)})");

		///	<summary>The label "Characters at the table:", in the reader's language.</summary>
		public static string EncounterPartyLabel(LanguageCode lang) => T(lang, "PG presenti al tavolo:", "Characters at the table:");

		///	<summary>The text "Enemy threat:", in the reader's language.</summary>
		public static string EncounterThreat(LanguageCode lang) => T(lang, "Minaccia dei nemici:", "Enemy threat:");

		///	<summary>The advice on the difficulty of an encounter for the party, in the reader's language.</summary>
		public static string EncounterAdvice(RulesetVersion ruleset, int rating, int xp, LanguageCode lang)
		{
			if (xp == 0)
			{
				return T(lang, "Nessun nemico ancora: aggiungili a mano o usa il generatore qui sotto.", "No enemies yet: add them by hand or use the generator below.");
			}
			var top = ruleset == RulesetVersion.Dnd5e_2014 ? 4 : 3;
			return rating switch
			{
				0 => T(lang, "I personaggi lo superano quasi senza consumare risorse.", "The characters get through it almost without spending anything."),
				1 => T(lang, "Uno scontro di riscaldamento: qualche ferita, vittoria quasi certa.", "A warm-up: a few wounds, a near-certain win."),
				_ when rating >= top => T(lang, "Attenzione: rischio concreto che qualche PG scenda a 0 punti ferita.", "Careful: one or more characters may well drop to 0 hit points."),
				2 => T(lang, "Uno scontro bilanciato: servirà qualche cura o qualche slot incantesimo.", "A balanced fight: it will take some healing or spell slots."),
				_ => T(lang, "Uno scontro duro: il gruppo dovrà usare le sue risorse migliori.", "A hard fight: the party will need its best resources.")
			};
		}

		///	<summary>The text "Generator", in the reader's language.</summary>
		public static string EncounterGenBadge(LanguageCode lang) => T(lang, "Generatore", "Generator");

		///	<summary>The title "Generate a balanced encounter for this party", in the reader's language.</summary>
		public static string EncounterGenTitle(LanguageCode lang) => T(lang, "Genera un incontro bilanciato per questo gruppo", "Generate a balanced encounter for this party");

		///	<summary>The text "Kind of creatures", in the reader's language.</summary>
		public static string EncounterGenTheme(LanguageCode lang) => T(lang, "Tipo di creature", "Kind of creatures");

		///	<summary>The text "Difficulty wanted", in the reader's language.</summary>
		public static string EncounterGenTarget(LanguageCode lang) => T(lang, "Difficoltà desiderata", "Difficulty wanted");

		///	<summary>The text "Generate", in the reader's language.</summary>
		public static string EncounterGenGo(LanguageCode lang) => T(lang, "Genera", "Generate");

		///	<summary>The text "Choose at least one character for the budget.", in the reader's language.</summary>
		public static string EncounterGenNeedParty(LanguageCode lang) => T(lang, "Scegli almeno un PG per il calcolo.", "Choose at least one character for the budget.");

		///	<summary>The text "Any", in the reader's language.</summary>
		public static string EncounterGenAny(LanguageCode lang) => T(lang, "Qualsiasi", "Any");

		///	<summary>The text "Generating…", in the reader's language.</summary>
		public static string EncounterGenRunning(LanguageCode lang) => T(lang, "Generazione in corso…", "Generating…");

		///	<summary>
		///	The text "Added: {monsters} · {rating}.", with monsters and rating, in the reader's language.
		///	</summary>
		public static string EncounterGenDone(string monsters, string rating, LanguageCode lang) => T(lang, $"Aggiunti: {monsters} · {rating}.", $"Added: {monsters} · {rating}.");

		///	<summary>
		///	The text "The bestiary is not available: try again shortly.", in the reader's language.
		///	</summary>
		public static string EncounterGenNoList(LanguageCode lang) => T(lang, "Il bestiario non è disponibile: riprova tra poco.", "The bestiary is not available: try again shortly.");

		///	<summary>The error "The generation failed: try again.", in the reader's language.</summary>
		public static string EncounterGenError(LanguageCode lang) => T(lang, "La generazione non è riuscita: riprova.", "The generation failed: try again.");

		///	<summary>
		///	The text "No monster of this kind fits the budget: try another kind or difficulty.", in the reader's
		///	language.
		///	</summary>
		public static string EncounterGenNone(LanguageCode lang) => T(lang, "Nessun mostro di questo tipo entra nel budget: prova un altro tipo o un'altra difficoltà.", "No monster of this kind fits the budget: try another kind or difficulty.");

		///	<summary>The text "Combatants and positions", in the reader's language.</summary>
		public static string EncounterCombatantsKicker(LanguageCode lang) => T(lang, "Combattenti e schieramento", "Combatants and positions");

		///	<summary>The text "Clear the enemies", in the reader's language.</summary>
		public static string EncounterClearMonsters(LanguageCode lang) => T(lang, "Svuota nemici", "Clear the enemies");

		///	<summary>
		///	The hint "Choose a combatant, then click its starting cell on the map.", in the reader's language.
		///	</summary>
		public static string EncounterPlaceHint(LanguageCode lang) => T(lang, "Scegli un combattente, poi clicca la sua casella di partenza sulla mappa.", "Choose a combatant, then click its starting cell on the map.");

		///	<summary>The text "Cell {cell}", with cell, in the reader's language.</summary>
		public static string EncounterCell(string cell, LanguageCode lang) => T(lang, $"Casella {cell}", $"Cell {cell}");

		///	<summary>The text "No cell", in the reader's language.</summary>
		public static string EncounterNoCell(LanguageCode lang) => T(lang, "Senza casella", "No cell");

		///	<summary>The text "Hidden", in the reader's language.</summary>
		public static string EncounterHiddenFoe(LanguageCode lang) => T(lang, "Nascosto", "Hidden");

		///	<summary>The text "Visible", in the reader's language.</summary>
		public static string EncounterVisibleFoe(LanguageCode lang) => T(lang, "Visibile", "Visible");

		///	<summary>The text "Fill by hand", in the reader's language.</summary>
		public static string EncounterAddKicker(LanguageCode lang) => T(lang, "Popola a mano", "Fill by hand");

		///	<summary>The text "One more (one click):", in the reader's language.</summary>
		public static string EncounterQuickAdd(LanguageCode lang) => T(lang, "Ancora uno (un clic):", "One more (one click):");

		///	<summary>The text "Starting positions", in the reader's language.</summary>
		public static string EncounterMapKicker(LanguageCode lang) => T(lang, "Schieramento iniziale", "Starting positions");

		///	<summary>The title "Positions on the map", in the reader's language.</summary>
		public static string EncounterMapTitle(LanguageCode lang) => T(lang, "Posizioni sulla mappa", "Positions on the map");

		///	<summary>
		///	The text "No map in the campaign yet: make one in the Maps tab.", in the reader's language.
		///	</summary>
		public static string EncounterNoMaps(LanguageCode lang) => T(lang, "Nessuna mappa nella campagna: creane una nella scheda Mappe.", "No map in the campaign yet: make one in the Maps tab.");

		///	<summary>The text "No map", in the reader's language.</summary>
		public static string EncounterNoMap(LanguageCode lang) => T(lang, "Nessuna mappa", "No map");

		///	<summary>
		///	The text "Select a combatant and &lt;strong&gt;click a cell&lt;/strong&gt; for where it starts: at…", in
		///	the reader's language.
		///	</summary>
		public static string EncounterPlaceHow(LanguageCode lang) => T(lang, "Seleziona un partecipante e <strong>clicca una casella</strong> per la sua posizione iniziale: al tavolo i segnalini partono da lì.", "Select a combatant and <strong>click a cell</strong> for where it starts: at the table its token starts there.");

		///	<summary>The text "Click a cell for {name}", with name, in the reader's language.</summary>
		public static string EncounterPlacing(string name, LanguageCode lang) => T(lang, $"Clicca una casella per {name}", $"Click a cell for {name}");

		///	<summary>The text "Arrange automatically", in the reader's language.</summary>
		public static string EncounterSpread(LanguageCode lang) => T(lang, "Disponi in automatico", "Arrange automatically");

		///	<summary>The text "Encounters", in the reader's language.</summary>
		public static string EncountersBack(LanguageCode lang) => T(lang, "Incontri", "Encounters");

		///	<summary>The message when it is not found "Encounter not available.", in the reader's language.</summary>
		public static string EncounterNotFound(LanguageCode lang) => T(lang, "Incontro non disponibile.", "Encounter not available.");

		///	<summary>The text "Encounter name", in the reader's language.</summary>
		public static string EncounterName(LanguageCode lang) => T(lang, "Nome dell'incontro", "Encounter name");

		///	<summary>The name of each encounter status, in the reader's language.</summary>
		public static string EncounterStatusName(EncounterStatus status, LanguageCode lang) => status switch
		{
			EncounterStatus.Running => T(lang, "In corso", "Under way"),
			EncounterStatus.Finished => T(lang, "Concluso", "Finished"),
			_ => T(lang, "In preparazione", "Planned")
		};

		///	<summary>The text "Round {round}", with round, in the reader's language.</summary>
		public static string EncounterRound(int round, LanguageCode lang) => T(lang, $"Round {round}", $"Round {round}");

		///	<summary>How many monsters in an encounter, singular or plural, in the reader's language.</summary>
		public static string EncounterMonsterCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 mostro" : $"{count} mostri")
			: (count == 1 ? "1 monster" : $"{count} monsters");

		///	<summary>The text "shown", in the reader's language.</summary>
		public static string EncounterShownShort(LanguageCode lang) => T(lang, "visibile", "shown");

		///	<summary>The text "Start the fight", in the reader's language.</summary>
		public static string EncounterStart(LanguageCode lang) => T(lang, "Inizia il combattimento", "Start the fight");

		///	<summary>The text "Next turn", in the reader's language.</summary>
		public static string EncounterNextTurn(LanguageCode lang) => T(lang, "Turno successivo", "Next turn");

		///	<summary>The text "Finish", in the reader's language.</summary>
		public static string EncounterFinish(LanguageCode lang) => T(lang, "Concludi", "Finish");

		///	<summary>The text "Back to planning", in the reader's language.</summary>
		public static string EncounterReopen(LanguageCode lang) => T(lang, "Riporta in preparazione", "Back to planning");

		///	<summary>The text "Shown to players", in the reader's language.</summary>
		public static string EncounterShown(LanguageCode lang) => T(lang, "Visibile ai giocatori", "Shown to players");

		///	<summary>The text "Hidden from players", in the reader's language.</summary>
		public static string EncounterHidden(LanguageCode lang) => T(lang, "Nascosto ai giocatori", "Hidden from players");

		///	<summary>
		///	The hint "While it is under way, the players see the initiative order, the conditions…", in the reader's
		///	language.
		///	</summary>
		public static string EncounterShownHint(LanguageCode lang) =>
			T(lang, "Quando è in corso, i giocatori vedono l'ordine di iniziativa, le condizioni e lo stato dei mostri (non i loro punti ferita).",
				"While it is under way, the players see the initiative order, the conditions and how hurt the monsters look (not their hit points).");

		///	<summary>The text "Difficulty", in the reader's language.</summary>
		public static string EncounterDifficulty(LanguageCode lang) => T(lang, "Difficoltà", "Difficulty");

		///	<summary>
		///	The text "No characters in the campaign: the difficulty is computed on the party's…", in the reader's
		///	language.
		///	</summary>
		public static string EncounterNoCharacters(LanguageCode lang) =>
			T(lang, "Nessun personaggio nella campagna: la difficoltà si calcola sui personaggi del gruppo.", "No characters in the campaign: the difficulty is computed on the party's characters.");

		///	<summary>The difficulty of an encounter as the edition names it, in the reader's language.</summary>
		public static string EncounterRating(RulesetVersion ruleset, int rating, LanguageCode lang) => ruleset == RulesetVersion.Dnd5e_2014
			? rating switch
			{
				0 => T(lang, "Banale", "Trivial"),
				1 => T(lang, "Facile", "Easy"),
				2 => T(lang, "Medio", "Medium"),
				3 => T(lang, "Difficile", "Hard"),
				_ => T(lang, "Mortale", "Deadly")
			}
			: rating switch
			{
				0 => T(lang, "Sotto il budget basso", "Below the low budget"),
				1 => T(lang, "Basso", "Low"),
				2 => T(lang, "Moderato", "Moderate"),
				_ => T(lang, "Alto", "High")
			};

		///	<summary>The experience of an encounter: total, multiplier and adjusted total, in the reader's language.</summary>
		public static string EncounterXpLine(int total, double multiplier, int adjusted, RulesetVersion ruleset, LanguageCode lang)
		{
			var xp = XpLabel(lang);
			return ruleset == RulesetVersion.Dnd5e_2014
				? T(lang, $"{MonsterMath.Thousands(total, lang)} {xp} × {multiplier:0.#} = {MonsterMath.Thousands(adjusted, lang)} {xp} adattati",
					$"{MonsterMath.Thousands(total, lang)} {xp} × {multiplier:0.#} = {MonsterMath.Thousands(adjusted, lang)} adjusted {xp}")
				: $"{MonsterMath.Thousands(total, lang)} {xp}";
		}

		///	<summary>The experience thresholds of the difficulties for the party, in the reader's language.</summary>
		public static string EncounterThresholds(RulesetVersion ruleset, int[] thresholds, LanguageCode lang)
		{
			var names = ruleset == RulesetVersion.Dnd5e_2014
				? new[] { T(lang, "facile", "easy"), T(lang, "medio", "medium"), T(lang, "difficile", "hard"), T(lang, "mortale", "deadly") }
				: new[] { T(lang, "basso", "low"), T(lang, "moderato", "moderate"), T(lang, "alto", "high") };
			return string.Join(" · ", thresholds.Select((t, i) => $"{names.ElementAtOrDefault(i)} {MonsterMath.Thousands(t, lang)}"));
		}

		///	<summary>The text "{xp} XP per character", with xp, in the reader's language.</summary>
		public static string EncounterXpEach(int xp, LanguageCode lang) =>
			T(lang, $"{MonsterMath.Thousands(xp, lang)} PE a personaggio", $"{MonsterMath.Thousands(xp, lang)} XP per character");

		///	<summary>The text "Initiative order", in the reader's language.</summary>
		public static string EncounterCombatants(LanguageCode lang) => T(lang, "Ordine di iniziativa", "Initiative order");

		///	<summary>The text "No combatants yet.", in the reader's language.</summary>
		public static string EncounterNoCombatants(LanguageCode lang) => T(lang, "Ancora nessun partecipante.", "No combatants yet.");

		///	<summary>The text "Roll missing initiative", in the reader's language.</summary>
		public static string EncounterRollInitiative(LanguageCode lang) => T(lang, "Tira l'iniziativa mancante", "Roll missing initiative");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string EncounterInitiative(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "Its turn", in the reader's language.</summary>
		public static string EncounterCurrentTurn(LanguageCode lang) => T(lang, "Tocca a lui", "Its turn");

		///	<summary>The text "statblock", in the reader's language.</summary>
		public static string EncounterStatblock(LanguageCode lang) => T(lang, "statistiche", "statblock");

		///	<summary>The text "This monster's statblock is no longer available.", in the reader's language.</summary>
		public static string EncounterStatblockMissing(LanguageCode lang) => T(lang, "Le statistiche di questo mostro non sono più disponibili.", "This monster's statblock is no longer available.");

		///	<summary>The text "Damage", in the reader's language.</summary>
		public static string EncounterDamage(LanguageCode lang) => T(lang, "Danni", "Damage");

		///	<summary>The text "Heal", in the reader's language.</summary>
		public static string EncounterHeal(LanguageCode lang) => T(lang, "Cura", "Heal");

		///	<summary>The text "Temporary hit points", in the reader's language.</summary>
		public static string EncounterTempHp(LanguageCode lang) => T(lang, "Punti ferita temporanei", "Temporary hit points");

		///	<summary>The hint "Hide from the players (ambush)", in the reader's language.</summary>
		public static string EncounterHideHint(LanguageCode lang) => T(lang, "Nascondi ai giocatori (imboscata)", "Hide from the players (ambush)");

		///	<summary>The text "condition", in the reader's language.</summary>
		public static string EncounterCondition(LanguageCode lang) => T(lang, "condizione", "condition");

		///	<summary>The text "Sheet", in the reader's language.</summary>
		public static string EncounterOpenSheet(LanguageCode lang) => T(lang, "Scheda", "Sheet");

		///	<summary>
		///	The text "Hit points, temporary hit points and conditions are the sheet's: changing…", in the reader's
		///	language.
		///	</summary>
		public static string EncounterSheetSynced(LanguageCode lang) =>
			T(lang, "Punti ferita, punti ferita temporanei e condizioni sono quelli della scheda: cambiarli qui li cambia anche lì.",
				"Hit points, temporary hit points and conditions are the sheet's: changing them here changes them there too.");

		///	<summary>The text "Add combatants", in the reader's language.</summary>
		public static string EncounterAddMonsters(LanguageCode lang) => T(lang, "Aggiungi partecipanti", "Add combatants");

		///	<summary>The text "Roll hit points", in the reader's language.</summary>
		public static string EncounterRollHp(LanguageCode lang) => T(lang, "Tira i punti ferita", "Roll hit points");

		///	<summary>The text "Party characters", in the reader's language.</summary>
		public static string EncounterAddParty(LanguageCode lang) => T(lang, "Personaggi del gruppo", "Party characters");

		///	<summary>The placeholder "Other (NPC, trap...)", in the reader's language.</summary>
		public static string EncounterOtherPlaceholder(LanguageCode lang) => T(lang, "Altro (PNG, trappola...)", "Other (NPC, trap...)");

		///	<summary>The text "Masters' notes", in the reader's language.</summary>
		public static string EncounterNotes(LanguageCode lang) => T(lang, "Note dei master", "Masters' notes");

		///	<summary>
		///	The hint "Tactics, terrain, treasure... (masters and co-masters only)", in the reader's language.
		///	</summary>
		public static string EncounterNotesHint(LanguageCode lang) => T(lang, "Tattiche, terreno, tesoro... (solo master e co-master)", "Tactics, terrain, treasure... (masters and co-masters only)");

		///	<summary>The confirmation "Delete the encounter", in the reader's language.</summary>
		public static string EncounterDeleteConfirm(LanguageCode lang) => T(lang, "Elimina l'incontro", "Delete the encounter");

		///	<summary>
		///	The text "Another master changed the encounter: it was reloaded, repeat your last change.", in the
		///	reader's language.
		///	</summary>
		public static string EncounterConflict(LanguageCode lang) =>
			T(lang, "Un altro master ha modificato l'incontro: è stato ricaricato, ripeti l'ultima modifica.", "Another master changed the encounter: it was reloaded, repeat your last change.");

		///	<summary>
		///	The text "At most {EncounterRules.MaxCombatants} combatants per encounter.", in the reader's language.
		///	</summary>
		public static string EncounterTooMany(LanguageCode lang) =>
			T(lang, $"Al massimo {EncounterRules.MaxCombatants} partecipanti per incontro.", $"At most {EncounterRules.MaxCombatants} combatants per encounter.");

		///	<summary>The name of each combatant kind, in the reader's language.</summary>
		public static string CombatantKindName(CombatantKind kind, LanguageCode lang) => kind switch
		{
			CombatantKind.Monster => T(lang, "Mostro", "Monster"),
			CombatantKind.Character => T(lang, "Personaggio", "Character"),
			_ => T(lang, "Altro", "Other")
		};

		///	<summary>The name of each combatant health, in the reader's language.</summary>
		public static string HealthName(CombatantHealth health, LanguageCode lang) => health switch
		{
			CombatantHealth.Unharmed => T(lang, "Illeso", "Unharmed"),
			CombatantHealth.Wounded => T(lang, "Ferito", "Wounded"),
			CombatantHealth.Bloodied => T(lang, "Malconcio", "Bloodied"),
			_ => T(lang, "A terra", "Down")
		};

		//	Three letters for a condition on a token, never the same for two of them
		public static string ConditionCode(string key, LanguageCode lang) => key switch
		{
			"blinded" => T(lang, "Acc", "Bli"),
			"charmed" => T(lang, "Aff", "Cha"),
			"deafened" => T(lang, "Ass", "Dea"),
			"frightened" => T(lang, "Spa", "Fri"),
			"grappled" => T(lang, "Afr", "Gra"),
			"incapacitated" => T(lang, "Inc", "Inc"),
			"invisible" => T(lang, "Inv", "Inv"),
			"paralyzed" => T(lang, "Par", "Par"),
			"petrified" => T(lang, "Pie", "Pet"),
			"poisoned" => T(lang, "Avv", "Poi"),
			"prone" => T(lang, "Prn", "Prn"),
			"restrained" => T(lang, "Tra", "Res"),
			"stunned" => T(lang, "Sto", "Stu"),
			"unconscious" => T(lang, "Sen", "Unc"),
			"exhaustion" => T(lang, "Ind", "Exh"),
			"concentrating" => T(lang, "Con", "Con"),
			_ => key.Length <= 3 ? key : key[..3]
		};

		//	The family of a condition, for its colour: out of the fight, movement, mind, senses, body, concentration
		public static string ConditionFamily(string key) => key switch
		{
			"unconscious" or "paralyzed" or "petrified" or "stunned" or "incapacitated" => "out",
			"prone" or "grappled" or "restrained" => "move",
			"frightened" or "charmed" => "mind",
			"blinded" or "deafened" or "invisible" => "sense",
			"poisoned" or "exhaustion" => "body",
			"concentrating" => "focus",
			_ => "other"
		};

		///	<summary>The name of a condition, in the reader's language.</summary>
		public static string ConditionName(string key, LanguageCode lang) => RealmForge.Shared.Campaigns.ConditionLimits.Name(key, lang == LanguageCode.It);
	}
}
