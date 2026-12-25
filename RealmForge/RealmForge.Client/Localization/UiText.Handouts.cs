using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the handouts: letters, clues and pictures revealed to the players.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Handouts", in the reader's language.</summary>
		public static string CampaignTabHandouts(LanguageCode lang) => T(lang, "Handout", "Handouts");

		///	<summary>
		///	The text "Prepare letters, clues, portraits and maps that are not tactical; reveal…", in the reader's
		///	language.
		///	</summary>
		public static string HandoutsHintMaster(LanguageCode lang) => T(lang,
			"Prepara lettere, indizi, ritratti e mappe non tattiche; rivelali durante la sessione: si aprono sullo schermo dei giocatori al tavolo, ognuno nella propria lingua.",
			"Prepare letters, clues, portraits and maps that are not tactical; reveal them during the session: they open on the players' screens at the table, each in their own language.");

		///	<summary>The text "The documents and clues the master showed you.", in the reader's language.</summary>
		public static string HandoutsHintPlayer(LanguageCode lang) => T(lang, "I documenti e gli indizi che il master vi ha mostrato.", "The documents and clues the master showed you.");

		///	<summary>The text "No handouts yet.", in the reader's language.</summary>
		public static string HandoutsEmptyMaster(LanguageCode lang) => T(lang, "Nessun handout ancora.", "No handouts yet.");

		///	<summary>The text "The master has not shown you any handout yet.", in the reader's language.</summary>
		public static string HandoutsEmptyPlayer(LanguageCode lang) => T(lang, "Il master non vi ha ancora mostrato nessun handout.", "The master has not shown you any handout yet.");

		///	<summary>
		///	The hint "Create documents, letters or riddles to show the players at the table.", in the reader's
		///	language.
		///	</summary>
		public static string HandoutsEmptyHint(LanguageCode lang) => T(lang, "Crea documenti, lettere o enigmi da mostrare ai giocatori al tavolo.", "Create documents, letters or riddles to show the players at the table.");

		///	<summary>The text "Language", in the reader's language.</summary>
		public static string HandoutLanguage(LanguageCode lang) => T(lang, "Lingua", "Language");

		///	<summary>The placeholder "e.g. The burgomaster's sealed letter", in the reader's language.</summary>
		public static string HandoutTitlePlaceholder(LanguageCode lang) => T(lang, "es. Lettera sigillata del borgomastro", "e.g. The burgomaster's sealed letter");

		///	<summary>The placeholder "Write the content of the handout…", in the reader's language.</summary>
		public static string HandoutBodyPlaceholder(LanguageCode lang) => T(lang, "Scrivi il contenuto dell'handout…", "Write the content of the handout…");

		///	<summary>The text "Riddle", in the reader's language.</summary>
		public static string HandoutPuzzle(LanguageCode lang) => T(lang, "Enigma", "Riddle");

		///	<summary>The text "Solved", in the reader's language.</summary>
		public static string HandoutSolved(LanguageCode lang) => T(lang, "Risolto", "Solved");

		///	<summary>The text "New handout", in the reader's language.</summary>
		public static string HandoutNew(LanguageCode lang) => T(lang, "Nuovo handout", "New handout");

		///	<summary>The title "Title", in the reader's language.</summary>
		public static string HandoutTitle(LanguageCode lang) => T(lang, "Titolo", "Title");

		///	<summary>The text "Text (Markdown)", in the reader's language.</summary>
		public static string HandoutBody(LanguageCode lang) => T(lang, "Testo (Markdown)", "Text (Markdown)");

		///	<summary>The text "Picture", in the reader's language.</summary>
		public static string HandoutImage(LanguageCode lang) => T(lang, "Immagine", "Picture");

		///	<summary>
		///	The hint "One language is enough: whoever reads the other one sees the one written.", in the reader's
		///	language.
		///	</summary>
		public static string HandoutLanguagesHint(LanguageCode lang) => T(lang, "Basta una lingua: chi legge nell'altra vede quella scritta.", "One language is enough: whoever reads the other one sees the one written.");

		///	<summary>The title "A title is needed, in one language at least.", in the reader's language.</summary>
		public static string HandoutNeedsTitle(LanguageCode lang) => T(lang, "Serve un titolo, in almeno una lingua.", "A title is needed, in one language at least.");

		///	<summary>The text "Reveal", in the reader's language.</summary>
		public static string HandoutReveal(LanguageCode lang) => T(lang, "Rivela", "Reveal");

		///	<summary>The text "Show again", in the reader's language.</summary>
		public static string HandoutRevealAgain(LanguageCode lang) => T(lang, "Mostra di nuovo", "Show again");

		///	<summary>The text "Hide from the players", in the reader's language.</summary>
		public static string HandoutHide(LanguageCode lang) => T(lang, "Nascondi ai giocatori", "Hide from the players");

		///	<summary>The text "Behind the screen", in the reader's language.</summary>
		public static string HandoutHidden(LanguageCode lang) => T(lang, "Dietro lo schermo", "Behind the screen");

		///	<summary>The text "Revealed {at}", with at, in the reader's language.</summary>
		public static string HandoutRevealedAt(DateTimeOffset at, LanguageCode lang) => T(lang, $"Rivelato {FormatDateTime(at, lang)}", $"Revealed {FormatDateTime(at, lang)}");

		///	<summary>The text "Show as a scene in place of the map", in the reader's language.</summary>
		public static string SceneShow(LanguageCode lang) => T(lang, "Mostra come scena al posto della mappa", "Show as a scene in place of the map");

		///	<summary>The text "Back to the map", in the reader's language.</summary>
		public static string SceneEnd(LanguageCode lang) => T(lang, "Torna alla mappa", "Back to the map");

		///	<summary>The text "Scene", in the reader's language.</summary>
		public static string SceneActive(LanguageCode lang) => T(lang, "Scena", "Scene");

		///	<summary>The text "Handouts", in the reader's language.</summary>
		public static string VttToolHandouts(LanguageCode lang) => T(lang, "Handout", "Handouts");
	}
}
