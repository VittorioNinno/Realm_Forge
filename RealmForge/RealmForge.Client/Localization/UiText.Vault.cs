using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the vault: the Obsidian notes of a campaign, for its masters.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Vault", in the reader's language.</summary>
		public static string CampaignTabVault(LanguageCode lang) => T(lang, "Vault", "Vault");

		///	<summary>The text "Vault notes", in the reader's language.</summary>
		public static string VttToolVault(LanguageCode lang) => T(lang, "Note del vault", "Vault notes");

		///	<summary>
		///	The text of an empty list "Upload your Obsidian vault (the folder or a .zip): the notes stay with the…",
		///	in the reader's language.
		///	</summary>
		public static string VaultEmpty(LanguageCode lang) => T(lang,
			"Carica il tuo vault di Obsidian (la cartella o un .zip): le note restano solo ai master della campagna, con link, immagini, callout e tag, da sfogliare qui o al tavolo.",
			"Upload your Obsidian vault (the folder or a .zip): the notes stay with the campaign's masters only, with links, pictures, callouts and tags, to browse here or at the table.");

		///	<summary>The text "Back", in the reader's language.</summary>
		public static string VaultBack(LanguageCode lang) => T(lang, "Indietro", "Back");

		///	<summary>The text "Forward", in the reader's language.</summary>
		public static string VaultForward(LanguageCode lang) => T(lang, "Avanti", "Forward");

		///	<summary>The text "Notes", in the reader's language.</summary>
		public static string VaultFiles(LanguageCode lang) => T(lang, "Note", "Notes");

		///	<summary>The text "Search the notes or #tag…", in the reader's language.</summary>
		public static string VaultSearch(LanguageCode lang) => T(lang, "Cerca nelle note o #tag…", "Search the notes or #tag…");

		///	<summary>The text "No note found.", in the reader's language.</summary>
		public static string VaultNoHits(LanguageCode lang) => T(lang, "Nessuna nota trovata.", "No note found.");

		///	<summary>The text "Pick a note from the list.", in the reader's language.</summary>
		public static string VaultPick(LanguageCode lang) => T(lang, "Scegli una nota dall'elenco.", "Pick a note from the list.");

		///	<summary>The text "Upload folder", in the reader's language.</summary>
		public static string VaultUploadFolder(LanguageCode lang) => T(lang, "Carica cartella", "Upload folder");

		///	<summary>
		///	The hint "The new vault replaces the current one: notes (.md) up to 1 MB, pictures up…", in the reader's
		///	language.
		///	</summary>
		public static string VaultUploadHint(LanguageCode lang) => T(lang,
			"Il nuovo vault sostituisce quello attuale: note (.md) fino a 1 MB, immagini fino a 4 MB, 100 MB in tutto.",
			"The new vault replaces the current one: notes (.md) up to 1 MB, pictures up to 4 MB, 100 MB in all.");

		///	<summary>
		///	The text "Uploading… {done} of {total} files", with done and total, in the reader's language.
		///	</summary>
		public static string VaultUploading(int done, int total, LanguageCode lang) => T(lang, $"Caricamento… {done} di {total} file", $"Uploading… {done} of {total} files");

		///	<summary>The text "Remove vault", in the reader's language.</summary>
		public static string VaultClear(LanguageCode lang) => T(lang, "Rimuovi vault", "Remove vault");

		///	<summary>
		///	The confirmation "Remove the vault from this campaign? The uploaded notes and pictures are…", in the
		///	reader's language.
		///	</summary>
		public static string VaultClearConfirm(LanguageCode lang) => T(lang,
			"Rimuovere il vault da questa campagna? Le note e le immagini caricate vengono eliminate (i file sul tuo computer restano).",
			"Remove the vault from this campaign? The uploaded notes and pictures are deleted (the files on your computer stay).");

		///	<summary>
		///	The text "The note “{name}” is not in the vault.", with name, in the reader's language.
		///	</summary>
		public static string VaultMissing(string name, LanguageCode lang) => T(lang, $"La nota «{name}» non è nel vault.", $"The note \"{name}\" is not in the vault.");

		///	<summary>
		///	The text "The vault goes past the limits (5000 files, 100 MB): part of it was not…", in the reader's
		///	language.
		///	</summary>
		public static string VaultFull(LanguageCode lang) => T(lang, "Il vault supera i limiti (5000 file, 100 MB): una parte non è stata caricata.", "The vault goes past the limits (5000 files, 100 MB): part of it was not uploaded.");

		///	<summary>The error "Upload stopped: try again.", in the reader's language.</summary>
		public static string VaultUploadFailed(LanguageCode lang) => T(lang, "Caricamento interrotto: riprova.", "Upload stopped: try again.");

		///	<summary>The error "This .zip cannot be read.", in the reader's language.</summary>
		public static string VaultZipFailed(LanguageCode lang) => T(lang, "Non riesco a leggere questo .zip.", "This .zip cannot be read.");

		///	<summary>The text "No note (.md) or picture found.", in the reader's language.</summary>
		public static string VaultNothing(LanguageCode lang) => T(lang, "Nessuna nota (.md) o immagine trovata.", "No note (.md) or picture found.");

		///	<summary>
		///	The text "1 note links here" when count == 1, else "{count} notes link here", with count, in the reader's
		///	language.
		///	</summary>
		public static string VaultBacklinks(int count, LanguageCode lang) => count == 1
			? T(lang, "1 nota collega qui", "1 note links here")
			: T(lang, $"{count} note collegano qui", $"{count} notes link here");

		///	<summary>The figures of a vault: notes, pictures, size and last upload, in the reader's language.</summary>
		public static string VaultStats(int notes, int images, long bytes, DateTimeOffset? updated, LanguageCode lang)
		{
			var size = bytes >= 1024 * 1024 ? $"{bytes / 1024d / 1024d:0.#} MB" : $"{Math.Max(1, bytes / 1024)} KB";
			var when = updated is { } at ? " · " + FormatDateTime(at, lang) : string.Empty;
			return T(lang, $"{notes} note · {images} immagini · {size}{when}", $"{notes} notes · {images} pictures · {size}{when}");
		}
	}
}
