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

		///	<summary>The text "Keep on this device", in the reader's language.</summary>
		public static string NarratorKeySave(LanguageCode lang) => T(lang, "Tienila su questo dispositivo", "Keep on this device");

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

		///	<summary>The text "The reading did not work.", in the reader's language.</summary>
		public static string NarratorFailed(LanguageCode lang) => T(lang, "La lettura non è riuscita.", "The reading did not work.");

		///	<summary>The sample the narrator reads to try a voice, in the reader's language.</summary>
		public static string NarratorSample(LanguageCode lang) => T(lang,
			"La pioggia batte sulle pietre della cripta. Dal buio, qualcosa vi osserva.",
			"Rain drums on the stones of the crypt. From the dark, something is watching you.");
	}
}
