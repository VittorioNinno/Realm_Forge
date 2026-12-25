using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the investigation board of a campaign (next to the map of bonds).</summary>
	public static partial class UiText
	{
		///	<summary>The text "Map of bonds", in the reader's language.</summary>
		public static string BondsViewMap(LanguageCode lang) => T(lang, "Mappa dei legami", "Map of bonds");

		///	<summary>The text "Investigation board", in the reader's language.</summary>
		public static string BondsViewBoard(LanguageCode lang) => T(lang, "Lavagna delle indagini", "Investigation board");

		///	<summary>The title "Investigation board", in the reader's language.</summary>
		public static string BoardTitle(LanguageCode lang) => T(lang, "Lavagna delle indagini", "Investigation board");

		///	<summary>
		///	The hint "The group's corkboard: pin NPCs, revealed handouts, places and clues, drag…", in the reader's
		///	language.
		///	</summary>
		public static string BoardHint(LanguageCode lang) => T(lang,
			"Il tavolo del gruppo: appunta PNG, dispense rivelate, luoghi e indizi, trascinali dove vuoi e collegali con fili colorati. Chi guarda la lavagna vede ogni mossa all'istante.",
			"The group's corkboard: pin NPCs, revealed handouts, places and clues, drag them where you like and tie them with coloured strings. Everyone looking at the board sees every move at once.");

		///	<summary>The text "New card", in the reader's language.</summary>
		public static string BoardAddCard(LanguageCode lang) => T(lang, "Nuova carta", "New card");

		///	<summary>
		///	The text of an empty list "The board is empty: pin the first clue.", in the reader's language.
		///	</summary>
		public static string BoardEmpty(LanguageCode lang) => T(lang, "La lavagna è vuota: appunta il primo indizio.", "The board is empty: pin the first clue.");

		///	<summary>The text "Zoom in", in the reader's language.</summary>
		public static string BoardZoomIn(LanguageCode lang) => T(lang, "Ingrandisci", "Zoom in");

		///	<summary>The text "Zoom out", in the reader's language.</summary>
		public static string BoardZoomOut(LanguageCode lang) => T(lang, "Rimpicciolisci", "Zoom out");

		///	<summary>The text "Live", in the reader's language.</summary>
		public static string BoardLive(LanguageCode lang) => T(lang, "In diretta", "Live");

		///	<summary>The text "Reconnecting…", in the reader's language.</summary>
		public static string BoardOffline(LanguageCode lang) => T(lang, "Riconnessione…", "Reconnecting…");

		///	<summary>The label "Kind of card", in the reader's language.</summary>
		public static string BoardKindLabel(LanguageCode lang) => T(lang, "Tipo di carta", "Kind of card");

		///	<summary>The text "Pick…", in the reader's language.</summary>
		public static string BoardPickRef(LanguageCode lang) => T(lang, "Scegli…", "Pick…");

		///	<summary>
		///	The text "Nothing of this kind to pin: it is all on the board already or not visible yet.", in the
		///	reader's language.
		///	</summary>
		public static string BoardNothingToPin(LanguageCode lang) => T(lang, "Niente da appuntare di questo tipo: è già tutto sulla lavagna o non ancora visibile.", "Nothing of this kind to pin: it is all on the board already or not visible yet.");

		///	<summary>The title "Title", in the reader's language.</summary>
		public static string BoardCardTitle(LanguageCode lang) => T(lang, "Titolo", "Title");

		///	<summary>The placeholder "e.g. Boot prints in the mud", in the reader's language.</summary>
		public static string BoardCardTitlePlaceholder(LanguageCode lang) => T(lang, "es. Impronte di stivale nel fango", "e.g. Boot prints in the mud");

		///	<summary>The text "Annotation", in the reader's language.</summary>
		public static string BoardCardBody(LanguageCode lang) => T(lang, "Annotazione", "Annotation");

		///	<summary>The placeholder "What you found out, who said it…", in the reader's language.</summary>
		public static string BoardCardBodyPlaceholder(LanguageCode lang) => T(lang, "Cosa avete scoperto, chi l'ha detto…", "What you found out, who said it…");

		///	<summary>The text "Hidden: only masters and co-masters see it", in the reader's language.</summary>
		public static string BoardHiddenCard(LanguageCode lang) => T(lang, "Nascosta: la vedono solo master e co-master", "Hidden: only masters and co-masters see it");

		///	<summary>The text "Secret: only masters and co-masters see it", in the reader's language.</summary>
		public static string BoardHiddenString(LanguageCode lang) => T(lang, "Segreto: lo vedono solo master e co-master", "Secret: only masters and co-masters see it");

		///	<summary>The text "Hidden", in the reader's language.</summary>
		public static string BoardHiddenShort(LanguageCode lang) => T(lang, "Nascosta", "Hidden");

		///	<summary>The text "No longer exists", in the reader's language.</summary>
		public static string BoardMissing(LanguageCode lang) => T(lang, "Non esiste più", "No longer exists");

		///	<summary>
		///	The text "Pick what to pin (or write a title) and keep within the length limits.", in the reader's
		///	language.
		///	</summary>
		public static string BoardInvalidCard(LanguageCode lang) => T(lang, "Scegli cosa appuntare (o scrivi un titolo) e resta nei limiti di lunghezza.", "Pick what to pin (or write a title) and keep within the length limits.");

		///	<summary>The text "It is already on the board.", in the reader's language.</summary>
		public static string BoardAlreadyPinned(LanguageCode lang) => T(lang, "È già sulla lavagna.", "It is already on the board.");

		///	<summary>The text "The board is full: take something off first.", in the reader's language.</summary>
		public static string BoardLimit(LanguageCode lang) => T(lang, "La lavagna è piena: togli qualcosa prima.", "The board is full: take something off first.");

		///	<summary>The error "It could not be saved: try again.", in the reader's language.</summary>
		public static string BoardFailed(LanguageCode lang) => T(lang, "Non è stato possibile salvare: riprova.", "It could not be saved: try again.");

		///	<summary>The text "Tie", in the reader's language.</summary>
		public static string BoardLink(LanguageCode lang) => T(lang, "Collega", "Tie");

		///	<summary>The text "Tap the card to tie to “{name}”.", with name, in the reader's language.</summary>
		public static string BoardLinkFrom(string name, LanguageCode lang) => T(lang, $"Tocca la carta da collegare a «{name}».", $"Tap the card to tie to “{name}”.");

		///	<summary>The text "New string", in the reader's language.</summary>
		public static string BoardNewString(LanguageCode lang) => T(lang, "Nuovo filo", "New string");

		///	<summary>The label "Label", in the reader's language.</summary>
		public static string BoardStringLabel(LanguageCode lang) => T(lang, "Etichetta", "Label");

		///	<summary>The placeholder "e.g. suspect", in the reader's language.</summary>
		public static string BoardStringLabelPlaceholder(LanguageCode lang) => T(lang, "es. sospetto", "e.g. suspect");

		///	<summary>The label "Colour", in the reader's language.</summary>
		public static string BoardStringColorLabel(LanguageCode lang) => T(lang, "Colore", "Colour");

		///	<summary>The text "Two different cards and a short label.", in the reader's language.</summary>
		public static string BoardInvalidString(LanguageCode lang) => T(lang, "Due carte diverse e un'etichetta breve.", "Two different cards and a short label.");

		///	<summary>The text "These cards are already tied.", in the reader's language.</summary>
		public static string BoardAlreadyTied(LanguageCode lang) => T(lang, "Queste carte sono già collegate.", "These cards are already tied.");

		///	<summary>The text "Strings", in the reader's language.</summary>
		public static string BoardStrings(LanguageCode lang) => T(lang, "Fili", "Strings");

		///	<summary>The text "No strings yet: pick a card and press “Tie”.", in the reader's language.</summary>
		public static string BoardNoStrings(LanguageCode lang) => T(lang, "Nessun filo ancora: scegli una carta e premi «Collega».", "No strings yet: pick a card and press “Tie”.");

		///	<summary>The text "Pinned by {name}", with name, in the reader's language.</summary>
		public static string BoardPinnedBy(string name, LanguageCode lang) => T(lang, $"Appuntata da {name}", $"Pinned by {name}");

		///	<summary>The text "Open", in the reader's language.</summary>
		public static string BoardOpen(LanguageCode lang) => T(lang, "Apri", "Open");

		///	<summary>The text "Hide from the players", in the reader's language.</summary>
		public static string BoardHide(LanguageCode lang) => T(lang, "Nascondi ai giocatori", "Hide from the players");

		///	<summary>The text "Show to the players", in the reader's language.</summary>
		public static string BoardShow(LanguageCode lang) => T(lang, "Mostra ai giocatori", "Show to the players");

		///	<summary>The text "Close", in the reader's language.</summary>
		public static string BoardDeselect(LanguageCode lang) => T(lang, "Chiudi", "Close");

		///	<summary>The text "{count} cards", with count, in the reader's language.</summary>
		public static string BoardCardsCount(int count, LanguageCode lang) => T(lang, $"{count} carte", $"{count} cards");

		//	Suggested labels of a string (the field takes any short text)
		public static IReadOnlyList<string> BoardLabelIdeas(LanguageCode lang) => lang == LanguageCode.It
			? ["alleato", "sospetto", "luogo del delitto", "mente", "testimone", "debito", "nemico", "pista falsa"]
			: ["ally", "suspect", "crime scene", "mastermind", "witness", "debt", "enemy", "red herring"];

		///	<summary>The name of each board card kind, in the reader's language.</summary>
		public static string BoardKindName(BoardCardKind kind, LanguageCode lang) => kind switch
		{
			BoardCardKind.Npc => T(lang, "PNG", "NPC"),
			BoardCardKind.Handout => T(lang, "Dispensa", "Handout"),
			BoardCardKind.Location => T(lang, "Luogo", "Location"),
			BoardCardKind.Note => T(lang, "Nota", "Note"),
			_ => T(lang, "Indizio", "Clue")
		};

		///	<summary>The name of each board string color, in the reader's language.</summary>
		public static string BoardColorName(BoardStringColor color, LanguageCode lang) => color switch
		{
			BoardStringColor.Orange => T(lang, "Arancio", "Orange"),
			BoardStringColor.Yellow => T(lang, "Giallo", "Yellow"),
			BoardStringColor.Green => T(lang, "Verde", "Green"),
			BoardStringColor.Blue => T(lang, "Blu", "Blue"),
			BoardStringColor.Purple => T(lang, "Viola", "Purple"),
			_ => T(lang, "Rosso", "Red")
		};
	}
}
