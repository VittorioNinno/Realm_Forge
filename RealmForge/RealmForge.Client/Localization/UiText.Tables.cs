using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the random tables: their page, the editor and the roll from the table's dice console.</summary>
	public static partial class UiText
	{
		///	<summary>The title "Random tables", in the reader's language.</summary>
		public static string TablesTitle(LanguageCode lang) => T(lang, "Tabelle casuali", "Random tables");

		///	<summary>
		///	The subtitle "Rumors, loot, journeys and twists a roll away", in the reader's language.
		///	</summary>
		public static string TablesSubtitle(LanguageCode lang) => T(lang, "Dicerie, bottini, viaggi e imprevisti a portata di dado", "Rumors, loot, journeys and twists a roll away");

		///	<summary>
		///	The introduction "Open a table and roll: the result is highlighted, with the dice written in…", in the
		///	reader's language.
		///	</summary>
		public static string TablesIntro(LanguageCode lang) => T(lang,
			"Apri una tabella e tira: il risultato esce evidenziato, con i dadi scritti nel testo già tirati. Crea le tue tabelle, clonale da quelle base, condividile nelle raccolte: in campagna il master le tira dalla console dei dadi, anche dietro lo schermo.",
			"Open a table and roll: the result is highlighted, with the dice written in its text already rolled. Create your own tables, clone them from the Base ones, share them in collections: in a campaign the master rolls them from the dice console, even behind the screen.");

		///	<summary>The text "New table", in the reader's language.</summary>
		public static string TablesAdd(LanguageCode lang) => T(lang, "Nuova tabella", "New table");

		///	<summary>The text "All", in the reader's language.</summary>
		public static string TablesAll(LanguageCode lang) => T(lang, "Tutte", "All");

		///	<summary>The text of an empty list "No tables yet.", in the reader's language.</summary>
		public static string TablesEmpty(LanguageCode lang) => T(lang, "Nessuna tabella per ora.", "No tables yet.");

		///	<summary>The text "{count} results", with count, in the reader's language.</summary>
		public static string TableResults(int count, LanguageCode lang) => T(lang, count == 1 ? "1 risultato" : $"{count} risultati", count == 1 ? "1 result" : $"{count} results");

		///	<summary>The text "Result", in the reader's language.</summary>
		public static string TableResult(LanguageCode lang) => T(lang, "Risultato", "Result");

		///	<summary>The text "Roll {dice}", with dice, in the reader's language.</summary>
		public static string TableRoll(string dice, LanguageCode lang) => T(lang, $"Tira {dice}", $"Roll {dice}");

		///	<summary>The text of each random table category, in the reader's language.</summary>
		public static string TableCategory(RandomTableCategory category, LanguageCode lang) => category switch
		{
			RandomTableCategory.Rumors => T(lang, "Dicerie", "Rumors"),
			RandomTableCategory.Loot => T(lang, "Bottino", "Loot"),
			RandomTableCategory.Encounters => T(lang, "Incontri", "Encounters"),
			RandomTableCategory.Travel => T(lang, "Viaggio", "Travel"),
			RandomTableCategory.Npcs => T(lang, "PNG", "NPCs"),
			RandomTableCategory.Places => T(lang, "Luoghi", "Places"),
			RandomTableCategory.Weather => T(lang, "Tempo atmosferico", "Weather"),
			_ => T(lang, "Altro", "Other")
		};

		///	<summary>
		///	The title "Edit table" when editing, else "New table", with editing, in the reader's language.
		///	</summary>
		public static string TableEditTitle(bool editing, LanguageCode lang) => editing ? T(lang, "Modifica tabella", "Edit table") : T(lang, "Nuova tabella", "New table");

		///	<summary>The label "Category", in the reader's language.</summary>
		public static string TableCategoryLabel(LanguageCode lang) => T(lang, "Categoria", "Category");

		///	<summary>The label "Dice", in the reader's language.</summary>
		public static string TableDiceLabel(LanguageCode lang) => T(lang, "Dadi", "Dice");

		///	<summary>The title "Results", in the reader's language.</summary>
		public static string TableResultsTitle(LanguageCode lang) => T(lang, "Risultati", "Results");

		///	<summary>
		///	The hint "Each result has the range of the die that brings it up. You can write dice…", in the reader's
		///	language.
		///	</summary>
		public static string TableRowsHint(LanguageCode lang) => T(lang,
			"Ogni risultato ha l'intervallo del dado che lo fa uscire. Puoi scrivere dadi nel testo tra doppie parentesi quadre, come [[2d6]] monete: vengono tirati quando il risultato esce.",
			"Each result has the range of the die that brings it up. You can write dice in the text between double square brackets, like [[2d6]] coins: they are rolled when the result comes up.");

		///	<summary>The text "Number automatically", in the reader's language.</summary>
		public static string TableSpread(LanguageCode lang) => T(lang, "Numera in automatico", "Number automatically");

		///	<summary>
		///	The hint "One value per result with the matching die (1d6 for six results), or a d100…", in the reader's
		///	language.
		///	</summary>
		public static string TableSpreadHint(LanguageCode lang) => T(lang, "Un valore per risultato col dado giusto (1d6 per sei risultati), o un d100 diviso in parti uguali", "One value per result with the matching die (1d6 for six results), or a d100 shared out evenly");

		///	<summary>The text "Add result", in the reader's language.</summary>
		public static string TableAddResult(LanguageCode lang) => T(lang, "Aggiungi risultato", "Add result");

		///	<summary>The text "Save table", in the reader's language.</summary>
		public static string TableSave(LanguageCode lang) => T(lang, "Salva tabella", "Save table");

		///	<summary>
		///	The warning "The table “{name}” goes to the bin: you can restore it for a few days.", with name, in the
		///	reader's language.
		///	</summary>
		public static string TableDeleteWarning(string name, LanguageCode lang) => T(lang,
			$"La tabella «{name}» finisce nel cestino: potrai ripristinarla per qualche giorno.",
			$"The table \"{name}\" goes to the bin: you can restore it for a few days.");

		///	<summary>The text of each value of code, in the reader's language.</summary>
		public static string TableError(string code, LanguageCode lang) => code switch
		{
			"dice" => T(lang, "Scrivi i dadi come 1d20, 2d6 o 1d100.", "Write the dice like 1d20, 2d6 or 1d100."),
			"rows" => T(lang, "Servono da 1 a 200 risultati.", "From 1 to 200 results are needed."),
			"text" => T(lang, "Ogni risultato ha bisogno di un testo (al massimo 300 caratteri).", "Each result needs a text (at most 300 characters)."),
			"range" => T(lang, "Un intervallo è al contrario o fuori dai valori che i dadi possono dare.", "A range is upside down or outside what the dice can give."),
			"overlap" => T(lang, "Due risultati hanno intervalli che si sovrappongono.", "Two results have overlapping ranges."),
			"gap" => T(lang, "Alcuni valori dei dadi non portano a nessun risultato: usa «Numera in automatico» o completa gli intervalli.", "Some values of the dice lead to no result: use \"Number automatically\" or complete the ranges."),
			"limit" => T(lang, "Hai raggiunto il numero massimo di tabelle.", "You reached the maximum number of tables."),
			"name" => T(lang, "Serve un nome (al massimo 100 caratteri).", "A name is needed (at most 100 characters)."),
			_ => T(lang, "La tabella non è valida.", "The table is not valid.")
		};

		//	The dice console of a campaign
		public static string RollTables(LanguageCode lang) => T(lang, "Tabelle", "Tables");

		///	<summary>
		///	The hint "Roll a random table: the result goes to the roll log", in the reader's language.
		///	</summary>
		public static string RollTablesHint(LanguageCode lang) => T(lang, "Tira una tabella casuale: il risultato va nel registro dei tiri", "Roll a random table: the result goes to the roll log");

		///	<summary>The text "Search a table…", in the reader's language.</summary>
		public static string RollTablesSearch(LanguageCode lang) => T(lang, "Cerca una tabella…", "Search a table…");

		///	<summary>The text "No tables available.", in the reader's language.</summary>
		public static string RollTablesNone(LanguageCode lang) => T(lang, "Nessuna tabella disponibile.", "No tables available.");
	}
}
