using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the party's chest.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Treasure", in the reader's language.</summary>
		public static string CampaignTabTreasure(LanguageCode lang) => T(lang, "Tesori", "Treasure");

		///	<summary>
		///	The text "The party's chest: put coins, gems and items in it after a fight.…", in the reader's language.
		///	</summary>
		public static string TreasureHintMaster(LanguageCode lang) => T(lang,
			"Il forziere del gruppo: deposita monete, gemme e oggetti dopo uno scontro. Gli oggetti non identificati mostrano ai giocatori solo il loro aspetto finché qualcuno non li identifica; le monete si dividono in parti uguali tra i personaggi, con il resto in monete più piccole.",
			"The party's chest: put coins, gems and items in it after a fight. Unidentified items show the players only what they look like until someone identifies them; the coins are shared out evenly among the characters, the change in smaller coins.");

		///	<summary>
		///	The text "The party's chest: take items for your character; identify them with a spell…", in the reader's
		///	language.
		///	</summary>
		public static string TreasureHintPlayer(LanguageCode lang) => T(lang,
			"Il forziere del gruppo: prendi gli oggetti per il tuo personaggio; identificali con un incantesimo o un riposo breve.",
			"The party's chest: take items for your character; identify them with a spell or a short rest.");

		///	<summary>The title of what a character puts in the chest, in the reader's language.</summary>
		public static string TreasureDeposit(LanguageCode lang) => T(lang, "Metti nel forziere", "Put in the chest");

		///	<summary>What putting something in the chest does, in the reader's language.</summary>
		public static string TreasureDepositHint(LanguageCode lang) => T(lang,
			"Oggetti e monete passano dall'inventario del personaggio alla borsa comune: chiunque al tavolo può prendere gli oggetti.",
			"Items and coins go from the character's inventory to the common bag: anyone at the table can take the items.");

		///	<summary>The character carries nothing to put in the chest, in the reader's language.</summary>
		public static string TreasureDepositEmpty(LanguageCode lang) => T(lang, "Non ha né oggetti né monete con sé.", "They carry no items and no coins.");

		///	<summary>The placeholder of the item to put in the chest, in the reader's language.</summary>
		public static string TreasureDepositPick(LanguageCode lang) => T(lang, "Scegli un oggetto", "Pick an item");

		///	<summary>An item worn or held, in the list of what to put in the chest, in the reader's language.</summary>
		public static string TreasureDepositItem(string name, int quantity, bool equipped, LanguageCode lang) =>
			$"{name}{(quantity > 1 ? $" ×{quantity}" : null)}{(equipped ? T(lang, " (in uso)", " (in use)") : null)}";

		///	<summary>The purse of the character, in the reader's language.</summary>
		public static string TreasureDepositPurse(string purse, LanguageCode lang) => T(lang, $"In tasca: {purse}", $"In the purse: {purse}");

		///	<summary>The text "Put the item", in the reader's language.</summary>
		public static string TreasureDepositItemButton(LanguageCode lang) => T(lang, "Metti l'oggetto", "Put the item");

		///	<summary>The text "Put the coins", in the reader's language.</summary>
		public static string TreasureDepositCoinsButton(LanguageCode lang) => T(lang, "Metti le monete", "Put the coins");

		///	<summary>What went in the chest, in the reader's language.</summary>
		public static string TreasureDeposited(string what, LanguageCode lang) => T(lang, $"Nel forziere: {what}.", $"In the chest: {what}.");

		///	<summary>The text "Coins in the chest", in the reader's language.</summary>
		public static string TreasureCoins(LanguageCode lang) => T(lang, "Monete nel forziere", "Coins in the chest");

		///	<summary>The text "Save coins", in the reader's language.</summary>
		public static string TreasureSaveCoins(LanguageCode lang) => T(lang, "Salva monete", "Save coins");

		///	<summary>The text "Share the coins", in the reader's language.</summary>
		public static string TreasureSplit(LanguageCode lang) => T(lang, "Dividi monete", "Share the coins");

		///	<summary>The text "Share among", in the reader's language.</summary>
		public static string TreasureSplitAmong(LanguageCode lang) => T(lang, "Dividi tra", "Share among");

		///	<summary>
		///	The text "Shared among {count} characters: {each} each{; {left} left}.", with each, left and count, in
		///	the reader's language.
		///	</summary>
		public static string TreasureSplitDone(string each, string left, int count, LanguageCode lang) => T(lang,
			$"Diviso tra {count} personaggi: {each} a testa{(left.Length > 0 ? $"; restano {left}" : string.Empty)}.",
			$"Shared among {count} characters: {each} each{(left.Length > 0 ? $"; {left} left" : string.Empty)}.");

		///	<summary>The text "Items", in the reader's language.</summary>
		public static string TreasureItems(LanguageCode lang) => T(lang, "Oggetti", "Items");

		///	<summary>The text of an empty list "The chest is empty.", in the reader's language.</summary>
		public static string TreasureEmpty(LanguageCode lang) => T(lang, "Il forziere è vuoto.", "The chest is empty.");

		///	<summary>The text of an empty list "Empty purse", in the reader's language.</summary>
		public static string TreasurePurseEmpty(LanguageCode lang) => T(lang, "Borsa vuota", "Empty purse");

		///	<summary>The text "{purse} each", with purse, in the reader's language.</summary>
		public static string TreasureEach(string purse, LanguageCode lang) => T(lang, $"{purse} a testa", $"{purse} each");

		///	<summary>The text "{count} items", with count, in the reader's language.</summary>
		public static string TreasureItemCount(int count, LanguageCode lang) => T(lang, count == 1 ? "1 oggetto" : $"{count} oggetti", count == 1 ? "1 item" : $"{count} items");

		///	<summary>
		///	The text "Add from the compendium (equipment, magic items)…", in the reader's language.
		///	</summary>
		public static string TreasureAddSearch(LanguageCode lang) => T(lang, "Aggiungi dal compendio (equipaggiamento, oggetti magici)…", "Add from the compendium (equipment, magic items)…");

		///	<summary>The text "Free item or gem", in the reader's language.</summary>
		public static string TreasureAddFree(LanguageCode lang) => T(lang, "Oggetto libero o gemma", "Free item or gem");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string TreasureName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The text "Appearance (what the players see)", in the reader's language.</summary>
		public static string TreasureAppearance(LanguageCode lang) => T(lang, "Aspetto (ciò che vedono i giocatori)", "Appearance (what the players see)");

		///	<summary>The text "Value (GP)", in the reader's language.</summary>
		public static string TreasureValueGp(LanguageCode lang) => T(lang, "Valore (mo)", "Value (GP)");

		///	<summary>The text "Quantity", in the reader's language.</summary>
		public static string TreasureQuantity(LanguageCode lang) => T(lang, "Quantità", "Quantity");

		///	<summary>The text "Unidentified", in the reader's language.</summary>
		public static string TreasureUnidentified(LanguageCode lang) => T(lang, "Non identificato", "Unidentified");

		///	<summary>The text "To be identified", in the reader's language.</summary>
		public static string TreasureAddUnidentified(LanguageCode lang) => T(lang, "Da identificare", "To be identified");

		///	<summary>The text "Unknown item", in the reader's language.</summary>
		public static string TreasureUnknownName(LanguageCode lang) => T(lang, "Oggetto sconosciuto", "Unknown item");

		///	<summary>The text "Identify", in the reader's language.</summary>
		public static string TreasureIdentify(LanguageCode lang) => T(lang, "Identifica", "Identify");

		///	<summary>
		///	The error "The item could not be identified: you need a connection and a seat at the…", in the reader's
		///	language.
		///	</summary>
		public static string SheetIdentifyFailed(LanguageCode lang) => T(lang, "Non è stato possibile identificare l'oggetto: serve la connessione e un posto al tavolo da cui viene.",
			"The item could not be identified: you need a connection and a seat at the table it came from.");

		///	<summary>The text "truly: {name}", with name, in the reader's language.</summary>
		public static string TreasureTrueName(string name, LanguageCode lang) => T(lang, $"in realtà: {name}", $"truly: {name}");

		///	<summary>The text "Give to", in the reader's language.</summary>
		public static string TreasureGive(LanguageCode lang) => T(lang, "Dai a", "Give to");

		///	<summary>The text "Take", in the reader's language.</summary>
		public static string TreasureTake(LanguageCode lang) => T(lang, "Prendi", "Take");

		///	<summary>The text "On the table", in the reader's language.</summary>
		public static string TreasurePlace(LanguageCode lang) => T(lang, "Sul tavolo", "On the table");

		///	<summary>
		///	The hint "Put it on a token of the map: a chest, a creature that carries it", in the reader's language.
		///	</summary>
		public static string TreasurePlaceHint(LanguageCode lang) => T(lang, "Mettilo su un segnalino della mappa: un forziere, una creatura che lo porta", "Put it on a token of the map: a chest, a creature that carries it");

		///	<summary>The text "On", in the reader's language.</summary>
		public static string TreasurePlaceOn(LanguageCode lang) => T(lang, "Su", "On");

		///	<summary>
		///	The text "{item} is on {token}: whoever opens or loots it takes it.", with item and token, in the
		///	reader's language.
		///	</summary>
		public static string TreasurePlaced(string item, string token, LanguageCode lang) => T(lang, $"{item} è su {token}: lo prende chi lo apre o lo perquisisce.", $"{item} is on {token}: whoever opens or loots it takes it.");

		///	<summary>
		///	The text "{item} is in {character}'s inventory.", with item and character, in the reader's language.
		///	</summary>
		public static string TreasureGiven(string item, string character, LanguageCode lang) => T(lang, $"{item} è nell'inventario di {character}.", $"{item} is in {character}'s inventory.");

		///	<summary>The text "No characters at the table.", in the reader's language.</summary>
		public static string TreasureNoCharacters(LanguageCode lang) => T(lang, "Nessun personaggio al tavolo.", "No characters at the table.");

		///	<summary>The error "That did not work.", in the reader's language.</summary>
		public static string TreasureFailed(LanguageCode lang) => T(lang, "Non è stato possibile.", "That did not work.");

		///	<summary>The text "inactive", in the reader's language.</summary>
		public static string TreasureInactive(LanguageCode lang) => T(lang, "inattivo", "inactive");

		///	<summary>The text "Turn the card", in the reader's language.</summary>
		public static string TreasureTurnCard(LanguageCode lang) => T(lang, "Gira la carta", "Turn the card");

		///	<summary>The text "Weight: {pounds}", with pounds, in the reader's language.</summary>
		public static string TreasureWeight(decimal pounds, LanguageCode lang) => T(lang, $"Peso: {FormatWeight(pounds, lang)}", $"Weight: {FormatWeight(pounds, lang)}");

		///	<summary>The text "Weight: —", in the reader's language.</summary>
		public static string TreasureWeightUnknown(LanguageCode lang) => T(lang, "Peso: —", "Weight: —");

		///	<summary>The text "Weight (lb.)", in the reader's language.</summary>
		public static string TreasureWeightInput(LanguageCode lang) => T(lang, "Peso (kg)", "Weight (lb.)");

		///	<summary>The text "Nothing stands out.", in the reader's language.</summary>
		public static string TreasureNoLook(LanguageCode lang) => T(lang, "Nessun segno particolare.", "Nothing stands out.");

		///	<summary>The text "Secret description (told once identified)", in the reader's language.</summary>
		public static string TreasureSecret(LanguageCode lang) => T(lang, "Descrizione segreta (dopo l'identificazione)", "Secret description (told once identified)");

		///	<summary>The text "Nothing more to know.", in the reader's language.</summary>
		public static string TreasureNoDescription(LanguageCode lang) => T(lang, "Nient'altro da sapere.", "Nothing more to know.");

		///	<summary>The text "Charges: {charges}", with charges, in the reader's language.</summary>
		public static string TreasureChargeCount(int charges, LanguageCode lang) => T(lang, $"Cariche: {charges}", $"Charges: {charges}");

		///	<summary>The text "Edit the card", in the reader's language.</summary>
		public static string TreasureEditCard(LanguageCode lang) => T(lang, "Modifica la carta", "Edit the card");

		///	<summary>
		///	The text "Put {item} in {character}'s inventory", with item and character, in the reader's language.
		///	</summary>
		public static string TreasureMoveTo(string item, string character, LanguageCode lang) => T(lang, $"Metti {item} nell'inventario di {character}", $"Put {item} in {character}'s inventory");
	}
}
