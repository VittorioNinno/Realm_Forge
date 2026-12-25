using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the magic items compendium and of the compendium picker of the sheet.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The title "Magic items", in the reader's language.</summary>
		public static string MagicItemsTitle(LanguageCode lang) => T(lang, "Oggetti magici", "Magic items");

		///	<summary>
		///	The subtitle "Weapons, armor, rings, potions and wonders, ready for the sheet", in the reader's language.
		///	</summary>
		public static string MagicItemsSubtitle(LanguageCode lang) =>
			T(lang, "Armi, armature, anelli, pozioni e meraviglie, pronti per la scheda", "Weapons, armor, rings, potions and wonders, ready for the sheet");

		///	<summary>The loading message "Loading magic items...", in the reader's language.</summary>
		public static string LoadingMagicItems(LanguageCode lang) => T(lang, "Caricamento oggetti magici...", "Loading magic items...");

		///	<summary>The text "No magic items found.", in the reader's language.</summary>
		public static string NoMagicItemsFound(LanguageCode lang) => T(lang, "Nessun oggetto magico trovato.", "No magic items found.");

		///	<summary>How many magic items, singular or plural, in the reader's language.</summary>
		public static string MagicItemCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 oggetto" : $"{count} oggetti")
			: (count == 1 ? "1 item" : $"{count} items");

		///	<summary>The label "Search", in the reader's language.</summary>
		public static string LabelSearchMagicItem(LanguageCode lang) => T(lang, "Cerca", "Search");

		///	<summary>The placeholder "Name or text...", in the reader's language.</summary>
		public static string PlaceholderSearchMagicItems(LanguageCode lang) => T(lang, "Nome o testo...", "Name or text...");

		///	<summary>The label "Category", in the reader's language.</summary>
		public static string LabelMagicType(LanguageCode lang) => T(lang, "Categoria", "Category");

		///	<summary>The label "Rarity", in the reader's language.</summary>
		public static string LabelRarity(LanguageCode lang) => T(lang, "Rarità", "Rarity");

		///	<summary>The text "All categories", in the reader's language.</summary>
		public static string FilterAllMagicTypes(LanguageCode lang) => T(lang, "Tutte le categorie", "All categories");

		///	<summary>The text "All rarities", in the reader's language.</summary>
		public static string FilterAllRarities(LanguageCode lang) => T(lang, "Tutte le rarità", "All rarities");

		///	<summary>The text "Requires attunement", in the reader's language.</summary>
		public static string FilterAttunement(LanguageCode lang) => T(lang, "Richiede sintonia", "Requires attunement");

		///	<summary>The text "No attunement", in the reader's language.</summary>
		public static string FilterNoAttunement(LanguageCode lang) => T(lang, "Senza sintonia", "No attunement");

		///	<summary>The text "Effects on the sheet", in the reader's language.</summary>
		public static string FilterAppliedOnSheet(LanguageCode lang) => T(lang, "Effetti sulla scheda", "Effects on the sheet");

		///	<summary>The text "Rarity varies", in the reader's language.</summary>
		public static string RarityVaries(LanguageCode lang) => T(lang, "Rarità variabile", "Rarity varies");

		///	<summary>The text "Variants", in the reader's language.</summary>
		public static string MagicVariants(LanguageCode lang) => T(lang, "Varianti", "Variants");

		///	<summary>The text "Variant of", in the reader's language.</summary>
		public static string MagicVariantOf(LanguageCode lang) => T(lang, "Variante di", "Variant of");

		///	<summary>The text "Also known as", in the reader's language.</summary>
		public static string MagicAlsoKnownAs(LanguageCode lang) => T(lang, "Noto anche come", "Also known as");

		///	<summary>The text "On the sheet", in the reader's language.</summary>
		public static string MagicOnSheet(LanguageCode lang) => T(lang, "Sulla scheda", "On the sheet");

		///	<summary>The text "{charges} charges", with charges, in the reader's language.</summary>
		public static string MagicChargesCount(int charges, LanguageCode lang) => T(lang, $"{charges} cariche", $"{charges} charges");

		///	<summary>
		///	The text "all at dawn" when dice is null, else "{dice} at dawn", with dice, in the reader's language.
		///	</summary>
		public static string MagicChargesBack(string? dice, LanguageCode lang) => dice is null
			? T(lang, "tutte all'alba", "all at dawn")
			: T(lang, $"{dice} all'alba", $"{dice} at dawn");

		///	<summary>The name of each magic item type, in the reader's language.</summary>
		public static string MagicTypeName(MagicItemType type, LanguageCode lang) => (type, lang == LanguageCode.It) switch
		{
			(MagicItemType.Armor, true) => "Armature",
			(MagicItemType.Potion, true) => "Pozioni",
			(MagicItemType.Ring, true) => "Anelli",
			(MagicItemType.Rod, true) => "Verghe",
			(MagicItemType.Scroll, true) => "Pergamene",
			(MagicItemType.Staff, true) => "Bastoni",
			(MagicItemType.Wand, true) => "Bacchette",
			(MagicItemType.Weapon, true) => "Armi",
			(MagicItemType.WondrousItem, true) => "Oggetti meravigliosi",
			(MagicItemType.Armor, false) => "Armor",
			(MagicItemType.Potion, false) => "Potions",
			(MagicItemType.Ring, false) => "Rings",
			(MagicItemType.Rod, false) => "Rods",
			(MagicItemType.Scroll, false) => "Scrolls",
			(MagicItemType.Staff, false) => "Staffs",
			(MagicItemType.Wand, false) => "Wands",
			(MagicItemType.Weapon, false) => "Weapons",
			_ => "Wondrous items"
		};

		//	Sheet: items taken from the compendium
		public static string MagicFromCompendium(LanguageCode lang) => T(lang, "Dal compendio", "From the compendium");

		///	<summary>The text "Search a magic item...", in the reader's language.</summary>
		public static string MagicCompendiumSearch(LanguageCode lang) => T(lang, "Cerca un oggetto magico...", "Search a magic item...");

		///	<summary>The text "No item found.", in the reader's language.</summary>
		public static string MagicCompendiumNone(LanguageCode lang) => T(lang, "Nessun oggetto trovato.", "No item found.");

		///	<summary>The text "Taken from the compendium", in the reader's language.</summary>
		public static string MagicCompendiumChosen(LanguageCode lang) => T(lang, "Preso dal compendio", "Taken from the compendium");

		///	<summary>The text "Details", in the reader's language.</summary>
		public static string MagicOpenDetail(LanguageCode lang) => T(lang, "Dettagli", "Details");

		// ===== Homebrew magic items =====

		///	<summary>The label of the button "New magic item", in the reader's language.</summary>
		public static string BtnNewMagicItem(LanguageCode lang) => T(lang, "Nuovo oggetto magico", "New magic item");

		///	<summary>The text "Category", in the reader's language.</summary>
		public static string MagicCategory(LanguageCode lang) => T(lang, "Categoria", "Category");

		///	<summary>The text "Item line", in the reader's language.</summary>
		public static string MagicItemLine(LanguageCode lang) => T(lang, "Riga dell'oggetto", "Item line");

		///	<summary>The hint "Wondrous item, rare (requires attunement)", in the reader's language.</summary>
		public static string MagicItemLineHint(LanguageCode lang) => T(lang, "Oggetto meraviglioso, raro (richiede sintonia)", "Wondrous item, rare (requires attunement)");

		///	<summary>The text "Description (Markdown)", in the reader's language.</summary>
		public static string MagicDescription(LanguageCode lang) => T(lang, "Descrizione (Markdown)", "Description (Markdown)");

		///	<summary>
		///	The hint "Optional: bonuses, charges and healing the sheet works out on its own while…", in the reader's
		///	language.
		///	</summary>
		public static string MagicSheetRulesHint(LanguageCode lang) =>
			T(lang, "Facoltative: bonus, cariche e cure che la scheda calcola da sola quando l'oggetto è indossato (e in sintonia, se la richiede).",
				"Optional: bonuses, charges and healing the sheet works out on its own while the item is worn (and attuned, when it needs it).");

		///	<summary>
		///	The hint "Variant of “{original}”: a Homebrew item listed under the original, with its…", with original,
		///	in the reader's language.
		///	</summary>
		public static string MagicVariantHint(string original, LanguageCode lang) =>
			T(lang, $"Variante di «{original}»: un oggetto Homebrew elencato sotto l'originale, con nome, rarità e regole proprie. L'originale resta com'è.",
				$"Variant of “{original}”: a Homebrew item listed under the original, with its own name, rarity and rules. The original stays as it is.");

		///	<summary>
		///	The warning "Delete “{name}”? Its variants go with it, the ones made by others stay…", with name, in the
		///	reader's language.
		///	</summary>
		public static string MagicItemDeleteWarning(string name, LanguageCode lang) =>
			T(lang, $"Eliminare «{name}»? Le sue varianti vanno con lui, quelle create da altri restano senza il collegamento; potrai recuperarlo dal cestino per 3 giorni.",
				$"Delete “{name}”? Its variants go with it, the ones made by others stay without the link; you can restore it from the bin for 3 days.");

		///	<summary>
		///	The text "Some values are not valid: check the effects, the charges, the dice (e.g.…", in the reader's
		///	language.
		///	</summary>
		public static string MagicItemInvalid(LanguageCode lang) =>
			T(lang, "Alcuni valori non sono validi: controlla gli effetti, le cariche, i dadi (es. 2d4+2) e la lunghezza dei testi.",
				"Some values are not valid: check the effects, the charges, the dice (e.g. 2d4+2) and the length of the texts.");

		///	<summary>The text "Homebrew variant", in the reader's language.</summary>
		public static string MagicHomebrewVariant(LanguageCode lang) => T(lang, "Variante Homebrew", "Homebrew variant");
	}
}
