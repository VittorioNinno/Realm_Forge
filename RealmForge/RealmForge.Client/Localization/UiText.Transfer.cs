using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the JSON files: characters and Homebrew exported and imported, the author's Homebrew page.</summary>
	public static partial class UiText
	{
		public static string BtnDownloadJson(LanguageCode lang) => T(lang, "Scarica il personaggio come file JSON (backup o un altro RealmForge)", "Download the character as a JSON file (a backup, or another RealmForge)");
		public static string BtnImport(LanguageCode lang) => T(lang, "Importa", "Import");
		public static string ImportCharacterHint(LanguageCode lang) => T(lang, "Un personaggio da un file JSON di RealmForge", "A character from a RealmForge JSON file");
		public static string ImportHomebrewHint(LanguageCode lang) => T(lang, "Homebrew da un file JSON di RealmForge: ogni voce diventa una tua voce privata", "Homebrew from a RealmForge JSON file: each entry becomes a private entry of yours");
		public static string TransferFailed(LanguageCode lang) => T(lang, "Non è stato possibile preparare il file.", "The file could not be made.");
		public static string TransferLoading(LanguageCode lang) => T(lang, "Caricamento...", "Loading...");
		public static string TransferSignIn(LanguageCode lang) => T(lang, "Accedi per vedere il tuo Homebrew.", "Sign in to see your Homebrew.");

		public static string ImportFailed(string? reason, string? title, LanguageCode lang) => reason switch
		{
			"format" => T(lang, "Il file non è un file JSON di RealmForge.", "The file is not a RealmForge JSON file."),
			"empty" => T(lang, "Il file non contiene niente da importare.", "The file has nothing to import."),
			"full" => T(lang, "Hai raggiunto il numero massimo di personaggi.", "You have reached the most characters."),
			"size" => T(lang, "Il file è vuoto o troppo grande.", "The file is empty or too big."),
			"rules" => T(lang, $"Il personaggio non segue le regole con i contenuti di questo RealmForge (manca un Homebrew?). {title}", $"The character does not follow the rules with the content of this RealmForge (a missing Homebrew?). {title}"),
			"network" => T(lang, "Connessione non riuscita: riprova.", "The connection failed: try again."),
			_ => T(lang, "Importazione non riuscita.", "The import failed.") + (string.IsNullOrEmpty(title) ? string.Empty : $" {title}")
		};

		public static string ImportMissing(string? missing, LanguageCode lang) => missing switch
		{
			"type" or "format" => T(lang, "voce non riconosciuta", "entry not recognised"),
			null => string.Empty,
			_ => T(lang, $"manca quello da cui dipende ({TrashKind(missing, lang)})", $"what it depends on is missing ({TrashKind(missing, lang)})")
		};

		public static string MyHomebrewTitle(LanguageCode lang) => T(lang, "Il mio Homebrew", "My Homebrew");
		public static string MyHomebrewSubtitle(LanguageCode lang) => T(lang, "Tutto ciò che hai creato, le lingue in cui è scritto, i file per salvarlo o portarlo altrove", "Everything you created, the languages it is written in, the files to keep it or take it elsewhere");
		public static string MyHomebrewEmpty(LanguageCode lang) => T(lang, "Non hai ancora creato Homebrew. Puoi importarne da un file.", "You have not created any Homebrew yet. You can import some from a file.");
		public static string MyHomebrewFilter(LanguageCode lang) => T(lang, "Mostra", "Show");
		public static string ToTranslate(LanguageCode language, LanguageCode lang) => language == LanguageCode.It
			? T(lang, "Da tradurre in IT", "To translate into IT")
			: T(lang, "Da tradurre in EN", "To translate into EN");
		public static string HomebrewCount(int count, LanguageCode lang) => T(lang, count == 1 ? "1 elemento" : $"{count} elementi", count == 1 ? "1 entry" : $"{count} entries");
		public static string HomebrewSearch(LanguageCode lang) => T(lang, "Cerca contenuto…", "Search entries…");
		public static string HomebrewFoldAll(LanguageCode lang) => T(lang, "Riduci tutto", "Collapse all");
		public static string HomebrewUnfoldAll(LanguageCode lang) => T(lang, "Espandi tutto", "Expand all");
		public static string HomebrewSelect(LanguageCode lang) => T(lang, "Seleziona", "Select");
		public static string HomebrewSelectDone(LanguageCode lang) => T(lang, "Fine selezione", "Done selecting");
		public static string HomebrewSelected(int count, LanguageCode lang) => T(lang, count == 1 ? "1 selezionato" : $"{count} selezionati", $"{count} selected");
		public static string HomebrewSelectedShort(int count, LanguageCode lang) => T(lang, $"{count} sel.", $"{count} sel.");
		public static string HomebrewSelectVisible(LanguageCode lang) => T(lang, "Seleziona tutti i visibili", "Select all shown");
		public static string HomebrewSelectKind(LanguageCode lang) => T(lang, "Seleziona tutta la categoria", "Select the whole kind");
		public static string HomebrewDelete(LanguageCode lang) => T(lang, "Elimina", "Delete");
		public static string HomebrewDeleteHint(LanguageCode lang) => T(lang, "Finiscono nel cestino: per qualche giorno si possono ripristinare.", "They go to the bin: they can be restored for a few days.");
		public static string HomebrewDeleteConfirm(int count, LanguageCode lang) => T(lang, $"Conferma: sposta {count} nel cestino", $"Confirm: move {count} to the bin");
		public static string HomebrewDeleted(int done, int total, LanguageCode lang) => done == total
			? T(lang, done == 1 ? "1 voce spostata nel cestino." : $"{done} voci spostate nel cestino.", done == 1 ? "1 entry moved to the bin." : $"{done} entries moved to the bin.")
			: T(lang, $"{done} voci su {total} spostate nel cestino: le altre non si possono eliminare (usate altrove?).", $"{done} of {total} entries moved to the bin: the others cannot be deleted (used elsewhere?).");
		public static string HomebrewNoneFound(LanguageCode lang) => T(lang, "Nessun contenuto trovato con i filtri attuali.", "No entry matches the current filters.");
		public static string HomebrewNoneFoundHint(LanguageCode lang) => T(lang, "Prova a cambiare filtro o a svuotare la ricerca.", "Try another filter or clear the search.");
		public static string HomebrewMissingEn(int count, LanguageCode lang) => T(lang, $"{count} da tradurre in EN", $"{count} to translate into EN");
		public static string HomebrewCollectionFilter(LanguageCode lang) => T(lang, "Filtra per raccolta", "Filter by collection");
		public static string HomebrewAllCollections(LanguageCode lang) => T(lang, "Tutte le raccolte", "All collections");
		public static string HomebrewNoCollection(LanguageCode lang) => T(lang, "In nessuna raccolta", "In no collection");
		public static string HomebrewInCollection(string name, LanguageCode lang) => T(lang, $"Fa parte della raccolta «{name}»", $"Part of the collection \"{name}\"");
		public static string HomebrewKindPlural(string kind, LanguageCode lang) => (kind, lang == LanguageCode.It) switch
		{
			("character", true) => "Personaggi", ("character", false) => "Characters",
			("campaign", true) => "Campagne", ("campaign", false) => "Campaigns",
			("species", true) => "Specie", ("species", false) => "Species",
			("subspecies", true) => "Sottospecie", ("subspecies", false) => "Subspecies",
			("class", true) => "Classi", ("class", false) => "Classes",
			("subclass", true) => "Sottoclassi", ("subclass", false) => "Subclasses",
			("background", _) => "Background",
			("feat", true) => "Talenti", ("feat", false) => "Feats",
			("spell", true) => "Incantesimi", ("spell", false) => "Spells",
			("equipment", true) => "Equipaggiamento", ("equipment", false) => "Equipment",
			("monster", true) => "Mostri", ("monster", false) => "Monsters",
			("npc", true) => "PNG", ("npc", false) => "NPCs",
			("magic-item", true) => "Oggetti magici", ("magic-item", false) => "Magic items",
			("module", true) => "Moduli di regole", ("module", false) => "Rule modules",
			("table", true) => "Tabelle casuali", ("table", false) => "Random tables",
			_ => TrashKind(kind, lang)
		};
		public static string ClearSelection(LanguageCode lang) => T(lang, "Deseleziona", "Clear selection");
		public static string ExportSelected(int count, LanguageCode lang) => T(lang, $"Esporta {count} selezionati", $"Export {count} selected");
		public static string ExportAll(LanguageCode lang) => T(lang, "Esporta tutto", "Export everything");
		public static string Exported(int count, LanguageCode lang) => T(lang, count == 1 ? "1 voce esportata." : $"{count} voci esportate.", count == 1 ? "1 entry exported." : $"{count} entries exported.");
		public static string BtnImportUpdate(LanguageCode lang) => T(lang, "Aggiorna da file", "Update from file");
		public static string ImportUpdateHint(LanguageCode lang) => T(lang,
			"Le voci del file che hai già (stesso tipo, nome ed edizione) vengono aggiornate mantenendo personaggi, raccolte e collegamenti; le altre vengono importate come nuove.",
			"The entries of the file you already have (same kind, name and edition) are updated, keeping characters, collections and links; the others are imported as new.");
		public static string ImportUpdatedTag(LanguageCode lang) => T(lang, "aggiornata", "updated");
		public static string ImportPreviewTitle(LanguageCode lang) => T(lang, "Anteprima dell'aggiornamento", "Update preview");
		public static string ImportPreviewHint(LanguageCode lang) => T(lang,
			"Ecco cosa farebbe il file: niente è ancora stato salvato. Le voci aggiornate mantengono personaggi, raccolte e collegamenti.",
			"This is what the file would do: nothing has been saved yet. Updated entries keep characters, collections and links.");
		public static string ImportPreviewApply(LanguageCode lang) => T(lang, "Applica", "Apply");
		public static string ImportPreviewGroup(string group, LanguageCode lang) => group switch
		{
			"new" => T(lang, "Nuove", "New"),
			"updated" => T(lang, "Modificate", "Changed"),
			"unchanged" => T(lang, "Già uguali", "Already the same"),
			_ => T(lang, "Non importabili", "Cannot be imported")
		};
		public static string ImportedUpdated(int updated, int added, int total, LanguageCode lang) => T(lang,
			$"{updated} voci aggiornate e {added} importate come nuove, su {total}.",
			$"{updated} entries updated and {added} imported as new, of {total}.");
		public static string Imported(int done, int total, LanguageCode lang) => T(lang, $"Importate {done} voci su {total}: le trovi qui sotto, private.", $"{done} of {total} entries imported: they are below, private.");
		public static string ForkButton(LanguageCode lang) => T(lang, "Clona e personalizza", "Clone and customise");
		public static string ForkHint(LanguageCode lang) => T(lang, "Una copia privata da modificare per le tue campagne: ricorda da dove viene", "A private copy to change for your campaigns: it remembers where it comes from");
		public static string ForkBasedOn(LanguageCode lang) => T(lang, "Basato su", "Based on");
		public static string ForkFailed(string? missing, LanguageCode lang) => missing is { Length: > 0 } and not "network"
			? T(lang, $"Non è stato possibile clonarlo: manca {TrashKind(missing, lang)}.", $"It could not be cloned: the {TrashKind(missing, lang)} it needs is missing.")
			: T(lang, "Non è stato possibile clonarlo. Hai confermato la tua email?", "It could not be cloned. Have you confirmed your e-mail?");
		public static string NavHomebrew(LanguageCode lang) => T(lang, "Il mio Homebrew", "My Homebrew");
	}
}
