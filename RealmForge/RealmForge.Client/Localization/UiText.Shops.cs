using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the shops: merchants the masters stock and the players buy from.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Shops", in the reader's language.</summary>
		public static string CampaignTabShops(LanguageCode lang) => T(lang, "Negozi", "Shops");

		///	<summary>
		///	The text "Prepare merchants with items of the compendium or your own and a price…", in the reader's
		///	language.
		///	</summary>
		public static string ShopsHintMaster(LanguageCode lang) => T(lang,
			"Prepara mercanti con oggetti del compendio o tuoi e un moltiplicatore di prezzo; aprili quando i personaggi entrano: i giocatori comprano, le monete escono dalla borsa e l'oggetto finisce nell'inventario.",
			"Prepare merchants with items of the compendium or your own and a price multiplier; open them when the characters walk in: the players buy, the coins leave the purse and the item lands in the inventory.");

		///	<summary>
		///	The text "The shops the master opened: pick the character and buy.", in the reader's language.
		///	</summary>
		public static string ShopsHintPlayer(LanguageCode lang) => T(lang, "I negozi aperti dal master: scegli il personaggio e compra.", "The shops the master opened: pick the character and buy.");

		///	<summary>The text "No shops yet.", in the reader's language.</summary>
		public static string ShopsEmptyMaster(LanguageCode lang) => T(lang, "Nessun negozio ancora.", "No shops yet.");

		///	<summary>The text "No shop is open right now.", in the reader's language.</summary>
		public static string ShopsEmptyPlayer(LanguageCode lang) => T(lang, "Nessun negozio aperto in questo momento.", "No shop is open right now.");

		///	<summary>The text "New shop", in the reader's language.</summary>
		public static string ShopNew(LanguageCode lang) => T(lang, "Nuovo negozio", "New shop");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string ShopName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The text "Description", in the reader's language.</summary>
		public static string ShopDescription(LanguageCode lang) => T(lang, "Descrizione", "Description");

		///	<summary>The text "Prices (% of the list price)", in the reader's language.</summary>
		public static string ShopPercent(LanguageCode lang) => T(lang, "Prezzi (% del listino)", "Prices (% of the list price)");

		///	<summary>The text "Open to the players", in the reader's language.</summary>
		public static string ShopOpen(LanguageCode lang) => T(lang, "Aperto ai giocatori", "Open to the players");

		///	<summary>The text "Closed", in the reader's language.</summary>
		public static string ShopClosed(LanguageCode lang) => T(lang, "Chiuso", "Closed");

		///	<summary>The text "A name is needed, in one language at least.", in the reader's language.</summary>
		public static string ShopNeedsName(LanguageCode lang) => T(lang, "Serve un nome, in almeno una lingua.", "A name is needed, in one language at least.");

		///	<summary>
		///	The text "List prices" when percent == 100, else "{percent}%", with percent, in the reader's language.
		///	</summary>
		public static string ShopPercentBadge(int percent, LanguageCode lang) => percent == 100 ? T(lang, "Prezzi di listino", "List prices") : $"{percent}%";

		///	<summary>The text of an empty list "Empty shelves.", in the reader's language.</summary>
		public static string ShopEmpty(LanguageCode lang) => T(lang, "Scaffali vuoti.", "Empty shelves.");

		///	<summary>
		///	The text "Add from the compendium (equipment, magic items)…", in the reader's language.
		///	</summary>
		public static string ShopAddSearch(LanguageCode lang) => T(lang, "Aggiungi dal compendio (equipaggiamento, oggetti magici)…", "Add from the compendium (equipment, magic items)…");

		///	<summary>The text "Free item", in the reader's language.</summary>
		public static string ShopAddFree(LanguageCode lang) => T(lang, "Oggetto libero", "Free item");

		///	<summary>The text "Item name", in the reader's language.</summary>
		public static string ShopFreeName(LanguageCode lang) => T(lang, "Nome dell'oggetto", "Item name");

		///	<summary>The text "Price (GP)", in the reader's language.</summary>
		public static string ShopPriceGp(LanguageCode lang) => T(lang, "Prezzo (mo)", "Price (GP)");

		///	<summary>The text "Stock", in the reader's language.</summary>
		public static string ShopStock(LanguageCode lang) => T(lang, "Scorte", "Stock");

		///	<summary>The hint "empty: unlimited", in the reader's language.</summary>
		public static string ShopStockHint(LanguageCode lang) => T(lang, "vuoto: illimitate", "empty: unlimited");

		///	<summary>
		///	The text "Sold out" when stock == 0, else "{stock} available", with stock, in the reader's language.
		///	</summary>
		public static string ShopStockLeft(int stock, LanguageCode lang) => stock == 0 ? T(lang, "Esaurito", "Sold out") : T(lang, $"{stock} disponibili", $"{stock} available");

		///	<summary>The title "Items on sale ({count})", with count, in the reader's language.</summary>
		public static string ShopItemsTitle(int count, LanguageCode lang) => T(lang, $"Oggetti in vendita ({count})", $"Items on sale ({count})");

		///	<summary>The hint "Change the price to override the list", in the reader's language.</summary>
		public static string ShopItemsHint(LanguageCode lang) => T(lang, "Modifica il prezzo per sovrascrivere il listino", "Change the price to override the list");

		///	<summary>
		///	The text "Confirm the shop: then add its items from its card or by opening it here again.", in the
		///	reader's language.
		///	</summary>
		public static string ShopItemsAfterSave(LanguageCode lang) => T(lang, "Conferma il negozio: poi aggiungi gli oggetti dalla sua scheda o riaprendolo qui.", "Confirm the shop: then add its items from its card or by opening it here again.");

		///	<summary>
		///	The text "Prices written by hand win over the shop's multiplier.", in the reader's language.
		///	</summary>
		public static string ShopManualWins(LanguageCode lang) => T(lang, "I prezzi scritti a mano prevalgono sul moltiplicatore del negozio.", "Prices written by hand win over the shop's multiplier.");

		///	<summary>The text "Shop and merchant", in the reader's language.</summary>
		public static string ShopDetails(LanguageCode lang) => T(lang, "Dettagli del negozio e mercante", "Shop and merchant");

		///	<summary>The text "Merchant (linked NPC)", in the reader's language.</summary>
		public static string ShopNpc(LanguageCode lang) => T(lang, "Mercante (PNG collegato)", "Merchant (linked NPC)");

		///	<summary>The text "— No linked NPC —", in the reader's language.</summary>
		public static string ShopNoNpc(LanguageCode lang) => T(lang, "— Nessun PNG collegato —", "— No linked NPC —");

		///	<summary>
		///	The hint "Share an NPC with the campaign to make them the merchant.", in the reader's language.
		///	</summary>
		public static string ShopNpcHint(LanguageCode lang) => T(lang, "Condividi un PNG con la campagna per farne il mercante.", "Share an NPC with the campaign to make them the merchant.");

		///	<summary>The text "Linked", in the reader's language.</summary>
		public static string ShopNpcLinked(LanguageCode lang) => T(lang, "Collegato", "Linked");

		///	<summary>The text "std {price}", with price, in the reader's language.</summary>
		public static string ShopStandardPrice(string price, LanguageCode lang) => T(lang, $"std {price}", $"std {price}");

		///	<summary>The text "Discount %", in the reader's language.</summary>
		public static string ShopDiscount(LanguageCode lang) => T(lang, "Sconto %", "Discount %");

		///	<summary>
		///	The hint "Discount on this item, after the shop's multiplier (0–90%)", in the reader's language.
		///	</summary>
		public static string ShopDiscountHint(LanguageCode lang) => T(lang, "Sconto su questo oggetto, dopo il moltiplicatore del negozio (0–90%)", "Discount on this item, after the shop's multiplier (0–90%)");

		///	<summary>The text "Back to the standard price", in the reader's language.</summary>
		public static string ShopResetPrice(LanguageCode lang) => T(lang, "Ripristina il prezzo standard", "Back to the standard price");

		///	<summary>The text "list {price}", with price, in the reader's language.</summary>
		public static string ShopListPrice(string price, LanguageCode lang) => T(lang, $"listino {price}", $"list {price}");

		///	<summary>The text "Buy", in the reader's language.</summary>
		public static string ShopBuy(LanguageCode lang) => T(lang, "Compra", "Buy");

		///	<summary>The text "For", in the reader's language.</summary>
		public static string ShopBuyFor(LanguageCode lang) => T(lang, "Per", "For");

		///	<summary>The text "Bring a character of yours to the table to buy.", in the reader's language.</summary>
		public static string ShopNoBuyer(LanguageCode lang) => T(lang, "Porta un tuo personaggio al tavolo per comprare.", "Bring a character of yours to the table to buy.");

		///	<summary>The text "Quantity", in the reader's language.</summary>
		public static string ShopQuantity(LanguageCode lang) => T(lang, "Quantità", "Quantity");

		///	<summary>The text "Total {price}", with price, in the reader's language.</summary>
		public static string ShopTotal(string price, LanguageCode lang) => T(lang, $"Totale {price}", $"Total {price}");

		///	<summary>
		///	The text "Bought: {item} ×{quantity} for {price}. It is in the inventory.", with item, quantity and
		///	price, in the reader's language.
		///	</summary>
		public static string ShopBought(string item, int quantity, string price, LanguageCode lang) => T(lang,
			$"Comprato: {item} ×{quantity} per {price}. È nell'inventario.", $"Bought: {item} ×{quantity} for {price}. It is in the inventory.");

		///	<summary>The text "Not enough coins.", in the reader's language.</summary>
		public static string ShopNoMoney(LanguageCode lang) => T(lang, "Le monete non bastano.", "Not enough coins.");

		///	<summary>The text "Not enough left in stock.", in the reader's language.</summary>
		public static string ShopSoldOut(LanguageCode lang) => T(lang, "Non ne restano abbastanza.", "Not enough left in stock.");

		///	<summary>The error "That did not work.", in the reader's language.</summary>
		public static string ShopFailed(LanguageCode lang) => T(lang, "Non è stato possibile.", "That did not work.");

		///	<summary>The text "Magic", in the reader's language.</summary>
		public static string ShopKindMagic(LanguageCode lang) => T(lang, "Magico", "Magic");

		//	A purse in short: "12 mo · 5 ma · 3 mr" (the coins there are)
		public static string PurseText(CoinPurse purse, LanguageCode lang)
		{
			var parts = new (int Amount, CoinType Type)[] { (purse.Pp, CoinType.Pp), (purse.Gp, CoinType.Gp), (purse.Ep, CoinType.Ep), (purse.Sp, CoinType.Sp), (purse.Cp, CoinType.Cp) }
				.Where(p => p.Amount > 0).Select(p => $"{p.Amount} {CoinName(p.Type, lang)}").ToList();
			return parts.Count == 0 ? T(lang, "borsa vuota", "empty purse") : string.Join(" · ", parts);
		}

		//	The shop generator
		public static string ShopOr(LanguageCode lang) => T(lang, "oppure", "or");

		///	<summary>The text "Kind of shop", in the reader's language.</summary>
		public static string ShopGenerateKind(LanguageCode lang) => T(lang, "Tipo di negozio", "Kind of shop");

		///	<summary>The text "Generate", in the reader's language.</summary>
		public static string ShopGenerate(LanguageCode lang) => T(lang, "Genera", "Generate");

		///	<summary>
		///	The hint "Name, keeper, atmosphere, prices and shelves from the official compendium:…", in the reader's
		///	language.
		///	</summary>
		public static string ShopGenerateHint(LanguageCode lang) => T(lang,
			"Nome, gestore, atmosfera, prezzi e scaffali presi dal compendio ufficiale: il negozio nasce chiuso, per controllarlo prima di aprirlo",
			"Name, keeper, atmosphere, prices and shelves from the official compendium: the shop starts closed, to check it before opening");

		///	<summary>
		///	The text "Made “{name}” with {items} items (closed).", with name and items, in the reader's language.
		///	</summary>
		public static string ShopGenerated(string name, int items, LanguageCode lang) => T(lang,
			$"Creato «{name}» con {items} articoli (chiuso).", $"Made “{name}” with {items} items (closed).");

		///	<summary>The name of each shop kind, in the reader's language.</summary>
		public static string ShopKindName(RealmForge.Shared.Campaigns.ShopKind kind, LanguageCode lang) => kind switch
		{
			RealmForge.Shared.Campaigns.ShopKind.Blacksmith => T(lang, "Fabbro", "Blacksmith"),
			RealmForge.Shared.Campaigns.ShopKind.Armorer => T(lang, "Armaiolo", "Armorer"),
			RealmForge.Shared.Campaigns.ShopKind.Alchemist => T(lang, "Alchimista", "Alchemist"),
			RealmForge.Shared.Campaigns.ShopKind.Arcane => T(lang, "Bottega arcana", "Arcane shop"),
			RealmForge.Shared.Campaigns.ShopKind.Tavern => T(lang, "Taverna", "Tavern"),
			_ => T(lang, "Emporio", "General store")
		};
	}
}
