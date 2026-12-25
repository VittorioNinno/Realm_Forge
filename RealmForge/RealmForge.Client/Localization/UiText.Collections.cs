using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the collections of Homebrew: one link for many entries, switched on in a campaign as a block.</summary>
	public static partial class UiText
	{
		///	<summary>The title "Collections", in the reader's language.</summary>
		public static string CollectionsTitle(LanguageCode lang) => T(lang, "Raccolte", "Collections");

		///	<summary>
		///	The hint "Gather several entries under one link: whoever opens it can add them all to…", in the reader's
		///	language.
		///	</summary>
		public static string CollectionsHint(LanguageCode lang) => T(lang,
			"Riunisci più contenuti sotto un unico link: chi lo apre può aggiungerli tutti alla propria raccolta o attivarli in blocco in una campagna.",
			"Gather several entries under one link: whoever opens it can add them all to their collection or switch them on as a block in a campaign.");

		///	<summary>The text of an empty list "No collections yet.", in the reader's language.</summary>
		public static string CollectionsEmpty(LanguageCode lang) => T(lang, "Nessuna raccolta ancora.", "No collections yet.");

		///	<summary>
		///	The text "New collection from the selection ({count})", with count, in the reader's language.
		///	</summary>
		public static string CollectionNewFromSelection(int count, LanguageCode lang) => T(lang, $"Nuova raccolta con la selezione ({count})", $"New collection from the selection ({count})");

		///	<summary>
		///	The text "Press “Select” above, pick the entries to gather and create the collection here.", in the
		///	reader's language.
		///	</summary>
		public static string CollectionSelectFirst(LanguageCode lang) => T(lang, "Premi «Seleziona» in alto, scegli i contenuti da riunire e crea qui la raccolta.", "Press \"Select\" above, pick the entries to gather and create the collection here.");

		///	<summary>The text "Collection name", in the reader's language.</summary>
		public static string CollectionName(LanguageCode lang) => T(lang, "Nome della raccolta", "Collection name");

		///	<summary>The text "Description", in the reader's language.</summary>
		public static string CollectionDescription(LanguageCode lang) => T(lang, "Descrizione", "Description");

		///	<summary>The text "{count} {entries}", with count, in the reader's language.</summary>
		public static string CollectionEntries(int count, LanguageCode lang) => T(lang, $"{count} {(count == 1 ? "contenuto" : "contenuti")}", $"{count} {(count == 1 ? "entry" : "entries")}");

		///	<summary>The text "Copy link", in the reader's language.</summary>
		public static string CollectionCopyLink(LanguageCode lang) => T(lang, "Copia link", "Copy link");

		///	<summary>The text "Link copied.", in the reader's language.</summary>
		public static string CollectionLinkCopied(LanguageCode lang) => T(lang, "Link copiato.", "Link copied.");

		///	<summary>The text "Replace with the selection ({count})", with count, in the reader's language.</summary>
		public static string CollectionReplace(int count, LanguageCode lang) => T(lang, $"Sostituisci con la selezione ({count})", $"Replace with the selection ({count})");

		///	<summary>The text "Collection by {author}", with author, in the reader's language.</summary>
		public static string CollectionBy(string author, LanguageCode lang) => T(lang, $"Raccolta di {author}", $"Collection by {author}");

		///	<summary>
		///	The message when it is not found "Collection not found: the link is not valid or it was deleted.", in the
		///	reader's language.
		///	</summary>
		public static string CollectionNotFound(LanguageCode lang) => T(lang, "Raccolta non trovata: il link non è valido o è stata eliminata.", "Collection not found: the link is not valid or it was deleted.");

		///	<summary>The text "Add all to my collection", in the reader's language.</summary>
		public static string CollectionCollect(LanguageCode lang) => T(lang, "Aggiungi tutto alla mia raccolta", "Add all to my collection");

		///	<summary>
		///	The text "{count} entries added to your collection.", with count, in the reader's language.
		///	</summary>
		public static string CollectionCollected(int count, LanguageCode lang) => T(lang, $"Aggiunti {count} contenuti alla tua raccolta.", $"{count} entries added to your collection.");

		///	<summary>The text "Switch on in a campaign", in the reader's language.</summary>
		public static string CollectionEnableIn(LanguageCode lang) => T(lang, "Attiva in una campagna", "Switch on in a campaign");

		///	<summary>The text "Switch on", in the reader's language.</summary>
		public static string CollectionEnable(LanguageCode lang) => T(lang, "Attiva", "Switch on");

		///	<summary>
		///	The text "“{name}” switched on: {added} entries{, {skipped} left out (other edition or…", with name,
		///	added, skipped and pending, in the reader's language.
		///	</summary>
		public static string CollectionEnabled(string name, int added, int skipped, bool pending, LanguageCode lang) => T(lang,
			$"«{name}» attivata: {added} contenuti{(skipped > 0 ? $", {skipped} esclusi (altra edizione o limite)" : string.Empty)}{(pending ? ", in attesa dei master" : string.Empty)}.",
			$"“{name}” switched on: {added} entries{(skipped > 0 ? $", {skipped} left out (other edition or limit)" : string.Empty)}{(pending ? ", waiting for the masters" : string.Empty)}.");

		///	<summary>The title "Collections switched on", in the reader's language.</summary>
		public static string CampaignCollectionsTitle(LanguageCode lang) => T(lang, "Raccolte attive", "Collections switched on");

		///	<summary>
		///	The hint "Paste the link of a Homebrew collection to switch all its entries on…", in the reader's
		///	language.
		///	</summary>
		public static string CampaignCollectionsHint(LanguageCode lang) => T(lang, "Incolla il link di una raccolta di Homebrew per attivarne tutti i contenuti insieme; disattivandola li rimuovi in blocco.",
			"Paste the link of a Homebrew collection to switch all its entries on together; switching it off removes them as a block.");

		///	<summary>The text "Collection link or code", in the reader's language.</summary>
		public static string CampaignCollectionCode(LanguageCode lang) => T(lang, "Link o codice della raccolta", "Collection link or code");

		///	<summary>
		///	The text "{count} · switched on by {who}", with who and count, in the reader's language.
		///	</summary>
		public static string CampaignCollectionBy(string who, int count, LanguageCode lang) => T(lang, $"{CollectionEntries(count, lang)} · attivata da {who}", $"{CollectionEntries(count, lang)} · switched on by {who}");

		///	<summary>The text "Replaces Base content", in the reader's language.</summary>
		public static string CollectionReplacesBase(LanguageCode lang) => T(lang, "Sostituisce i contenuti base", "Replaces Base content");

		///	<summary>
		///	The hint "When the campaign's characters are made or edited (and in their links) the…", in the reader's
		///	language.
		///	</summary>
		public static string CollectionReplacesBaseHint(LanguageCode lang) => T(lang,
			"Nella creazione e modifica dei personaggi della campagna (e nei loro collegamenti) i contenuti di questa raccolta prendono il posto dei contenuti base con lo stesso nome: specie, classi, sottoclassi, background, talenti e incantesimi. Chi usa già la versione base la mantiene.",
			"When the campaign's characters are made or edited (and in their links) the entries of this collection take the place of the Base entries with the same name: species, classes, subclasses, backgrounds, feats and spells. Characters already using the Base one keep it.");

		///	<summary>The text "Switch off", in the reader's language.</summary>
		public static string CampaignCollectionOff(LanguageCode lang) => T(lang, "Disattiva", "Switch off");

		///	<summary>The error "That did not work{: {reason}}", with reason, in the reader's language.</summary>
		public static string CollectionFailed(string? reason, LanguageCode lang) => T(lang, $"Non è stato possibile{(reason is null ? "." : $": {reason}")}", $"That did not work{(reason is null ? "." : $": {reason}")}");
	}
}
