using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	All the texts of the user interface, in Italian and English, grouped by page or component.
	///	Data texts (names, descriptions) come translated from the API instead.
	///	</summary>
	public static partial class UiText
	{
		#region Navigation & Layout

		///	<summary>The text "Dashboard", in the reader's language.</summary>
		public static string NavDashboard(LanguageCode lang) =>
			lang == LanguageCode.It ? "Dashboard" : "Dashboard";

		///	<summary>The text "Species", in the reader's language.</summary>
		public static string NavSpecies(LanguageCode lang) =>
			lang == LanguageCode.It ? "Specie" : "Species";

		//	Reference data (species, backgrounds, feats) is grouped under a collapsible "Compendium" section
		public static string NavCompendium(LanguageCode lang) =>
			lang == LanguageCode.It ? "Compendio" : "Compendium";

		///	<summary>The text "RealmForge TTRPG Suite v0.1", in the reader's language.</summary>
		public static string VersionNotice(LanguageCode lang) =>
			lang == LanguageCode.It ? "RealmForge TTRPG Suite v0.1" : "RealmForge TTRPG Suite v0.1";
		#endregion

		#region Dashboard

		///	<summary>The title "WELCOME TO THE FORGE", in the reader's language.</summary>
		public static string HomeTitle(LanguageCode lang) =>
			lang == LanguageCode.It ? "BENVENUTO NELLA FORGIA" : "WELCOME TO THE FORGE";

		//	Presentation of the project on the dashboard, one paragraph per item
		public static IReadOnlyList<string> HomeIntro(LanguageCode lang) => lang == LanguageCode.It
			? new[]
			{
				"RealmForge è una piattaforma web per chi gioca di ruolo da tavolo: un luogo in cui consultare le regole, preparare le sessioni e dare forma ai propri mondi. Nasce dal desiderio di avere tutto ciò che serve al tavolo, ai giocatori come al Dungeon Master, raccolto in un'unica forgia ordinata e sempre a portata di mano, dal computer come dal telefono.",
				"Si ispira alle regole moderne di D&D, sia alla quinta edizione del 2014 sia alla sua revisione del 2024. Le due versioni convivono fianco a fianco: ogni voce dichiara a quale appartiene e puoi consultarle insieme o una alla volta. Il bilinguismo è nativo: italiano e inglese ovunque, con i nomi ufficiali dei manuali italiani, e si passa da una lingua all'altra in un istante.",
				"I contenuti Base provengono dai System Reference Document pubblicati con licenza aperta, verificati sui manuali, e da testi scritti appositamente per RealmForge. Accanto a questi c'è la tua forgia personale: con un account crei i tuoi contenuti Homebrew, li tieni per te o li condividi con il tuo gruppo, e dai vita ai tuoi personaggi.",
				"RealmForge è un progetto in crescita: compendio, personaggi, campagne e tavolo virtuale ci sono già, e si arricchiscono di continuo."
			}
			: new[]
			{
				"RealmForge is a web platform for tabletop roleplayers: a place to look up the rules, prepare your sessions and shape your own worlds. It comes from the wish to have everything the table needs, for players and Dungeon Masters alike, gathered in one tidy forge that is always at hand, on a computer or on a phone.",
				"It is inspired by the modern D&D rules, both the fifth edition of 2014 and its 2024 revision. The two versions live side by side: every entry states which one it belongs to, and you can browse them together or one at a time. It is bilingual by design: Italian and English everywhere, with the official names of the Italian books, and switching language takes an instant.",
				"Base content comes from the System Reference Documents released under an open license, checked against the books, and from texts written for RealmForge. Next to it is your own forge: with an account you create your Homebrew content, keep it to yourself or share it with your group, and bring your characters to life.",
				"RealmForge keeps growing: the compendium, characters, campaigns and the virtual tabletop are already here, and more is always on the way."
			};

		///	<summary>
		///	The text "Conditions, actions, areas of effect and game terms of both editions.", in the reader's
		///	language.
		///	</summary>
		public static string HomeRulesModule(LanguageCode lang) => lang == LanguageCode.It
			? "Condizioni, azioni, aree di effetto e termini di gioco delle due edizioni."
			: "Conditions, actions, areas of effect and game terms of both editions.";

		///	<summary>The title "What you will find", in the reader's language.</summary>
		public static string HomeWhatTitle(LanguageCode lang) => lang == LanguageCode.It ? "Cosa trovi" : "What you will find";

		///	<summary>The title "How it works", in the reader's language.</summary>
		public static string HomeHowTitle(LanguageCode lang) => lang == LanguageCode.It ? "Come funziona" : "How it works";

		///	<summary>The title "House rules", in the reader's language.</summary>
		public static string HomeRulesTitle(LanguageCode lang) => lang == LanguageCode.It ? "Regole della forgia" : "House rules";

		///	<summary>
		///	The introduction "The compendium is open to everyone; a few rules apply to using the forge and…", in the
		///	reader's language.
		///	</summary>
		public static string HomeRulesIntro(LanguageCode lang) => lang == LanguageCode.It
			? "Il compendio è aperto a tutti; per usare la forgia e condividere i propri contenuti valgono poche regole."
			: "The compendium is open to everyone; a few rules apply to using the forge and sharing your own content.";

		//	Short explanations of the app: (title, text)
		public static IReadOnlyList<(string Title, string Text)> HomeHowItWorks(LanguageCode lang) => lang == LanguageCode.It
			? new[]
			{
				("Due edizioni", "Ogni voce è segnata come 5e (2014) o 5.5e (2024): i filtri di ogni pagina mostrano una sola edizione o entrambe."),
				("Testi collegati", "I termini di regola sottolineati mostrano la loro definizione al passaggio del mouse; i nomi di incantesimi, classi e oggetti aprono la loro scheda."),
				("Base e Homebrew", "I contenuti Base vengono dagli SRD (CC BY 4.0) o sono testi scritti per RealmForge e non si modificano. Con un account crei i tuoi contenuti Homebrew."),
				("Due lingue", "Italiano e inglese si scelgono dal selettore in alto; la scelta viene ricordata alla visita successiva.")
			}
			: new[]
			{
				("Two editions", "Every entry is marked 5e (2014) or 5.5e (2024): the filters of each page show one edition or both."),
				("Linked texts", "Underlined rules terms show their definition on hover; the names of spells, classes and items open their entry."),
				("Base and Homebrew", "Base content comes from the SRDs (CC BY 4.0) or is text written for RealmForge and cannot be changed. With an account you create your own Homebrew content."),
				("Two languages", "Italian and English are chosen from the selector at the top; the choice is remembered on your next visit.")
			};

		///	<summary>The house rules of the home page, title and text, in the reader's language.</summary>
		public static IReadOnlyList<(string Title, string Text)> HomeHouseRules(LanguageCode lang) => lang == LanguageCode.It
			? new[]
			{
				("Rispetto", "Niente contenuti offensivi, discriminatori, sessualmente espliciti o illegali, soprattutto in quelli pubblici."),
				("Solo testi tuoi", "Non pubblicare testi copiati da manuali o da altre opere protette, anche di D&D se non fanno parte dell'SRD: scrivi con parole tue o crea contenuti originali."),
				("Visibilità consapevole", "Un contenuto Pubblico lo vedono tutti, uno Con link solo chi riceve il link, uno Privato soltanto tu: scegli prima di condividere."),
				("Account personale", "Le credenziali sono personali: non condividerle e usa una password robusta."),
				("Moderazione", "Gli amministratori possono modificare o rimuovere i contenuti che non rispettano queste regole."),
				("Progetto non ufficiale", "RealmForge è un progetto amatoriale, non affiliato a Wizards of the Coast. Dungeons & Dragons è un marchio di Wizards of the Coast.")
			}
			: new[]
			{
				("Respect", "No offensive, discriminatory, sexually explicit or illegal content, especially in public content."),
				("Only your own texts", "Do not publish text copied from rulebooks or other protected works, D&D included when it is not part of the SRD: write in your own words or create original content."),
				("Mindful sharing", "Public content is visible to everyone, Link content only to whoever has the link, Private content only to you: choose before you share."),
				("Personal account", "Credentials are personal: do not share them and use a strong password."),
				("Moderation", "Administrators may edit or remove content that breaks these rules."),
				("Unofficial project", "RealmForge is a fan project, not affiliated with Wizards of the Coast. Dungeons & Dragons is a trademark of Wizards of the Coast.")
			};

		///	<summary>The title "Compendium content", in the reader's language.</summary>
		public static string AccountCompendiumTitle(LanguageCode lang) => lang == LanguageCode.It ? "Contenuti del compendio" : "Compendium content";

		///	<summary>The text "Section", in the reader's language.</summary>
		public static string AccountCompendiumModule(LanguageCode lang) => lang == LanguageCode.It ? "Sezione" : "Section";

		///	<summary>
		///	The text "Could not read the compendium from the server. If the site was idle, the…", in the reader's
		///	language.
		///	</summary>
		public static string DashboardUnavailable(LanguageCode lang) => lang == LanguageCode.It
			? "Impossibile leggere il compendio dal server. Se il sito è rimasto inattivo, il server si sta riavviando: riprova tra un minuto."
			: "Could not read the compendium from the server. If the site was idle, the server is starting up: try again in a minute.";

		///	<summary>
		///	The hint "Anyone can browse the compendium. Sign in to forge your own Homebrew content…", in the reader's
		///	language.
		///	</summary>
		public static string DashboardAnonymousHint(LanguageCode lang) => lang == LanguageCode.It
			? "Tutti possono consultare il compendio. Accedi per forgiare i tuoi contenuti Homebrew e condividerli."
			: "Anyone can browse the compendium. Sign in to forge your own Homebrew content and share it.";

		///	<summary>
		///	The hint "Your Homebrew content, e-mail verification and password are on your account…", in the reader's
		///	language.
		///	</summary>
		public static string DashboardSignedInHint(LanguageCode lang) => lang == LanguageCode.It
			? "I tuoi contenuti Homebrew, la verifica dell'email e la password sono nella pagina del tuo account."
			: "Your Homebrew content, e-mail verification and password are on your account page.";
		#endregion

		#region Common UI Elements & Actions

		///	<summary>The text "Actions", in the reader's language.</summary>
		public static string Actions(LanguageCode lang) => lang == LanguageCode.It ? "Azioni" : "Actions";

		///	<summary>The text "Edit", in the reader's language.</summary>
		public static string Edit(LanguageCode lang) => lang == LanguageCode.It ? "Modifica" : "Edit";

		///	<summary>The text "Delete", in the reader's language.</summary>
		public static string Delete(LanguageCode lang) => lang == LanguageCode.It ? "Elimina" : "Delete";

		///	<summary>The text "Cancel", in the reader's language.</summary>
		public static string Cancel(LanguageCode lang) => lang == LanguageCode.It ? "Annulla" : "Cancel";

		///	<summary>The label of the button "CLOSE", in the reader's language.</summary>
		public static string BtnClose(LanguageCode lang) => lang == LanguageCode.It ? "CHIUDI" : "CLOSE";

		///	<summary>The label of the button "CANCEL", in the reader's language.</summary>
		public static string BtnCancel(LanguageCode lang) => lang == LanguageCode.It ? "ANNULLA" : "CANCEL";

		///	<summary>The label of the button "DETAILS", in the reader's language.</summary>
		public static string BtnViewDetails(LanguageCode lang) => lang == LanguageCode.It ? "DETTAGLI" : "DETAILS";

		///	<summary>The label of the button "Inspect", in the reader's language.</summary>
		public static string BtnInspect(LanguageCode lang) => lang == LanguageCode.It ? "Esamina" : "Inspect";

		///	<summary>The confirmation "Confirm Deletion", in the reader's language.</summary>
		public static string ConfirmDeletion(LanguageCode lang) => lang == LanguageCode.It ? "Conferma Eliminazione" : "Confirm Deletion";

		///	<summary>The text "🇮🇹 Italian Translation", in the reader's language.</summary>
		public static string TabItalian(LanguageCode lang) => lang == LanguageCode.It ? "🇮🇹 Traduzione Italiana" : "🇮🇹 Italian Translation";

		///	<summary>The text "🇬🇧 English Translation", in the reader's language.</summary>
		public static string TabEnglish(LanguageCode lang) => lang == LanguageCode.It ? "🇬🇧 Traduzione Inglese" : "🇬🇧 English Translation";

		///	<summary>The label "Name", in the reader's language.</summary>
		public static string LabelName(LanguageCode lang) => lang == LanguageCode.It ? "Nome" : "Name";

		///	<summary>The label "Description / Notes", in the reader's language.</summary>
		public static string LabelDescription(LanguageCode lang) => lang == LanguageCode.It ? "Descrizione / Note" : "Description / Notes";

		///	<summary>The text "No notes available.", in the reader's language.</summary>
		public static string NoDescription(LanguageCode lang) => lang == LanguageCode.It ? "Nessuna annotazione disponibile." : "No notes available.";
		#endregion

		#region Backgrounds

		///	<summary>The title "Backgrounds", in the reader's language.</summary>
		public static string BackgroundsTitle(LanguageCode lang) => lang == LanguageCode.It ? "Background" : "Backgrounds";

		///	<summary>
		///	The subtitle "Character origins, proficiencies and starting feats", in the reader's language.
		///	</summary>
		public static string BackgroundsSubtitle(LanguageCode lang) => lang == LanguageCode.It
			? "Origini, competenze e talenti di partenza dei personaggi"
			: "Character origins, proficiencies and starting feats";

		///	<summary>The loading message "Consulting the archives...", in the reader's language.</summary>
		public static string LoadingBackgrounds(LanguageCode lang) => lang == LanguageCode.It ? "Consultazione degli archivi..." : "Consulting the archives...";

		///	<summary>The text "No backgrounds found.", in the reader's language.</summary>
		public static string NoBackgroundsFound(LanguageCode lang) => lang == LanguageCode.It ? "Nessun background trovato." : "No backgrounds found.";

		///	<summary>The label of the button "+ ADD BACKGROUND", in the reader's language.</summary>
		public static string BtnAddBackground(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVO BACKGROUND" : "+ ADD BACKGROUND";

		///	<summary>The label of the button "SAVE BACKGROUND", in the reader's language.</summary>
		public static string BtnSaveBackground(LanguageCode lang) => lang == LanguageCode.It ? "SALVA BACKGROUND" : "SAVE BACKGROUND";

		///	<summary>The text "FORGE BACKGROUND", in the reader's language.</summary>
		public static string ModalTitleAddBackground(LanguageCode lang) => lang == LanguageCode.It ? "FORGIA BACKGROUND" : "FORGE BACKGROUND";

		///	<summary>The label "Search background", in the reader's language.</summary>
		public static string LabelSearchBackground(LanguageCode lang) => lang == LanguageCode.It ? "Cerca background" : "Search background";

		///	<summary>The placeholder "e.g. Acolyte, Soldier...", in the reader's language.</summary>
		public static string PlaceholderSearchBackgrounds(LanguageCode lang) => lang == LanguageCode.It ? "Es. Accolito, Soldato..." : "e.g. Acolyte, Soldier...";

		///	<summary>The label "Mechanics", in the reader's language.</summary>
		public static string LabelMechanics(LanguageCode lang) => lang == LanguageCode.It ? "Meccaniche" : "Mechanics";

		///	<summary>The label "Abilities (max 3)", in the reader's language.</summary>
		public static string LabelAbilityOptions(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristiche (max 3)" : "Abilities (max 3)";

		///	<summary>The label "Abilities:", in the reader's language.</summary>
		public static string LabelAbilityOptionsShort(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristiche:" : "Abilities:";

		///	<summary>The label "Skill proficiencies (max 4)", in the reader's language.</summary>
		public static string LabelSkillProficiencies(LanguageCode lang) => lang == LanguageCode.It ? "Competenze nelle abilità (max 4)" : "Skill proficiencies (max 4)";

		///	<summary>The label "Skills:", in the reader's language.</summary>
		public static string LabelSkillsShort(LanguageCode lang) => lang == LanguageCode.It ? "Abilità:" : "Skills:";

		///	<summary>The label "Origin feat", in the reader's language.</summary>
		public static string LabelOriginFeat(LanguageCode lang) => lang == LanguageCode.It ? "Talento di origine" : "Origin feat";

		///	<summary>The label "Feat:", in the reader's language.</summary>
		public static string LabelOriginFeatShort(LanguageCode lang) => lang == LanguageCode.It ? "Talento:" : "Feat:";

		///	<summary>The label "Feat variant", in the reader's language.</summary>
		public static string LabelOriginFeatNote(LanguageCode lang) => lang == LanguageCode.It ? "Variante del talento" : "Feat variant";

		///	<summary>The placeholder "e.g. lista degli incantesimi del Chierico", in the reader's language.</summary>
		public static string PlaceholderOriginFeatNoteIt(LanguageCode lang) => lang == LanguageCode.It ? "Es. lista degli incantesimi del Chierico" : "e.g. lista degli incantesimi del Chierico";

		///	<summary>The placeholder "e.g. Cleric spell list", in the reader's language.</summary>
		public static string PlaceholderOriginFeatNoteEn(LanguageCode lang) => lang == LanguageCode.It ? "Es. Cleric spell list" : "e.g. Cleric spell list";

		///	<summary>The label "Tool proficiencies", in the reader's language.</summary>
		public static string LabelToolProficiencies(LanguageCode lang) => lang == LanguageCode.It ? "Competenze negli strumenti" : "Tool proficiencies";

		///	<summary>The label "Languages", in the reader's language.</summary>
		public static string LabelLanguages(LanguageCode lang) => lang == LanguageCode.It ? "Linguaggi" : "Languages";

		///	<summary>The label "Equipment", in the reader's language.</summary>
		public static string LabelEquipment(LanguageCode lang) => lang == LanguageCode.It ? "Equipaggiamento" : "Equipment";

		///	<summary>The hint "one item per line", in the reader's language.</summary>
		public static string LabelEquipmentHint(LanguageCode lang) => lang == LanguageCode.It ? "un oggetto per riga" : "one item per line";

		///	<summary>The label "Choose A or B", in the reader's language.</summary>
		public static string LabelEquipmentChoice(LanguageCode lang) => lang == LanguageCode.It ? "Scegli A o B" : "Choose A or B";

		///	<summary>The label "Option A · Equipment", in the reader's language.</summary>
		public static string LabelEquipmentOptionA(LanguageCode lang) => lang == LanguageCode.It ? "Opzione A · Equipaggiamento" : "Option A · Equipment";

		///	<summary>The label "Option B · Gold", in the reader's language.</summary>
		public static string LabelEquipmentOptionB(LanguageCode lang) => lang == LanguageCode.It ? "Opzione B · Monete d'oro" : "Option B · Gold";

		///	<summary>The label "Option B (gp)", in the reader's language.</summary>
		public static string LabelGoldAlternative(LanguageCode lang) => lang == LanguageCode.It ? "Opzione B (mo)" : "Option B (gp)";

		///	<summary>
		///	The hint "Gold pieces instead of the equipment; leave empty if the background offers…", in the reader's
		///	language.
		///	</summary>
		public static string HintGoldAlternative(LanguageCode lang) => lang == LanguageCode.It ? "Monete d'oro al posto dell'equipaggiamento; vuoto se il background offre solo l'equipaggiamento" : "Gold pieces instead of the equipment; leave empty if the background offers only its equipment";

		///	<summary>The text "{gp} gp", with gp, in the reader's language.</summary>
		public static string FormatGold(int gp, LanguageCode lang) => lang == LanguageCode.It ? $"{gp} mo" : $"{gp} gp";

		//	Starting equipment (classes and backgrounds)
		public static string LinkClassSpellList(LanguageCode lang) => lang == LanguageCode.It ? "Vai alla lista degli incantesimi" : "Open the spell list";

		///	<summary>The text "Option", in the reader's language.</summary>
		public static string LoadoutKit(LanguageCode lang) => lang == LanguageCode.It ? "Opzione" : "Option";

		///	<summary>The text "or", in the reader's language.</summary>
		public static string LoadoutOr(LanguageCode lang) => lang == LanguageCode.It ? "oppure" : "or";

		///	<summary>The text "and", in the reader's language.</summary>
		public static string LoadoutAnd(LanguageCode lang) => lang == LanguageCode.It ? " e " : " and ";

		///	<summary>The text "Coins", in the reader's language.</summary>
		public static string LoadoutCoins(LanguageCode lang) => lang == LanguageCode.It ? "Monete" : "Coins";

		///	<summary>The choice among the kits of the starting equipment ("choose A or B"), in the reader's language.</summary>
		public static string LoadoutChooseKit(IReadOnlyList<string> letters, LanguageCode lang)
		{
			var list = letters.Count <= 1 ? string.Join("", letters) : $"{string.Join(", ", letters.Take(letters.Count - 1))} {(lang == LanguageCode.It ? "o" : "or")} {letters[^1]}";
			return lang == LanguageCode.It ? $"scegli {list}" : $"choose {list}";
		}

		///	<summary>The label "Feature", in the reader's language.</summary>
		public static string LabelFeatureName(LanguageCode lang) => lang == LanguageCode.It ? "Privilegio" : "Feature";

		///	<summary>The label "Feature description", in the reader's language.</summary>
		public static string LabelFeatureDescription(LanguageCode lang) => lang == LanguageCode.It ? "Descrizione del privilegio" : "Feature description";

		///	<summary>The label "Suggested characteristics", in the reader's language.</summary>
		public static string LabelSuggestedCharacteristics(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristiche suggerite" : "Suggested characteristics";

		///	<summary>The introduction "Introduction", in the reader's language.</summary>
		public static string LabelCharacteristicsIntro(LanguageCode lang) => lang == LanguageCode.It ? "Introduzione" : "Introduction";

		///	<summary>The label "Personality traits", in the reader's language.</summary>
		public static string LabelPersonalityTraits(LanguageCode lang) => lang == LanguageCode.It ? "Tratti caratteriali" : "Personality traits";

		///	<summary>The label "Ideals", in the reader's language.</summary>
		public static string LabelIdeals(LanguageCode lang) => lang == LanguageCode.It ? "Ideali" : "Ideals";

		///	<summary>The label "Bonds", in the reader's language.</summary>
		public static string LabelBonds(LanguageCode lang) => lang == LanguageCode.It ? "Legami" : "Bonds";

		///	<summary>The label "Flaws", in the reader's language.</summary>
		public static string LabelFlaws(LanguageCode lang) => lang == LanguageCode.It ? "Difetti" : "Flaws";

		///	<summary>The hint "One entry per line, in die-roll order", in the reader's language.</summary>
		public static string HintOnePerLine(LanguageCode lang) => lang == LanguageCode.It ? "Una voce per riga, nell'ordine del tiro di dado" : "One entry per line, in die-roll order";

		///	<summary>The label of the button "Suggested characteristics", in the reader's language.</summary>
		public static string BtnShowCharacteristics(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristiche suggerite" : "Suggested characteristics";

		///	<summary>The label of the button "Open feat", in the reader's language.</summary>
		public static string BtnOpenFeat(LanguageCode lang) => lang == LanguageCode.It ? "Apri talento" : "Open feat";

		///	<summary>The text "None", in the reader's language.</summary>
		public static string NoOriginFeat(LanguageCode lang) => lang == LanguageCode.It ? "Nessuno" : "None";

		///	<summary>
		///	The warning "Delete the background “{name}”? You can restore it from the bin for 3 days.", with name, in
		///	the reader's language.
		///	</summary>
		public static string DeleteBackgroundWarning(LanguageCode lang, string name) => lang == LanguageCode.It
			? $"Eliminare il background \"{name}\"? Potrai recuperarlo dal cestino per 3 giorni."
			: $"Delete the background \"{name}\"? You can restore it from the bin for 3 days.";

		///	<summary>The error "Failed to delete background.", in the reader's language.</summary>
		public static string ErrDeleteBackground(LanguageCode lang) => lang == LanguageCode.It ? "Errore durante l'eliminazione del background." : "Failed to delete background.";
		#endregion

		#region Account

		///	<summary>The title "Account", in the reader's language.</summary>
		public static string AccountTitle(LanguageCode lang) => lang == LanguageCode.It ? "Account" : "Account";

		///	<summary>The title "SIGN IN TO THE FORGE", in the reader's language.</summary>
		public static string AccountLoginTitle(LanguageCode lang) => lang == LanguageCode.It ? "ACCEDI ALLA FORGIA" : "SIGN IN TO THE FORGE";

		///	<summary>The title "CREATE AN ACCOUNT", in the reader's language.</summary>
		public static string AccountRegisterTitle(LanguageCode lang) => lang == LanguageCode.It ? "CREA UN ACCOUNT" : "CREATE AN ACCOUNT";

		///	<summary>The text "Signed in as", in the reader's language.</summary>
		public static string AccountSignedInAs(LanguageCode lang) => lang == LanguageCode.It ? "Accesso effettuato come" : "Signed in as";

		///	<summary>The text "No account? Register", in the reader's language.</summary>
		public static string AccountSwitchToRegister(LanguageCode lang) => lang == LanguageCode.It ? "Non hai un account? Registrati" : "No account? Register";

		///	<summary>The text "Already registered? Sign in", in the reader's language.</summary>
		public static string AccountSwitchToLogin(LanguageCode lang) => lang == LanguageCode.It ? "Hai già un account? Accedi" : "Already registered? Sign in";

		///	<summary>The label "Password", in the reader's language.</summary>
		public static string LabelPassword(LanguageCode lang) => lang == LanguageCode.It ? "Password" : "Password";

		///	<summary>
		///	The hint "At least 6 characters, with an uppercase, a lowercase letter, a digit and a…", in the reader's
		///	language.
		///	</summary>
		public static string PasswordHint(LanguageCode lang) => lang == LanguageCode.It
			? "Almeno 6 caratteri, con una maiuscola, una minuscola, un numero e un simbolo."
			: "At least 6 characters, with an uppercase, a lowercase letter, a digit and a symbol.";

		///	<summary>The text "Show password", in the reader's language.</summary>
		public static string ShowPassword(LanguageCode lang) => lang == LanguageCode.It ? "Mostra password" : "Show password";

		///	<summary>The text "Hide password", in the reader's language.</summary>
		public static string HidePassword(LanguageCode lang) => lang == LanguageCode.It ? "Nascondi password" : "Hide password";

		///	<summary>
		///	The text "Careful: the repeated password differs from the new one.", in the reader's language.
		///	</summary>
		public static string PasswordRepeatDiffers(LanguageCode lang) => lang == LanguageCode.It
			? "Attenzione: la password ripetuta è diversa dalla nuova."
			: "Careful: the repeated password differs from the new one.";

		///	<summary>The text "The passwords match.", in the reader's language.</summary>
		public static string PasswordsMatch(LanguageCode lang) => lang == LanguageCode.It ? "Le password coincidono." : "The passwords match.";

		///	<summary>The label of the button "Sign in", in the reader's language.</summary>
		public static string BtnLogin(LanguageCode lang) => lang == LanguageCode.It ? "Accedi" : "Sign in";

		///	<summary>The label of the button "Register", in the reader's language.</summary>
		public static string BtnRegister(LanguageCode lang) => lang == LanguageCode.It ? "Registrati" : "Register";

		///	<summary>The label of the button "Verify your e-mail to forge", in the reader's language.</summary>
		public static string BtnVerifyToForge(LanguageCode lang) => lang == LanguageCode.It ? "Verifica l'email per forgiare" : "Verify your e-mail to forge";

		///	<summary>
		///	The hint "Confirm your e-mail address before creating or editing Homebrew content.", in the reader's
		///	language.
		///	</summary>
		public static string HintVerifyToForge(LanguageCode lang) => lang == LanguageCode.It
			? "Per creare o modificare contenuti Homebrew devi prima confermare il tuo indirizzo email."
			: "Confirm your e-mail address before creating or editing Homebrew content.";

		///	<summary>
		///	The label of the button "Send the verification e-mail again", in the reader's language.
		///	</summary>
		public static string BtnResendConfirmation(LanguageCode lang) => lang == LanguageCode.It ? "Invia di nuovo l'email di verifica" : "Send the verification e-mail again";

		///	<summary>
		///	The confirmation "Verification e-mail sent to {email}. Check your spam folder too.", with email, in the
		///	reader's language.
		///	</summary>
		public static string ConfirmationSent(string email, LanguageCode lang) => lang == LanguageCode.It
			? $"Email di verifica inviata a {email}. Controlla anche la cartella spam."
			: $"Verification e-mail sent to {email}. Check your spam folder too.";

		///	<summary>The confirmation "Confirm e-mail", in the reader's language.</summary>
		public static string ConfirmEmailTitle(LanguageCode lang) => lang == LanguageCode.It ? "Conferma email" : "Confirm e-mail";

		///	<summary>The confirmation "Confirming...", in the reader's language.</summary>
		public static string ConfirmEmailWorking(LanguageCode lang) => lang == LanguageCode.It ? "Conferma in corso..." : "Confirming...";

		///	<summary>
		///	The confirmation "E-mail address confirmed: you can now create and edit your Homebrew content.", in the
		///	reader's language.
		///	</summary>
		public static string ConfirmEmailDone(LanguageCode lang) => lang == LanguageCode.It
			? "Indirizzo email confermato: ora puoi creare e modificare i tuoi contenuti Homebrew."
			: "E-mail address confirmed: you can now create and edit your Homebrew content.";

		///	<summary>
		///	The confirmation "The RealmForge tab you already had open has been updated: this tab will…", in the
		///	reader's language.
		///	</summary>
		public static string ConfirmEmailOtherTab(LanguageCode lang) => lang == LanguageCode.It
			? "La scheda di RealmForge già aperta è stata aggiornata: questa scheda si chiuderà da sola."
			: "The RealmForge tab you already had open has been updated: this tab will close by itself.";
		//	Password recovery (/forgot-password and /reset-password)
		public static string LinkForgotPassword(LanguageCode lang) => lang == LanguageCode.It ? "Password dimenticata?" : "Forgot your password?";

		///	<summary>The title "FORGOT PASSWORD", in the reader's language.</summary>
		public static string ForgotPasswordTitle(LanguageCode lang) => lang == LanguageCode.It ? "PASSWORD DIMENTICATA" : "FORGOT PASSWORD";

		///	<summary>
		///	The introduction "Enter your account e-mail: we will send you a link to choose a new password.", in the
		///	reader's language.
		///	</summary>
		public static string ForgotPasswordIntro(LanguageCode lang) => lang == LanguageCode.It
			? "Inserisci l'email del tuo account: ti invieremo un link per scegliere una nuova password."
			: "Enter your account e-mail: we will send you a link to choose a new password.";

		///	<summary>The label of the button "Send the link", in the reader's language.</summary>
		public static string BtnSendResetLink(LanguageCode lang) => lang == LanguageCode.It ? "Invia il link" : "Send the link";

		///	<summary>
		///	The text "If {email} belongs to an account with a confirmed e-mail, you will shortly…", with email, in
		///	the reader's language.
		///	</summary>
		public static string ForgotPasswordSent(string email, LanguageCode lang) => lang == LanguageCode.It
			? $"Se {email} corrisponde a un account con email confermata, riceverai a breve un link per reimpostare la password. Controlla anche la cartella spam."
			: $"If {email} belongs to an account with a confirmed e-mail, you will shortly receive a link to reset your password. Check your spam folder too.";

		///	<summary>
		///	The hint "For security, the link is only sent to addresses that have already been…", in the reader's
		///	language.
		///	</summary>
		public static string ForgotPasswordUnconfirmedHint(LanguageCode lang) => lang == LanguageCode.It
			? "Per sicurezza il link viene inviato solo agli indirizzi già confermati."
			: "For security, the link is only sent to addresses that have already been confirmed.";

		///	<summary>The title "NEW PASSWORD", in the reader's language.</summary>
		public static string ResetPasswordTitle(LanguageCode lang) => lang == LanguageCode.It ? "NUOVA PASSWORD" : "NEW PASSWORD";

		///	<summary>The text "Choose a new password for {email}.", with email, in the reader's language.</summary>
		public static string ResetPasswordFor(string email, LanguageCode lang) => lang == LanguageCode.It ? $"Scegli una nuova password per {email}." : $"Choose a new password for {email}.";

		///	<summary>The label of the button "Save the new password", in the reader's language.</summary>
		public static string BtnSetPassword(LanguageCode lang) => lang == LanguageCode.It ? "Salva la nuova password" : "Save the new password";

		///	<summary>
		///	The text "Password updated: you can now sign in with the new password.", in the reader's language.
		///	</summary>
		public static string ResetPasswordDone(LanguageCode lang) => lang == LanguageCode.It
			? "Password aggiornata: ora puoi accedere con la nuova password."
			: "Password updated: you can now sign in with the new password.";

		///	<summary>The label of the button "Back to sign in", in the reader's language.</summary>
		public static string BtnBackToLogin(LanguageCode lang) => lang == LanguageCode.It ? "Torna all'accesso" : "Back to sign in";

		///	<summary>The label of the button "Ask for a new link", in the reader's language.</summary>
		public static string BtnRequestNewLink(LanguageCode lang) => lang == LanguageCode.It ? "Richiedi un nuovo link" : "Ask for a new link";

		///	<summary>The label of the button "Go to your account", in the reader's language.</summary>
		public static string BtnGoToAccount(LanguageCode lang) => lang == LanguageCode.It ? "Vai al tuo account" : "Go to your account";

		///	<summary>The label of the button "Sign in to forge", in the reader's language.</summary>
		public static string BtnLoginToForge(LanguageCode lang) => lang == LanguageCode.It ? "Accedi per forgiare" : "Sign in to forge";

		///	<summary>The label of the button "Sign out", in the reader's language.</summary>
		public static string BtnLogout(LanguageCode lang) => lang == LanguageCode.It ? "Esci" : "Sign out";

		///	<summary>The text "My account", in the reader's language.</summary>
		public static string NavAccount(LanguageCode lang) => lang == LanguageCode.It ? "Il mio account" : "My account";

		///	<summary>The label "Language", in the reader's language.</summary>
		public static string LabelLanguage(LanguageCode lang) => lang == LanguageCode.It ? "Lingua" : "Language";

		//	Each language is shown in its own name, so it can be found whatever the current language is
		public static string LanguageName(LanguageCode lang) => lang switch
		{
			LanguageCode.It => "Italiano",
			LanguageCode.En => "English",
			_ => lang.ToString()
		};

		///	<summary>The text of each value of code, in the reader's language.</summary>
		public static string AuthError(string code, LanguageCode lang) => (code, lang == LanguageCode.It) switch
		{
			("TooManyRequests", true) => "Troppi tentativi ravvicinati: riprova tra un minuto.",
			("TooManyRequests", false) => "Too many attempts in a short time: try again in a minute.",
			("WrongPassword", true) => "Password non corretta.",
			("WrongPassword", false) => "Wrong password.",
			("InvalidCredentials", true) => "Email o password non corrette.",
			("InvalidCredentials", false) => "Wrong email or password.",
			("LockedOut", true) => "Account bloccato: troppi tentativi falliti o sospeso da un amministratore. Riprova più tardi.",
			("LockedOut", false) => "Account locked: too many failed attempts or suspended by an administrator. Try again later.",
			("PasskeyUnsupported", true) => "Questo browser o dispositivo non supporta le passkey.",
			("PasskeyUnsupported", false) => "This browser or device does not support passkeys.",
			("PasskeyCancelled", true) => "Operazione annullata o scaduta.",
			("PasskeyCancelled", false) => "Cancelled or timed out.",
			("PasskeyExists", true) => "Su questo dispositivo c'è già una passkey per il tuo account.",
			("PasskeyExists", false) => "This device already has a passkey for your account.",
			("PasskeyExpired", true) => "La richiesta è scaduta: riprova.",
			("PasskeyExpired", false) => "The request expired: try again.",
			("PasskeyFailed", true) => "Passkey non riconosciuta. Accedi con email e password e controlla le tue passkey nella pagina account.",
			("PasskeyFailed", false) => "Passkey not recognised. Sign in with e-mail and password and check your passkeys on the account page.",
			("MissingFields", true) => "Inserisci email e password.",
			("MissingFields", false) => "Enter email and password.",
			("Unreachable", true) => "Impossibile contattare il server.",
			("Unreachable", false) => "Cannot reach the server.",
			("DuplicateUserName" or "DuplicateEmail", true) => "Esiste già un account con questa email.",
			("DuplicateUserName" or "DuplicateEmail", false) => "An account with this email already exists.",
			("InvalidEmail" or "InvalidUserName", true) => "Email non valida.",
			("InvalidEmail" or "InvalidUserName", false) => "Invalid email.",
			("PasswordTooShort", true) => "La password deve avere almeno 6 caratteri.",
			("PasswordTooShort", false) => "The password must be at least 6 characters long.",
			("PasswordRequiresDigit", true) => "La password deve contenere un numero.",
			("PasswordRequiresDigit", false) => "The password must contain a digit.",
			("PasswordRequiresUpper", true) => "La password deve contenere una lettera maiuscola.",
			("PasswordRequiresUpper", false) => "The password must contain an uppercase letter.",
			("PasswordRequiresLower", true) => "La password deve contenere una lettera minuscola.",
			("PasswordRequiresLower", false) => "The password must contain a lowercase letter.",
			("PasswordRequiresNonAlphanumeric", true) => "La password deve contenere un simbolo (es. ! ? #).",
			("PasswordRequiresNonAlphanumeric", false) => "The password must contain a symbol (e.g. ! ? #).",
			("MissingPasswords", true) => "Compila tutti i campi della password.",
			("MissingPasswords", false) => "Fill in all the password fields.",
			("InvalidConfirmationLink", true) => "Il link di conferma non è valido o è scaduto: richiedine uno nuovo dalla pagina account.",
			("InvalidConfirmationLink", false) => "The confirmation link is invalid or has expired: ask for a new one from the account page.",
			("PasswordMismatch", true) => "La password attuale non è corretta.",
			("PasswordMismatch", false) => "The current password is wrong.",
			("InvalidToken" or "InvalidResetLink", true) => "Il link per reimpostare la password non è valido o è scaduto: richiedine uno nuovo.",
			("InvalidToken" or "InvalidResetLink", false) => "The password reset link is invalid or has expired: ask for a new one.",
			("MissingEmail", true) => "Inserisci la tua email.",
			("MissingEmail", false) => "Enter your e-mail.",
			("PasswordsDiffer", true) => "Le due nuove password non coincidono.",
			("PasswordsDiffer", false) => "The two new passwords do not match.",
			(_, true) => "Operazione non riuscita. Riprova.",
			(_, false) => "Something went wrong. Please try again."
		};

		//	Account page (signed in)
		public static string LabelSubspeciesShort(LanguageCode lang) => lang == LanguageCode.It ? "Sottospecie" : "Subspecies";

		///	<summary>The title "Your account", in the reader's language.</summary>
		public static string AccountProfileTitle(LanguageCode lang) => lang == LanguageCode.It ? "Il tuo account" : "Your account";

		//	The tabs of the account page: the profile, and the content (Homebrew counts, Base compendium, bin)
		public static string AccountTabProfile(LanguageCode lang) => lang == LanguageCode.It ? "Profilo" : "Profile";

		///	<summary>The text "Content", in the reader's language.</summary>
		public static string AccountTabContent(LanguageCode lang) => lang == LanguageCode.It ? "Contenuti" : "Content";

		///	<summary>The text of each value of isAdmin, in the reader's language.</summary>
		public static string AccountRole(bool isAdmin, LanguageCode lang) => (isAdmin, lang == LanguageCode.It) switch
		{
			(true, true) => "Amministratore",
			(true, false) => "Administrator",
			(false, true) => "Utente",
			(false, false) => "User"
		};

		///	<summary>The hint of each value of isAdmin, in the reader's language.</summary>
		public static string AccountRoleHint(bool isAdmin, LanguageCode lang) => (isAdmin, lang == LanguageCode.It) switch
		{
			(true, true) => "Puoi modificare tutti i contenuti Homebrew.",
			(true, false) => "You can edit every Homebrew entry.",
			(false, true) => "Puoi creare contenuti Homebrew e modificare i tuoi.",
			(false, false) => "You can create Homebrew content and edit your own."
		};
		//	Dates are formatted by hand: the WebAssembly runtime may not ship culture data for every language
		private static readonly string[] MonthsIt = ["gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno", "luglio", "agosto", "settembre", "ottobre", "novembre", "dicembre"];
		private static readonly string[] MonthsEn = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

		///	<summary>The text "{date.Day} {MonthsEn} {date.Year}", with date, in the reader's language.</summary>
		public static string FormatDate(DateTimeOffset date, LanguageCode lang) => lang == LanguageCode.It
			? $"{date.Day} {MonthsIt[date.Month - 1]} {date.Year}"
			: $"{date.Day} {MonthsEn[date.Month - 1]} {date.Year}";

		///	<summary>The label "Member since", in the reader's language.</summary>
		public static string LabelMemberSince(LanguageCode lang) => lang == LanguageCode.It ? "Registrato il" : "Member since";

		///	<summary>The label "not available", in the reader's language.</summary>
		public static string LabelNotAvailable(LanguageCode lang) => lang == LanguageCode.It ? "non disponibile" : "not available";

		///	<summary>The label "Email", in the reader's language.</summary>
		public static string LabelEmailStatus(LanguageCode lang) => lang == LanguageCode.It ? "Email" : "Email";

		///	<summary>The text of each value of confirmed, in the reader's language.</summary>
		public static string EmailStatus(bool confirmed, LanguageCode lang) => (confirmed, lang == LanguageCode.It) switch
		{
			(true, true) => "verificata",
			(true, false) => "verified",
			(false, true) => "non verificata",
			(false, false) => "not verified"
		};

		///	<summary>The label "Interface language", in the reader's language.</summary>
		public static string LabelInterfaceLanguage(LanguageCode lang) => lang == LanguageCode.It ? "Lingua dell'interfaccia" : "Interface language";

		///	<summary>The title "Your Homebrew content", in the reader's language.</summary>
		public static string AccountHomebrewTitle(LanguageCode lang) => lang == LanguageCode.It ? "I tuoi contenuti Homebrew" : "Your Homebrew content";

		///	<summary>
		///	The text of an empty list "You have not created any content yet: use the “Forge” buttons in the…", in the
		///	reader's language.
		///	</summary>
		public static string AccountHomebrewEmpty(LanguageCode lang) => lang == LanguageCode.It
			? "Non hai ancora creato contenuti: usa i pulsanti \"Forgia\" nelle pagine del Compendio."
			: "You have not created any content yet: use the \"Forge\" buttons in the Compendium pages.";

		///	<summary>The title "Change password", in the reader's language.</summary>
		public static string AccountSecurityTitle(LanguageCode lang) => lang == LanguageCode.It ? "Cambia password" : "Change password";

		///	<summary>The label of the button "Sign in with a passkey", in the reader's language.</summary>
		public static string BtnPasskeyLogin(LanguageCode lang) => lang == LanguageCode.It ? "Accedi con una passkey" : "Sign in with a passkey";

		///	<summary>The text "or", in the reader's language.</summary>
		public static string LoginOr(LanguageCode lang) => lang == LanguageCode.It ? "oppure" : "or";

		///	<summary>The title "Passkey", the same in both languages.</summary>
		public static string PasskeysTitle(LanguageCode lang) => "Passkey";

		///	<summary>
		///	The hint "Sign in without a password with your device's fingerprint, face or PIN. Each…", in the reader's
		///	language.
		///	</summary>
		public static string PasskeysHint(LanguageCode lang) => lang == LanguageCode.It
			? "Accedi senza password con l'impronta, il volto o il PIN del dispositivo. Ogni dispositivo (o gestore di password) ha la sua passkey; la password resta valida."
			: "Sign in without a password with your device's fingerprint, face or PIN. Each device (or password manager) has its own passkey; the password keeps working.";

		///	<summary>The text of an empty list "No passkeys yet.", in the reader's language.</summary>
		public static string PasskeysEmpty(LanguageCode lang) => lang == LanguageCode.It ? "Nessuna passkey ancora." : "No passkeys yet.";

		///	<summary>The placeholder "Name (e.g. Phone, Laptop)", in the reader's language.</summary>
		public static string PasskeyNamePlaceholder(LanguageCode lang) => lang == LanguageCode.It ? "Nome (es. Telefono, Portatile)" : "Name (e.g. Phone, Laptop)";

		///	<summary>The label of the button "Add passkey", in the reader's language.</summary>
		public static string BtnAddPasskey(LanguageCode lang) => lang == LanguageCode.It ? "Aggiungi passkey" : "Add passkey";

		///	<summary>
		///	The text "Passkey added: next time you can sign in with this device.", in the reader's language.
		///	</summary>
		public static string PasskeyAdded(LanguageCode lang) => lang == LanguageCode.It ? "Passkey aggiunta: la prossima volta puoi accedere con questo dispositivo." : "Passkey added: next time you can sign in with this device.";

		///	<summary>The text "added on {at.ToLocalTime}", with at, in the reader's language.</summary>
		public static string PasskeyCreated(DateTimeOffset at, LanguageCode lang) => lang == LanguageCode.It ? $"aggiunta il {FormatDate(at.ToLocalTime(), lang)}" : $"added on {FormatDate(at.ToLocalTime(), lang)}";

		///	<summary>
		///	The confirmation "Remove the passkey “{name}”? Remember to delete it from the device or…", with name, in
		///	the reader's language.
		///	</summary>
		public static string PasskeyRemoveConfirm(string name, LanguageCode lang) => lang == LanguageCode.It
			? $"Rimuovere la passkey «{name}»? Ricordati di eliminarla anche dal dispositivo o dal gestore di password."
			: $"Remove the passkey “{name}”? Remember to delete it from the device or password manager too.";

		///	<summary>The title "Change e-mail", in the reader's language.</summary>
		public static string AccountEmailTitle(LanguageCode lang) => lang == LanguageCode.It ? "Cambia email" : "Change e-mail";

		///	<summary>
		///	The hint "We send a link to the new address: the e-mail changes only when you open it.…", in the reader's
		///	language.
		///	</summary>
		public static string AccountEmailHint(LanguageCode lang) => lang == LanguageCode.It
			? "Ti mandiamo un link al nuovo indirizzo: l'email cambia solo quando lo apri. Fino ad allora resta quella attuale."
			: "We send a link to the new address: the e-mail changes only when you open it. Until then the current one stays.";

		///	<summary>The placeholder "New e-mail address", in the reader's language.</summary>
		public static string PlaceholderNewEmail(LanguageCode lang) => lang == LanguageCode.It ? "Nuovo indirizzo email" : "New e-mail address";

		///	<summary>The label of the button "Send the link", in the reader's language.</summary>
		public static string BtnChangeEmail(LanguageCode lang) => lang == LanguageCode.It ? "Invia il link" : "Send the link";

		///	<summary>
		///	The text "Link sent to {email}: open it to complete the change.", with email, in the reader's language.
		///	</summary>
		public static string EmailChangeSent(string email, LanguageCode lang) => lang == LanguageCode.It
			? $"Link inviato a {email}: aprilo per completare il cambio."
			: $"Link sent to {email}: open it to complete the change.";

		///	<summary>The title "Delete account", in the reader's language.</summary>
		public static string AccountDeleteTitle(LanguageCode lang) => lang == LanguageCode.It ? "Elimina account" : "Delete account";

		///	<summary>
		///	The hint "Deletes the account and your data for good: it does not go through the bin…", in the reader's
		///	language.
		///	</summary>
		public static string AccountDeleteHint(LanguageCode lang) => lang == LanguageCode.It
			? "Elimina l'account e i tuoi dati in modo definitivo: non passa dal cestino e non si può annullare."
			: "Deletes the account and your data for good: it does not go through the bin and cannot be undone.";

		///	<summary>The label of the button "Delete account", in the reader's language.</summary>
		public static string BtnDeleteAccount(LanguageCode lang) => lang == LanguageCode.It ? "Elimina account" : "Delete account";

		///	<summary>The label of the button "Delete for good", in the reader's language.</summary>
		public static string BtnDeleteAccountForever(LanguageCode lang) => lang == LanguageCode.It ? "Elimina per sempre" : "Delete for good";

		///	<summary>What deleting the account removes, in the reader's language.</summary>
		public static IReadOnlyList<string> AccountDeleteEffects(LanguageCode lang) => lang == LanguageCode.It
			? new[]
			{
				"I tuoi personaggi, il cestino, le note personali e le condivisioni vengono eliminati.",
				"I contenuti Homebrew privati e mai condivisi vengono eliminati; quelli pubblici o condivisi restano senza autore, così i personaggi degli altri continuano a funzionare.",
				"Nelle campagne in cui sei l'unico master il ruolo passa a un co-master (o al membro presente da più tempo); le campagne senza altri membri vengono eliminate.",
				"Le pagine di diario e le note per i master che hai scritto restano nella campagna, senza autore."
			}
			: new[]
			{
				"Your characters, bin, personal notes and shares are deleted.",
				"Private Homebrew never shared is deleted; public or shared Homebrew stays without an author, so the characters of others keep working.",
				"In campaigns where you are the only master the role passes to a co-master (or to the longest-standing member); campaigns without other members are deleted.",
				"The journal pages and masters' notes you wrote stay in the campaign, without an author."
			};

		///	<summary>The title "Account deleted", in the reader's language.</summary>
		public static string AccountDeletedTitle(LanguageCode lang) => lang == LanguageCode.It ? "Account eliminato" : "Account deleted";

		///	<summary>
		///	The text "Your account and your data have been deleted. Thank you for forging with us.", in the reader's
		///	language.
		///	</summary>
		public static string AccountDeletedText(LanguageCode lang) => lang == LanguageCode.It
			? "Il tuo account e i tuoi dati sono stati eliminati. Grazie per aver forgiato con noi."
			: "Your account and your data have been deleted. Thank you for forging with us.";

		///	<summary>The label of the button "Back to home", in the reader's language.</summary>
		public static string BtnBackHome(LanguageCode lang) => lang == LanguageCode.It ? "Torna alla home" : "Back to home";

		///	<summary>The label "Current password", in the reader's language.</summary>
		public static string LabelCurrentPassword(LanguageCode lang) => lang == LanguageCode.It ? "Password attuale" : "Current password";

		///	<summary>The label "New password", in the reader's language.</summary>
		public static string LabelNewPassword(LanguageCode lang) => lang == LanguageCode.It ? "Nuova password" : "New password";

		///	<summary>The label "Repeat the new password", in the reader's language.</summary>
		public static string LabelRepeatPassword(LanguageCode lang) => lang == LanguageCode.It ? "Ripeti la nuova password" : "Repeat the new password";

		///	<summary>The label of the button "Update password", in the reader's language.</summary>
		public static string BtnChangePassword(LanguageCode lang) => lang == LanguageCode.It ? "Aggiorna password" : "Update password";

		///	<summary>The text "Password updated.", in the reader's language.</summary>
		public static string PasswordChanged(LanguageCode lang) => lang == LanguageCode.It ? "Password aggiornata." : "Password updated.";
		#endregion

		#region Common Validation & Errors

		///	<summary>The text of each api error kind, in the reader's language.</summary>
		public static string ApiError(RealmForge.Client.Services.ApiErrorKind kind, LanguageCode lang) => (kind, lang == LanguageCode.It) switch
		{
			(RealmForge.Client.Services.ApiErrorKind.Unreachable, true) => "Impossibile contattare il server. Verifica che l'API sia avviata.",
			(RealmForge.Client.Services.ApiErrorKind.Unreachable, false) => "Cannot reach the server. Check that the API is running.",
			(RealmForge.Client.Services.ApiErrorKind.Forbidden, true) => "Operazione non consentita: puoi modificare solo i tuoi contenuti Homebrew (i contenuti Base sono in sola lettura).",
			(RealmForge.Client.Services.ApiErrorKind.Forbidden, false) => "Operation not allowed: you can only modify your own Homebrew content (Base content is read-only).",
			(RealmForge.Client.Services.ApiErrorKind.NotAvailable, true) => ContentNotAvailable(lang),
			(RealmForge.Client.Services.ApiErrorKind.NotAvailable, false) => ContentNotAvailable(lang),
			(RealmForge.Client.Services.ApiErrorKind.EmailNotConfirmed, true) => "Conferma il tuo indirizzo email per creare o modificare contenuti (trovi il pulsante per reinviare l'email nella pagina account).",
			(RealmForge.Client.Services.ApiErrorKind.EmailNotConfirmed, false) => "Confirm your e-mail address to create or edit content (the button to resend the e-mail is on the account page).",
			(RealmForge.Client.Services.ApiErrorKind.AccountNeeded, true) => "Per questo serve un account gratuito: crealo e tieni anche la campagna di prova.",
			(RealmForge.Client.Services.ApiErrorKind.AccountNeeded, false) => "This needs a free account: create one and keep the trial campaign too.",
			(RealmForge.Client.Services.ApiErrorKind.Unauthorized, true) => "Accesso richiesto: effettua il login per creare o modificare contenuti.",
			(RealmForge.Client.Services.ApiErrorKind.Unauthorized, false) => "Sign-in required: log in to create or edit content.",
			(RealmForge.Client.Services.ApiErrorKind.Validation, true) => "Dati non validi: controlla i campi del modulo.",
			(RealmForge.Client.Services.ApiErrorKind.Validation, false) => "Invalid data: please check the form fields.",
			(_, true) => "Errore del server. Riprova tra poco.",
			(_, false) => "Server error. Please try again shortly."
		};

		///	<summary>
		///	The error "Please provide both Italian and English names before saving!", in the reader's language.
		///	</summary>
		public static string ErrFillNames(LanguageCode lang) =>
			lang == LanguageCode.It ? "Inserire sia il nome italiano che quello inglese prima di salvare!" : "Please provide both Italian and English names before saving!";

		///	<summary>The error "Error while saving to the archive.", in the reader's language.</summary>
		public static string ErrApiSave(LanguageCode lang) =>
			lang == LanguageCode.It ? "Errore durante il salvataggio nell'archivio." : "Error while saving to the archive.";
		#endregion

		#region Game System & Metadata (Shared)

		///	<summary>The label "Ruleset / Edition", in the reader's language.</summary>
		public static string LabelRuleset(LanguageCode lang) =>
			lang == LanguageCode.It ? "Regolamento / Edizione" : "Ruleset / Edition";

		///	<summary>The text "Main menu", in the reader's language.</summary>
		public static string NavMain(LanguageCode lang) => lang == LanguageCode.It ? "Menu principale" : "Main menu";

		///	<summary>The text "Collapse the sidebar", in the reader's language.</summary>
		public static string SidebarCollapse(LanguageCode lang) => lang == LanguageCode.It ? "Comprimi la barra" : "Collapse the sidebar";

		///	<summary>The text "Expand the sidebar", in the reader's language.</summary>
		public static string SidebarExpand(LanguageCode lang) => lang == LanguageCode.It ? "Espandi la barra" : "Expand the sidebar";

		///	<summary>The name of an edition, in the reader's language.</summary>
		public static string FormatRuleset(RulesetVersion ruleset, LanguageCode lang) => (ruleset, lang) switch
		{
			(RulesetVersion.Dnd5e_2014, LanguageCode.It) => "5e (2014)",
			(RulesetVersion.Dnd5e_2014, LanguageCode.En) => "5e (2014)",
			(RulesetVersion.Dnd5e_2024, LanguageCode.It) => "5.5e (2024)",
			(RulesetVersion.Dnd5e_2024, LanguageCode.En) => "5.5e (2024)",
			_ => ruleset.ToString()
		};

		//	Platform content (seeded, read-only for everyone); the text origin is shown by FormatSource
		//	Homebrew visibility and sharing
		public static string LabelVisibility(LanguageCode lang) => lang == LanguageCode.It ? "Visibilità" : "Visibility";

		///	<summary>The text of each content visibility, in the reader's language.</summary>
		public static string FormatVisibility(ContentVisibility visibility, LanguageCode lang) => (visibility, lang == LanguageCode.It) switch
		{
			(ContentVisibility.Private, true) => "Privato",
			(ContentVisibility.Private, false) => "Private",
			(ContentVisibility.Link, true) => "Con link",
			(ContentVisibility.Link, false) => "With link",
			(_, true) => "Pubblico",
			(_, false) => "Public"
		};

		///	<summary>The hint of each content visibility, in the reader's language.</summary>
		public static string VisibilityHint(ContentVisibility visibility, LanguageCode lang) => (visibility, lang == LanguageCode.It) switch
		{
			(ContentVisibility.Private, true) => "Solo tu e le persone con cui lo condividi potete vederlo.",
			(ContentVisibility.Private, false) => "Only you and the people you share it with can see it.",
			(ContentVisibility.Link, true) => "Chi ha il link può vederlo e aggiungerlo alla propria raccolta; non compare negli elenchi degli altri utenti.",
			(ContentVisibility.Link, false) => "Anyone with the link can see it and add it to their collection; it does not appear in other users' lists.",
			(_, true) => "Visibile a tutti negli elenchi del Compendio.",
			(_, false) => "Listed for everyone in the Compendium."
		};

		///	<summary>The hint of a visibility setting, in the reader's language.</summary>
		public static string ShareHint(ContentVisibility visibility, LanguageCode lang) => (visibility == ContentVisibility.Link, lang == LanguageCode.It) switch
		{
			(true, true) => "Condivisibile tramite link (sola lettura).",
			(true, false) => "Shareable through its link (read-only).",
			(false, true) => "Pubblico: visibile a tutti. Puoi anche inviarne il link.",
			(false, false) => "Public: visible to everyone. You can also send its link."
		};

		///	<summary>
		///	The hint "Private: to share it, set its visibility to "With link" or "Public" with Edit.", in the
		///	reader's language.
		///	</summary>
		public static string SharePrivateHint(LanguageCode lang) => lang == LanguageCode.It
			? "Privato: per condividerlo imposta la visibilità su \"Con link\" o \"Pubblico\" con Modifica."
			: "Private: to share it, set its visibility to \"With link\" or \"Public\" with Edit.";

		///	<summary>The label of the button "Copy link", in the reader's language.</summary>
		public static string BtnCopyLink(LanguageCode lang) => lang == LanguageCode.It ? "Copia link" : "Copy link";

		///	<summary>The text "Link copied", in the reader's language.</summary>
		public static string LinkCopied(LanguageCode lang) => lang == LanguageCode.It ? "Link copiato" : "Link copied";

		///	<summary>
		///	The text "Content not available: it may be private or it was deleted.", in the reader's language.
		///	</summary>
		public static string ContentNotAvailable(LanguageCode lang) => lang == LanguageCode.It
			? "Contenuto non disponibile: potrebbe essere privato o essere stato eliminato."
			: "Content not available: it may be private or it was deleted.";

		///	<summary>The text "Base", in the reader's language.</summary>
		public static string BadgeBase(LanguageCode lang) => lang == LanguageCode.It ? "Base" : "Base";

		///	<summary>The text of each content source, in the reader's language.</summary>
		public static string FormatSource(ContentSource? source, LanguageCode lang) => (source, lang == LanguageCode.It) switch
		{
			(ContentSource.Srd51, true) => "Fonte: SRD 5.1",
			(ContentSource.Srd51, false) => "Source: SRD 5.1",
			(ContentSource.Srd52, true) => "Fonte: SRD 5.2",
			(ContentSource.Srd52, false) => "Source: SRD 5.2",
			(_, true) => "Fonte: testo RealmForge",
			(_, false) => "Source: RealmForge text"
		};

		//	Tooltip on the source label: SRD texts are reused under the Creative Commons Attribution 4.0 licence
		public static string SourceDetails(ContentSource? source, LanguageCode lang) => (source, lang == LanguageCode.It) switch
		{
			(ContentSource.Srd51 or ContentSource.Srd52, true) =>
				$"Testo tratto dal System Reference Document {(source == ContentSource.Srd51 ? "5.1" : "5.2")} di Wizards of the Coast, distribuito con licenza Creative Commons Attribuzione 4.0 (CC BY 4.0).",
			(ContentSource.Srd51 or ContentSource.Srd52, false) =>
				$"Text from the System Reference Document {(source == ContentSource.Srd51 ? "5.1" : "5.2")} by Wizards of the Coast, licensed under Creative Commons Attribution 4.0 (CC BY 4.0).",
			(_, true) => "Testo scritto per RealmForge.",
			(_, false) => "Text written for RealmForge."
		};

		///	<summary>The text "Homebrew", in the reader's language.</summary>
		public static string BadgeHomebrew(LanguageCode lang) => lang == LanguageCode.It ? "Homebrew" : "Homebrew";

		///	<summary>The label "Level {level}", with level, in the reader's language.</summary>
		public static string LabelRequiredLevel(int level, LanguageCode lang) => lang == LanguageCode.It ? $"Livello {level}" : $"Level {level}";
		#endregion

		#region Global Filters

		///	<summary>The label "Content Origin", in the reader's language.</summary>
		public static string LabelOrigin(LanguageCode lang) => lang == LanguageCode.It ? "Origine Contenuto" : "Content Origin";

		///	<summary>The text "All", in the reader's language.</summary>
		public static string FilterAll(LanguageCode lang) => lang == LanguageCode.It ? "Tutti" : "All";

		///	<summary>The text "All Editions", in the reader's language.</summary>
		public static string FilterRulesetAll(LanguageCode lang) => lang == LanguageCode.It ? "Tutte le Edizioni" : "All Editions";

		///	<summary>The text "All Origins", in the reader's language.</summary>
		public static string FilterOriginAll(LanguageCode lang) => lang == LanguageCode.It ? "Tutte le Origini" : "All Origins";
		//	"Base" is the platform content (SRD text or RealmForge text), as on the card badges
		public static string FilterOnlyBase(LanguageCode lang) => lang == LanguageCode.It ? "Solo Base" : "Base Only";

		///	<summary>The text "Homebrew Only", in the reader's language.</summary>
		public static string FilterOnlyHomebrew(LanguageCode lang) => lang == LanguageCode.It ? "Solo Homebrew" : "Homebrew Only";
		#endregion

		#region Feats Compendium

		///	<summary>The title "Feats", in the reader's language.</summary>
		public static string FeatsTitle(LanguageCode lang) => lang == LanguageCode.It ? "Talenti" : "Feats";

		///	<summary>
		///	The subtitle "Browse origin feats, heroic capabilities, and combat styles across the…", in the reader's
		///	language.
		///	</summary>
		public static string FeatsSubtitle(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Consulta i talenti di origine, le doti eroiche e le tecniche di combattimento del multiverso."
				: "Browse origin feats, heroic capabilities, and combat styles across the multiverse.";

		///	<summary>The loading message "Loading feats archive...", in the reader's language.</summary>
		public static string LoadingFeats(LanguageCode lang) =>
			lang == LanguageCode.It ? "Caricamento talenti in corso..." : "Loading feats archive...";

		///	<summary>The text "No feats found matching the criteria.", in the reader's language.</summary>
		public static string NoFeatsFound(LanguageCode lang) =>
			lang == LanguageCode.It ? "Nessun talento trovato per i criteri selezionati." : "No feats found matching the criteria.";

		///	<summary>The label of the button "+ ADD FEAT", in the reader's language.</summary>
		public static string BtnAddFeat(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVO TALENTO" : "+ ADD FEAT";

		///	<summary>The label of the button "SAVE FEAT", in the reader's language.</summary>
		public static string BtnSaveFeat(LanguageCode lang) => lang == LanguageCode.It ? "SALVA TALENTO" : "SAVE FEAT";

		///	<summary>The text "ADD NEW FEAT", in the reader's language.</summary>
		public static string ModalTitleAddFeat(LanguageCode lang) => lang == LanguageCode.It ? "AGGIUNGI NUOVO TALENTO" : "ADD NEW FEAT";

		///	<summary>The label "Search Feat", in the reader's language.</summary>
		public static string LabelSearchFeat(LanguageCode lang) => lang == LanguageCode.It ? "Cerca Talento" : "Search Feat";

		///	<summary>The placeholder "Search feat by name or description...", in the reader's language.</summary>
		public static string PlaceholderSearchFeats(LanguageCode lang) =>
			lang == LanguageCode.It ? "Cerca talento per nome o descrizione..." : "Search feat by name or description...";

		///	<summary>The label "Feat Category", in the reader's language.</summary>
		public static string LabelFeatCategory(LanguageCode lang) => lang == LanguageCode.It ? "Categoria Talento" : "Feat Category";

		///	<summary>The label "Category:", in the reader's language.</summary>
		public static string LabelCategory(LanguageCode lang) => lang == LanguageCode.It ? "Categoria:" : "Category:";

		///	<summary>The text "All", in the reader's language.</summary>
		public static string FilterCategoryAll(LanguageCode lang) => lang == LanguageCode.It ? "Tutti" : "All";

		///	<summary>The label "Prerequisite:", in the reader's language.</summary>
		public static string LabelPrerequisite(LanguageCode lang) => lang == LanguageCode.It ? "Prerequisito:" : "Prerequisite:";

		///	<summary>The placeholder "e.g. Level 4+, Strength 13+", in the reader's language.</summary>
		public static string PlaceholderPrerequisite(LanguageCode lang) => lang == LanguageCode.It ? "Es. Livello 4+, Forza 13+" : "e.g. Level 4+, Strength 13+";

		///	<summary>The label "Minimum level", in the reader's language.</summary>
		public static string LabelMinimumLevel(LanguageCode lang) => lang == LanguageCode.It ? "Livello minimo" : "Minimum level";

		///	<summary>The label "Minimum score", in the reader's language.</summary>
		public static string LabelMinimumScore(LanguageCode lang) => lang == LanguageCode.It ? "Punteggio minimo" : "Minimum score";

		///	<summary>The label "Feature / Training", in the reader's language.</summary>
		public static string LabelRequiredFeature(LanguageCode lang) => lang == LanguageCode.It ? "Privilegio / Addestramento" : "Feature / Training";

		///	<summary>The label "Abilities (any one of)", in the reader's language.</summary>
		public static string LabelAnyOfAbilities(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristiche (almeno una)" : "Abilities (any one of)";

		///	<summary>The label "Preview:", in the reader's language.</summary>
		public static string LabelPreview(LanguageCode lang) => lang == LanguageCode.It ? "Anteprima:" : "Preview:";

		///	<summary>The label "Other prerequisite (free text)", in the reader's language.</summary>
		public static string LabelPrerequisiteNote(LanguageCode lang) => lang == LanguageCode.It ? "Altro prerequisito (testo libero)" : "Other prerequisite (free text)";

		///	<summary>The placeholder "e.g. Elfo o Mezzelfo (Italian)", in the reader's language.</summary>
		public static string PlaceholderPrerequisiteNoteIt(LanguageCode lang) => lang == LanguageCode.It ? "Es. Elfo o Mezzelfo" : "e.g. Elfo o Mezzelfo (Italian)";

		///	<summary>The placeholder "e.g. Elf or Half-Elf", in the reader's language.</summary>
		public static string PlaceholderPrerequisiteNoteEn(LanguageCode lang) => lang == LanguageCode.It ? "Es. Elf or Half-Elf (inglese)" : "e.g. Elf or Half-Elf";

		///	<summary>The placeholder "e.g. Skilled, Alert, Lucky...", in the reader's language.</summary>
		public static string PlaceholderFeatNameIt(LanguageCode lang) => lang == LanguageCode.It ? "Es. Abile, Allerta, Fortunato..." : "e.g. Skilled, Alert, Lucky...";

		///	<summary>The placeholder "e.g. Skilled, Alert, Lucky...", in the reader's language.</summary>
		public static string PlaceholderFeatNameEn(LanguageCode lang) => lang == LanguageCode.It ? "Es. Skilled, Alert, Lucky..." : "e.g. Skilled, Alert, Lucky...";

		///	<summary>
		///	The warning "Are you sure you want to delete the feat '{featName}'? You can restore it…", with featName,
		///	in the reader's language.
		///	</summary>
		public static string DeleteFeatWarning(LanguageCode lang, string featName) =>
			lang == LanguageCode.It
				? $"Sei sicuro di voler eliminare il talento '{featName}'? Potrai recuperarlo dal cestino per 3 giorni."
				: $"Are you sure you want to delete the feat '{featName}'? You can restore it from the bin for 3 days.";

		///	<summary>The error "Failed to delete feat.", in the reader's language.</summary>
		public static string ErrDeleteFeat(LanguageCode lang) => lang == LanguageCode.It ? "Errore durante l'eliminazione del talento." : "Failed to delete feat.";

		///	<summary>The name of each feat category, in the reader's language.</summary>
		public static string FormatFeatCategory(FeatCategory cat, LanguageCode lang) => (cat, lang) switch
		{
			(FeatCategory.Origin, LanguageCode.It) => "Origine",
			(FeatCategory.Origin, _) => "Origin",
			(FeatCategory.General, LanguageCode.It) => "Generale",
			(FeatCategory.General, _) => "General",
			(FeatCategory.FightingStyle, LanguageCode.It) => "Stile di Combattimento",
			(FeatCategory.FightingStyle, _) => "Fighting Style",
			(FeatCategory.EpicBoon, LanguageCode.It) => "Dono Epico",
			(FeatCategory.EpicBoon, _) => "Epic Boon",
			_ => cat.ToString()
		};
		#endregion

		#region Spells Compendium

		///	<summary>The title "Spells", in the reader's language.</summary>
		public static string SpellsTitle(LanguageCode lang) => lang == LanguageCode.It ? "Incantesimi" : "Spells";

		///	<summary>
		///	The subtitle "Cantrips and spells of 1st to 9th level, with class spell lists.", in the reader's
		///	language.
		///	</summary>
		public static string SpellsSubtitle(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Trucchetti e incantesimi dal 1° al 9° livello, con liste per classe."
				: "Cantrips and spells of 1st to 9th level, with class spell lists.";

		///	<summary>The loading message "Consulting the spellbooks...", in the reader's language.</summary>
		public static string LoadingSpells(LanguageCode lang) =>
			lang == LanguageCode.It ? "Consultazione dei grimori..." : "Consulting the spellbooks...";

		///	<summary>The text "No spells match the filters.", in the reader's language.</summary>
		public static string NoSpellsFound(LanguageCode lang) =>
			lang == LanguageCode.It ? "Nessun incantesimo corrisponde ai filtri." : "No spells match the filters.";

		///	<summary>The label "Search spell", in the reader's language.</summary>
		public static string LabelSearchSpell(LanguageCode lang) => lang == LanguageCode.It ? "Cerca incantesimo" : "Search spell";

		///	<summary>The placeholder "e.g. Fireball, healing...", in the reader's language.</summary>
		public static string PlaceholderSearchSpells(LanguageCode lang) => lang == LanguageCode.It ? "Es. Palla di Fuoco, guarigione..." : "e.g. Fireball, healing...";

		///	<summary>The label "Level", in the reader's language.</summary>
		public static string LabelSpellLevel(LanguageCode lang) => lang == LanguageCode.It ? "Livello" : "Level";

		///	<summary>The label "School", in the reader's language.</summary>
		public static string LabelSpellSchool(LanguageCode lang) => lang == LanguageCode.It ? "Scuola" : "School";

		///	<summary>The label "Class", in the reader's language.</summary>
		public static string LabelSpellClass(LanguageCode lang) => lang == LanguageCode.It ? "Classe" : "Class";

		///	<summary>The text "All levels", in the reader's language.</summary>
		public static string FilterAllLevels(LanguageCode lang) => lang == LanguageCode.It ? "Tutti i livelli" : "All levels";

		///	<summary>The text "All schools", in the reader's language.</summary>
		public static string FilterAllSchools(LanguageCode lang) => lang == LanguageCode.It ? "Tutte le scuole" : "All schools";

		///	<summary>The text "All classes", in the reader's language.</summary>
		public static string FilterAllClasses(LanguageCode lang) => lang == LanguageCode.It ? "Tutte le classi" : "All classes";

		///	<summary>The label "Ritual", in the reader's language.</summary>
		public static string LabelRitual(LanguageCode lang) => lang == LanguageCode.It ? "Rituale" : "Ritual";

		///	<summary>The label "Concentration", in the reader's language.</summary>
		public static string LabelConcentration(LanguageCode lang) => lang == LanguageCode.It ? "Concentrazione" : "Concentration";

		///	<summary>The label "Casting time", in the reader's language.</summary>
		public static string LabelCastingTime(LanguageCode lang) => lang == LanguageCode.It ? "Tempo di lancio" : "Casting time";

		///	<summary>The label "Range", in the reader's language.</summary>
		public static string LabelRange(LanguageCode lang) => lang == LanguageCode.It ? "Gittata" : "Range";

		///	<summary>The label "Components", in the reader's language.</summary>
		public static string LabelComponents(LanguageCode lang) => lang == LanguageCode.It ? "Componenti" : "Components";

		///	<summary>The label "Duration", in the reader's language.</summary>
		public static string LabelDuration(LanguageCode lang) => lang == LanguageCode.It ? "Durata" : "Duration";

		///	<summary>The label "Material component", in the reader's language.</summary>
		public static string LabelMaterialComponent(LanguageCode lang) => lang == LanguageCode.It ? "Componente materiale" : "Material component";

		///	<summary>The label "At higher levels", in the reader's language.</summary>
		public static string LabelHigherLevels(LanguageCode lang) => lang == LanguageCode.It ? "Ai livelli superiori" : "At higher levels";

		///	<summary>The label "Spell lists", in the reader's language.</summary>
		public static string LabelSpellLists(LanguageCode lang) => lang == LanguageCode.It ? "Liste degli incantesimi" : "Spell lists";

		///	<summary>How many spells, singular or plural, in the reader's language.</summary>
		public static string SpellCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 incantesimo" : $"{count} incantesimi")
			: (count == 1 ? "1 spell" : $"{count} spells");

		///	<summary>The label of the button "+ ADD SPELL", in the reader's language.</summary>
		public static string BtnAddSpell(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVO INCANTESIMO" : "+ ADD SPELL";

		///	<summary>The label of the button "SAVE SPELL", in the reader's language.</summary>
		public static string BtnSaveSpell(LanguageCode lang) => lang == LanguageCode.It ? "SALVA INCANTESIMO" : "SAVE SPELL";

		///	<summary>The text "ADD NEW SPELL", in the reader's language.</summary>
		public static string ModalTitleAddSpell(LanguageCode lang) => lang == LanguageCode.It ? "AGGIUNGI NUOVO INCANTESIMO" : "ADD NEW SPELL";

		///	<summary>The placeholder "e.g. Dardo di Brina", in the reader's language.</summary>
		public static string PlaceholderSpellNameIt(LanguageCode lang) => lang == LanguageCode.It ? "Es. Dardo di Brina" : "e.g. Dardo di Brina";

		///	<summary>The placeholder "e.g. Frost Dart", in the reader's language.</summary>
		public static string PlaceholderSpellNameEn(LanguageCode lang) => lang == LanguageCode.It ? "Es. Frost Dart" : "e.g. Frost Dart";

		///	<summary>
		///	The placeholder "1 azione" when field == LanguageCode.It, else "1 action", with field, in the reader's
		///	language.
		///	</summary>
		public static string PlaceholderCastingTime(LanguageCode lang, LanguageCode field) => field == LanguageCode.It ? "1 azione" : "1 action";

		///	<summary>
		///	The placeholder "18 metri" when field == LanguageCode.It, else "60 feet", with field, in the reader's
		///	language.
		///	</summary>
		public static string PlaceholderRange(LanguageCode lang, LanguageCode field) => field == LanguageCode.It ? "18 metri" : "60 feet";

		///	<summary>
		///	The placeholder "Concentrazione, fino a 1 minuto" when field == LanguageCode.It, else "Concentration, up
		///	to 1 minute", with field, in the reader's language.
		///	</summary>
		public static string PlaceholderDuration(LanguageCode lang, LanguageCode field) => field == LanguageCode.It ? "Concentrazione, fino a 1 minuto" : "Concentration, up to 1 minute";

		///	<summary>
		///	The error "Fill in casting time, range and duration in both languages.", in the reader's language.
		///	</summary>
		public static string ErrSpellStats(LanguageCode lang) => lang == LanguageCode.It
			? "Compila tempo di lancio, gittata e durata in entrambe le lingue."
			: "Fill in casting time, range and duration in both languages.";

		///	<summary>
		///	The warning "Do you want to delete the spell “{spellName}”? You can restore it from the…", with
		///	spellName, in the reader's language.
		///	</summary>
		public static string DeleteSpellWarning(LanguageCode lang, string spellName) =>
			lang == LanguageCode.It
				? $"Vuoi eliminare l'incantesimo \"{spellName}\"? Potrai recuperarlo dal cestino per 3 giorni."
				: $"Do you want to delete the spell \"{spellName}\"? You can restore it from the bin for 3 days.";

		///	<summary>The error "Failed to delete spell.", in the reader's language.</summary>
		public static string ErrDeleteSpell(LanguageCode lang) => lang == LanguageCode.It ? "Errore durante l'eliminazione dell'incantesimo." : "Failed to delete spell.";
		#endregion

		#region Equipment Compendium

		///	<summary>The title "Equipment", in the reader's language.</summary>
		public static string EquipmentTitle(LanguageCode lang) => lang == LanguageCode.It ? "Equipaggiamento" : "Equipment";

		///	<summary>
		///	The subtitle "Weapons, armor, tools, adventuring gear, mounts and vehicles.", in the reader's language.
		///	</summary>
		public static string EquipmentSubtitle(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Armi, armature, strumenti, equipaggiamento d'avventura, cavalcature e veicoli."
				: "Weapons, armor, tools, adventuring gear, mounts and vehicles.";

		///	<summary>The loading message "Taking stock of the armory...", in the reader's language.</summary>
		public static string LoadingEquipment(LanguageCode lang) =>
			lang == LanguageCode.It ? "Inventario dell'armeria..." : "Taking stock of the armory...";

		///	<summary>The text "No items match the filters.", in the reader's language.</summary>
		public static string NoEquipmentFound(LanguageCode lang) =>
			lang == LanguageCode.It ? "Nessun oggetto corrisponde ai filtri." : "No items match the filters.";

		///	<summary>The label of the button "Expand all", in the reader's language.</summary>
		public static string BtnExpandAll(LanguageCode lang) => lang == LanguageCode.It ? "Espandi tutto" : "Expand all";

		///	<summary>The label of the button "Collapse all", in the reader's language.</summary>
		public static string BtnCollapseAll(LanguageCode lang) => lang == LanguageCode.It ? "Riduci tutto" : "Collapse all";

		///	<summary>The label "Search item", in the reader's language.</summary>
		public static string LabelSearchEquipment(LanguageCode lang) => lang == LanguageCode.It ? "Cerca oggetto" : "Search item";

		///	<summary>The placeholder "e.g. longsword, rope, lute...", in the reader's language.</summary>
		public static string PlaceholderSearchEquipment(LanguageCode lang) => lang == LanguageCode.It ? "Es. spada lunga, corda, liuto..." : "e.g. longsword, rope, lute...";

		///	<summary>The label "Category", in the reader's language.</summary>
		public static string LabelEquipmentCategory(LanguageCode lang) => lang == LanguageCode.It ? "Categoria" : "Category";

		///	<summary>The text "All categories", in the reader's language.</summary>
		public static string FilterAllCategories(LanguageCode lang) => lang == LanguageCode.It ? "Tutte le categorie" : "All categories";

		///	<summary>The label "Weapon kind", in the reader's language.</summary>
		public static string LabelWeaponKind(LanguageCode lang) => lang == LanguageCode.It ? "Tipo di arma" : "Weapon kind";

		///	<summary>The text "All weapons", in the reader's language.</summary>
		public static string FilterAllWeapons(LanguageCode lang) => lang == LanguageCode.It ? "Tutte le armi" : "All weapons";

		///	<summary>The label "Armor kind", in the reader's language.</summary>
		public static string LabelArmorKind(LanguageCode lang) => lang == LanguageCode.It ? "Tipo di armatura" : "Armor kind";

		///	<summary>The text "All armor", in the reader's language.</summary>
		public static string FilterAllArmor(LanguageCode lang) => lang == LanguageCode.It ? "Tutte le armature" : "All armor";

		///	<summary>The label "Tool kind", in the reader's language.</summary>
		public static string LabelToolKind(LanguageCode lang) => lang == LanguageCode.It ? "Tipo di strumento" : "Tool kind";

		///	<summary>The text "All tools", in the reader's language.</summary>
		public static string FilterAllTools(LanguageCode lang) => lang == LanguageCode.It ? "Tutti gli strumenti" : "All tools";

		///	<summary>The label "Mastery", in the reader's language.</summary>
		public static string LabelMastery(LanguageCode lang) => lang == LanguageCode.It ? "Padronanza" : "Mastery";

		///	<summary>The text "Any mastery", in the reader's language.</summary>
		public static string FilterAnyMastery(LanguageCode lang) => lang == LanguageCode.It ? "Qualsiasi padronanza" : "Any mastery";

		///	<summary>How many items, singular or plural, in the reader's language.</summary>
		public static string EquipmentCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 oggetto" : $"{count} oggetti")
			: (count == 1 ? "1 item" : $"{count} items");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string ColName(LanguageCode lang) => lang == LanguageCode.It ? "Nome" : "Name";

		///	<summary>The text "Damage", in the reader's language.</summary>
		public static string ColDamage(LanguageCode lang) => lang == LanguageCode.It ? "Danni" : "Damage";

		///	<summary>The text "Properties", in the reader's language.</summary>
		public static string ColProperties(LanguageCode lang) => lang == LanguageCode.It ? "Proprietà" : "Properties";

		///	<summary>The text "Weight", in the reader's language.</summary>
		public static string ColWeight(LanguageCode lang) => lang == LanguageCode.It ? "Peso" : "Weight";

		///	<summary>The text "Cost", in the reader's language.</summary>
		public static string ColCost(LanguageCode lang) => lang == LanguageCode.It ? "Costo" : "Cost";

		///	<summary>The text "Armor Class (AC)", in the reader's language.</summary>
		public static string ColArmorClass(LanguageCode lang) => lang == LanguageCode.It ? "Classe Armatura (CA)" : "Armor Class (AC)";

		///	<summary>The text "Strength", in the reader's language.</summary>
		public static string ColStrength(LanguageCode lang) => lang == LanguageCode.It ? "Forza" : "Strength";

		///	<summary>The text "Stealth", in the reader's language.</summary>
		public static string ColStealth(LanguageCode lang) => lang == LanguageCode.It ? "Furtività" : "Stealth";

		///	<summary>The text "Disadvantage", in the reader's language.</summary>
		public static string StealthDisadvantage(LanguageCode lang) => lang == LanguageCode.It ? "Svantaggio" : "Disadvantage";

		///	<summary>The text "Str {score}", with score, in the reader's language.</summary>
		public static string StrengthRequirement(int score, LanguageCode lang) => lang == LanguageCode.It ? $"For {score}" : $"Str {score}";

		///	<summary>The text "Ability", in the reader's language.</summary>
		public static string ColAbility(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristica" : "Ability";

		///	<summary>The text "Amount", in the reader's language.</summary>
		public static string ColQuantity(LanguageCode lang) => lang == LanguageCode.It ? "Quantità" : "Amount";

		///	<summary>The text "Speed", in the reader's language.</summary>
		public static string ColSpeed(LanguageCode lang) => lang == LanguageCode.It ? "Velocità" : "Speed";

		///	<summary>The text "Carrying capacity", in the reader's language.</summary>
		public static string ColCapacity(LanguageCode lang) => lang == LanguageCode.It ? "Capacità di trasporto" : "Carrying capacity";

		///	<summary>The text "Kind", in the reader's language.</summary>
		public static string ColKind(LanguageCode lang) => lang == LanguageCode.It ? "Tipo" : "Kind";

		///	<summary>The label of the button "Weapon properties", in the reader's language.</summary>
		public static string BtnWeaponRules(LanguageCode lang) => lang == LanguageCode.It ? "Proprietà delle armi" : "Weapon properties";

		///	<summary>The title "Weapon properties", in the reader's language.</summary>
		public static string WeaponRulesTitle(LanguageCode lang) => lang == LanguageCode.It ? "Proprietà delle armi" : "Weapon properties";

		///	<summary>The title "Mastery properties (2024)", in the reader's language.</summary>
		public static string MasteryRulesTitle(LanguageCode lang) => lang == LanguageCode.It ? "Proprietà di padronanza (2024)" : "Mastery properties (2024)";

		///	<summary>
		///	The introduction "They work only with the Weapon Mastery feature (or a feat) that unlocks that…", in the
		///	reader's language.
		///	</summary>
		public static string MasteryRulesIntro(LanguageCode lang) => lang == LanguageCode.It
			? "Si usano solo con il privilegio Padronanza nelle armi (o un talento) che sblocca quell'arma."
			: "They work only with the Weapon Mastery feature (or a feat) that unlocks that weapon.";

		///	<summary>The label of the button "+ ADD ITEM", in the reader's language.</summary>
		public static string BtnAddEquipment(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVO OGGETTO" : "+ ADD ITEM";

		///	<summary>The label of the button "SAVE ITEM", in the reader's language.</summary>
		public static string BtnSaveEquipment(LanguageCode lang) => lang == LanguageCode.It ? "SALVA OGGETTO" : "SAVE ITEM";

		///	<summary>The text "ADD NEW ITEM", in the reader's language.</summary>
		public static string ModalTitleAddEquipment(LanguageCode lang) => lang == LanguageCode.It ? "AGGIUNGI NUOVO OGGETTO" : "ADD NEW ITEM";

		///	<summary>The placeholder "e.g. Lama del Tramonto", in the reader's language.</summary>
		public static string PlaceholderEquipmentNameIt(LanguageCode lang) => lang == LanguageCode.It ? "Es. Lama del Tramonto" : "e.g. Lama del Tramonto";

		///	<summary>The placeholder "e.g. Dusk Blade", in the reader's language.</summary>
		public static string PlaceholderEquipmentNameEn(LanguageCode lang) => lang == LanguageCode.It ? "Es. Dusk Blade" : "e.g. Dusk Blade";

		///	<summary>The label "Cost", in the reader's language.</summary>
		public static string LabelCostAmount(LanguageCode lang) => lang == LanguageCode.It ? "Costo" : "Cost";

		///	<summary>The label "Coin", in the reader's language.</summary>
		public static string LabelCoin(LanguageCode lang) => lang == LanguageCode.It ? "Moneta" : "Coin";

		///	<summary>The name of each value of copperValue, in the reader's language.</summary>
		public static string CoinName(int copperValue, LanguageCode lang) => (copperValue, lang == LanguageCode.It) switch
		{
			(100, true) => "mo (oro)",
			(10, true) => "ma (argento)",
			(1, true) => "mr (rame)",
			(100, false) => "GP (gold)",
			(10, false) => "SP (silver)",
			_ => "CP (copper)"
		};

		///	<summary>The label "Weight (lb.)", in the reader's language.</summary>
		public static string LabelWeightUnit(LanguageCode lang) => lang == LanguageCode.It ? "Peso (kg)" : "Weight (lb.)";

		///	<summary>The label "Damage dice", in the reader's language.</summary>
		public static string LabelDamageDice(LanguageCode lang) => lang == LanguageCode.It ? "Dadi di danno" : "Damage dice";

		///	<summary>The label "Damage type", in the reader's language.</summary>
		public static string LabelDamageType(LanguageCode lang) => lang == LanguageCode.It ? "Tipo di danno" : "Damage type";

		///	<summary>The label "Two-handed damage", in the reader's language.</summary>
		public static string LabelVersatileDice(LanguageCode lang) => lang == LanguageCode.It ? "Danni a due mani" : "Two-handed damage";

		///	<summary>The label "Normal range (ft.)", in the reader's language.</summary>
		public static string LabelNormalRange(LanguageCode lang) => lang == LanguageCode.It ? "Gittata normale (m)" : "Normal range (ft.)";

		///	<summary>The label "Long range (ft.)", in the reader's language.</summary>
		public static string LabelLongRange(LanguageCode lang) => lang == LanguageCode.It ? "Gittata lunga (m)" : "Long range (ft.)";

		///	<summary>The label "Base AC (or shield bonus)", in the reader's language.</summary>
		public static string LabelBaseArmorClass(LanguageCode lang) => lang == LanguageCode.It ? "CA base (o bonus dello scudo)" : "Base AC (or shield bonus)";

		///	<summary>The label "Adds Dexterity", in the reader's language.</summary>
		public static string LabelAddsDexterity(LanguageCode lang) => lang == LanguageCode.It ? "Somma la Destrezza" : "Adds Dexterity";

		///	<summary>The label "Dexterity cap", in the reader's language.</summary>
		public static string LabelMaxDexterity(LanguageCode lang) => lang == LanguageCode.It ? "Massimo di Destrezza" : "Dexterity cap";

		///	<summary>The label "Strength requirement", in the reader's language.</summary>
		public static string LabelStrengthRequirement(LanguageCode lang) => lang == LanguageCode.It ? "Forza richiesta" : "Strength requirement";

		///	<summary>The label "Speed (ft.)", in the reader's language.</summary>
		public static string LabelSpeedFeet(LanguageCode lang) => lang == LanguageCode.It ? "Velocità (m)" : "Speed (ft.)";

		///	<summary>The label "Carrying capacity (lb.)", in the reader's language.</summary>
		public static string LabelCapacityUnit(LanguageCode lang) => lang == LanguageCode.It ? "Capacità di trasporto (kg)" : "Carrying capacity (lb.)";

		///	<summary>The label "Speed (mph)", in the reader's language.</summary>
		public static string LabelShipSpeed(LanguageCode lang) => lang == LanguageCode.It ? "Velocità (km/h)" : "Speed (mph)";

		///	<summary>The text "None", in the reader's language.</summary>
		public static string OptionNone(LanguageCode lang) => lang == LanguageCode.It ? "Nessuno" : "None";

		///	<summary>The text "Any", in the reader's language.</summary>
		public static string OptionAny(LanguageCode lang) => lang == LanguageCode.It ? "Qualsiasi" : "Any";

		///	<summary>The label "None", in the reader's language.</summary>
		public static string LabelNone(LanguageCode lang) => lang == LanguageCode.It ? "Nessuna" : "None";

		///	<summary>
		///	The error "Check the statistics: a weapon needs damage dice (e.g. 1d8) and a damage…", in the reader's
		///	language.
		///	</summary>
		public static string ErrEquipmentStats(LanguageCode lang) => lang == LanguageCode.It
			? "Controlla le statistiche: un'arma ha bisogno di dadi di danno (es. 1d8) e tipo di danno, le armi a distanza o da lancio di una gittata, un'armatura della sua CA."
			: "Check the statistics: a weapon needs damage dice (e.g. 1d8) and a damage type, ranged or thrown weapons a range, armor its AC.";

		///	<summary>
		///	The warning "Do you want to delete the item “{name}”? You can restore it from the bin for…", with name,
		///	in the reader's language.
		///	</summary>
		public static string DeleteEquipmentWarning(LanguageCode lang, string name) =>
			lang == LanguageCode.It
				? $"Vuoi eliminare l'oggetto \"{name}\"? Potrai recuperarlo dal cestino per 3 giorni."
				: $"Do you want to delete the item \"{name}\"? You can restore it from the bin for 3 days.";

		///	<summary>The error "Failed to delete item.", in the reader's language.</summary>
		public static string ErrDeleteEquipment(LanguageCode lang) => lang == LanguageCode.It ? "Errore durante l'eliminazione dell'oggetto." : "Failed to delete item.";
		#endregion

		#region Classes Compendium

		///	<summary>The title "Classes", in the reader's language.</summary>
		public static string ClassesTitle(LanguageCode lang) => lang == LanguageCode.It ? "Classi" : "Classes";

		///	<summary>
		///	The subtitle "Classes with their level-by-level features, progression table and subclasses.", in the
		///	reader's language.
		///	</summary>
		public static string ClassesSubtitle(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Le classi con i privilegi livello per livello, la tabella di progressione e le sottoclassi."
				: "Classes with their level-by-level features, progression table and subclasses.";

		///	<summary>The loading message "Gathering the adventurers...", in the reader's language.</summary>
		public static string LoadingClasses(LanguageCode lang) =>
			lang == LanguageCode.It ? "Radunando gli avventurieri..." : "Gathering the adventurers...";

		///	<summary>The text "No classes match the filters.", in the reader's language.</summary>
		public static string NoClassesFound(LanguageCode lang) =>
			lang == LanguageCode.It ? "Nessuna classe corrisponde ai filtri." : "No classes match the filters.";

		///	<summary>The label "Search class", in the reader's language.</summary>
		public static string LabelSearchClass(LanguageCode lang) => lang == LanguageCode.It ? "Cerca classe" : "Search class";

		///	<summary>The placeholder "e.g. Wizard, Berserker...", in the reader's language.</summary>
		public static string PlaceholderSearchClasses(LanguageCode lang) => lang == LanguageCode.It ? "Es. Mago, Berserker..." : "e.g. Wizard, Berserker...";

		///	<summary>The label "Spellcasting", in the reader's language.</summary>
		public static string LabelSpellcasting(LanguageCode lang) => lang == LanguageCode.It ? "Incantesimi" : "Spellcasting";

		///	<summary>The label "Spellcasting ability", in the reader's language.</summary>
		public static string LabelSpellcastingAbility(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristica da incantatore" : "Spellcasting ability";

		///	<summary>The text "All", in the reader's language.</summary>
		public static string FilterAllCasters(LanguageCode lang) => lang == LanguageCode.It ? "Tutte" : "All";

		///	<summary>How many classes, singular or plural, in the reader's language.</summary>
		public static string ClassCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 classe" : $"{count} classi")
			: (count == 1 ? "1 class" : $"{count} classes");

		///	<summary>How many subclasses, singular or plural, in the reader's language.</summary>
		public static string SubclassCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 sottoclasse" : $"{count} sottoclassi")
			: (count == 1 ? "1 subclass" : $"{count} subclasses");

		///	<summary>The label "Hit Die", in the reader's language.</summary>
		public static string LabelHitDie(LanguageCode lang) => lang == LanguageCode.It ? "Dado Vita" : "Hit Die";

		///	<summary>The text "d{hitDie} per level", with hitDie, in the reader's language.</summary>
		public static string FormatHitDie(int hitDie, LanguageCode lang) => lang == LanguageCode.It ? $"d{hitDie} per livello" : $"d{hitDie} per level";

		///	<summary>The label "Hit points", in the reader's language.</summary>
		public static string LabelHitPoints(LanguageCode lang) => lang == LanguageCode.It ? "Punti ferita" : "Hit points";

		//	1st level: max die + Con; later levels: average (rounded up) or a roll
		public static string FormatHitPoints(int hitDie, LanguageCode lang) => lang == LanguageCode.It
			? $"{hitDie} + mod. Costituzione al 1° livello; poi 1d{hitDie} (o {hitDie / 2 + 1}) + mod. Costituzione per livello"
			: $"{hitDie} + Con modifier at 1st level; then 1d{hitDie} (or {hitDie / 2 + 1}) + Con modifier per level";

		///	<summary>The label "Primary ability", in the reader's language.</summary>
		public static string LabelPrimaryAbility(LanguageCode lang) => lang == LanguageCode.It ? "Caratteristica primaria" : "Primary ability";

		///	<summary>The label "Saving throws", in the reader's language.</summary>
		public static string LabelSaves(LanguageCode lang) => lang == LanguageCode.It ? "Tiri salvezza" : "Saving throws";

		///	<summary>The label "Skills", in the reader's language.</summary>
		public static string LabelSkills(LanguageCode lang) => lang == LanguageCode.It ? "Abilità" : "Skills";

		///	<summary>The text "any skills", in the reader's language.</summary>
		public static string AnySkills(LanguageCode lang) => lang == LanguageCode.It ? "qualsiasi abilità" : "any skills";

		///	<summary>
		///	The text "Choose {count} from {options}", with count and options, in the reader's language.
		///	</summary>
		public static string FormatSkillChoice(int count, string options, LanguageCode lang) => lang == LanguageCode.It
			? $"{count} a scelta tra {options}"
			: $"Choose {count} from {options}";

		///	<summary>The label "Armor", in the reader's language.</summary>
		public static string LabelArmor(LanguageCode lang) => lang == LanguageCode.It ? "Armature" : "Armor";

		///	<summary>The label "Weapons", in the reader's language.</summary>
		public static string LabelWeapons(LanguageCode lang) => lang == LanguageCode.It ? "Armi" : "Weapons";

		///	<summary>The label "Tools", in the reader's language.</summary>
		public static string LabelTools(LanguageCode lang) => lang == LanguageCode.It ? "Strumenti" : "Tools";

		///	<summary>The label "Starting equipment", in the reader's language.</summary>
		public static string LabelStartingEquipment(LanguageCode lang) => lang == LanguageCode.It ? "Equipaggiamento iniziale" : "Starting equipment";

		///	<summary>The label "Subclass", in the reader's language.</summary>
		public static string LabelSubclass(LanguageCode lang) => lang == LanguageCode.It ? "Sottoclasse" : "Subclass";

		///	<summary>The label "Subclasses", in the reader's language.</summary>
		public static string LabelSubclasses(LanguageCode lang) => lang == LanguageCode.It ? "Sottoclassi" : "Subclasses";

		///	<summary>The label "Subclasses", in the reader's language.</summary>
		public static string LabelSubclassesShort(LanguageCode lang) => lang == LanguageCode.It ? "Sottoclassi" : "Subclasses";

		///	<summary>The title "Subclass family name", in the reader's language.</summary>
		public static string LabelSubclassTitle(LanguageCode lang) => lang == LanguageCode.It ? "Nome delle sottoclassi" : "Subclass family name";

		///	<summary>The label "Subclass at", in the reader's language.</summary>
		public static string LabelSubclassLevel(LanguageCode lang) => lang == LanguageCode.It ? "Sottoclasse al" : "Subclass at";

		///	<summary>The label "Skills to choose", in the reader's language.</summary>
		public static string LabelSkillCount(LanguageCode lang) => lang == LanguageCode.It ? "Abilità a scelta" : "Skills to choose";

		///	<summary>The label "Skill options (none = any)", in the reader's language.</summary>
		public static string LabelSkillOptions(LanguageCode lang) => lang == LanguageCode.It ? "Abilità tra cui scegliere (nessuna = tutte)" : "Skill options (none = any)";

		///	<summary>The label "Progression table (Markdown)", in the reader's language.</summary>
		public static string LabelProgressionTable(LanguageCode lang) => lang == LanguageCode.It ? "Tabella di progressione (Markdown)" : "Progression table (Markdown)";

		///	<summary>The label "Class", in the reader's language.</summary>
		public static string LabelParentClass(LanguageCode lang) => lang == LanguageCode.It ? "Classe" : "Class";

		///	<summary>The label "Level", in the reader's language.</summary>
		public static string LabelLevel(LanguageCode lang) => lang == LanguageCode.It ? "Livello" : "Level";

		///	<summary>The text "Level {level}", with level, in the reader's language.</summary>
		public static string FormatClassLevel(int level, LanguageCode lang) => lang == LanguageCode.It ? $"{level}° livello" : $"Level {level}";

		///	<summary>The text "Lv {level}", with level, in the reader's language.</summary>
		public static string FormatClassLevelShort(int level, LanguageCode lang) => lang == LanguageCode.It ? $"{level}°" : $"Lv {level}";

		///	<summary>The text "Overview", in the reader's language.</summary>
		public static string TabClassOverview(LanguageCode lang) => lang == LanguageCode.It ? "Panoramica" : "Overview";

		///	<summary>The text "Table", in the reader's language.</summary>
		public static string TabClassTable(LanguageCode lang) => lang == LanguageCode.It ? "Tabella" : "Table";

		///	<summary>The text "Features", in the reader's language.</summary>
		public static string TabClassFeatures(LanguageCode lang) => lang == LanguageCode.It ? "Privilegi" : "Features";

		///	<summary>The text "No progression table.", in the reader's language.</summary>
		public static string NoProgressionTable(LanguageCode lang) => lang == LanguageCode.It ? "Nessuna tabella di progressione." : "No progression table.";

		///	<summary>The text "No subclasses available.", in the reader's language.</summary>
		public static string NoSubclasses(LanguageCode lang) => lang == LanguageCode.It ? "Nessuna sottoclasse disponibile." : "No subclasses available.";

		///	<summary>The label "Features", in the reader's language.</summary>
		public static string LabelClassFeatures(LanguageCode lang) => lang == LanguageCode.It ? "Privilegi" : "Features";

		///	<summary>The label of the button "+ Feature", in the reader's language.</summary>
		public static string BtnAddFeature(LanguageCode lang) => lang == LanguageCode.It ? "+ Privilegio" : "+ Feature";

		///	<summary>The text "No features.", in the reader's language.</summary>
		public static string NoFeaturesYet(LanguageCode lang) => lang == LanguageCode.It ? "Nessun privilegio." : "No features.";

		///	<summary>The text "Move up", in the reader's language.</summary>
		public static string MoveUp(LanguageCode lang) => lang == LanguageCode.It ? "Sposta su" : "Move up";

		///	<summary>The text "Move down", in the reader's language.</summary>
		public static string MoveDown(LanguageCode lang) => lang == LanguageCode.It ? "Sposta giù" : "Move down";

		///	<summary>The placeholder "Name (Italian)", in the reader's language.</summary>
		public static string PlaceholderFeatureNameIt(LanguageCode lang) => lang == LanguageCode.It ? "Nome (italiano)" : "Name (Italian)";

		///	<summary>The placeholder "Name (English)", in the reader's language.</summary>
		public static string PlaceholderFeatureNameEn(LanguageCode lang) => lang == LanguageCode.It ? "Nome (inglese)" : "Name (English)";

		///	<summary>The label of the button "+ ADD CLASS", in the reader's language.</summary>
		public static string BtnAddClass(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVA CLASSE" : "+ ADD CLASS";

		///	<summary>The label of the button "+ ADD SUBCLASS", in the reader's language.</summary>
		public static string BtnAddSubclass(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVA SOTTOCLASSE" : "+ ADD SUBCLASS";

		///	<summary>The label of the button "SAVE CLASS", in the reader's language.</summary>
		public static string BtnSaveClass(LanguageCode lang) => lang == LanguageCode.It ? "SALVA CLASSE" : "SAVE CLASS";

		///	<summary>The label of the button "SAVE SUBCLASS", in the reader's language.</summary>
		public static string BtnSaveSubclass(LanguageCode lang) => lang == LanguageCode.It ? "SALVA SOTTOCLASSE" : "SAVE SUBCLASS";

		///	<summary>The text "FORGE NEW CLASS", in the reader's language.</summary>
		public static string ModalTitleAddClass(LanguageCode lang) => lang == LanguageCode.It ? "FORGIA NUOVA CLASSE" : "FORGE NEW CLASS";

		///	<summary>The text "FORGE NEW SUBCLASS", in the reader's language.</summary>
		public static string ModalTitleAddSubclass(LanguageCode lang) => lang == LanguageCode.It ? "FORGIA NUOVA SOTTOCLASSE" : "FORGE NEW SUBCLASS";

		///	<summary>
		///	The error "Every feature needs a name in Italian and in English.", in the reader's language.
		///	</summary>
		public static string ErrFeatureNames(LanguageCode lang) => lang == LanguageCode.It
			? "Ogni privilegio deve avere un nome in italiano e in inglese."
			: "Every feature needs a name in Italian and in English.";

		///	<summary>The error "Failed to delete.", in the reader's language.</summary>
		public static string ErrDeleteClass(LanguageCode lang) => lang == LanguageCode.It ? "Errore durante l'eliminazione." : "Failed to delete.";

		///	<summary>The warning before deleting a class or a subclass, in the reader's language.</summary>
		public static string DeleteClassWarning(LanguageCode lang, string name, bool isSubclass) => (lang == LanguageCode.It, isSubclass) switch
		{
			(true, true) => $"Vuoi eliminare la sottoclasse \"{name}\" e i suoi privilegi? Potrai recuperarla dal cestino per 3 giorni.",
			(true, false) => $"Vuoi eliminare la classe \"{name}\", con i suoi privilegi e le sue sottoclassi? Potrai recuperarla dal cestino per 3 giorni.",
			(false, true) => $"Do you want to delete the subclass \"{name}\" and its features? You can restore it from the bin for 3 days.",
			_ => $"Do you want to delete the class \"{name}\", with its features and subclasses? You can restore it from the bin for 3 days."
		};
		#endregion

		#region Rules Glossary

		///	<summary>The title "Rules Glossary", in the reader's language.</summary>
		public static string RulesTitle(LanguageCode lang) => lang == LanguageCode.It ? "Glossario delle regole" : "Rules Glossary";

		///	<summary>The text "Glossary", in the reader's language.</summary>
		public static string NavRules(LanguageCode lang) => lang == LanguageCode.It ? "Glossario" : "Glossary";

		///	<summary>
		///	The subtitle "Conditions, actions, areas of effect and game terms. Underlined terms in the…", in the
		///	reader's language.
		///	</summary>
		public static string RulesSubtitle(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Condizioni, azioni, aree di effetto e termini di gioco. Nei testi del compendio i termini sottolineati rimandano qui."
				: "Conditions, actions, areas of effect and game terms. Underlined terms in the compendium texts lead here.";

		///	<summary>The loading message "Opening the glossary...", in the reader's language.</summary>
		public static string LoadingRules(LanguageCode lang) => lang == LanguageCode.It ? "Consultazione del glossario..." : "Opening the glossary...";

		///	<summary>The text "No terms match the filters.", in the reader's language.</summary>
		public static string NoRulesFound(LanguageCode lang) =>
			lang == LanguageCode.It ? "Nessun termine corrisponde ai filtri." : "No terms match the filters.";

		///	<summary>The label "Search a term", in the reader's language.</summary>
		public static string LabelSearchRules(LanguageCode lang) => lang == LanguageCode.It ? "Cerca un termine" : "Search a term";

		///	<summary>The placeholder "e.g. prone, bonus action, cover...", in the reader's language.</summary>
		public static string PlaceholderSearchRules(LanguageCode lang) => lang == LanguageCode.It ? "Es. prono, azione bonus, copertura..." : "e.g. prone, bonus action, cover...";

		///	<summary>The label "Kind of term", in the reader's language.</summary>
		public static string LabelRuleCategory(LanguageCode lang) => lang == LanguageCode.It ? "Tipo di termine" : "Kind of term";

		///	<summary>The text "All terms", in the reader's language.</summary>
		public static string FilterAllRuleCategories(LanguageCode lang) => lang == LanguageCode.It ? "Tutti i termini" : "All terms";

		///	<summary>The text "See also", in the reader's language.</summary>
		public static string SectionSeeAlso(LanguageCode lang) => lang == LanguageCode.It ? "Vedi anche" : "See also";

		///	<summary>How many glossary entries, singular or plural, in the reader's language.</summary>
		public static string RulesCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 termine" : $"{count} termini")
			: (count == 1 ? "1 term" : $"{count} terms");

		//	Tag of an entry, as in "Prono [Condizione]"
		public static string RuleCategoryName(RuleCategory category, LanguageCode lang) => (category, lang) switch
		{
			(RuleCategory.Condition, LanguageCode.It) => "Condizione",
			(RuleCategory.Action, LanguageCode.It) => "Azione",
			(RuleCategory.AreaOfEffect, LanguageCode.It) => "Area di effetto",
			(RuleCategory.Attitude, LanguageCode.It) => "Atteggiamento",
			(RuleCategory.Hazard, LanguageCode.It) => "Pericolo",
			(RuleCategory.Rule, LanguageCode.It) => "Regola",
			(RuleCategory.AreaOfEffect, _) => "Area of Effect",
			_ => category.ToString()
		};

		//	Heading of a group of entries
		public static string RuleCategoryGroup(RuleCategory category, LanguageCode lang) => (category, lang) switch
		{
			(RuleCategory.Condition, LanguageCode.It) => "Condizioni",
			(RuleCategory.Action, LanguageCode.It) => "Azioni",
			(RuleCategory.AreaOfEffect, LanguageCode.It) => "Aree di effetto",
			(RuleCategory.Attitude, LanguageCode.It) => "Atteggiamenti",
			(RuleCategory.Hazard, LanguageCode.It) => "Pericoli",
			(RuleCategory.Rule, LanguageCode.It) => "Regole e termini di gioco",
			(RuleCategory.Condition, _) => "Conditions",
			(RuleCategory.Action, _) => "Actions",
			(RuleCategory.AreaOfEffect, _) => "Areas of Effect",
			(RuleCategory.Attitude, _) => "Attitudes",
			(RuleCategory.Hazard, _) => "Hazards",
			_ => "Rules and Game Terms"
		};
		#endregion

		#region Species Compendium

		///	<summary>The title "Species", in the reader's language.</summary>
		public static string SpeciesTitle(LanguageCode lang) => lang == LanguageCode.It ? "Specie" : "Species";

		///	<summary>
		///	The subtitle "Archive of registered species for your tabletop sessions", in the reader's language.
		///	</summary>
		public static string SpeciesSubtitle(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Archivio delle specie registrate per le tue sessioni"
				: "Archive of registered species for your tabletop sessions";

		///	<summary>The loading message "Consulting the archives...", in the reader's language.</summary>
		public static string LoadingArchives(LanguageCode lang) =>
			lang == LanguageCode.It ? "Consultazione degli archivi..." : "Consulting the archives...";

		///	<summary>The label "Search species", in the reader's language.</summary>
		public static string LabelSearchSpecies(LanguageCode lang) => lang == LanguageCode.It ? "Cerca specie" : "Search species";

		///	<summary>The placeholder "e.g. Elf, Dwarf...", in the reader's language.</summary>
		public static string PlaceholderSearchSpecies(LanguageCode lang) => lang == LanguageCode.It ? "Es. Elfo, Nano..." : "e.g. Elf, Dwarf...";

		///	<summary>The text "No species match your search.", in the reader's language.</summary>
		public static string NoSpeciesMatch(LanguageCode lang) => lang == LanguageCode.It
			? "Nessuna specie corrisponde alla ricerca."
			: "No species match your search.";

		///	<summary>
		///	The text "No species registered in the compendium for the selected language.", in the reader's language.
		///	</summary>
		public static string NoSpeciesFound(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Nessuna specie registrata nel compendio per la lingua selezionata."
				: "No species registered in the compendium for the selected language.";

		///	<summary>The label of the button "+ NEW SPECIES", in the reader's language.</summary>
		public static string BtnAddSpecies(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVA SPECIE" : "+ NEW SPECIES";

		///	<summary>The label of the button "FORGE SPECIES", in the reader's language.</summary>
		public static string BtnSave(LanguageCode lang) => lang == LanguageCode.It ? "FORGIA SPECIE" : "FORGE SPECIES";

		///	<summary>The text "FORGE NEW SPECIES", in the reader's language.</summary>
		public static string ModalTitleAddSpecies(LanguageCode lang) => lang == LanguageCode.It ? "FORGIA NUOVA SPECIE" : "FORGE NEW SPECIES";

		///	<summary>The label "Creature Type", in the reader's language.</summary>
		public static string LabelCreatureType(LanguageCode lang) => lang == LanguageCode.It ? "Tipo di Creatura" : "Creature Type";

		///	<summary>The label "Available Sizes", in the reader's language.</summary>
		public static string LabelSizes(LanguageCode lang) => lang == LanguageCode.It ? "Taglie Disponibili" : "Available Sizes";

		///	<summary>The label "Base Speed", in the reader's language.</summary>
		public static string LabelSpeed(LanguageCode lang) => lang == LanguageCode.It ? "Velocità Base" : "Base Speed";

		///	<summary>The text "Size", in the reader's language.</summary>
		public static string MetaSize(LanguageCode lang) => lang == LanguageCode.It ? "Taglia" : "Size";

		///	<summary>The text "Speed", in the reader's language.</summary>
		public static string MetaSpeed(LanguageCode lang) => lang == LanguageCode.It ? "Velocità" : "Speed";

		///	<summary>The placeholder "E.g., Nano delle Colline...", in the reader's language.</summary>
		public static string PlaceholderNameIt(LanguageCode lang) => lang == LanguageCode.It ? "Es. Nano delle Colline..." : "E.g., Nano delle Colline...";

		///	<summary>The placeholder "E.g., Hill Dwarf...", in the reader's language.</summary>
		public static string PlaceholderNameEn(LanguageCode lang) => lang == LanguageCode.It ? "Es. Hill Dwarf..." : "E.g., Hill Dwarf...";

		///	<summary>
		///	The warning "Are you sure you want to delete the species '{speciesName}'? You can restore…", with
		///	speciesName, in the reader's language.
		///	</summary>
		public static string DeleteSpeciesWarning(LanguageCode lang, string speciesName) =>
			lang == LanguageCode.It
				? $"Sei sicuro di voler eliminare la specie '{speciesName}'? Potrai recuperarla dal cestino per 3 giorni."
				: $"Are you sure you want to delete the species '{speciesName}'? You can restore it from the bin for 3 days.";

		///	<summary>The label "Subspecies / Lineage:", in the reader's language.</summary>
		public static string LabelSelectSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "Sottospecie / Lignaggio:" : "Subspecies / Lineage:";

		///	<summary>The text "Base Species", in the reader's language.</summary>
		public static string OptionBaseSpeciesOnly(LanguageCode lang) => lang == LanguageCode.It ? "Specie Base" : "Base Species";

		///	<summary>The text "Species", in the reader's language.</summary>
		public static string BadgeSourceBase(LanguageCode lang) => lang == LanguageCode.It ? "Specie" : "Species";

		///	<summary>The text "Subspecies", in the reader's language.</summary>
		public static string BadgeSourceSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "Sottospecie" : "Subspecies";

		///	<summary>The text "Species Traits", in the reader's language.</summary>
		public static string SectionBaseTraits(LanguageCode lang) => lang == LanguageCode.It ? "Tratti della Specie" : "Species Traits";

		///	<summary>The text "Subspecies &amp; Lineages", in the reader's language.</summary>
		public static string SectionSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "Sottospecie e Lignaggi" : "Subspecies & Lineages";

		///	<summary>The text "{count} Traits", with count, in the reader's language.</summary>
		public static string BadgeTraitsCount(int count, LanguageCode lang) => lang == LanguageCode.It ? $"{count} Tratti" : $"{count} Traits";

		///	<summary>The text "{count} Subspecies", with count, in the reader's language.</summary>
		public static string BadgeSubspeciesCount(int count, LanguageCode lang) => lang == LanguageCode.It ? $"{count} Sottospecie" : $"{count} Subspecies";

		///	<summary>The name of each creature type, in the reader's language.</summary>
		public static string FormatCreatureType(CreatureType type, LanguageCode lang) => (type, lang) switch
		{
			(CreatureType.Humanoid, LanguageCode.It) => "Umanoide",
			(CreatureType.Beast, LanguageCode.It) => "Bestia",
			(CreatureType.Fey, LanguageCode.It) => "Folletto",
			(CreatureType.Fiend, LanguageCode.It) => "Immondo",
			(CreatureType.Celestial, LanguageCode.It) => "Celestiale",
			(CreatureType.Undead, LanguageCode.It) => "Non Morto",
			(CreatureType.Construct, LanguageCode.It) => "Costrutto",
			(CreatureType.Dragon, LanguageCode.It) => "Drago",
			(CreatureType.Elemental, LanguageCode.It) => "Elementale",
			(CreatureType.Monstrosity, LanguageCode.It) => "Mostruosità",
			(CreatureType.Aberration, LanguageCode.It) => "Aberrazione",
			(CreatureType.Giant, LanguageCode.It) => "Gigante",
			(CreatureType.Ooze, LanguageCode.It) => "Melma",
			(CreatureType.Plant, LanguageCode.It) => "Vegetale",
			_ => type.ToString()
		};

		///	<summary>The name of each creature size, singular, in the reader's language.</summary>
		public static string FormatSizeSingle(CreatureSize size, LanguageCode lang) => (size, lang) switch
		{
			(CreatureSize.Tiny, LanguageCode.It) => "Minuscola",
			(CreatureSize.Small, LanguageCode.It) => "Piccola",
			(CreatureSize.Medium, LanguageCode.It) => "Media",
			(CreatureSize.Large, LanguageCode.It) => "Grande",
			(CreatureSize.Huge, LanguageCode.It) => "Enorme",
			(CreatureSize.Gargantuan, LanguageCode.It) => "Mastodontica",
			_ => size.ToString()
		};

		///	<summary>The sizes a species allows ("Small or Medium"), in the reader's language.</summary>
		public static string FormatSizes(IEnumerable<CreatureSize>? sizes, LanguageCode lang)
		{
			if (sizes == null || !sizes.Any())
			{
				return "-";
			}

			var localizedSizes = sizes.Select(s => FormatSizeSingle(s, lang));
			var separator = lang == LanguageCode.It ? " o " : " or ";
			return string.Join(separator, localizedSizes);
		}

		///	<summary>A speed in feet, or in metres in Italian.</summary>
		public static string FormatSpeed(int speedInFeet, LanguageCode lang)
		{
			if (lang == LanguageCode.It)
			{
				double meters = (speedInFeet / 5.0) * 1.5;
				return $"{meters:0.#} m";
			}

			return $"{speedInFeet} ft.";
		}
		#endregion

		#region Subspecies Compendium

		///	<summary>The title "Subspecies &amp; Lineages", in the reader's language.</summary>
		public static string SubspeciesTitle(LanguageCode lang) => lang == LanguageCode.It ? "Sottospecie e Lignaggi" : "Subspecies & Lineages";

		///	<summary>
		///	The subtitle "Manage regional variants and lineages derived from the parent species.", in the reader's
		///	language.
		///	</summary>
		public static string SubspeciesSubtitle(LanguageCode lang) => lang == LanguageCode.It
			? "Gestisci le varianti regionali e i lignaggi derivati dalla specie madre."
			: "Manage regional variants and lineages derived from the parent species.";

		///	<summary>The label of the button "Manage Subspecies", in the reader's language.</summary>
		public static string BtnManageSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "Gestisci Sottospecie" : "Manage Subspecies";

		///	<summary>The label of the button "BACK TO SPECIES", in the reader's language.</summary>
		public static string BtnBackToSpecies(LanguageCode lang) => lang == LanguageCode.It ? "TORNA ALLA SPECIE" : "BACK TO SPECIES";

		///	<summary>The text "No subspecies found. Forge the first variant!", in the reader's language.</summary>
		public static string NoSubspeciesFound(LanguageCode lang) => lang == LanguageCode.It
			? "Nessuna sottospecie trovata. Forgia la prima variante!"
			: "No subspecies found. Forge the first variant!";

		///	<summary>The label of the button "+ NEW SUBSPECIES", in the reader's language.</summary>
		public static string BtnAddSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "+ NUOVA SOTTOSPECIE" : "+ NEW SUBSPECIES";

		///	<summary>The text "FORGE SUBSPECIES", in the reader's language.</summary>
		public static string ModalTitleAddSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "FORGIA SOTTOSPECIE" : "FORGE SUBSPECIES";

		///	<summary>The text "EDIT SUBSPECIES", in the reader's language.</summary>
		public static string ModalTitleEditSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "MODIFICA SOTTOSPECIE" : "EDIT SUBSPECIES";

		///	<summary>The label of the button "SAVE SUBSPECIES", in the reader's language.</summary>
		public static string BtnSaveSubspecies(LanguageCode lang) => lang == LanguageCode.It ? "SALVA SOTTOSPECIE" : "SAVE SUBSPECIES";

		///	<summary>The label "Speed Override (Optional)", in the reader's language.</summary>
		public static string LabelSpeedOverride(LanguageCode lang) => lang == LanguageCode.It ? "Override Velocità (Opzionale)" : "Speed Override (Optional)";

		///	<summary>
		///	The warning "Are you sure you want to delete the subspecies '{name}'? You can restore it…", with name, in
		///	the reader's language.
		///	</summary>
		public static string DeleteSubspeciesWarning(LanguageCode lang, string name) => lang == LanguageCode.It
			? $"Sei sicuro di voler eliminare la sottospecie '{name}'? Potrai recuperarla dal cestino per 3 giorni."
			: $"Are you sure you want to delete the subspecies '{name}'? You can restore it from the bin for 3 days.";

		///	<summary>The text "Inherited from Species", in the reader's language.</summary>
		public static string InheritedFromParent(LanguageCode lang) => lang == LanguageCode.It ? "Ereditato dalla Specie" : "Inherited from Species";
		#endregion

		#region Error Pages (404)

		///	<summary>The message when it is not found "ROUTE LOST", in the reader's language.</summary>
		public static string NotFoundTitle(LanguageCode lang) =>
			lang == LanguageCode.It ? "ROTTA SMARRITA" : "ROUTE LOST";

		///	<summary>
		///	The message when it is not found "The path you are seeking leads to no hall in this forge.", in the
		///	reader's language.
		///	</summary>
		public static string NotFoundSubtitle(LanguageCode lang) =>
			lang == LanguageCode.It
				? "Il sentiero che stai cercando non conduce ad alcuna sala di questa forgia."
				: "The path you are seeking leads to no hall in this forge.";

		///	<summary>The message when it is not found "RETURN TO DASHBOARD", in the reader's language.</summary>
		public static string NotFoundBackHome(LanguageCode lang) =>
			lang == LanguageCode.It ? "RITORNA ALLA DASHBOARD" : "RETURN TO DASHBOARD";
		#endregion
	}
}