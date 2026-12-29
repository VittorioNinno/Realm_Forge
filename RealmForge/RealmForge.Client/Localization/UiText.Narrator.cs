using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the narrator that reads texts aloud.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Narrator", in the reader's language.</summary>
		public static string NarratorTitle(LanguageCode lang) => T(lang, "Narratore", "Narrator");

		///	<summary>
		///	The text "Reads handouts and scenes aloud on this device. With your own ElevenLabs key…", in the reader's language.
		///	</summary>
		public static string NarratorHint(LanguageCode lang) => T(lang,
			"Legge ad alta voce handout e scene su questo dispositivo, con il pulsante «Leggi ad alta voce». Con una tua chiave di ElevenLabs puoi usare le sue voci: la chiave resta solo in questo browser e non arriva mai al server di RealmForge.",
			"Reads handouts and scenes aloud on this device, with the \"Read aloud\" button. With your own ElevenLabs key you can use its voices: the key stays in this browser only and never reaches the RealmForge server.");

		///	<summary>The text "Voice of the browser", in the reader's language.</summary>
		public static string NarratorBrowser(LanguageCode lang) => T(lang, "Voce del browser", "Browser voice");

		///	<summary>The text "Free, the voices of this browser", in the reader's language.</summary>
		public static string NarratorBrowserSub(LanguageCode lang) => T(lang, "Gratis, le voci di questo browser", "Free, the voices of this browser");

		///	<summary>The text "Lifelike voices, with your own key", in the reader's language.</summary>
		public static string NarratorElevenSub(LanguageCode lang) => T(lang, "Voci realistiche, con la tua chiave", "Lifelike voices, with your own key");

		///	<summary>The text "Listen", in the reader's language.</summary>
		public static string NarratorListen(LanguageCode lang) => T(lang, "Ascolta", "Listen");

		///	<summary>The text "Your ElevenLabs account has no voices yet.", in the reader's language.</summary>
		public static string NarratorNoElevenVoices(LanguageCode lang) => T(lang, "Il tuo account ElevenLabs non ha ancora voci.", "Your ElevenLabs account has no voices yet.");

		///	<summary>The text "Voice", in the reader's language.</summary>
		public static string NarratorVoice(LanguageCode lang) => T(lang, "Voce", "Voice");

		///	<summary>The text "The most natural voice of the language", in the reader's language.</summary>
		public static string NarratorVoiceDefault(LanguageCode lang) => T(lang, "La voce più naturale della lingua", "The most natural voice of the language");

		///	<summary>The label "More natural" of the most human browser voices, in the reader's language.</summary>
		public static string NarratorNatural(LanguageCode lang) => T(lang, "Più naturale", "More natural");

		///	<summary>The text "Choose a voice", in the reader's language.</summary>
		public static string NarratorChooseVoice(LanguageCode lang) => T(lang, "Scegli una voce", "Choose a voice");

		///	<summary>The text "This browser offers no voices in this language.", in the reader's language.</summary>
		public static string NarratorNoVoices(LanguageCode lang) => T(lang, "Questo browser non offre voci in questa lingua.", "This browser offers no voices in this language.");

		///	<summary>
		///	The text "The voices of this browser are the old ones of the system. The most natural free voices are…", in the
		///	reader's language.
		///	</summary>
		public static string NarratorBetterVoices(LanguageCode lang) => T(lang,
			"Questo browser offre solo le voci di sistema più vecchie. Le voci gratuite più naturali sono quelle «Online (Natural)» di Microsoft Edge: apri RealmForge in Edge per usarle.",
			"This browser offers only the older system voices. The most natural free voices are the \"Online (Natural)\" ones of Microsoft Edge: open RealmForge in Edge to use them.");

		///	<summary>The text "Your ElevenLabs API key", in the reader's language.</summary>
		public static string NarratorKey(LanguageCode lang) => T(lang, "La tua chiave API di ElevenLabs", "Your ElevenLabs API key");

		///	<summary>The text "Save the key", in the reader's language.</summary>
		public static string NarratorKeySave(LanguageCode lang) => T(lang, "Salva la chiave", "Save the key");

		///	<summary>
		///	The text "You find it in ElevenLabs under My Account → API Keys. It is kept in this browser only…", in the reader's
		///	language.
		///	</summary>
		public static string NarratorKeyHint(LanguageCode lang) => T(lang,
			"La trovi su ElevenLabs in Il mio account → API Keys. Resta solo in questo browser: su un altro dispositivo va inserita di nuovo. Le letture usano i crediti del tuo account ElevenLabs.",
			"You find it in ElevenLabs under My Account → API Keys. It stays in this browser only: another device needs it again. The readings use the credits of your ElevenLabs account.");

		///	<summary>The text "Key kept in this browser", in the reader's language.</summary>
		public static string NarratorKeyKept(LanguageCode lang) => T(lang, "Chiave tenuta in questo browser", "Key kept in this browser");

		///	<summary>The text "Forget the key", in the reader's language.</summary>
		public static string NarratorKeyForget(LanguageCode lang) => T(lang, "Dimentica la chiave", "Forget the key");

		///	<summary>The text "ElevenLabs refused the key.", in the reader's language.</summary>
		public static string NarratorKeyRefused(LanguageCode lang) => T(lang, "ElevenLabs ha rifiutato la chiave.", "ElevenLabs refused the key.");

		///	<summary>Why ElevenLabs refused the key (wrong, without the permissions, no network), in the reader's language.</summary>
		public static string NarratorKeyError(string? error, LanguageCode lang) => error switch
		{
			"invalid_api_key" or "http_401" => T(lang,
				"ElevenLabs dice che la chiave non è valida: ricopiala per intero, senza spazi, o creane una nuova.",
				"ElevenLabs says the key is not valid: copy it whole, without spaces, or create a new one."),
			"missing_permissions" => T(lang,
				"La chiave non ha i permessi: su ElevenLabs, nella chiave, attiva «Text to Speech» e «Voices» (lettura), oppure creala senza restrizioni.",
				"The key lacks permissions: in ElevenLabs, on the key, turn on \"Text to Speech\" and \"Voices\" (read), or create it without restrictions."),
			"network" => T(lang, "ElevenLabs non risponde: controlla la connessione.", "ElevenLabs does not answer: check the connection."),
			_ => T(lang, $"ElevenLabs ha rifiutato la chiave ({error}).", $"ElevenLabs refused the key ({error}).")
		};

		///	<summary>The text "Speed", in the reader's language.</summary>
		public static string NarratorRate(LanguageCode lang) => T(lang, "Velocità", "Speed");

		///	<summary>The text "Read aloud", in the reader's language.</summary>
		public static string NarratorRead(LanguageCode lang) => T(lang, "Leggi ad alta voce", "Read aloud");

		///	<summary>The text "Stop", in the reader's language.</summary>
		public static string NarratorStop(LanguageCode lang) => T(lang, "Ferma", "Stop");

		///	<summary>The label of an ElevenLabs voice the account could not use, in the reader's language.</summary>
		public static string NarratorPaidVoice(LanguageCode lang) => T(lang, "Serve un piano a pagamento", "Needs a paid plan");

		///	<summary>Why a reading did not work (the code the script gives back), in the reader's language.</summary>
		public static string NarratorReadError(string? code, LanguageCode lang) => code switch
		{
			"key" => NarratorKeyRefused(lang),
			"paid" => T(lang,
				"ElevenLabs non permette questa voce col piano gratuito: le voci aggiunte dalla Voice Library servono un piano a pagamento. Scegli una voce predefinita o una creata da te.",
				"ElevenLabs does not allow this voice on the free plan: voices added from the Voice Library need a paid plan. Choose a default voice or one you made."),
			"quota" => T(lang, "Hai finito i crediti ElevenLabs di questo mese.", "You have used up this month's ElevenLabs credits."),
			"permissions" => T(lang,
				"La chiave non ha il permesso «Text to Speech»: attivalo su ElevenLabs, nella chiave.",
				"The key lacks the \"Text to Speech\" permission: turn it on in ElevenLabs, on the key."),
			"voice" => T(lang, "Questa voce non è più nel tuo account ElevenLabs.", "This voice is no longer in your ElevenLabs account."),
			"busy" => T(lang, "ElevenLabs è occupato: riprova tra poco.", "ElevenLabs is busy: try again in a moment."),
			"unusual" => T(lang,
				"ElevenLabs ha sospeso il piano gratuito per attività insolita (per esempio una VPN): controlla il tuo account su ElevenLabs.",
				"ElevenLabs paused the free plan for unusual activity (a VPN, for example): check your ElevenLabs account."),
			null or "" or "failed" or "blocked" => NarratorFailed(lang),
			_ => T(lang, $"La lettura non è riuscita (ElevenLabs: {code}).", $"The reading did not work (ElevenLabs: {code}).")
		};

		///	<summary>How many voices of the account the plan does not allow, hidden from the list, in the reader's language.</summary>
		public static string NarratorHiddenVoices(int count, LanguageCode lang) => T(lang,
			count == 1
				? "1 voce della Voice Library è nascosta: col piano gratuito ElevenLabs non la permette fuori dal suo sito."
				: $"{count} voci della Voice Library sono nascoste: col piano gratuito ElevenLabs non le permette fuori dal suo sito.",
			count == 1
				? "1 Voice Library voice is hidden: on the free plan ElevenLabs does not allow it outside its site."
				: $"{count} Voice Library voices are hidden: on the free plan ElevenLabs does not allow them outside its site.");

		///	<summary>The hint shown when the key may not read the plan of the account, in the reader's language.</summary>
		public static string NarratorPlanUnknown(LanguageCode lang) => T(lang,
			"La chiave non può leggere il tuo piano, quindi mostro tutte le voci. Per nascondere quelle che il piano non permette, attiva nella chiave il permesso «User» (lettura).",
			"The key may not read your plan, so all voices are shown. To hide the ones your plan does not allow, turn on the \"User\" (read) permission on the key.");

		///	<summary>The placeholder of the search among the voices, in the reader's language.</summary>
		public static string NarratorSearch(LanguageCode lang) => T(lang, "Cerca per nome o descrizione", "Search by name or description");

		///	<summary>The "any" choice of a filter of the voices (kind, gender, age, accent, use), in the reader's language.</summary>
		public static string NarratorFilterAny(string filter, LanguageCode lang) => filter switch
		{
			"kind" => T(lang, "Tipo", "Kind"),
			"gender" => T(lang, "Genere", "Gender"),
			"age" => T(lang, "Età", "Age"),
			"accent" => T(lang, "Accento", "Accent"),
			_ => T(lang, "Uso", "Use")
		};

		///	<summary>The text "Clear filters", in the reader's language.</summary>
		public static string NarratorFilterClear(LanguageCode lang) => T(lang, "Azzera filtri", "Clear filters");

		///	<summary>How many voices the filters show out of all, in the reader's language.</summary>
		public static string NarratorShownCount(int shown, int all, LanguageCode lang) =>
			shown == all ? T(lang, $"{all} voci", $"{all} voices") : T(lang, $"{shown} voci su {all}", $"{shown} of {all} voices");

		///	<summary>The text "No voice matches the filters.", in the reader's language.</summary>
		public static string NarratorNoMatch(LanguageCode lang) => T(lang, "Nessuna voce corrisponde ai filtri.", "No voice matches the filters.");

		///	<summary>Where an ElevenLabs voice comes from (default, made by you, Voice Library), in the reader's language.</summary>
		public static string NarratorKind(string kind, LanguageCode lang) => kind switch
		{
			"premade" => T(lang, "Predefinite", "Default"),
			"library" => T(lang, "Voice Library", "Voice Library"),
			_ => T(lang, "Create da te", "Made by you")
		};

		///	<summary>The gender label of an ElevenLabs voice, in the reader's language.</summary>
		public static string NarratorGender(string gender, LanguageCode lang) => gender switch
		{
			"male" => T(lang, "Maschile", "Male"),
			"female" => T(lang, "Femminile", "Female"),
			"neutral" or "non-binary" or "non binary" => T(lang, "Neutra", "Neutral"),
			_ => char.ToUpperInvariant(gender[0]) + gender[1..]
		};

		///	<summary>The age label of an ElevenLabs voice, in the reader's language.</summary>
		public static string NarratorAge(string age, LanguageCode lang) => age switch
		{
			"young" => T(lang, "Giovane", "Young"),
			"middle aged" or "middle-aged" => T(lang, "Adulta", "Middle-aged"),
			"old" => T(lang, "Anziana", "Old"),
			_ => char.ToUpperInvariant(age[0]) + age[1..]
		};

		///	<summary>The text "The reading did not work.", in the reader's language.</summary>
		public static string NarratorFailed(LanguageCode lang) => T(lang, "La lettura non è riuscita.", "The reading did not work.");

		///	<summary>The sample the narrator reads to try a voice, in the reader's language.</summary>
		public static string NarratorSample(LanguageCode lang) => T(lang,
			"La pioggia batte sulle pietre della cripta. Dal buio, qualcosa vi osserva.",
			"Rain drums on the stones of the crypt. From the dark, something is watching you.");

		///	<summary>The button that reads a text to the whole table, or that it is being prepared, in the reader's language.</summary>
		public static string ReadingStart(bool busy, LanguageCode lang) => busy
			? T(lang, "Preparo la voce…", "Preparing the voice…") : T(lang, "Leggi a tutto il tavolo", "Read to the whole table");

		///	<summary>What reading to the whole table does, in the reader's language.</summary>
		public static string ReadingStartHint(LanguageCode lang) => T(lang,
			"La sentono tutti gli schermi collegati al tavolo. Con ElevenLabs l'audio si crea una volta sola, con la tua chiave, e gli altri ricevono solo quello.",
			"Every screen connected to the table hears it. With ElevenLabs the audio is made only once, with your key, and the others receive just that.");

		///	<summary>The text "Being read to the table", in the reader's language.</summary>
		public static string ReadingNow(LanguageCode lang) => T(lang, "Lettura al tavolo", "Being read to the table");

		///	<summary>The browser waits for a tap before it plays, in the reader's language.</summary>
		public static string ReadingBlocked(LanguageCode lang) => T(lang, "Premi Ascolta per sentire la lettura", "Press Listen to hear the reading");

		///	<summary>The button "Listen", in the reader's language.</summary>
		public static string ReadingListen(LanguageCode lang) => T(lang, "Ascolta", "Listen");

		///	<summary>The button that silences the reading on this screen, in the reader's language.</summary>
		public static string ReadingSilence(LanguageCode lang) => T(lang, "Silenzia qui", "Silence here");

		///	<summary>The button that stops the reading for everyone, in the reader's language.</summary>
		public static string ReadingStopAll(LanguageCode lang) => T(lang, "Ferma per tutti", "Stop for everyone");

		///	<summary>A text too long to be read to the table, in the reader's language.</summary>
		public static string ReadingTooLong(LanguageCode lang) => T(lang, "Il testo è troppo lungo per leggerlo al tavolo.", "The text is too long to read to the table.");

		///	<summary>The players are shown no map, in the reader's language.</summary>
		public static string ReadingNoMap(LanguageCode lang) => T(lang,
			"Mostra prima una mappa ai giocatori: la lettura arriva agli schermi che la seguono.",
			"Show a map to the players first: the reading reaches the screens that follow it.");

		///	<summary>The reading could not be started, in the reader's language.</summary>
		public static string ReadingFailed(LanguageCode lang) => T(lang, "La lettura al tavolo non è partita: riprova.", "The reading to the table did not start: try again.");
	}
}
