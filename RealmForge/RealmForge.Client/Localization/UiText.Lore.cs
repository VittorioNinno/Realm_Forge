using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of Lorebinder in the app: the menu entry and the "Manuale" tab of a campaign.
	///	</summary>
	public static partial class UiText
	{
		// ===== Lorebinder =====

		///	<summary>The text "Lorebinder", the same in both languages.</summary>
		public static string NavLorebinder(LanguageCode lang) => "Lorebinder";

		///	<summary>The text "Tools", in the reader's language.</summary>
		public static string NavTools(LanguageCode lang) => T(lang, "Strumenti", "Tools");

		///	<summary>The text "Session scheduler", in the reader's language.</summary>
		public static string NavScheduler(LanguageCode lang) => T(lang, "Calendario sessioni", "Session scheduler");

		///	<summary>The text "Manual", in the reader's language.</summary>
		public static string CampaignTabLore(LanguageCode lang) => T(lang, "Manuale", "Manual");

		///	<summary>The text "Campaign manual", in the reader's language.</summary>
		public static string LoreKicker(LanguageCode lang) => T(lang, "Manuale della campagna", "Campaign manual");

		///	<summary>
		///	The hint "Places, NPCs, factions, monsters and session logs laid out as a manual,…" when runs, else "The
		///	documents the GM shared with the party: read, print or export them as PDF.", with runs, in the reader's
		///	language.
		///	</summary>
		public static string LoreHint(bool runs, LanguageCode lang) => runs
			? T(lang, "Luoghi, PNG, fazioni, mostri e diari di sessione impaginati come un manuale, scritti con Lorebinder. Restano dietro lo schermo finché non li condividi con i giocatori.",
				"Places, NPCs, factions, monsters and session logs laid out as a manual, written with Lorebinder. They stay behind the screen until you share them with the players.")
			: T(lang, "I documenti che il master ha condiviso con il gruppo: leggili, stampali o esportali in PDF.",
				"The documents the GM shared with the party: read, print or export them as PDF.");

		///	<summary>The text "New document", in the reader's language.</summary>
		public static string LoreNew(LanguageCode lang) => T(lang, "Nuovo documento", "New document");

		///	<summary>The title "Document title", in the reader's language.</summary>
		public static string LoreNewTitle(LanguageCode lang) => T(lang, "Titolo del documento", "Document title");

		///	<summary>The placeholder "e.g. Atlas of the Free Cities", in the reader's language.</summary>
		public static string LoreNewPlaceholder(LanguageCode lang) => T(lang, "es. Atlante di Sol-Aeterna", "e.g. Atlas of the Free Cities");

		///	<summary>The text "Create and open", in the reader's language.</summary>
		public static string LoreCreate(LanguageCode lang) => T(lang, "Crea e apri", "Create and open");

		///	<summary>The text "No documents for this campaign yet.", in the reader's language.</summary>
		public static string LoreEmptyMaster(LanguageCode lang) => T(lang, "Ancora nessun documento per questa campagna.", "No documents for this campaign yet.");

		///	<summary>The text "The GM has not shared any documents yet.", in the reader's language.</summary>
		public static string LoreEmptyPlayer(LanguageCode lang) => T(lang, "Il master non ha ancora condiviso documenti.", "The GM has not shared any documents yet.");

		///	<summary>
		///	The text "Open in Lorebinder" when edit, else "Read", with edit, in the reader's language.
		///	</summary>
		public static string LoreOpen(bool edit, LanguageCode lang) => edit ? T(lang, "Apri in Lorebinder", "Open in Lorebinder") : T(lang, "Leggi", "Read");

		///	<summary>The text "Shared with the players", in the reader's language.</summary>
		public static string LoreShared(LanguageCode lang) => T(lang, "Condiviso con i giocatori", "Shared with the players");

		///	<summary>The text "GMs only", in the reader's language.</summary>
		public static string LoreMasters(LanguageCode lang) => T(lang, "Solo master", "GMs only");

		///	<summary>The text "Share", in the reader's language.</summary>
		public static string LoreShare(LanguageCode lang) => T(lang, "Condividi", "Share");

		///	<summary>The text "Hide", in the reader's language.</summary>
		public static string LoreUnshare(LanguageCode lang) => T(lang, "Nascondi", "Hide");

		///	<summary>
		///	The confirmation "Delete “{title}” for good? This cannot be undone.", with title, in the reader's
		///	language.
		///	</summary>
		public static string LoreDeleteConfirm(string title, LanguageCode lang) => T(lang,
			$"Eliminare definitivamente \"{title}\"? Non si può annullare.", $"Delete \"{title}\" for good? This cannot be undone.");

		///	<summary>The text "{at} · {{Math.Max} KB}", with at and length, the same in both languages.</summary>
		public static string LoreUpdated(DateTimeOffset at, int length, LanguageCode lang) =>
			$"{at.ToLocalTime():dd/MM/yyyy HH:mm} · {(length >= 1_000_000 ? $"{length / 1_000_000.0:0.0} MB" : $"{Math.Max(1, length / 1000)} KB")}";

		///	<summary>The error "Something went wrong: try again.", in the reader's language.</summary>
		public static string LoreError(LanguageCode lang) => T(lang, "Operazione non riuscita: riprova.", "Something went wrong: try again.");
	}
}
