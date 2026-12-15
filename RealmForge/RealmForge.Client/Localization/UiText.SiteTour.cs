using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the guided tour of the whole site (started from the Home) and of the card that offers it.</summary>
	public static partial class UiText
	{
		public static string SiteTourKicker(LanguageCode lang) => T(lang, "Sei nuovo?", "New here?");
		public static string SiteTourTitle(LanguageCode lang) => T(lang, "Sei nuovo? Esplora Realm Forge", "New here? Explore Realm Forge");
		public static string SiteTourOfferText(LanguageCode lang) => T(lang,
			"RealmForge è un compendio completo di D&D 5e (2014 e 2024), un creatore di personaggi passo per passo, dadi 3D sempre a portata di mano, contenuti Homebrew tuoi e un tavolo virtuale per le campagne: tutto gratis, in italiano e in inglese. Una guida ti porta a vedere ogni angolo del sito in pochi minuti.",
			"RealmForge is a complete D&D 5e compendium (2014 and 2024), a step-by-step character creator, 3D dice always at hand, your own Homebrew content and a virtual tabletop for campaigns: all free, in Italian and English. A guide takes you through every corner of the site in a few minutes.");
		public static string SiteTourStart(LanguageCode lang) => T(lang, "Esplora il sito", "Start the site tour");
		public static string SiteTourStartCampaignTutorial(LanguageCode lang) => T(lang, "Avvia il Tutorial Campagna", "Start the Campaign Tutorial");
		public static string SiteTourSignIn(LanguageCode lang) => T(lang, "Accedi per forgiare", "Sign in to forge");

		//	The steps keyed as in SiteTourPlan; Try is the hint "try it", when there is one
		public sealed record SiteTourText(string Title, string Text, string? Try = null);

		public static SiteTourText SiteTourStepText(string key, LanguageCode lang) => key switch
		{
			"welcome" => new(
				T(lang, "Benvenuto in RealmForge", "Welcome to RealmForge"),
				T(lang, "Questa è la Home: una presentazione di quello che trovi e delle regole della casa. Questa guida attraversa le pagine principali del sito, in ordine, e si apre da sola ognuna; per il tavolo virtuale e le campagne c'è una guida a parte, nel Tutorial Campagna, che ti aspetta alla fine. Puoi chiudere con la **X** e riprendere quando vuoi dal pulsante in fondo alla Home.",
					"This is the Home: an introduction to what you will find and to the house rules. This guide crosses the main pages of the site, in order, opening each one by itself; the virtual tabletop and the campaigns have a guide of their own, in the Campaign Tutorial, waiting at the end. You can close with the **X** and take it up again whenever you like from the button at the bottom of the Home.")),
			"menu" => new(
				T(lang, "Il menu laterale", "The side menu"),
				T(lang, "A sinistra (su telefono dal pulsante in alto) trovi le pagine principali: **Dashboard**, **Cerca**, **Personaggi**, **Il mio Homebrew**, **Strumenti** e **Campagne**; sotto, il **Glossario** e il **Compendio**. Con il pulsante in alto lo comprimi alle sole icone.",
					"On the left (on a phone, from the button at the top) are the main pages: **Dashboard**, **Search**, **Characters**, **My Homebrew**, **Tools** and **Campaigns**; below, the **Glossary** and the **Compendium**. The button at the top folds it to icons only.")),
			"pins" => new(
				T(lang, "Pagine fissate", "Pinned pages"),
				T(lang, "**Fissa** aggiunge la pagina che stai guardando al menu laterale, sotto **Fissati**: una lista del compendio, un personaggio, una campagna. Al massimo dodici pagine, ricordate in questo browser; con la **X** accanto alla voce nel menu la togli.",
					"**Pin** adds the page you are looking at to the side menu, under **Pinned**: a list of the compendium, a character, a campaign. At most twelve pages, remembered in this browser; the **X** next to the entry in the menu takes it away."),
				T(lang, "Apri una pagina del Compendio e premi **Fissa**.", "Open a page of the Compendium and press **Pin**.")),
			"language" => new(
				T(lang, "Italiano e inglese al volo", "Italian and English at once"),
				T(lang, "Il selettore della lingua cambia subito tutto il sito, senza ricaricare: testi, nomi del compendio e regole. Le voci hanno sempre le due traduzioni, quindi puoi passare dall'una all'altra senza perdere nulla.",
					"The language selector switches the whole site at once, without reloading: texts, compendium names and rules. Every entry has both translations, so you can go from one to the other without losing anything."),
				T(lang, "Scegli l'altra lingua e torna indietro.", "Pick the other language and come back.")),
			"search" => new(
				T(lang, "La ricerca globale", "Global search"),
				T(lang, "**Cerca** (nel menu) apre una ricerca unica su incantesimi, mostri, oggetti, classi, specie, talenti e regole, in italiano o in inglese. Scrivi almeno due lettere; le schede sotto la barra filtrano per tipo e, prima di scrivere, la pagina elenca le sezioni del compendio per edizione.",
					"**Search** (in the menu) opens one search over spells, monsters, items, classes, species, feats and rules, in Italian or English. Type at least two letters; the chips under the bar filter by kind and, before typing, the page lists the sections of the compendium by edition."),
				T(lang, "Scrivi «fireball» o «palla di fuoco».", "Type “fireball” or “palla di fuoco”.")),
			"search-recent" => new(
				T(lang, "Visti di recente e voce casuale", "Recently viewed and random entry"),
				T(lang, "**Visti di recente** ricorda le ultime voci aperte da qui (solo su questo browser), con **Pulisci** per svuotarla. **Voce casuale** apre una voce a caso del compendio, della categoria scelta: ottima per trovare spunti.",
					"**Recently viewed** remembers the last entries opened from here (in this browser only), with **Clear** to empty it. **Random entry** opens a random entry of the compendium, of the chosen kind: great for finding ideas."),
				T(lang, "Premi **Voce casuale**.", "Press **Random entry**.")),
			"dice-nav" => new(
				T(lang, "I dadi sempre a portata di mano", "Dice always at hand"),
				T(lang, "Sotto **Strumenti** trovi il **Vassoio dadi**: aperto a tutti, anche senza account. I tiri restano solo in questo browser; i dadi rotolano in 3D con fisica vera, e dentro una campagna gli stessi dadi condividono il risultato con il tavolo.",
					"Under **Tools** you find the **Dice tray**: open to everyone, even without an account. The rolls stay in this browser only; the dice roll in 3D with real physics, and inside a campaign the same dice share the result with the table.")),
			"dice-roll" => new(
				T(lang, "Tirare e mantenere i dadi", "Rolling and keeping the dice"),
				T(lang, "Scegli i dadi o scrivi una formula (per esempio 2d6+3) e premi **Tira**, in modo normale, con vantaggio o con svantaggio. **Mantieni i dadi** lascia selezionati i dadi per il prossimo tiro, così rilanci la stessa formula con un tocco.",
					"Pick the dice or write a formula (for example 2d6+3) and press **Roll**, normally, with advantage or with disadvantage. **Keep the dice** leaves the dice selected for the next roll, so you throw the same formula again with one tap."),
				T(lang, "Attiva **Mantieni i dadi** e tira due volte.", "Switch on **Keep the dice** and roll twice.")),
			"dice-sets" => new(
				T(lang, "Set, colori ed effetti dei dadi", "Dice sets, colours and effects"),
				T(lang, "In **Dadi 3D** (nell'account) scegli il set, filtrandoli per **Resina**, **Speciali** e **Segreti**, e il **Colore**, anche personalizzato. Alcuni set si sbloccano con i trofei; **Prova un critico** e **Prova un fallimento** mostrano l'effetto del dado su un 20 e su un 1 naturali. Le scelte restano su questo dispositivo.",
					"In **3D dice** (in the account) you pick the set, filtering them by **Resin**, **Special** and **Secret**, and the **Colour**, even a custom one. Some sets unlock with trophies; **Try a critical** and **Try a fumble** show the die's effect on a natural 20 and a natural 1. The choices stay on this device.")),
			"compendium" => new(
				T(lang, "Il Compendio, 2014 e 2024", "The Compendium, 2014 and 2024"),
				T(lang, "Qui si aprono le sezioni: **Specie**, **Background**, **Talenti**, **Incantesimi**, **Classi** (con le sottoclassi), **Equipaggiamento**, **Oggetti magici**, **Mostri**, **PNG**, **Moduli di regole** e **Tabelle casuali**; il **Glossario** delle regole è sopra. Ogni sezione ha entrambe le edizioni, con il distintivo 2014 o 2024.",
					"Here the sections open: **Species**, **Backgrounds**, **Feats**, **Spells**, **Classes** (with their subclasses), **Equipment**, **Magic items**, **Monsters**, **NPCs**, **Rule modules** and **Random tables**; the rules **Glossary** is above. Every section has both editions, marked 2014 or 2024.")),
			"spells" => new(
				T(lang, "Incantesimi e filtri", "Spells and filters"),
				T(lang, "Ogni elenco ha una ricerca rapida e filtri (per edizione, livello, classe, concentrazione, rituale…). Apri un incantesimo: sotto il nome una riga indica la voce corrispondente nell'altra edizione, per convertire personaggi e avventure tra 2014 e 2024.",
					"Every list has a quick search and filters (by edition, level, class, concentration, ritual…). Open a spell: a line under the name shows the corresponding entry in the other edition, to convert characters and adventures between 2014 and 2024."),
				T(lang, "Apri un incantesimo e cerca il link all'altra edizione.", "Open a spell and look for the link to the other edition.")),
			"classes" => new(
				T(lang, "Classi e sottoclassi", "Classes and subclasses"),
				T(lang, "Le classi con i privilegi livello per livello e le loro sottoclassi; le specie e i background hanno lo stesso schema, con ricerca e filtri per edizione.",
					"The classes with their features level by level and their subclasses; species and backgrounds follow the same layout, with search and filters by edition.")),
			"monsters" => new(
				T(lang, "Bestiario: i mostri", "Bestiary: monsters"),
				T(lang, "Statistiche pronte per gli incontri, con ricerca, edizione, taglia e un intervallo di GS (grado di sfida). Dal mostro puoi ricavare un PNG.",
					"Statblocks ready for encounters, with search, edition, size and a CR range (challenge rating). You can make an NPC out of a monster.")),
			"npcs" => new(
				T(lang, "Bestiario: i PNG", "Bestiary: NPCs"),
				T(lang, "Il registro dei PNG: ricerca, filtri e schede di personaggi non giocanti, da riusare nelle tue campagne.",
					"The NPC registry: search, filters and sheets of non-player characters, to reuse in your campaigns.")),
			"rules" => new(
				T(lang, "Glossario delle regole", "Rules Glossary"),
				T(lang, "Condizioni, azioni e regole spiegate in breve, con ricerca e raggruppamento per categoria. I termini sottolineati nei testi del sito mostrano la loro spiegazione.",
					"Conditions, actions and rules explained briefly, with search and grouping by category. The underlined terms in the site's texts show their explanation.")),
			"tables" => new(
				T(lang, "Tabelle casuali", "Random tables"),
				T(lang, "Tabelle da tirare con i dadi e, se hai un account, le tue: i risultati possono contenere dadi, come «[[1d4]] ratti», che si tirano da soli.",
					"Tables to roll with the dice and, with an account, your own: results can contain dice, like “[[1d4]] rats”, which roll by themselves.")),
			"homebrew" => new(
				T(lang, "Il mio Homebrew", "My Homebrew"),
				T(lang, "I contenuti creati da te: incantesimi, mostri, oggetti, classi e altro, anche varianti di voci del compendio (**Clona e personalizza**). **Importa** ed **Esporta tutto** spostano tutto in file JSON, per fare copie o condividere. La pagina li raggruppa per tipo e per lingua.",
					"The content you made: spells, monsters, items, classes and more, including variants of compendium entries (**Clone and customise**). **Import** and **Export everything** move it all in JSON files, to back up or share. The page groups it by kind and by language.")),
			"collections" => new(
				T(lang, "Raccolte", "Collections"),
				T(lang, "Seleziona delle voci e crea una **raccolta**: ha un link da condividere, e chi lo incolla in una campagna attiva tutti i contenuti insieme (e li toglie insieme). Perfetto per distribuire un'ambientazione. La sezione compare quando hai almeno un contenuto Homebrew.",
					"Select some entries and make a **collection**: it has a link to share, and whoever pastes it into a campaign switches all the content on together (and off together). Perfect for handing out a setting. The section shows up once you have at least one Homebrew entry.")),
			"modules" => new(
				T(lang, "Moduli di regole: il costruttore di automazioni", "Rule modules: the automation builder"),
				T(lang, "Regole della casa fatte di dati: aggiungi **effetti** (una caratteristica in più, risorse, bonus, competenze, difese) e la scheda li calcola da sola. Si scelgono quando crei un personaggio.",
					"House rules made of data: add **effects** (an extra ability, resources, bonuses, training, defences) and the sheet works them out by itself. You pick them when you create a character.")),
			"trash" => new(
				T(lang, "Il cestino", "The bin"),
				T(lang, "Quello che elimini non sparisce subito: resta nel **Cestino** per qualche giorno e lo ripristini, o lo elimini per sempre. Si raggiunge dall'account con **Apri il cestino**.",
					"What you delete does not vanish at once: it stays in the **Bin** for a few days and you can restore it, or delete it for good. It is reached from the account with **Open the bin**.")),
			"homebrew-visitor" => new(
				T(lang, "Il tuo Homebrew (serve un account)", "Your Homebrew (needs an account)"),
				T(lang, "**Il mio Homebrew** raccoglie i contenuti che crei, con le raccolte, i moduli di regole e il cestino. Per usarlo serve un account gratuito: accedi con **Accedi per forgiare** e rifai la guida per vederli.",
					"**My Homebrew** gathers the content you make, with the collections, the rule modules and the bin. It needs a free account: sign in with **Sign in to forge** and take the guide again to see them.")),
			"characters" => new(
				T(lang, "I tuoi personaggi", "Your characters"),
				T(lang, "La lista dei tuoi eroi. **Forgia un personaggio** apre la creazione guidata; **Importa** (accanto) carica un personaggio da un file JSON di RealmForge.",
					"The list of your heroes. **Forge a character** opens the guided creation; **Import** (next to it) loads a character from a RealmForge JSON file.")),
			"wizard" => new(
				T(lang, "Creazione guidata, 2014 o 2024", "Guided creation, 2014 or 2024"),
				T(lang, "Il primo passo è l'**Edizione**: cambia l'ordine delle scelte. Nel 2014 vai da Specie a Classe, Caratteristiche e Background; nel 2024 parti da Classe e Background, poi Specie e Caratteristiche. A fianco il riepilogo e la barra dei passi: puoi tornare indietro.",
					"The first step is the **Edition**: it changes the order of the choices. In 2014 you go from Species to Class, Abilities and Background; in 2024 you start from Class and Background, then Species and Abilities. Beside it, the recap and the bar of steps: you can go back.")),
			"wizard-heroes" => new(
				T(lang, "Eroi pronti", "Ready-made heroes"),
				T(lang, "**Nessuna idea? Parti da un eroe pronto**: 12 eroi pronti (sei per edizione) con tutte le scelte già fatte, che puoi cambiare in ogni passo prima di salvare.",
					"**No idea yet? Start from a ready-made hero**: 12 ready heroes (six per edition) with every choice already made, which you can change in any step before saving.")),
			"wizard-import" => new(
				T(lang, "Importa da D&D Beyond", "Import from D&D Beyond"),
				T(lang, "**Hai già un personaggio? Importalo**: con **Scegli il PDF** carichi la scheda esportata da D&D Beyond (fino a 10 MB). Il wizard si apre già compilato, sul riepilogo, con in evidenza le parti da controllare e quelle non importate.",
					"**Already have a character? Import it**: with **Choose the PDF** you upload the sheet exported from D&D Beyond (up to 10 MB). The wizard opens filled in, on the summary, with the parts to check and the ones not imported highlighted.")),
			"wizard-assistant" => new(
				T(lang, "L'assistente nel browser", "The in-browser assistant"),
				T(lang, "Nel passo **Background** l'**Assistente del passato** ti aiuta con la storia del personaggio: parte con un assistente semplice, e con WebGPU puoi scaricare (una volta) un modello che gira nel tuo browser, senza account né limiti.",
					"In the **Background** step the **Backstory assistant** helps with the character's story: it starts as a simple assistant, and with WebGPU you can download (once) a model that runs in your browser, with no account and no limits.")),
			"sheet" => new(
				T(lang, "La scheda interattiva", "The interactive sheet"),
				T(lang, "Ogni personaggio ha una scheda che calcola da sola: punti ferita, risorse, incantesimi, attacchi. Il pulsante **Sali di livello** apre il livello successivo, e puoi scegliere un'altra classe per il **multiclasse**; **PDF** scarica la scheda da stampare.",
					"Each character has a sheet that works things out by itself: hit points, resources, spells, attacks. The **Level up** button opens the next level, and you can pick another class to **multiclass**; **PDF** downloads the sheet to print.")),
			"characters-visitor" => new(
				T(lang, "Personaggi (serve un account)", "Characters (needs an account)"),
				T(lang, "**Personaggi** è dove forgi e gestisci i tuoi eroi: creazione guidata, eroi pronti, import da D&D Beyond, scheda interattiva, livelli, multiclasse e PDF. Serve un account gratuito: con **Accedi per forgiare** puoi iniziare, e rifare questa guida per vedere ogni passo.",
					"**Characters** is where you forge and manage your heroes: guided creation, ready-made heroes, D&D Beyond import, interactive sheet, levels, multiclassing and PDF. It needs a free account: with **Sign in to forge** you can start, and take this guide again to see every step.")),
			"trophies" => new(
				T(lang, "I trofei e i dadi sbloccabili", "Trophies and unlockable dice"),
				T(lang, "La bacheca dei **Trofei**: trenta traguardi, dai primi tiri ai più nascosti, e ognuno sblocca un dado per i set 3D. Dai filtri vedi quelli ottenuti e quelli ancora sigillati.",
					"The **Achievements** board: thirty milestones, from the first rolls to the most hidden, and each one unlocks a die for the 3D sets. The filters show the ones earned and the ones still sealed.")),
			"offline" => new(
				T(lang, "Schede leggibili offline", "Sheets readable offline"),
				T(lang, "RealmForge si può installare come app (PWA) dal browser: i file dell'app e le schede dei tuoi personaggi restano sul dispositivo, quindi le leggi anche senza rete. Le modifiche fatte offline si inviano appena torni online.",
					"RealmForge can be installed as an app (PWA) from the browser: the app files and your characters' sheets stay on the device, so you read them without a network. Changes made offline are sent as soon as you are back online.")),
			"wrapped" => new(
				T(lang, "Il tuo Wrapped", "Your Wrapped"),
				T(lang, "A fine anno **Il tuo anno su RealmForge** racconta i tuoi tiri e le tue serate in una serie di carte da guardare o salvare come immagine; l'archivio qui sotto conserva anche gli anni passati.",
					"At the end of the year **Your year on RealmForge** tells your rolls and evenings in a series of cards to watch or save as an image; the archive below also keeps past years.")),
			"account-visitor" => new(
				T(lang, "Account, trofei e Wrapped", "Account, trophies and Wrapped"),
				T(lang, "Con un account gratuito (e anche con una passkey) hai i personaggi, l'Homebrew, i **Trofei** con i dadi sbloccabili, le schede leggibili offline e il riepilogo di fine anno. Registrati o accedi da qui.",
					"With a free account (a passkey works too) you get characters, Homebrew, the **Achievements** with unlockable dice, sheets readable offline and the end-of-year recap. Register or sign in from here.")),
			"campaigns" => new(
				T(lang, "Campagne e tavolo virtuale", "Campaigns and the virtual tabletop"),
				T(lang, "Qui gestisci le tue **Campagne**: sessioni, giocatori e contenuti condivisi. Il **tavolo virtuale** completo (mappa, visione dinamica, iniziativa, combattimento e strumenti del master) ha una guida interattiva a parte, dentro la **campagna tutorial**: una campagna già pronta, solo tua. Il pulsante qui sotto la crea e la avvia subito.",
					"Here you run your **Campaigns**: sessions, players and shared content. The complete **virtual tabletop** (map, dynamic vision, initiative, combat and the master's tools) has an interactive guide of its own, inside the **tutorial campaign**: a ready-made campaign, yours alone. The button below creates it and starts it right away.")),
			"campaigns-visitor" => new(
				T(lang, "Campagne e tavolo virtuale", "Campaigns and the virtual tabletop"),
				T(lang, "**Campagne** è dove gestisci sessioni, giocatori e il **tavolo virtuale** (mappa, visione dinamica, iniziativa, combattimento e strumenti del master). Il tavolo ha una guida interattiva nella **campagna tutorial**, che si crea con un account gratuito: accedi e riparti da qui.",
					"**Campaigns** is where you run sessions, players and the **virtual tabletop** (map, dynamic vision, initiative, combat and the master's tools). The tabletop has an interactive guide in the **tutorial campaign**, made with a free account: sign in and start again from here.")),
			_ => new(key, key)
		};
	}
}
