using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the background assistant of the wizard.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Backstory assistant", in the reader's language.</summary>
		public static string BgAssistant(LanguageCode lang) => T(lang, "Assistente del passato", "Backstory assistant");

		///	<summary>
		///	The hint "Three ideas for the character's past, shaped by class, alignment and…", in the reader's
		///	language.
		///	</summary>
		public static string BgAssistantHint(LanguageCode lang) => T(lang,
			"Tre idee per il passato del personaggio, pensate per la sua classe, il suo allineamento e il suo background: scegline una e modificala nei Dettagli.",
			"Three ideas for the character's past, shaped by class, alignment and background: pick one and edit it in Details.");

		///	<summary>The text "Suggest 3 ideas", in the reader's language.</summary>
		public static string BgAssistantPropose(LanguageCode lang) => T(lang, "Proponi 3 idee", "Suggest 3 ideas");

		///	<summary>The text "3 more ideas", in the reader's language.</summary>
		public static string BgAssistantAgain(LanguageCode lang) => T(lang, "Altre 3 idee", "3 more ideas");

		///	<summary>The text "Use this one", in the reader's language.</summary>
		public static string BgAssistantUse(LanguageCode lang) => T(lang, "Usa questa", "Use this one");

		///	<summary>The text "Chosen", in the reader's language.</summary>
		public static string BgAssistantUsed(LanguageCode lang) => T(lang, "Scelta", "Chosen");

		//	The conversation
		public static string BgChatHint(LanguageCode lang) => T(lang,
			"Scrivi i tuoi spunti (un luogo, una persona, un torto subito…): l'assistente li arricchisce e ti fa una domanda, e si va avanti così. Ogni risposta può finire nella storia del personaggio.",
			"Write your ideas (a place, a person, a wrong suffered…): the assistant enriches them and asks you a question, and so on. Any answer can go into the character's story.");

		///	<summary>The text "Simple assistant", in the reader's language.</summary>
		public static string BgEngineRules(LanguageCode lang) => T(lang, "Assistente semplice", "Simple assistant");

		///	<summary>
		///	The text "Answering: advanced assistant (in your browser)" when model, else "Answering: simple
		///	assistant", with model, in the reader's language.
		///	</summary>
		public static string BgEngineActive(bool model, LanguageCode lang) => model
			? T(lang, "Risponde: assistente avanzato (nel tuo browser)", "Answering: advanced assistant (in your browser)")
			: T(lang, "Risponde: assistente semplice", "Answering: simple assistant");

		///	<summary>The text "Advanced" when model, else "Simple", with model, in the reader's language.</summary>
		public static string BgEngineShort(bool model, LanguageCode lang) => model ? T(lang, "Avanzato", "Advanced") : T(lang, "Semplice", "Simple");

		///	<summary>The text of each value of reason, in the reader's language.</summary>
		public static string BgEngineRulesWhy(string? reason, LanguageCode lang) => reason switch
		{
			"nowebgpu" => T(lang,
				"Questo browser non ha WebGPU, che serve all'assistente avanzato: risponde la versione a tabelle, sempre disponibile. Su computer prova con Chrome o Edge aggiornati.",
				"This browser has no WebGPU, which the advanced assistant needs: the table-based version answers, always available. On a computer, try an up-to-date Chrome or Edge."),
			"noadapter" => T(lang,
				"Il browser ha WebGPU ma non trova una scheda video utilizzabile: risponde la versione a tabelle, sempre disponibile.",
				"The browser has WebGPU but finds no usable graphics card: the table-based version answers, always available."),
			_ => BgEngineRulesHint(lang)
		};

		///	<summary>The title "Before downloading", in the reader's language.</summary>
		public static string BgCheckTitle(LanguageCode lang) => T(lang, "Prima di scaricare", "Before downloading");

		///	<summary>
		///	The text "Compatible graphics card (standard version of the model)", with f16, in the reader's language.
		///	</summary>
		public static string BgCheckGpu(bool f16, LanguageCode lang) => T(lang,
			f16 ? "Scheda video compatibile (versione leggera del modello)" : "Scheda video compatibile (versione standard del modello)",
			f16 ? "Compatible graphics card (light version of the model)" : "Compatible graphics card (standard version of the model)");

		///	<summary>
		///	The text "A download of about {sizeMb} GB, only once: then it stays in the browser…", with sizeMb, in the
		///	reader's language.
		///	</summary>
		public static string BgCheckSize(int sizeMb, LanguageCode lang) => T(lang,
			$"Download di circa {sizeMb / 1000.0:0.#} GB, una volta sola: poi resta nel browser finché non premi «Libera spazio»",
			$"A download of about {sizeMb / 1000.0:0.#} GB, only once: then it stays in the browser until you press \"Free up space\"");

		///	<summary>
		///	The text "Space available in the browser: about {freeMb} GB" when ok, else "Not enough space in the
		///	browser (about {freeMb} GB free): free up space on…", with freeMb and ok, in the reader's language.
		///	</summary>
		public static string BgCheckRoom(int freeMb, bool ok, LanguageCode lang) => ok
			? T(lang, $"Spazio disponibile nel browser: circa {freeMb / 1000.0:0.#} GB", $"Space available in the browser: about {freeMb / 1000.0:0.#} GB")
			: T(lang, $"Spazio insufficiente nel browser (circa {freeMb / 1000.0:0.#} GB liberi): libera spazio sul dispositivo e riprova", $"Not enough space in the browser (about {freeMb / 1000.0:0.#} GB free): free up space on the device and try again");

		///	<summary>
		///	The text "You seem to be on a mobile or slow network: better download it on Wi‑Fi" when metered, else
		///	"Connection suited to the download", with metered, in the reader's language.
		///	</summary>
		public static string BgCheckConnection(bool metered, LanguageCode lang) => metered
			? T(lang, "Sembri su una rete mobile o lenta: meglio scaricarlo con il Wi‑Fi", "You seem to be on a mobile or slow network: better download it on Wi‑Fi")
			: T(lang, "Connessione adatta al download", "Connection suited to the download");

		///	<summary>
		///	The text "Device memory: {gb} GB or more" when ok, else "Low device memory ({gb} GB): answers may be
		///	slow", with gb and ok, in the reader's language.
		///	</summary>
		public static string BgCheckMemory(double gb, bool ok, LanguageCode lang) => ok
			? T(lang, $"Memoria del dispositivo: {gb:0.#} GB o più", $"Device memory: {gb:0.#} GB or more")
			: T(lang, $"Memoria del dispositivo bassa ({gb:0.#} GB): le risposte potrebbero essere lente", $"Low device memory ({gb:0.#} GB): answers may be slow");

		///	<summary>The text "Not now", in the reader's language.</summary>
		public static string BgCheckLater(LanguageCode lang) => T(lang, "Non ora", "Not now");

		///	<summary>The text "Download now", in the reader's language.</summary>
		public static string BgCheckDownload(LanguageCode lang) => T(lang, "Scarica ora", "Download now");

		///	<summary>The title "How the assistant works", in the reader's language.</summary>
		public static string BgHowTitle(LanguageCode lang) => T(lang, "Come funziona l'assistente", "How the assistant works");

		///	<summary>
		///	The text "Simple assistant: it recognises the themes of your ideas (family, revenge,…", in the reader's
		///	language.
		///	</summary>
		public static string BgHowSimple(LanguageCode lang) => T(lang,
			"Assistente semplice: riconosce i temi dei tuoi spunti (famiglia, vendetta, fede, magia…) e i nomi che inventi, li arricchisce con tabelle scritte per RealmForge e ti fa una domanda. Funziona su ogni dispositivo, subito.",
			"Simple assistant: it recognises the themes of your ideas (family, revenge, faith, magic…) and the names you invent, enriches them with tables written for RealmForge and asks you a question. It works on every device, at once.");

		///	<summary>
		///	The text "Advanced assistant: a small language model (Qwen 2.5, 1.5 billion…", in the reader's language.
		///	</summary>
		public static string BgHowAdvanced(LanguageCode lang) => T(lang,
			"Assistente avanzato: un piccolo modello linguistico (Qwen 2.5, 1,5 miliardi di parametri) che gira nella scheda video del tuo dispositivo. Legge il personaggio, ciò che hai già scritto nella scheda e gli ultimi messaggi, e risponde in massimo 150 parole chiudendo con una domanda. Nulla viene inviato a un server. Essendo piccolo può ripetersi o dimenticare un dettaglio: tieni ciò che ti piace con «Aggiungi alla storia». Se non riesce a rispondere, risponde quello semplice.",
			"Advanced assistant: a small language model (Qwen 2.5, 1.5 billion parameters) running on your device's graphics card. It reads the character, what you already wrote on the sheet and the latest messages, and answers in at most 150 words, ending with a question. Nothing is sent to a server. Being small, it may repeat itself or forget a detail: keep what you like with \"Add to the story\". If it cannot answer, the simple one does.");

		///	<summary>
		///	The hint "This device does not support the advanced assistant (WebGPU is needed): the…", in the reader's
		///	language.
		///	</summary>
		public static string BgEngineRulesHint(LanguageCode lang) => T(lang,
			"Questo dispositivo non supporta l'assistente avanzato (serve WebGPU): risponde la versione a tabelle, sempre disponibile.",
			"This device does not support the advanced assistant (WebGPU is needed): the table-based version answers, always available.");

		///	<summary>
		///	The text "Download the advanced assistant (~{sizeMb} GB)", with sizeMb, in the reader's language.
		///	</summary>
		public static string BgEngineDownload(int sizeMb, LanguageCode lang) => T(lang,
			$"Scarica l'assistente avanzato (~{sizeMb / 1000.0:0.#} GB)", $"Download the advanced assistant (~{sizeMb / 1000.0:0.#} GB)");

		///	<summary>
		///	The hint "A language model that runs in your browser: downloaded only once, then it…", in the reader's
		///	language.
		///	</summary>
		public static string BgEngineDownloadHint(LanguageCode lang) => T(lang,
			"Un modello linguistico che gira nel tuo browser: si scarica una volta sola, poi funziona senza limiti, senza costi e senza inviare nulla a nessuno.",
			"A language model that runs in your browser: downloaded only once, then it works without limits, without costs and without sending anything anywhere.");

		///	<summary>
		///	The loading message "Preparing the advanced assistant… {percent}%", with percent, in the reader's
		///	language.
		///	</summary>
		public static string BgEngineLoading(int percent, LanguageCode lang) => T(lang, $"Preparo l'assistente avanzato… {percent}%", $"Preparing the advanced assistant… {percent}%");

		///	<summary>The text "Advanced assistant ready (in your browser)", in the reader's language.</summary>
		public static string BgEngineReady(LanguageCode lang) => T(lang, "Assistente avanzato pronto (nel tuo browser)", "Advanced assistant ready (in your browser)");

		///	<summary>The text "Free up space", in the reader's language.</summary>
		public static string BgEngineRemove(LanguageCode lang) => T(lang, "Libera spazio", "Free up space");

		///	<summary>
		///	The error "The advanced assistant did not start: the simple one answers.", in the reader's language.
		///	</summary>
		public static string BgEngineFailed(LanguageCode lang) => T(lang, "L'assistente avanzato non è partito: risponde quello semplice.", "The advanced assistant did not start: the simple one answers.");

		///	<summary>
		///	The text of an empty list "To start: where does the character come from? Who did they leave behind?…", in
		///	the reader's language.
		///	</summary>
		public static string BgChatEmpty(LanguageCode lang) => T(lang,
			"Per cominciare: da dove viene il personaggio? Chi ha lasciato indietro? Cosa non si è mai perdonato?",
			"To start: where does the character come from? Who did they leave behind? What have they never forgiven themselves for?");

		///	<summary>
		///	The placeholder "Your idea… (e.g. my brother Aldric vanished in the Morvenna woods)", in the reader's
		///	language.
		///	</summary>
		public static string BgChatPlaceholder(LanguageCode lang) => T(lang, "Il tuo spunto… (es. mio fratello Aldric è sparito nella foresta di Morvenna)", "Your idea… (e.g. my brother Aldric vanished in the Morvenna woods)");

		///	<summary>The text "Inspire me", in the reader's language.</summary>
		public static string BgChatInspire(LanguageCode lang) => T(lang, "Ispirami", "Inspire me");

		///	<summary>The hint "A random idea to edit before sending it", in the reader's language.</summary>
		public static string BgChatInspireHint(LanguageCode lang) => T(lang, "Uno spunto casuale da modificare prima di inviarlo", "A random idea to edit before sending it");

		///	<summary>The text "Send", in the reader's language.</summary>
		public static string BgChatSend(LanguageCode lang) => T(lang, "Invia", "Send");

		///	<summary>The text "Stop", in the reader's language.</summary>
		public static string BgChatStop(LanguageCode lang) => T(lang, "Ferma", "Stop");

		///	<summary>The text "Add to the story", in the reader's language.</summary>
		public static string BgChatAddToStory(LanguageCode lang) => T(lang, "Aggiungi alla storia", "Add to the story");

		///	<summary>
		///	The text "Added to the story: you will find it in the Details step.", in the reader's language.
		///	</summary>
		public static string BgChatAdded(LanguageCode lang) => T(lang, "Aggiunto alla storia: lo trovi nel passo Dettagli.", "Added to the story: you will find it in the Details step.");

		///	<summary>The text "Fill traits, ideals, bonds and flaws", in the reader's language.</summary>
		public static string BgChatFill(LanguageCode lang) => T(lang, "Compila tratti, ideali, legami e difetti", "Fill traits, ideals, bonds and flaws");

		///	<summary>
		///	The text "Personality filled: you can edit it in the Details step.", in the reader's language.
		///	</summary>
		public static string BgChatFilled(LanguageCode lang) => T(lang, "Personalità compilata: puoi modificarla nel passo Dettagli.", "Personality filled: you can edit it in the Details step.");

		///	<summary>The text "Start the conversation over", in the reader's language.</summary>
		public static string BgChatRestart(LanguageCode lang) => T(lang, "Ricomincia la conversazione", "Start the conversation over");
	}
}
