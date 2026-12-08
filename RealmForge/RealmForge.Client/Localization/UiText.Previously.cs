using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of "Nella puntata precedente…" in the session editor.</summary>
	public static partial class UiText
	{
		public static string PreviouslyTitle(LanguageCode lang) => T(lang, "Nella puntata precedente…", "Previously…");
		public static string PreviouslyFrom(int number, string title, LanguageCode lang) => T(lang,
			$"dal resoconto della sessione {number}{(string.IsNullOrWhiteSpace(title) ? null : $" · {title}")}",
			$"from the recap of session {number}{(string.IsNullOrWhiteSpace(title) ? null : $" · {title}")}");
		public static string PreviouslyNone(LanguageCode lang) => T(lang,
			"Scrivi il resoconto di una sessione: da lì nascerà il riassunto da leggere all'inizio della successiva.",
			"Write the recap of a session: the summary to read at the start of the next one comes from there.");
		public static string PreviouslyWrite(LanguageCode lang) => T(lang, "Scrivi il riassunto", "Write the summary");
		public static string PreviouslyHint(bool model, LanguageCode lang) => model
			? T(lang, "Lo scrive l'assistente avanzato, già scaricato in questo browser.", "Written by the advanced assistant, already downloaded in this browser.")
			: T(lang, "Lo compone l'assistente semplice dai momenti chiave del resoconto. Con l'assistente avanzato scaricato (dalla creazione del personaggio) lo scrive il modello.",
				"The simple assistant puts it together from the key moments of the recap. With the advanced assistant downloaded (from character creation) the model writes it.");
		public static string PreviouslyUse(LanguageCode lang) => T(lang, "Aggiungi in cima al piano", "Add on top of the plan");
		public static string PreviouslySpeak(LanguageCode lang) => T(lang, "Leggi ad alta voce", "Read aloud");
		public static string PreviouslyHush(LanguageCode lang) => T(lang, "Ferma la lettura", "Stop reading");
		public static string PreviouslyAgain(LanguageCode lang) => T(lang, "Riscrivi", "Rewrite");
		public static string PreviouslyEngine(bool model, LanguageCode lang) => model
			? T(lang, "Scritto dall'assistente avanzato", "Written by the advanced assistant")
			: T(lang, "Composto dall'assistente semplice", "Put together by the simple assistant");
		public static string PreviouslyNoVoice(LanguageCode lang) => T(lang, "Questo browser non ha voci per la lettura.", "This browser has no voices to read with.");
	}
}
