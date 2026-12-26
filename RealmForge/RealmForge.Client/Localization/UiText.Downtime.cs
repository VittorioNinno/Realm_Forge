using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Localization;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the downtime activities of the sheet.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Downtime activities", in the reader's language.</summary>
		public static string DowntimeTitle(LanguageCode lang) => T(lang, "Attività di intervallo", "Downtime activities");

		///	<summary>The text "New activity", in the reader's language.</summary>
		public static string BtnNewDowntime(LanguageCode lang) => T(lang, "Nuova attività", "New activity");

		///	<summary>
		///	The text "Between adventures: training, crafting, research… Every day spent is paid from…", in the reader's language.
		///	</summary>
		public static string DowntimeEmpty(LanguageCode lang) => T(lang,
			"Tra un'avventura e l'altra: addestramento, creazione di oggetti, ricerche… Ogni giorno speso viene pagato dalle monete della scheda.",
			"Between adventures: training, crafting, research… Every day spent is paid from the coins of the sheet.");

		///	<summary>The name of a kind of downtime activity, in the reader's language.</summary>
		public static string DowntimeKindName(DowntimeKind kind, LanguageCode lang) => kind switch
		{
			DowntimeKind.Training => T(lang, "Addestramento", "Training"),
			DowntimeKind.Crafting => T(lang, "Creazione di oggetti", "Crafting"),
			DowntimeKind.Research => T(lang, "Ricerca", "Research"),
			DowntimeKind.Work => T(lang, "Lavoro", "Work"),
			DowntimeKind.Carousing => T(lang, "Bagordi", "Carousing"),
			DowntimeKind.Recuperating => T(lang, "Convalescenza", "Recuperating"),
			DowntimeKind.Religious => T(lang, "Servizio religioso", "Religious service"),
			_ => T(lang, "Altro", "Other")
		};

		///	<summary>The text "At most {max} activities.", with the limit, in the reader's language.</summary>
		public static string DowntimeTooMany(int max, LanguageCode lang) => T(lang, $"Al massimo {max} attività.", $"At most {max} activities.");

		///	<summary>What a few days spent on an activity cost, in the reader's language.</summary>
		public static string DowntimeSpent(string name, int days, int copper, LanguageCode lang) => copper > 0
			? T(lang, $"{name}: {DaysText(days, lang)} in più, pagati {EquipmentTerms.FormatCost(copper, lang)}.", $"{name}: {DaysText(days, lang)} more, {EquipmentTerms.FormatCost(copper, lang)} paid.")
			: T(lang, $"{name}: {DaysText(days, lang)} in più.", $"{name}: {DaysText(days, lang)} more.");

		///	<summary>The text "Not enough coins on the sheet for those days.", in the reader's language.</summary>
		public static string DowntimeNoCoins(LanguageCode lang) => T(lang, "Non ci sono abbastanza monete sulla scheda per quei giorni.", "Not enough coins on the sheet for those days.");

		///	<summary>The days of an activity: done out of needed, or done alone when it has no end.</summary>
		public static string DowntimeDays(DowntimeProject project, LanguageCode lang) => project.DaysNeeded > 0
			? T(lang, $"{project.DaysDone} / {project.DaysNeeded} giorni", $"{project.DaysDone} / {project.DaysNeeded} days")
			: T(lang, $"{DaysText(project.DaysDone, lang)} finora", $"{DaysText(project.DaysDone, lang)} so far");

		///	<summary>What a day of an activity costs, in the reader's language.</summary>
		public static string DowntimePerDay(int copper, LanguageCode lang) => copper > 0
			? T(lang, $"{EquipmentTerms.FormatCost(copper, lang)} al giorno", $"{EquipmentTerms.FormatCost(copper, lang)} a day")
			: T(lang, "Senza costo", "No cost");

		///	<summary>The text "Done", in the reader's language.</summary>
		public static string DowntimeDone(LanguageCode lang) => T(lang, "Completata", "Done");

		///	<summary>The text "Name (e.g. Learn Elvish)", in the reader's language.</summary>
		public static string DowntimeName(LanguageCode lang) => T(lang, "Nome (es. Imparare l'elfico)", "Name (e.g. Learn Elvish)");

		///	<summary>The text "Days needed (0: no end)", in the reader's language.</summary>
		public static string DowntimeNeeded(LanguageCode lang) => T(lang, "Giorni necessari (0: senza fine)", "Days needed (0: no end)");

		///	<summary>The text "Days already spent", in the reader's language.</summary>
		public static string DowntimeDoneDays(LanguageCode lang) => T(lang, "Giorni già spesi", "Days already spent");

		///	<summary>The text "Gold a day", in the reader's language.</summary>
		public static string DowntimeGold(LanguageCode lang) => T(lang, "Monete d'oro al giorno", "Gold a day");

		///	<summary>The text "Notes", in the reader's language.</summary>
		public static string DowntimeNotes(LanguageCode lang) => T(lang, "Note", "Notes");

		///	<summary>The text "The days and the cost start from the usual ones of the kind: change them to the rules of your table.", in the reader's language.</summary>
		public static string DowntimeFormHint(LanguageCode lang) => T(lang,
			"Giorni e costo partono da quelli abituali del tipo scelto: cambiali secondo le regole del tuo tavolo.",
			"The days and the cost start from the usual ones of the kind: change them to the rules of your table.");

		///	<summary>The text "+1 day", in the reader's language.</summary>
		public static string DowntimePlusDay(LanguageCode lang) => T(lang, "+1 giorno", "+1 day");

		///	<summary>The text "+5 days", in the reader's language.</summary>
		public static string DowntimePlusWeek(LanguageCode lang) => T(lang, "+5 giorni", "+5 days");

		private static string DaysText(int days, LanguageCode lang) => days == 1 ? T(lang, "1 giorno", "1 day") : T(lang, $"{days} giorni", $"{days} days");
	}
}
