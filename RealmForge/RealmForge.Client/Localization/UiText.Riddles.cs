using RealmForge.Shared.Enums;
using RealmForge.Shared.Puzzles;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the riddles lab and of the riddles in the handouts.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Riddle and ciphers", in the reader's language.</summary>
		public static string RiddleLab(LanguageCode lang) => T(lang, "Enigma e cifrari", "Riddle and ciphers");

		///	<summary>The text "Answer", in the reader's language.</summary>
		public static string RiddleAnswer(LanguageCode lang) => T(lang, "Soluzione", "Answer");

		///	<summary>
		///	The hint "The accepted answers, split by | (empty: no riddle)", in the reader's language.
		///	</summary>
		public static string RiddleAnswerHint(LanguageCode lang) => T(lang, "Le risposte accettate, separate da | (vuoto: nessun enigma)", "The accepted answers, split by | (empty: no riddle)");

		///	<summary>The text "Opens the door", in the reader's language.</summary>
		public static string RiddleDoor(LanguageCode lang) => T(lang, "Apre la porta", "Opens the door");

		///	<summary>The text "None", in the reader's language.</summary>
		public static string RiddleNoDoor(LanguageCode lang) => T(lang, "Nessuna", "None");

		///	<summary>The text "Cipher", in the reader's language.</summary>
		public static string RiddleCipher(LanguageCode lang) => T(lang, "Cifrario", "Cipher");

		///	<summary>The text "Shift (e.g. 3)", in the reader's language.</summary>
		public static string RiddleShift(LanguageCode lang) => T(lang, "Spostamento (es. 3)", "Shift (e.g. 3)");

		///	<summary>The text "Keyword", in the reader's language.</summary>
		public static string RiddleKeyword(LanguageCode lang) => T(lang, "Parola chiave", "Keyword");

		///	<summary>The text "The plain message", in the reader's language.</summary>
		public static string RiddlePlain(LanguageCode lang) => T(lang, "Il messaggio in chiaro", "The plain message");

		///	<summary>The text "Add to the text", in the reader's language.</summary>
		public static string RiddleInsert(LanguageCode lang) => T(lang, "Inserisci nel testo", "Add to the text");

		///	<summary>The text "Use the message as the answer", in the reader's language.</summary>
		public static string RiddleUseAnswer(LanguageCode lang) => T(lang, "Usa il messaggio come soluzione", "Use the message as the answer");

		///	<summary>The text "Catalogue of environmental riddles", in the reader's language.</summary>
		public static string RiddleCatalog(LanguageCode lang) => T(lang, "Catalogo di enigmi ambientali", "Catalogue of environmental riddles");

		///	<summary>
		///	The text "Hints for whoever passes the check (for you only):", in the reader's language.
		///	</summary>
		public static string RiddleHintsFor(LanguageCode lang) => T(lang, "Indizi per chi supera la prova (solo per te):", "Hints for whoever passes the check (for you only):");

		///	<summary>The text "Use this riddle", in the reader's language.</summary>
		public static string RiddleUse(LanguageCode lang) => T(lang, "Usa questo enigma", "Use this riddle");

		///	<summary>The text "Your answer…", in the reader's language.</summary>
		public static string RiddleYourAnswer(LanguageCode lang) => T(lang, "La vostra risposta…", "Your answer…");

		///	<summary>The text "Try", in the reader's language.</summary>
		public static string RiddleTry(LanguageCode lang) => T(lang, "Prova", "Try");

		///	<summary>The text "Nothing happens. That is not the answer.", in the reader's language.</summary>
		public static string RiddleWrong(LanguageCode lang) => T(lang, "Non succede nulla. Non è la risposta giusta.", "Nothing happens. That is not the answer.");

		///	<summary>
		///	The text "Riddle solved by {by}." when by is { Length: &gt; 0 }, else "Riddle solved.", with by, in the
		///	reader's language.
		///	</summary>
		public static string RiddleSolved(string? by, LanguageCode lang) => by is { Length: > 0 }
			? T(lang, $"Enigma risolto da {by}.", $"Riddle solved by {by}.")
			: T(lang, "Enigma risolto.", "Riddle solved.");

		///	<summary>The text "A door opens on the map.", in the reader's language.</summary>
		public static string RiddleDoorOpened(LanguageCode lang) => T(lang, "Una porta si apre sulla mappa.", "A door opens on the map.");

		///	<summary>The name of each cipher kind, in the reader's language.</summary>
		public static string CipherName(CipherKind kind, LanguageCode lang) => kind switch
		{
			CipherKind.Caesar => T(lang, "Cesare (spostamento)", "Caesar (shift)"),
			CipherKind.Vigenere => T(lang, "Vigenère (parola chiave)", "Vigenère (keyword)"),
			CipherKind.Atbash => T(lang, "Atbash (alfabeto rovesciato)", "Atbash (reversed alphabet)"),
			CipherKind.Runes => T(lang, "Rune", "Runes"),
			CipherKind.Draconic => T(lang, "Draconico", "Draconic"),
			_ => T(lang, "Numeri (A=1 … Z=26)", "Numbers (A=1 … Z=26)")
		};
	}
}
