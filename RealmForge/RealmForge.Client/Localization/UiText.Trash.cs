using RealmForge.Shared.Enums;
using RealmForge.Shared.Trash;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the bin: what was deleted in the last days, restored or deleted for good.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The title "Bin", in the reader's language.</summary>
		public static string TrashTitle(LanguageCode lang) => T(lang, "Cestino", "Bin");

		///	<summary>
		///	The subtitle "What you delete stays here for {TrashRules.RetentionDays} days: restore it,…", in the
		///	reader's language.
		///	</summary>
		public static string TrashSubtitle(LanguageCode lang) => T(lang,
			$"Quello che elimini resta qui per {TrashRules.RetentionDays} giorni: puoi ripristinarlo o eliminarlo subito per sempre",
			$"What you delete stays here for {TrashRules.RetentionDays} days: restore it, or delete it for good right away");

		///	<summary>The text of an empty list "The bin is empty.", in the reader's language.</summary>
		public static string TrashEmpty(LanguageCode lang) => T(lang, "Il cestino è vuoto.", "The bin is empty.");

		///	<summary>The text "{count} entries in the bin", with count, in the reader's language.</summary>
		public static string TrashCount(int count, LanguageCode lang) => T(lang, count == 1 ? "1 elemento nel cestino" : $"{count} elementi nel cestino", count == 1 ? "1 entry in the bin" : $"{count} entries in the bin");

		///	<summary>The text "Empty bin", in the reader's language.</summary>
		public static string TrashEmptyAll(LanguageCode lang) => T(lang, "Svuota cestino", "Empty bin");

		///	<summary>
		///	The confirmation "Confirm: delete {count} for good", with count, in the reader's language.
		///	</summary>
		public static string TrashEmptyConfirm(int count, LanguageCode lang) => T(lang, $"Conferma: elimina per sempre {count}", $"Confirm: delete {count} for good");

		///	<summary>The text "Bin emptied.", in the reader's language.</summary>
		public static string TrashEmptied(LanguageCode lang) => T(lang, "Cestino svuotato.", "Bin emptied.");

		///	<summary>The text "Select all", in the reader's language.</summary>
		public static string TrashSelectAll(LanguageCode lang) => T(lang, "Seleziona tutti", "Select all");

		///	<summary>The text "Restore {count}", with count, in the reader's language.</summary>
		public static string TrashRestoreSelected(int count, LanguageCode lang) => T(lang, $"Ripristina {count}", $"Restore {count}");

		///	<summary>
		///	The confirmation "Confirm: delete {count} for good", with count, in the reader's language.
		///	</summary>
		public static string TrashPurgeSelectedConfirm(int count, LanguageCode lang) => T(lang, $"Conferma: elimina per sempre {count}", $"Confirm: delete {count} for good");

		///	<summary>How many entries were restored, out of those asked, in the reader's language.</summary>
		public static string TrashRestoredMany(int done, int total, LanguageCode lang) => done == total
			? T(lang, done == 1 ? "1 elemento ripristinato." : $"{done} elementi ripristinati.", done == 1 ? "1 entry restored." : $"{done} entries restored.")
			: T(lang, $"{done} elementi su {total} ripristinati: gli altri dipendono da contenuti che non ci sono più.", $"{done} of {total} entries restored: the others depend on content that is gone.");

		///	<summary>How many entries were deleted for good, out of those asked, in the reader's language.</summary>
		public static string TrashPurgedMany(int done, int total, LanguageCode lang) => done == total
			? T(lang, done == 1 ? "1 elemento eliminato per sempre." : $"{done} elementi eliminati per sempre.", done == 1 ? "1 entry deleted for good." : $"{done} entries deleted for good.")
			: T(lang, $"{done} elementi su {total} eliminati.", $"{done} of {total} entries deleted.");

		///	<summary>The text "Search the bin...", in the reader's language.</summary>
		public static string TrashSearch(LanguageCode lang) => T(lang, "Cerca nel cestino...", "Search the bin...");

		///	<summary>The hint "What you delete will show up here.", in the reader's language.</summary>
		public static string TrashEmptyHint(LanguageCode lang) => T(lang, "Quello che elimini comparirà qui.", "What you delete will show up here.");

		///	<summary>The hint "Try another search or clear it.", in the reader's language.</summary>
		public static string TrashNoneFoundHint(LanguageCode lang) => T(lang, "Prova a cambiare o svuotare la ricerca.", "Try another search or clear it.");

		///	<summary>The text "No results found.", in the reader's language.</summary>
		public static string TrashNoneFound(LanguageCode lang) => T(lang, "Nessun risultato trovato.", "No results found.");

		//	Short label for the expiry pill: today, tomorrow, in N days
		public static string TrashExpiryShort(DateTimeOffset expires, LanguageCode lang)
		{
			var left = expires - DateTimeOffset.UtcNow;
			if (left.TotalHours < 24)
			{
				return T(lang, "Scade oggi", "Expires today");
			}
			var days = (int)Math.Ceiling(left.TotalDays) - 1;
			return days <= 1 ? T(lang, "Tra 1 giorno", "In 1 day") : T(lang, $"Tra {days} giorni", $"In {days} days");
		}

		///	<summary>The loading message "Loading the bin...", in the reader's language.</summary>
		public static string TrashLoading(LanguageCode lang) => T(lang, "Caricamento del cestino...", "Loading the bin...");

		///	<summary>The label of the button "Restore", in the reader's language.</summary>
		public static string BtnRestore(LanguageCode lang) => T(lang, "Ripristina", "Restore");

		///	<summary>The label of the button "Delete for good", in the reader's language.</summary>
		public static string BtnDeleteForever(LanguageCode lang) => T(lang, "Elimina per sempre", "Delete for good");

		///	<summary>The label of the button "Open the bin", in the reader's language.</summary>
		public static string BtnOpenTrash(LanguageCode lang) => T(lang, "Apri il cestino", "Open the bin");

		///	<summary>The label of the button "Open", in the reader's language.</summary>
		public static string BtnOpenRestored(LanguageCode lang) => T(lang, "Apri", "Open");

		///	<summary>
		///	The hint "Deleted characters, campaigns and Homebrew content can be restored for…", in the reader's
		///	language.
		///	</summary>
		public static string AccountTrashHint(LanguageCode lang) => T(lang,
			$"Personaggi, campagne e contenuti Homebrew eliminati restano recuperabili per {TrashRules.RetentionDays} giorni.",
			$"Deleted characters, campaigns and Homebrew content can be restored for {TrashRules.RetentionDays} days.");

		///	<summary>The text "Deleted on {when} · {when}", with when, in the reader's language.</summary>
		public static string TrashDeletedOn(DateTimeOffset when, LanguageCode lang) => T(lang,
			$"Eliminato il {when.ToLocalTime():dd/MM/yyyy} · {when.ToLocalTime():HH:mm}",
			$"Deleted on {when.ToLocalTime():yyyy-MM-dd} · {when.ToLocalTime():HH:mm}");

		//	Time left before the entry is gone: hours under a day, days above
		public static string TrashExpiresIn(DateTimeOffset expires, LanguageCode lang)
		{
			var left = expires - DateTimeOffset.UtcNow;
			if (left.TotalHours < 1)
			{
				return T(lang, "si elimina tra meno di un'ora", "gone in less than an hour");
			}
			if (left.TotalHours < 24)
			{
				var hours = (int)Math.Floor(left.TotalHours);
				return T(lang, hours == 1 ? "si elimina tra 1 ora" : $"si elimina tra {hours} ore", hours == 1 ? "gone in 1 hour" : $"gone in {hours} hours");
			}
			var days = (int)Math.Ceiling(left.TotalDays);
			return T(lang, days == 1 ? "si elimina tra 1 giorno" : $"si elimina tra {days} giorni", days == 1 ? "gone in 1 day" : $"gone in {days} days");
		}

		///	<summary>The name of each value of kind, in the reader's language.</summary>
		public static string TrashKind(string kind, LanguageCode lang) => (kind, lang == LanguageCode.It) switch
		{
			("character", true) => "Personaggio",
			("campaign", true) => "Campagna",
			("species", true) => "Specie",
			("subspecies", true) => "Sottospecie",
			("class", true) => "Classe",
			("subclass", true) => "Sottoclasse",
			("background", true) => "Background",
			("feat", true) => "Talento",
			("spell", true) => "Incantesimo",
			("equipment", true) => "Equipaggiamento",
			("monster", true) => "Mostro",
			("npc", true) => "PNG",
			("magic-item", true) => "Oggetto magico",
			("module", true) => "Modulo di regole",
			("table", true) => "Tabella casuale",
			("character", false) => "Character",
			("campaign", false) => "Campaign",
			("species", false) => "Species",
			("subspecies", false) => "Subspecies",
			("class", false) => "Class",
			("subclass", false) => "Subclass",
			("background", false) => "Background",
			("feat", false) => "Feat",
			("spell", false) => "Spell",
			("equipment", false) => "Equipment",
			("monster", false) => "Monster",
			("npc", false) => "NPC",
			("magic-item", false) => "Magic item",
			("module", false) => "Rule module",
			("table", false) => "Random table",
			_ => kind
		};

		///	<summary>The text "“{name}” was restored.", with name, in the reader's language.</summary>
		public static string TrashRestored(string name, LanguageCode lang) => T(lang, $"«{name}» è stato ripristinato.", $"“{name}” was restored.");

		///	<summary>
		///	The text "It cannot be restored: it already exists or depends on something that is gone." when kind is
		///	null, else "It cannot be restored: it depends on an entry ({kind}) that is gone. If it…", with kind, in
		///	the reader's language.
		///	</summary>
		public static string TrashRestoreMissing(string? kind, LanguageCode lang) => kind is null
			? T(lang, "Non si può ripristinare: esiste già oppure dipende da qualcosa che non c'è più.", "It cannot be restored: it already exists or depends on something that is gone.")
			: T(lang, $"Non si può ripristinare: dipende da un elemento ({TrashKind(kind, lang).ToLowerInvariant()}) che non esiste più. Se è nel cestino, ripristina prima quello.",
				$"It cannot be restored: it depends on an entry ({TrashKind(kind, lang).ToLowerInvariant()}) that is gone. If it is in the bin, restore that first.");

		///	<summary>The error "Something went wrong. Try again.", in the reader's language.</summary>
		public static string TrashActionFailed(LanguageCode lang) => T(lang, "Qualcosa è andato storto. Riprova.", "Something went wrong. Try again.");
	}
}
