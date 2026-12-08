using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the tutorial campaign and of its guide.</summary>
	public static partial class UiText
	{
		public sealed record TutorialStepText(string? Tab, string Selector, string Title, string Text, string? Try = null);

		public static string TutorialBadge(LanguageCode lang) => T(lang, "Tutorial", "Tutorial");
		public static string TutorialOfferKicker(LanguageCode lang) => T(lang, "Nuovo su RealmForge?", "New to RealmForge?");
		public static string TutorialOfferTitle(LanguageCode lang) => T(lang, "Prova la campagna tutorial", "Try the tutorial campaign");
		public static string TutorialOfferText(LanguageCode lang) => T(lang,
			"Una campagna già pronta, solo tua, dove fai il master: una cripta con goblin, un enigma, un negozio, sessioni e orologi. Una guida ti mostra ogni strumento; quello che fai resta nella tua copia.",
			"A ready-made campaign, yours alone, where you are the master: a crypt with goblins, a riddle, a shop, sessions and clocks. A guide shows you every tool; what you do stays in your copy.");
		public static string TutorialStart(LanguageCode lang) => T(lang, "Inizia il tutorial", "Start the tutorial");
		public static string TutorialShowAgain(LanguageCode lang) => T(lang, "Mostra di nuovo la campagna tutorial", "Show the tutorial campaign again");
		public static string TutorialBannerText(LanguageCode lang) => T(lang,
			"Questa campagna è solo tua: nessuno può entrarci e puoi provare ogni strumento da master senza rompere nulla.",
			"This campaign is yours alone: nobody can join and you can try every master's tool without breaking anything.");
		public static string TutorialGuide(LanguageCode lang) => T(lang, "Guida", "Guide");
		public static string TutorialRestart(LanguageCode lang) => T(lang, "Ricomincia da capo", "Start over");
		public static string TutorialRestartWarning(LanguageCode lang) => T(lang,
			"La campagna tutorial torna com'era all'inizio: quello che hai cambiato in questa copia va perso (i tuoi personaggi restano tuoi).",
			"The tutorial campaign goes back to how it started: what you changed in this copy is lost (your characters stay yours).");
		public static string TutorialHide(LanguageCode lang) => T(lang, "Nascondi la campagna", "Hide the campaign");
		public static string TutorialKeep(LanguageCode lang) => T(lang, "La tengo ancora", "Keep it for now");
		public static string TutorialDone(LanguageCode lang) => T(lang,
			"Hai finito la guida! Puoi tenere la campagna tutorial per fare altre prove o nasconderla: dalla lista delle campagne potrai sempre farla ricomparire.",
			"You finished the guide! Keep the tutorial campaign for more tries or hide it: from the list of campaigns you can always bring it back.");
		public static string TourStep(int step, int of, LanguageCode lang) => T(lang, $"Passo {step} di {of}", $"Step {step} of {of}");
		public static string TourBack(LanguageCode lang) => T(lang, "Indietro", "Back");
		public static string TourNext(LanguageCode lang) => T(lang, "Avanti", "Next");
		public static string TourFinish(LanguageCode lang) => T(lang, "Fine", "Finish");

		private static string TourTabSelector(string name) => $"[data-test=campaign-tab-{name.ToLowerInvariant()}]";

		public static List<TutorialStepText> TutorialSteps(LanguageCode lang) =>
		[
			new("Overview", "[data-test=tutorial-banner]",
				T(lang, "Benvenuto nella tua campagna", "Welcome to your campaign"),
				T(lang, "Sei il master della Cripta di Valdombra. Questa copia è solo tua: prova tutto, al massimo ricominci da capo.",
					"You are the master of the Crypt of Valdombra. This copy is yours alone: try everything, at worst you start over.")),
			new("Overview", "[data-test=campaign-tabs]",
				T(lang, "Le schede della campagna", "The tabs of the campaign"),
				T(lang, "Ogni scheda è uno strumento del master: sessioni, personaggi, incontri, mappe, handout, negozi, tesoro e altro. La guida le apre una alla volta.",
					"Each tab is a master's tool: sessions, characters, encounters, maps, handouts, shops, treasure and more. The guide opens them one by one.")),
			new("Sessions", TourTabSelector("Sessions"),
				T(lang, "Sessioni", "Sessions"),
				T(lang, "La sessione 1 è già giocata e ha il suo resoconto; la 2 è in programma con il piano per i giocatori e le note solo per te. Puoi esportare il diario di una sessione e aprire il calendario.",
					"Session 1 is already played and has its recap; session 2 is planned, with the plan for the players and the notes for you alone. You can export a session's log and open the calendar."),
				T(lang, "Apri la sessione 2 con la matita e scrivi qualcosa nel piano.", "Open session 2 with the pencil and write something in the plan.")),
			new("Characters", TourTabSelector("Characters"),
				T(lang, "Personaggi", "Characters"),
				T(lang, "Qui arrivano i personaggi del gruppo: porta uno dei tuoi o creane uno nuovo scegliendo questa campagna nella creazione.",
					"The party's characters come here: bring one of yours or create a new one picking this campaign in character creation.")),
			new("Encounters", TourTabSelector("Encounters"),
				T(lang, "Incontri", "Encounters"),
				T(lang, "«Agguato nella cripta» è pronto: due goblin e uno scheletro nascosto. Vedi la difficoltà rispetto al gruppo e lo avvii sulla mappa.",
					"\"Ambush in the crypt\" is ready: two goblins and a hidden skeleton. You see its difficulty for the party and start it on the map.")),
			new("Map", TourTabSelector("Map"),
				T(lang, "Mappe", "Maps"),
				T(lang, "La cripta ha una porta chiusa a chiave, uno scrigno sull'altare, i goblin tra le colonne e uno scheletro che i giocatori non vedono.",
					"The crypt has a locked door, a chest on the altar, goblins among the pillars and a skeleton the players cannot see.")),
			new("Handouts", TourTabSelector("Handouts"),
				T(lang, "Handout ed enigmi", "Handouts and riddles"),
				T(lang, "«Una lettera strappata» contiene un enigma: quando i giocatori rispondono giusto, la porta della cripta si apre da sola.",
					"\"A torn letter\" holds a riddle: when the players answer right, the crypt door opens by itself."),
				T(lang, "Rivelala ai giocatori; la risposta è «luna».", "Reveal it to the players; the answer is \"moon\".")),
			new("Shops", TourTabSelector("Shops"),
				T(lang, "Negozi", "Shops"),
				T(lang, "La bottega di Mastro Orsolo è aperta: i giocatori comprano con le monete dei loro personaggi e gli oggetti finiscono nell'inventario.",
					"Master Orsolo's shop is open: the players buy with their characters' coins and the items land in the inventory.")),
			new("Treasure", TourTabSelector("Treasure"),
				T(lang, "Tesoro del gruppo", "Party treasure"),
				T(lang, "Il forziere comune: monete e oggetti da identificare e dividere tra i personaggi.",
					"The shared chest: coins and items to identify and share out among the characters.")),
			new("Progress", TourTabSelector("Progress"),
				T(lang, "Orologi e fazioni", "Clocks and factions"),
				T(lang, "L'orologio del rituale avanza verso la catastrofe; la Guardia di Valdombra è amichevole e i suoi negozi fanno prezzi migliori.",
					"The ritual's clock moves towards disaster; the Valdombra Watch is friendly and its shops give better prices."),
				T(lang, "Riempi un segmento dell'orologio.", "Fill a segment of the clock.")),
			new("Content", TourTabSelector("Content"),
				T(lang, "Contenuti Homebrew", "Homebrew content"),
				T(lang, "Le specie, classi, tabelle e regole create da te o dalla comunità si attivano qui, anche come raccolta che sostituisce i contenuti base.",
					"Species, classes, tables and rules made by you or the community are switched on here, also as a collection that replaces the Base content.")),
			new("Notes", TourTabSelector("Notes"),
				T(lang, "Note e diario", "Notes and journal"),
				T(lang, "Note private, note per i master e il diario condiviso con il gruppo.", "Private notes, notes for the masters and the journal shared with the party.")),
			new("Lore", TourTabSelector("Lore"),
				T(lang, "Manuale della campagna", "Campaign manual"),
				T(lang, "Scrivi il manuale della tua ambientazione con Lorebinder, con i blocchi dei mostri presi dal compendio.",
					"Write your setting's manual with Lorebinder, with monster blocks taken from the compendium.")),
			new("Vault", TourTabSelector("Vault"),
				T(lang, "Vault di Obsidian", "Obsidian vault"),
				T(lang, "Carica le tue note di Obsidian in un .zip: collegamenti e proprietà restano navigabili.", "Upload your Obsidian notes as a .zip: links and properties stay navigable.")),
			new("Audio", TourTabSelector("Audio"),
				T(lang, "Audio", "Audio"),
				T(lang, "Musiche, ambienti ed effetti da far suonare a tutto il tavolo.", "Music, ambiences and effects to play for the whole table.")),
			new("Members", TourTabSelector("Members"),
				T(lang, "Giocatori", "Players"),
				T(lang, "In una campagna vera qui inviti i giocatori per email o con un link. Nel tutorial sei da solo.",
					"In a real campaign you invite players here by e-mail or with a link. In the tutorial you are on your own.")),
			new("Overview", "[data-test=campaign-open-dice]",
				T(lang, "Dadi", "Dice"),
				T(lang, "Il registro dei tiri della campagna: tutti vedono gli stessi risultati, i master possono tirare dietro lo schermo.",
					"The campaign's roll log: everyone sees the same results, the masters can roll behind the screen.")),
			new("Overview", "[data-test=campaign-open-vtt]",
				T(lang, "Il tavolo virtuale", "The virtual tabletop"),
				T(lang, "Qui si gioca: mappa, gettoni, nebbia, luci, combattimento a turni, attacchi e incantesimi con i calcoli fatti per te.",
					"This is where you play: map, tokens, fog, lights, turn-based combat, attacks and spells with the maths done for you."),
				T(lang, "Apri il tavolo, avvia «Agguato nella cripta», sposta un goblin e prova ad aprire la porta.",
					"Open the table, start \"Ambush in the crypt\", move a goblin and try to open the door."))
		];
	}
}
