using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of "Nella puntata precedente…" in the session editor.</summary>
	public static partial class UiText
	{
		///	<summary>The title "Previously…", in the reader's language.</summary>
		public static string PreviouslyTitle(LanguageCode lang) => T(lang, "Nella puntata precedente…", "Previously…");

		///	<summary>
		///	The text "from the recap of session {number}{ · {title}}", with number and title, in the reader's
		///	language.
		///	</summary>
		public static string PreviouslyFrom(int number, string title, LanguageCode lang) => T(lang,
			$"dal resoconto della sessione {number}{(string.IsNullOrWhiteSpace(title) ? null : $" · {title}")}",
			$"from the recap of session {number}{(string.IsNullOrWhiteSpace(title) ? null : $" · {title}")}");

		///	<summary>
		///	The text "Write the recap of a session: the summary to read at the start of the next…", in the reader's
		///	language.
		///	</summary>
		public static string PreviouslyNone(LanguageCode lang) => T(lang,
			"Scrivi il resoconto di una sessione: da lì nascerà il riassunto da leggere all'inizio della successiva.",
			"Write the recap of a session: the summary to read at the start of the next one comes from there.");

		///	<summary>The text "Write the summary", in the reader's language.</summary>
		public static string PreviouslyWrite(LanguageCode lang) => T(lang, "Scrivi il riassunto", "Write the summary");

		///	<summary>
		///	The hint "Written by the advanced assistant, already downloaded in this browser." when model, else "The
		///	simple assistant puts it together from the key moments of the recap.…", with model, in the reader's
		///	language.
		///	</summary>
		public static string PreviouslyHint(bool model, LanguageCode lang) => model
			? T(lang, "Lo scrive l'assistente avanzato, già scaricato in questo browser.", "Written by the advanced assistant, already downloaded in this browser.")
			: T(lang, "Lo compone l'assistente semplice dai momenti chiave del resoconto. Con l'assistente avanzato scaricato (dalla creazione del personaggio) lo scrive il modello.",
				"The simple assistant puts it together from the key moments of the recap. With the advanced assistant downloaded (from character creation) the model writes it.");

		///	<summary>The text "Add on top of the plan", in the reader's language.</summary>
		public static string PreviouslyUse(LanguageCode lang) => T(lang, "Aggiungi in cima al piano", "Add on top of the plan");

		///	<summary>The text "Read aloud", in the reader's language.</summary>
		public static string PreviouslySpeak(LanguageCode lang) => T(lang, "Leggi ad alta voce", "Read aloud");

		///	<summary>The text "Stop reading", in the reader's language.</summary>
		public static string PreviouslyHush(LanguageCode lang) => T(lang, "Ferma la lettura", "Stop reading");

		///	<summary>The text "Rewrite", in the reader's language.</summary>
		public static string PreviouslyAgain(LanguageCode lang) => T(lang, "Riscrivi", "Rewrite");

		///	<summary>
		///	The text "Written by the advanced assistant" when model, else "Put together by the simple assistant",
		///	with model, in the reader's language.
		///	</summary>
		public static string PreviouslyEngine(bool model, LanguageCode lang) => model
			? T(lang, "Scritto dall'assistente avanzato", "Written by the advanced assistant")
			: T(lang, "Composto dall'assistente semplice", "Put together by the simple assistant");

		///	<summary>The text "This browser has no voices to read with.", in the reader's language.</summary>
		public static string PreviouslyNoVoice(LanguageCode lang) => T(lang, "Questo browser non ha voci per la lettura.", "This browser has no voices to read with.");
	}
}
