using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the snapshots of the map: the button at the table, the dialog, the gallery of the sessions and of the recap.</summary>
	public static partial class UiText
	{
		///	<summary>The title "Map snapshot", in the reader's language.</summary>
		public static string SnapTitle(LanguageCode lang) => T(lang, "Istantanea della mappa", "Map snapshot");

		///	<summary>The text "Map snapshot: keep a moment in the session", in the reader's language.</summary>
		public static string SnapButton(LanguageCode lang) => T(lang, "Istantanea della mappa: salva un momento nella sessione", "Map snapshot: keep a moment in the session");

		///	<summary>
		///	The introduction "Keeps the map with its tokens in tonight's session. It is made as the…" when master,
		///	else "Keeps the map as you see it in tonight's session: every member of the table…", with master, in the
		///	reader's language.
		///	</summary>
		public static string SnapIntro(bool master, LanguageCode lang) => master
			? T(lang, "Salva la mappa con i segnalini nella sessione di stasera. È fatta come la vedono i giocatori: niente segnalini nascosti, niente nebbia svelata, niente barre.",
				"Keeps the map with its tokens in tonight's session. It is made as the players see it: no hidden tokens, no uncovered fog, no bars.")
			: T(lang, "Salva la mappa come la vedi tu nella sessione di stasera: vedranno l'immagine tutti i membri del tavolo, nel riepilogo della prossima puntata.",
				"Keeps the map as you see it in tonight's session: every member of the table will see it, in the recap of the next episode.");

		///	<summary>The text "Caption (optional)", in the reader's language.</summary>
		public static string SnapCaption(LanguageCode lang) => T(lang, "Didascalia (facoltativa)", "Caption (optional)");

		///	<summary>The hint "E.g. The dragon breaks down the gate", in the reader's language.</summary>
		public static string SnapCaptionHint(LanguageCode lang) => T(lang, "Es. Il drago sfonda il portone", "E.g. The dragon breaks down the gate");

		///	<summary>The text "What I see", in the reader's language.</summary>
		public static string SnapModeView(LanguageCode lang) => T(lang, "Quello che vedo", "What I see");

		///	<summary>The text "The whole map", in the reader's language.</summary>
		public static string SnapModeMap(LanguageCode lang) => T(lang, "Tutta la mappa", "The whole map");

		///	<summary>The text "Capture and save", in the reader's language.</summary>
		public static string SnapTake(LanguageCode lang) => T(lang, "Scatta e salva", "Capture and save");

		///	<summary>The text "Capturing…", in the reader's language.</summary>
		public static string SnapBusy(LanguageCode lang) => T(lang, "Sto scattando…", "Capturing…");

		///	<summary>The text "Snapshot saved in the session.", in the reader's language.</summary>
		public static string SnapSaved(LanguageCode lang) => T(lang, "Istantanea salvata nella sessione.", "Snapshot saved in the session.");

		///	<summary>
		///	The text "There is no session being played: ask the master to create one.", in the reader's language.
		///	</summary>
		public static string SnapNoSession(LanguageCode lang) => T(lang,
			"Non c'è una sessione in corso: chiedi al master di crearne una.", "There is no session being played: ask the master to create one.");

		///	<summary>
		///	The text "Too many snapshots in this session: remove a few.", in the reader's language.
		///	</summary>
		public static string SnapTooMany(LanguageCode lang) => T(lang, "Troppe istantanee in questa sessione: eliminane qualcuna.", "Too many snapshots in this session: remove a few.");

		///	<summary>The error "The snapshot could not be taken.", in the reader's language.</summary>
		public static string SnapFailed(LanguageCode lang) => T(lang, "Non sono riuscito a scattare l'istantanea.", "The snapshot could not be taken.");

		///	<summary>
		///	The text "The picture is too big: try a smaller part of the map.", in the reader's language.
		///	</summary>
		public static string SnapTooBig(LanguageCode lang) => T(lang, "L'immagine è troppo pesante: prova con una porzione più piccola della mappa.", "The picture is too big: try a smaller part of the map.");

		///	<summary>The text "Snapshots ({count})", with count, in the reader's language.</summary>
		public static string SnapGallery(int count, LanguageCode lang) => T(lang, $"Istantanee ({count})", $"Snapshots ({count})");

		///	<summary>The text "by {author}", with author, in the reader's language.</summary>
		public static string SnapBy(string author, LanguageCode lang) => T(lang, $"di {author}", $"by {author}");

		///	<summary>The text "Open the picture", in the reader's language.</summary>
		public static string SnapOpen(LanguageCode lang) => T(lang, "Apri l'immagine", "Open the picture");

		///	<summary>The text "Edit the caption", in the reader's language.</summary>
		public static string SnapEditCaption(LanguageCode lang) => T(lang, "Modifica la didascalia", "Edit the caption");

		///	<summary>The text "Remove the snapshot", in the reader's language.</summary>
		public static string SnapRemove(LanguageCode lang) => T(lang, "Elimina l'istantanea", "Remove the snapshot");

		///	<summary>The confirmation "Remove this snapshot from the session?", in the reader's language.</summary>
		public static string SnapRemoveConfirm(LanguageCode lang) => T(lang, "Eliminare questa istantanea dalla sessione?", "Remove this snapshot from the session?");

		///	<summary>The text "No caption", in the reader's language.</summary>
		public static string SnapNoCaption(LanguageCode lang) => T(lang, "Senza didascalia", "No caption");

		///	<summary>The title "Pictures from last time", in the reader's language.</summary>
		public static string SnapPreviousTitle(LanguageCode lang) => T(lang, "Le immagini della volta scorsa", "Pictures from last time");

		///	<summary>The text "Snapshot", in the reader's language.</summary>
		public static string SnapPrint(LanguageCode lang) => T(lang, "Istantanea", "Snapshot");
	}
}
