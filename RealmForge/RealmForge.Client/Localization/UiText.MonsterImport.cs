using RealmForge.Shared.Enums;
using RealmForge.Shared.Monsters;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the import of monsters from 5etools and Foundry VTT.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Import monsters", in the reader's language.</summary>
		public static string MonsterImportTitle(LanguageCode lang) => T(lang, "Importa mostri", "Import monsters");

		///	<summary>The text "Import", in the reader's language.</summary>
		public static string BtnImportMonsters(LanguageCode lang) => T(lang, "Importa", "Import");

		///	<summary>
		///	The text "A JSON file of 5etools (a bestiary or a single monster) or of Foundry VTT (exported NPCs)…", in the
		///	reader's language.
		///	</summary>
		public static string MonsterImportHint(LanguageCode lang) => T(lang,
			"Un file JSON di 5etools (un bestiario o un singolo mostro) o di Foundry VTT (PNG esportati con «Esporta dati»). I mostri entrano nel tuo Homebrew con i testi in inglese; prima di importarli vedi cosa entra e cosa resta fuori. Importa solo contenuti che hai il diritto di usare.",
			"A JSON file of 5etools (a bestiary or a single monster) or of Foundry VTT (NPCs exported with \"Export Data\"). The monsters come into your Homebrew with English texts; before importing you see what comes in and what is left out. Import only content you have the right to use.");

		///	<summary>The text "Choose the file", in the reader's language.</summary>
		public static string MonsterImportPick(LanguageCode lang) => T(lang, "Scegli il file", "Choose the file");

		///	<summary>What a file holds: its format and how many monsters come in, in the reader's language.</summary>
		public static string MonsterImportFound(MonsterImportFormat format, int count, LanguageCode lang)
		{
			var source = format switch
			{
				MonsterImportFormat.FiveTools => "5etools",
				MonsterImportFormat.Foundry => "Foundry VTT",
				_ => T(lang, "formato sconosciuto", "unknown format")
			};
			return count == 1
				? T(lang, $"File {source}: 1 mostro pronto.", $"{source} file: 1 monster ready.")
				: T(lang, $"File {source}: {count} mostri pronti.", $"{source} file: {count} monsters ready.");
		}

		///	<summary>The text "and {count} more", with the count, in the reader's language.</summary>
		public static string MonsterImportMore(int count, LanguageCode lang) => T(lang, $"e altri {count}", $"and {count} more");

		///	<summary>The text "{count} left out (why)", with the count, in the reader's language.</summary>
		public static string MonsterImportSkipped(int count, LanguageCode lang) => T(lang, $"{count} lasciati fuori (perché)", $"{count} left out (why)");

		///	<summary>The button that imports the monsters, with how many, in the reader's language.</summary>
		public static string MonsterImportGo(int count, LanguageCode lang) => count == 1
			? T(lang, "Importa 1 mostro", "Import 1 monster")
			: T(lang, $"Importa {count} mostri", $"Import {count} monsters");

		///	<summary>The text "{count} monsters are in your Homebrew.", with the count, in the reader's language.</summary>
		public static string MonsterImportDone(int count, LanguageCode lang) => count == 1
			? T(lang, "1 mostro è nel tuo Homebrew.", "1 monster is in your Homebrew.")
			: T(lang, $"{count} mostri sono nel tuo Homebrew.", $"{count} monsters are in your Homebrew.");

		///	<summary>The text "The file is too large (at most 4 MB).", in the reader's language.</summary>
		public static string MonsterImportTooLarge(LanguageCode lang) => T(lang, "Il file è troppo grande (al massimo 4 MB).", "The file is too large (at most 4 MB).");

		///	<summary>The text "The file could not be read.", in the reader's language.</summary>
		public static string MonsterImportFailed(LanguageCode lang) => T(lang, "Non è stato possibile leggere il file.", "The file could not be read.");
	}
}
