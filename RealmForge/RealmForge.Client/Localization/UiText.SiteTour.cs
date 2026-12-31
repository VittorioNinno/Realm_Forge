using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the guided tour of the whole site (started from the Home) and of the card that offers it.</summary>
	public static partial class UiText
	{
		///	<summary>The text "New here?", in the reader's language.</summary>
		public static string SiteTourKicker(LanguageCode lang) => T(lang, "Sei nuovo?", "New here?");

		///	<summary>The title "Explore RealmForge", in the reader's language.</summary>
		public static string SiteTourTitle(LanguageCode lang) => T(lang, "Esplora RealmForge", "Explore RealmForge");

		///	<summary>
		///	The invitation to the guided tour ("If you do not know where to start…"), in the reader's
		///	language.
		///	</summary>
		public static string SiteTourOfferText(LanguageCode lang) => T(lang,
			"Se non sai da dove iniziare, fai un giro guidato: in pochi minuti vedi dove si trova tutto e a cosa serve.",
			"If you do not know where to start, take the guided tour: in a few minutes you see where everything is and what it is for.");

		///	<summary>The text "Hide", on the card of the guide, in the reader's language.</summary>
		public static string HomeGuideHide(LanguageCode lang) => T(lang, "Nascondi", "Hide");

		///	<summary>The text "Show the site guide", in the reader's language.</summary>
		public static string HomeGuideShow(LanguageCode lang) => T(lang, "Mostra la guida del sito", "Show the site guide");

		///	<summary>The text "Start the site tour", in the reader's language.</summary>
		public static string SiteTourStart(LanguageCode lang) => T(lang, "Esplora il sito", "Start the site tour");

		///	<summary>The text "Start the Campaign Tutorial", in the reader's language.</summary>
		public static string SiteTourStartCampaignTutorial(LanguageCode lang) => T(lang, "Avvia il Tutorial Campagna", "Start the Campaign Tutorial");

		///	<summary>
		///	The steps keyed as in SiteTourPlan; Try is the hint "try it", when there is one
		///	</summary>
		public sealed record SiteTourText(string Title, string Text, string? Try = null);

		///	<summary>The title and text of each step of the site tour, in the reader's language.</summary>
		public static SiteTourText SiteTourStepText(string key, LanguageCode lang) => key switch
		{
			"welcome" => new(
				T(lang, "Benvenuto in RealmForge", "Welcome to RealmForge"),
				T(lang, "Questa è la Home di RealmForge, il compendio completo di D&D 5e (2014) e 5.5e (2024): il punto di partenza dove trovi una panoramica delle funzionalità della piattaforma e delle regole della casa. Questa guida interattiva ti accompagna in ordine attraverso tutte le pagine principali del sito, aprendole automaticamente una dopo l'altra per mostrarti dove si trova ogni strumento. Per imparare a usare il tavolo virtuale e la gestione completa delle campagne esiste una guida dedicata — il Tutorial Campagna — che troverai pronta ad aspettarti al termine di questo giro. Se vuoi fermarti, puoi chiudere in qualsiasi momento con la **X** e riprendere quando preferisci dalla Home, anche se hai nascosto la guida: basta mostrarla di nuovo.",
					"This is the Home: an introduction to what you will find and to the house rules. This guide crosses the main pages of the site, in order, opening each one by itself; the virtual tabletop and the campaigns have a guide of their own, in the Campaign Tutorial, waiting at the end. You can close with the **X** and take it up again whenever you like from the Home, even if you have hidden the guide: just show it again.")),
			"menu" => new(
				T(lang, "Il menu laterale", "The side menu"),
				T(lang, "Sul lato sinistro dello schermo (oppure dal pulsante in alto se navighi da telefono) trovi il menu di navigazione con tutte le aree principali: **Dashboard**, **Cerca**, **Personaggi**, **Il mio Homebrew**, **Catalogo Homebrew**, **Strumenti** e **Campagne**. Più in basso sono raccolti il **Glossario** e le sezioni del **Compendio**, sempre a portata di clic durante la lettura o la sessione. Se preferisci avere più spazio orizzontale per la pagina aperta, puoi usare il pulsante in alto per comprimere il menu alle sole icone.",
					"On the left (on a phone, from the button at the top) are the main pages: **Dashboard**, **Search**, **Characters**, **My Homebrew**, **Homebrew catalogue**, **Tools** and **Campaigns**; below, the **Glossary** and the **Compendium**. The button at the top folds it to icons only.")),
			"pins" => new(
				T(lang, "Pagine fissate", "Pinned pages"),
				T(lang, "Il pulsante **Fissa** aggiunge la pagina che stai consultando direttamente nel menu laterale, sotto la voce **Fissati**: è comodissimo per tenere sempre a portata di mano un elenco del compendio, la scheda di un personaggio o la tua campagna attiva. Puoi salvare fino a dodici pagine, memorizzate localmente in questo browser senza appesantire l'account; quando non ti serve più un collegamento rapido, ti basta premere la **X** accanto alla voce nel menu per rimuoverlo.",
					"**Pin** adds the page you are looking at to the side menu, under **Pinned**: a list of the compendium, a character, a campaign. At most twelve pages, remembered in this browser; the **X** next to the entry in the menu takes it away."),
				T(lang, "Apri una pagina del Compendio e premi **Fissa**.", "Open a page of the Compendium and press **Pin**.")),
			"language" => new(
				T(lang, "Italiano e inglese al volo", "Italian and English at once"),
				T(lang, "Il selettore della lingua traduce istantaneamente l'intera interfaccia del sito senza dover ricaricare la pagina: si aggiornano subito menu, descrizioni, nomi del compendio e regole. Ogni voce è già collegata a entrambe le traduzioni, così puoi passare dall'italiano all'inglese (e viceversa) in qualsiasi momento — ad esempio per verificare un termine originale del manuale — senza perdere la pagina o il lavoro in corso.",
					"The language selector switches the whole site at once, without reloading: texts, compendium names and rules. Every entry has both translations, so you can go from one to the other without losing anything."),
				T(lang, "Scegli l'altra lingua e torna indietro.", "Pick the other language and come back.")),
			"search" => new(
				T(lang, "La ricerca globale", "Global search"),
				T(lang, "**Cerca** nel menu apre una barra di ricerca unificata che interroga contemporaneamente incantesimi, mostri, oggetti, classi, specie, talenti e regole, funzionando sia in italiano che in inglese. Ti basta digitare almeno due lettere per vedere i risultati: le schede sotto la barra ti permettono di filtrarli rapidamente per categoria. Prima ancora di iniziare a scrivere, la pagina ti offre un indice ordinato di tutte le sezioni del compendio divise per edizione.",
					"**Search** (in the menu) opens one search over spells, monsters, items, classes, species, feats and rules, in Italian or English. Type at least two letters; the chips under the bar filter by kind and, before typing, the page lists the sections of the compendium by edition."),
				T(lang, "Scrivi «fireball» o «palla di fuoco».", "Type “fireball” or “palla di fuoco”.")),
			"search-recent" => new(
				T(lang, "Visti di recente e voce casuale", "Recently viewed and random entry"),
				T(lang, "La sezione **Visti di recente** tiene traccia delle ultime voci del compendio che hai aperto da questa pagina (memorizzate solo su questo browser), così puoi tornare subito a un incantesimo o a un mostro consultato poco fa; con **Pulisci** puoi svuotare l'elenco in un attimo. **Voce casuale**, invece, pesca e apre una voce a caso nella categoria selezionata: è uno strumento ottimo per trovare ispirazione improvvisata durante la preparazione o il gioco.",
					"**Recently viewed** remembers the last entries opened from here (in this browser only), with **Clear** to empty it. **Random entry** opens a random entry of the compendium, of the chosen kind: great for finding ideas."),
				T(lang, "Premi **Voce casuale**.", "Press **Random entry**.")),
			"dice-nav" => new(
				T(lang, "I dadi sempre a portata di mano", "Dice always at hand"),
				T(lang, "Sotto la voce **Strumenti** trovi il **Vassoio dadi**, accessibile a chiunque anche senza registrare un account. I tiri effettuati da qui restano privati in questo browser, ma i dadi rotolano comunque in 3D con una simulazione fisica reale; quando poi entri in una campagna, lo stesso identico vassoio condivide automaticamente ogni risultato in tempo reale con tutto il tavolo.",
					"Under **Tools** you find the **Dice tray**: open to everyone, even without an account. The rolls stay in this browser only; the dice roll in 3D with real physics, and inside a campaign the same dice share the result with the table.")),
			"dice-roll" => new(
				T(lang, "Tirare e mantenere i dadi", "Rolling and keeping the dice"),
				T(lang, "Seleziona i dadi che ti servono oppure digita direttamente una formula testuale (come 2d6+3) e premi **Tira**, scegliendo tra tiro normale, con vantaggio o con svantaggio. Attivando **Mantieni i dadi**, la selezione resta bloccata anche dopo il lancio: in questo modo puoi ripetere la stessa formula — come un attacco ricorrente o più tiri salvezza — con un solo tocco.",
					"Pick the dice or write a formula (for example 2d6+3) and press **Roll**, normally, with advantage or with disadvantage. **Keep the dice** leaves the dice selected for the next roll, so you throw the same formula again with one tap."),
				T(lang, "Attiva **Mantieni i dadi** e tira due volte.", "Switch on **Keep the dice** and roll twice.")),
			"dice-sets" => new(
				T(lang, "Set, colori ed effetti dei dadi", "Dice sets, colours and effects"),
				T(lang, "Nella sezione **Dadi 3D** del tuo account puoi personalizzare l'aspetto dei tuoi dadi scegliendo il set — filtrando comodamente tra **Resina**, **Speciali** e **Segreti** — e impostando il **Colore**, anche completamente personalizzato. Alcuni set speciali si sbloccano completando i trofei della piattaforma; inoltre, con **Prova un critico** e **Prova un fallimento** puoi vedere in anteprima gli effetti speciali sul 20 e sull'1 naturali. Tutte le preferenze estetiche restano salvate su questo dispositivo.",
					"In **3D dice** (in the account) you pick the set, filtering them by **Resin**, **Special** and **Secret**, and the **Colour**, even a custom one. Some sets unlock with trophies; **Try a critical** and **Try a fumble** show the die's effect on a natural 20 and a natural 1. The choices stay on this device.")),
			"compendium" => new(
				T(lang, "Il Compendio, 5e (2014) e 5.5e (2024)", "The Compendium, 5e (2014) and 5.5e (2024)"),
				T(lang, "Da qui accedi a tutte le sezioni del Compendio: **Specie**, **Background**, **Talenti**, **Incantesimi**, **Classi** (complete di sottoclassi), **Equipaggiamento**, **Oggetti magici**, **Mostri**, **PNG**, **Moduli di regole** e **Tabelle casuali**, mentre il **Glossario** delle regole è subito sopra. Ogni sezione include entrambe le edizioni — **5e (2014)** e **5.5e (2024)** — sempre riconoscibili a colpo d'occhio grazie al distintivo 2014 o 2024.",
					"Here the sections open: **Species**, **Backgrounds**, **Feats**, **Spells**, **Classes** (with their subclasses), **Equipment**, **Magic items**, **Monsters**, **NPCs**, **Rule modules** and **Random tables**; the rules **Glossary** is above. Every section has both editions, 5e (2014) and 5.5e (2024), marked by the 2014 or 2024 badge.")),
			"spells" => new(
				T(lang, "Incantesimi e filtri", "Spells and filters"),
				T(lang, "Ogni elenco del compendio dispone di una ricerca rapida e di filtri mirati (come edizione, livello, classe, concentrazione o rituale) per trovare subito ciò che cerchi durante il turno. Quando apri un incantesimo, subito sotto il nome trovi un collegamento diretto alla voce corrispondente nell'altra edizione: uno strumento prezioso per confrontare le differenze e convertire facilmente personaggi e avventure tra 5e (2014) e 5.5e (2024).",
					"Every list has a quick search and filters (by edition, level, class, concentration, ritual…). Open a spell: a line under the name shows the corresponding entry in the other edition, to convert characters and adventures between 5e (2014) and 5.5e (2024)."),
				T(lang, "Apri un incantesimo e cerca il link all'altra edizione.", "Open a spell and look for the link to the other edition.")),
			"classes" => new(
				T(lang, "Classi e sottoclassi", "Classes and subclasses"),
				T(lang, "Qui esplori tutte le classi con la progressione completa dei privilegi livello per livello e le rispettive sottoclassi. Anche le sezioni dedicate a specie e background seguono esattamente lo stesso schema ordinato, offrendo ricerca istantanea e filtri per edizione così da orientarti sempre nello stesso modo.",
					"The classes with their features level by level and their subclasses; species and backgrounds follow the same layout, with search and filters by edition.")),
			"monsters" => new(
				T(lang, "Bestiario: i mostri", "Bestiary: monsters"),
				T(lang, "Il bestiario raccoglie blocchi statistiche pronti per essere portati in combattimento, con ricerca rapida e filtri per edizione, taglia e intervallo di GS (grado di sfida) per bilanciare al meglio i tuoi incontri. Da qualsiasi scheda di mostro puoi anche ricavare direttamente un PNG personalizzato da riutilizzare nelle tue storie.",
					"Statblocks ready for encounters, with search, edition, size and a CR range (challenge rating). You can make an NPC out of a monster.")),
			"npcs" => new(
				T(lang, "Bestiario: i PNG", "Bestiary: NPCs"),
				T(lang, "Il registro dei PNG raccoglie schede di personaggi non giocanti già pronte, complete di ricerca e filtri dedicati. Puoi consultarle rapidamente per popolare taverne, corti o fazioni e riutilizzarle in qualsiasi momento all'interno delle tue campagne.",
					"The NPC registry: search, filters and sheets of non-player characters, to reuse in your campaigns.")),
			"rules" => new(
				T(lang, "Glossario delle regole", "Rules Glossary"),
				T(lang, "Il glossario raccoglie condizioni, azioni di combattimento e meccaniche di gioco spiegate in modo chiaro e sintetico, con ricerca istantanea e raggruppamento per categoria. Inoltre, in tutto il sito i termini di regolamento sottolineati sono interattivi: ti basta selezionarli per leggere subito la loro definizione senza perdere il filo.",
					"Conditions, actions and rules explained briefly, with search and grouping by category. The underlined terms in the site's texts show their explanation.")),
			"tables" => new(
				T(lang, "Tabelle casuali", "Random tables"),
				T(lang, "Qui trovi tabelle già pronte da tirare con i dadi e, se hai un account, puoi creare e gestire anche le tue tabelle personalizzate. I risultati supportano formule di dadi integrate, come «[[1d4]] ratti», che vengono tirate e risolte automaticamente al momento dell'estrazione per darti subito il risultato definitivo.",
					"Tables to roll with the dice and, with an account, your own: results can contain dice, like “[[1d4]] rats”, which roll by themselves.")),
			"homebrew" => new(
				T(lang, "Il mio Homebrew", "My Homebrew"),
				T(lang, "Questo è il tuo laboratorio personale per tutti i contenuti creati da te: incantesimi, mostri, oggetti, classi e molto altro, incluse le varianti di voci esistenti del compendio create tramite **Clona e personalizza**. I pulsanti **Importa** ed **Esporta tutto** ti permettono di salvare o caricare l'intera libreria in formato JSON, ideale per fare copie di backup o scambiare materiale con altri giocatori. Agli oggetti magici puoi dare un **rischio**, con la sua probabilità e ciò che accade. La pagina organizza automaticamente tutto per tipo e per lingua. Quello che rendi pubblico entra nel **Catalogo Homebrew**, dove la comunità può votarlo e usarlo.",
					"The content you made: spells, monsters, items, classes and more, including variants of compendium entries (**Clone and customise**). **Import** and **Export everything** move it all in JSON files, to back up or share. Magic items can carry a **risk**, with its chance and what happens. The page groups it by kind and by language. What you make public joins the **Homebrew catalogue**, where the community can vote for it and use it.")),
			"collections" => new(
				T(lang, "Raccolte", "Collections"),
				T(lang, "Selezionando più voci del tuo Homebrew puoi raggrupparle in una **raccolta**, che genera un link univoco pronto da condividere. Chi incolla quel link nella propria campagna attiva tutti i contenuti della raccolta con un solo clic — e può disattivarli insieme altrettanto facilmente — rendendolo lo strumento ideale per distribuire un'intera ambientazione o un pacchetto di regole della casa. La sezione compare automaticamente non appena crei almeno un contenuto Homebrew.",
					"Select some entries and make a **collection**: it has a link to share, and whoever pastes it into a campaign switches all the content on together (and off together). Perfect for handing out a setting. The section shows up once you have at least one Homebrew entry.")),
			"modules" => new(
				T(lang, "Moduli di regole: il costruttore di automazioni", "Rule modules: the automation builder"),
				T(lang, "I moduli di regole trasformano le tue regole della casa in dati automatizzati: aggiungi **effetti** personalizzati (come una caratteristica aggiuntiva, nuove risorse, bonus fissi, competenze o difese) e la scheda del personaggio li calcolerà automaticamente al posto tuo. I moduli attivati possono essere scelti direttamente durante la creazione di un personaggio.",
					"House rules made of data: add **effects** (an extra ability, resources, bonuses, training, defences) and the sheet works them out by itself. You pick them when you create a character.")),
			"trash" => new(
				T(lang, "Il cestino", "The bin"),
				T(lang, "Qualsiasi contenuto che elimini non viene cancellato all'istante: resta al sicuro nel **Cestino** per alcuni giorni, dandoti tutto il tempo per ripristinarlo in caso di errore oppure per eliminarlo definitivamente. Puoi raggiungere il cestino in qualsiasi momento dalla pagina del tuo account premendo **Apri il cestino**.",
					"What you delete does not vanish at once: it stays in the **Bin** for a few days and you can restore it, or delete it for good. It is reached from the account with **Open the bin**.")),
			"homebrew-visitor" => new(
				T(lang, "Il tuo Homebrew (serve un account)", "Your Homebrew (needs an account)"),
				T(lang, "**Il mio Homebrew** è lo spazio in cui raccogli tutte le tue creazioni personalizzate, insieme alle raccolte condivisibili, ai moduli di regole automatizzati e al cestino di sicurezza. Per iniziare a creare serve un account gratuito: accedi con **Accedi per forgiare** e riavvia questa guida per esplorare tutte le funzioni nel dettaglio.",
					"**My Homebrew** gathers the content you make, with the collections, the rule modules and the bin. It needs a free account: sign in with **Sign in to forge** and take the guide again to see them.")),
			"characters" => new(
				T(lang, "I tuoi personaggi", "Your characters"),
				T(lang, "Questa è la bacheca con l'elenco completo dei tuoi eroi. Premi **Forgia un personaggio** per avviare la creazione guidata passo dopo passo, oppure usa **Importa** (subito accanto) per caricare rapidamente un personaggio esportato in formato JSON da RealmForge.",
					"The list of your heroes. **Forge a character** opens the guided creation; **Import** (next to it) loads a character from a RealmForge JSON file.")),
			"wizard" => new(
				T(lang, "Creazione guidata, 5e (2014) o 5.5e (2024)", "Guided creation, 5e (2014) or 5.5e (2024)"),
				T(lang, "Il primo passo della creazione è scegliere l'**Edizione**, che adatta automaticamente l'ordine delle scelte al regolamento selezionato: per la 5e (2014) procedi da Specie a Classe, Caratteristiche e Background; per la 5.5e (2024) parti da Classe e Background, passando poi a Specie e Caratteristiche. A fianco hai sempre il riepilogo aggiornato in tempo reale e la barra dei passi per tornare indietro e modificare qualsiasi scelta.",
					"The first step is the **Edition**: it changes the order of the choices. In 5e (2014) you go from Species to Class, Abilities and Background; in 5.5e (2024) you start from Class and Background, then Species and Abilities. Beside it, the recap and the bar of steps: you can go back.")),
			"wizard-heroes" => new(
				T(lang, "Eroi pronti", "Ready-made heroes"),
				T(lang, "Con **Nessuna idea? Parti da un eroe pronto** puoi scegliere tra 12 eroi precompilati (sei per la 5e del 2014 e sei per la 5.5e del 2024) con tutte le scelte già bilanciate e impostate. Non sono schede bloccate: puoi comunque entrare in ogni singolo passo e personalizzare ciò che preferisci prima di salvare.",
					"**No idea yet? Start from a ready-made hero**: 12 ready heroes (six for 5e (2014) and six for 5.5e (2024)) with every choice already made, which you can change in any step before saving.")),
			"wizard-import" => new(
				T(lang, "Importa da D&D Beyond", "Import from D&D Beyond"),
				T(lang, "Se usi già un'altra piattaforma, con **Hai già un personaggio? Importalo** e il pulsante **Scegli il PDF** puoi caricare la scheda esportata da D&D Beyond (fino a 10 MB). La creazione guidata si apre già compilata direttamente sul riepilogo finale, mettendo in evidenza eventuali campi da verificare e segnalando con chiarezza eventuali elementi non importati.",
					"**Already have a character? Import it**: with **Choose the PDF** you upload the sheet exported from D&D Beyond (up to 10 MB). The wizard opens filled in, on the summary, with the parts to check and the ones not imported highlighted.")),
			"wizard-assistant" => new(
				T(lang, "L'assistente nel browser", "The in-browser assistant"),
				T(lang, "Durante il passo **Background**, l'**Assistente del passato** ti aiuta a scrivere e rifinire la storia del tuo personaggio: parte con un assistente leggero integrato e, se il tuo dispositivo supporta WebGPU, ti permette di scaricare (una sola volta) un modello AI che gira interamente nel tuo browser, in modo privato, senza account esterni né limiti d'uso.",
					"In the **Background** step the **Backstory assistant** helps with the character's story: it starts as a simple assistant, and with WebGPU you can download (once) a model that runs in your browser, with no account and no limits.")),
			"sheet" => new(
				T(lang, "La scheda interattiva", "The interactive sheet"),
				T(lang, "Ogni personaggio dispone di una scheda interattiva che calcola automaticamente punti ferita, risorse di classe, incantesimi e bonus d'attacco. Quando avanzi d'esperienza, il pulsante **Sali di livello** ti guida nel nuovo livello e ti consente anche di aggiungere una nuova classe per il **multiclasse**; quando preferisci la carta, il pulsante **PDF** scarica subito la scheda formattata e pronta da stampare. Con le **Macro** raccogli in un solo pulsante più tiri in fila, ad esempio un attacco seguito dal suo danno extra. Se un oggetto magico o un incantesimo comporta un **rischio**, la scheda lo tira da sola e lancia una moneta.",
					"Each character has a sheet that works things out by itself: hit points, resources, spells, attacks. The **Level up** button opens the next level, and you can pick another class to **multiclass**; **PDF** downloads the sheet to print. With **Macros** one button rolls several things in a row, such as an attack followed by its extra damage. When a magic item or a spell carries a **risk**, the sheet rolls it by itself and tosses a coin.")),
			"characters-visitor" => new(
				T(lang, "Personaggi (serve un account)", "Characters (needs an account)"),
				T(lang, "**Personaggi** è l'area dedicata a forgiare e gestire tutti i tuoi eroi: include la creazione guidata 5e (2014) / 5.5e (2024), gli eroi pronti, l'importazione da PDF di D&D Beyond, la scheda interattiva con avanzamento di livello, il multiclasse e l'esportazione in PDF. Ti basta un account gratuito: premi **Accedi per forgiare** per iniziare e riavvia questa guida per vedere ogni passaggio.",
					"**Characters** is where you forge and manage your heroes: guided creation, ready-made heroes, D&D Beyond import, interactive sheet, levels, multiclassing and PDF. It needs a free account: with **Sign in to forge** you can start, and take this guide again to see every step.")),
			"trophies" => new(
				T(lang, "I trofei e i dadi sbloccabili", "Trophies and unlockable dice"),
				T(lang, "Ecco la bacheca dei **Trofei**: raccoglie più di trenta traguardi da conquistare giocando, dai primi tiri alle creature evocate, fino alle imprese più nascoste; quindici di questi trofei sbloccano un dado esclusivo per i tuoi set 3D, altri una **cornice** per i tuoi token. Usa i filtri in alto per distinguere subito i trofei già ottenuti da quelli ancora sigillati.",
					"The **Achievements** board: more than thirty milestones, from the first rolls to the creatures summoned and the most hidden feats; fifteen of them unlock a die for the 3D sets, others a **frame** for your tokens. The filters show the ones earned and the ones still sealed.")),
			"offline" => new(
				T(lang, "Schede leggibili offline", "Sheets readable offline"),
				T(lang, "Puoi installare RealmForge come app (PWA) direttamente dal tuo browser: in questo modo i file dell'applicazione e le schede dei tuoi personaggi vengono salvati sul dispositivo, permettendoti di consultarli e modificarli anche quando non hai connessione. Appena torni online, tutte le modifiche fatte offline si sincronizzano automaticamente.",
					"RealmForge can be installed as an app (PWA) from the browser: the app files and your characters' sheets stay on the device, so you read them without a network. Changes made offline are sent as soon as you are back online.")),
			"wrapped" => new(
				T(lang, "Il tuo Wrapped", "Your Wrapped"),
				T(lang, "Al termine dell'anno, **Il tuo anno su RealmForge** raccoglie le statistiche dei tuoi tiri, dei tuoi personaggi e delle tue serate di gioco in una serie di schede illustrate, pensate per essere sfogliate o salvate come immagine da condividere con il gruppo. L'archivio qui sotto conserva anche i riepiloghi degli anni passati per riviverli quando vuoi.",
					"At the end of the year **Your year on RealmForge** tells your rolls and evenings in a series of cards to watch or save as an image; the archive below also keeps past years.")),
			"account-visitor" => new(
				T(lang, "Account, trofei e Wrapped", "Account, trophies and Wrapped"),
				T(lang, "Creando un account gratuito (con email o tramite passkey per un accesso ancora più rapido e sicuro) sblocchi la gestione dei personaggi, l'Homebrew, i **Trofei** con i dadi sbloccabili, le schede consultabili offline e il riepilogo annuale. Puoi registrarti o accedere direttamente da qui.",
					"With a free account (a passkey works too) you get characters, Homebrew, the **Achievements** with unlockable dice, sheets readable offline and the end-of-year recap. Register or sign in from here.")),
			"campaigns" => new(
				T(lang, "Campagne e tavolo virtuale", "Campaigns and the virtual tabletop"),
				T(lang, "Da questa pagina gestisci tutte le tue **Campagne**: pianificazione delle sessioni, gestione dei giocatori e contenuti condivisi. Il **tavolo virtuale** completo — con mappe, visione dinamica, iniziativa, combattimento e strumenti del master — dispone di una guida interattiva dedicata all'interno della **campagna tutorial**, un'avventura già pronta e riservata solo a te. Il pulsante qui sotto la crea e la avvia all'istante.",
					"Here you run your **Campaigns**: sessions, players and shared content. The complete **virtual tabletop** (map, dynamic vision, initiative, combat and the master's tools) has an interactive guide of its own, inside the **tutorial campaign**: a ready-made campaign, yours alone. The button below creates it and starts it right away.")),
			"campaigns-visitor" => new(
				T(lang, "Campagne e tavolo virtuale", "Campaigns and the virtual tabletop"),
				T(lang, "**Campagne** è il centro di comando dove organizzi sessioni, giocatori e il **tavolo virtuale** completo (mappa, visione dinamica, iniziativa, combattimento e strumenti del master). Per provare il tavolo senza impegno esiste una guida interattiva nella **campagna tutorial**, che puoi avviare subito, anche senza account: ti porta il pulsante qui sotto.",
					"**Campaigns** is where you run sessions, players and the **virtual tabletop** (map, dynamic vision, initiative, combat and the master's tools). The tabletop has an interactive guide in the **tutorial campaign**, which you can start right now, even without an account: the button below takes you there.")),
			_ => new(key, key)
		};
	}
}
