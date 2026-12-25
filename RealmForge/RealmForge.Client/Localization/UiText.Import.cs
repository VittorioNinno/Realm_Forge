using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the import of a character from the PDF of another site.</summary>
	public static partial class UiText
	{
		public static string ImportTitle(LanguageCode lang) => T(lang, "Hai già un personaggio? Importalo", "Already have a character? Import it");
		public static string ImportHint(LanguageCode lang) => T(lang,
			"Carica il PDF della scheda esportata da D&D Beyond: il wizard si apre già compilato, con le parti da controllare in evidenza.",
			"Upload the sheet PDF exported from D&D Beyond: the wizard opens filled in, with the parts to check highlighted.");
		public static string ImportPick(LanguageCode lang) => T(lang, "Scegli il PDF", "Choose the PDF");
		public static string ImportReading(LanguageCode lang) => T(lang, "Lettura…", "Reading…");
		public static string ImportTooLarge(LanguageCode lang) => T(lang, "Il PDF supera i 10 MB.", "The PDF is over 10 MB.");
		public static string ImportUnknown(LanguageCode lang) => T(lang,
			"Questo PDF non sembra una scheda di D&D Beyond: esporta la scheda del personaggio come PDF e riprova.",
			"This PDF doesn't look like a D&D Beyond sheet: export the character sheet as PDF and try again.");
		public static string ImportFailed(LanguageCode lang) => T(lang, "Non riesco a importare questo PDF.", "This PDF cannot be imported.");
		public static string ImportCheck(LanguageCode lang) => T(lang, "Da controllare:", "To check:");
		public static string ImportLeftOut(LanguageCode lang) => T(lang, "Non importati (non presenti nei contenuti di base):", "Not imported (not in the Base content):");
	}
}
