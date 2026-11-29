using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the vault: the Obsidian notes of a campaign, for its masters.</summary>
	public static partial class UiText
	{
		public static string CampaignTabVault(LanguageCode lang) => T(lang, "Vault", "Vault");
		public static string VttToolVault(LanguageCode lang) => T(lang, "Note del vault", "Vault notes");
		public static string VaultEmpty(LanguageCode lang) => T(lang,
			"Carica il tuo vault di Obsidian (la cartella o un .zip): le note restano solo ai master della campagna, con link, immagini, callout e tag, da sfogliare qui o al tavolo.",
			"Upload your Obsidian vault (the folder or a .zip): the notes stay with the campaign's masters only, with links, pictures, callouts and tags, to browse here or at the table.");
		public static string VaultBack(LanguageCode lang) => T(lang, "Indietro", "Back");
		public static string VaultForward(LanguageCode lang) => T(lang, "Avanti", "Forward");
		public static string VaultFiles(LanguageCode lang) => T(lang, "Note", "Notes");
		public static string VaultSearch(LanguageCode lang) => T(lang, "Cerca nelle note o #tag…", "Search the notes or #tag…");
		public static string VaultNoHits(LanguageCode lang) => T(lang, "Nessuna nota trovata.", "No note found.");
		public static string VaultPick(LanguageCode lang) => T(lang, "Scegli una nota dall'elenco.", "Pick a note from the list.");
		public static string VaultUploadFolder(LanguageCode lang) => T(lang, "Carica cartella", "Upload folder");
		public static string VaultUploadHint(LanguageCode lang) => T(lang,
			"Il nuovo vault sostituisce quello attuale: note (.md) fino a 1 MB, immagini fino a 4 MB, 100 MB in tutto.",
			"The new vault replaces the current one: notes (.md) up to 1 MB, pictures up to 4 MB, 100 MB in all.");
		public static string VaultUploading(int done, int total, LanguageCode lang) => T(lang, $"Caricamento… {done} di {total} file", $"Uploading… {done} of {total} files");
		public static string VaultClear(LanguageCode lang) => T(lang, "Rimuovi vault", "Remove vault");
		public static string VaultClearConfirm(LanguageCode lang) => T(lang,
			"Rimuovere il vault da questa campagna? Le note e le immagini caricate vengono eliminate (i file sul tuo computer restano).",
			"Remove the vault from this campaign? The uploaded notes and pictures are deleted (the files on your computer stay).");
		public static string VaultMissing(string name, LanguageCode lang) => T(lang, $"La nota «{name}» non è nel vault.", $"The note \"{name}\" is not in the vault.");
		public static string VaultFull(LanguageCode lang) => T(lang, "Il vault supera i limiti (5000 file, 100 MB): una parte non è stata caricata.", "The vault goes past the limits (5000 files, 100 MB): part of it was not uploaded.");
		public static string VaultUploadFailed(LanguageCode lang) => T(lang, "Caricamento interrotto: riprova.", "Upload stopped: try again.");
		public static string VaultZipFailed(LanguageCode lang) => T(lang, "Non riesco a leggere questo .zip.", "This .zip cannot be read.");
		public static string VaultNothing(LanguageCode lang) => T(lang, "Nessuna nota (.md) o immagine trovata.", "No note (.md) or picture found.");

		public static string VaultBacklinks(int count, LanguageCode lang) => count == 1
			? T(lang, "1 nota collega qui", "1 note links here")
			: T(lang, $"{count} note collegano qui", $"{count} notes link here");

		public static string VaultStats(int notes, int images, long bytes, DateTimeOffset? updated, LanguageCode lang)
		{
			var size = bytes >= 1024 * 1024 ? $"{bytes / 1024d / 1024d:0.#} MB" : $"{Math.Max(1, bytes / 1024)} KB";
			var when = updated is { } at ? " · " + FormatDateTime(at, lang) : string.Empty;
			return T(lang, $"{notes} note · {images} immagini · {size}{when}", $"{notes} notes · {images} pictures · {size}{when}");
		}
	}
}
