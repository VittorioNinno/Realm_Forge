using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the investigation board of a campaign (next to the map of bonds).</summary>
	public static partial class UiText
	{
		public static string BondsViewMap(LanguageCode lang) => T(lang, "Mappa dei legami", "Map of bonds");
		public static string BondsViewBoard(LanguageCode lang) => T(lang, "Lavagna delle indagini", "Investigation board");
		public static string BoardTitle(LanguageCode lang) => T(lang, "Lavagna delle indagini", "Investigation board");
		public static string BoardHint(LanguageCode lang) => T(lang,
			"Il tavolo del gruppo: appunta PNG, dispense rivelate, luoghi e indizi, trascinali dove vuoi e collegali con fili colorati. Chi guarda la lavagna vede ogni mossa all'istante.",
			"The group's corkboard: pin NPCs, revealed handouts, places and clues, drag them where you like and tie them with coloured strings. Everyone looking at the board sees every move at once.");
		public static string BoardAddCard(LanguageCode lang) => T(lang, "Nuova carta", "New card");
		public static string BoardEmpty(LanguageCode lang) => T(lang, "La lavagna è vuota: appunta il primo indizio.", "The board is empty: pin the first clue.");
		public static string BoardZoomIn(LanguageCode lang) => T(lang, "Ingrandisci", "Zoom in");
		public static string BoardZoomOut(LanguageCode lang) => T(lang, "Rimpicciolisci", "Zoom out");
		public static string BoardLive(LanguageCode lang) => T(lang, "In diretta", "Live");
		public static string BoardOffline(LanguageCode lang) => T(lang, "Riconnessione…", "Reconnecting…");
		public static string BoardKindLabel(LanguageCode lang) => T(lang, "Tipo di carta", "Kind of card");
		public static string BoardPickRef(LanguageCode lang) => T(lang, "Scegli…", "Pick…");
		public static string BoardNothingToPin(LanguageCode lang) => T(lang, "Niente da appuntare di questo tipo: è già tutto sulla lavagna o non ancora visibile.", "Nothing of this kind to pin: it is all on the board already or not visible yet.");
		public static string BoardCardTitle(LanguageCode lang) => T(lang, "Titolo", "Title");
		public static string BoardCardTitlePlaceholder(LanguageCode lang) => T(lang, "es. Impronte di stivale nel fango", "e.g. Boot prints in the mud");
		public static string BoardCardBody(LanguageCode lang) => T(lang, "Annotazione", "Annotation");
		public static string BoardCardBodyPlaceholder(LanguageCode lang) => T(lang, "Cosa avete scoperto, chi l'ha detto…", "What you found out, who said it…");
		public static string BoardHiddenCard(LanguageCode lang) => T(lang, "Nascosta: la vedono solo master e co-master", "Hidden: only masters and co-masters see it");
		public static string BoardHiddenString(LanguageCode lang) => T(lang, "Segreto: lo vedono solo master e co-master", "Secret: only masters and co-masters see it");
		public static string BoardHiddenShort(LanguageCode lang) => T(lang, "Nascosta", "Hidden");
		public static string BoardMissing(LanguageCode lang) => T(lang, "Non esiste più", "No longer exists");
		public static string BoardInvalidCard(LanguageCode lang) => T(lang, "Scegli cosa appuntare (o scrivi un titolo) e resta nei limiti di lunghezza.", "Pick what to pin (or write a title) and keep within the length limits.");
		public static string BoardAlreadyPinned(LanguageCode lang) => T(lang, "È già sulla lavagna.", "It is already on the board.");
		public static string BoardLimit(LanguageCode lang) => T(lang, "La lavagna è piena: togli qualcosa prima.", "The board is full: take something off first.");
		public static string BoardFailed(LanguageCode lang) => T(lang, "Non è stato possibile salvare: riprova.", "It could not be saved: try again.");
		public static string BoardLink(LanguageCode lang) => T(lang, "Collega", "Tie");
		public static string BoardLinkFrom(string name, LanguageCode lang) => T(lang, $"Tocca la carta da collegare a «{name}».", $"Tap the card to tie to “{name}”.");
		public static string BoardNewString(LanguageCode lang) => T(lang, "Nuovo filo", "New string");
		public static string BoardStringLabel(LanguageCode lang) => T(lang, "Etichetta", "Label");
		public static string BoardStringLabelPlaceholder(LanguageCode lang) => T(lang, "es. sospetto", "e.g. suspect");
		public static string BoardStringColorLabel(LanguageCode lang) => T(lang, "Colore", "Colour");
		public static string BoardInvalidString(LanguageCode lang) => T(lang, "Due carte diverse e un'etichetta breve.", "Two different cards and a short label.");
		public static string BoardAlreadyTied(LanguageCode lang) => T(lang, "Queste carte sono già collegate.", "These cards are already tied.");
		public static string BoardStrings(LanguageCode lang) => T(lang, "Fili", "Strings");
		public static string BoardNoStrings(LanguageCode lang) => T(lang, "Nessun filo ancora: scegli una carta e premi «Collega».", "No strings yet: pick a card and press “Tie”.");
		public static string BoardPinnedBy(string name, LanguageCode lang) => T(lang, $"Appuntata da {name}", $"Pinned by {name}");
		public static string BoardOpen(LanguageCode lang) => T(lang, "Apri", "Open");
		public static string BoardHide(LanguageCode lang) => T(lang, "Nascondi ai giocatori", "Hide from the players");
		public static string BoardShow(LanguageCode lang) => T(lang, "Mostra ai giocatori", "Show to the players");
		public static string BoardDeselect(LanguageCode lang) => T(lang, "Chiudi", "Close");
		public static string BoardCardsCount(int count, LanguageCode lang) => T(lang, $"{count} carte", $"{count} cards");

		//	Suggested labels of a string (the field takes any short text)
		public static IReadOnlyList<string> BoardLabelIdeas(LanguageCode lang) => lang == LanguageCode.It
			? ["alleato", "sospetto", "luogo del delitto", "mente", "testimone", "debito", "nemico", "pista falsa"]
			: ["ally", "suspect", "crime scene", "mastermind", "witness", "debt", "enemy", "red herring"];

		public static string BoardKindName(BoardCardKind kind, LanguageCode lang) => kind switch
		{
			BoardCardKind.Npc => T(lang, "PNG", "NPC"),
			BoardCardKind.Handout => T(lang, "Dispensa", "Handout"),
			BoardCardKind.Location => T(lang, "Luogo", "Location"),
			BoardCardKind.Note => T(lang, "Nota", "Note"),
			_ => T(lang, "Indizio", "Clue")
		};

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
