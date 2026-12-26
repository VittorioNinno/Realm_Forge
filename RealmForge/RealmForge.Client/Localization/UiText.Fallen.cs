using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the hall of the fallen heroes.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Hall of the fallen", in the reader's language.</summary>
		public static string FallenTitle(LanguageCode lang) => T(lang, "Sala degli eroi caduti", "Hall of the fallen");

		///	<summary>The text "The heroes who died in the story, remembered by the whole table.", in the reader's language.</summary>
		public static string FallenHint(LanguageCode lang) => T(lang, "Gli eroi morti nella storia, ricordati da tutto il tavolo.", "The heroes who died in the story, remembered by the whole table.");

		///	<summary>The text "No hero has fallen. May it stay so.", in the reader's language.</summary>
		public static string FallenEmpty(LanguageCode lang) => T(lang, "Nessun eroe è caduto. Che resti così.", "No hero has fallen. May it stay so.");

		///	<summary>The text "Remember a hero", in the reader's language.</summary>
		public static string FallenAdd(LanguageCode lang) => T(lang, "Ricorda un eroe", "Remember a hero");

		///	<summary>The text "A character of the party", in the reader's language.</summary>
		public static string FallenPick(LanguageCode lang) => T(lang, "Un personaggio del gruppo", "A character of the party");

		///	<summary>The text "Someone else (written by hand)", in the reader's language.</summary>
		public static string FallenByHand(LanguageCode lang) => T(lang, "Qualcun altro (scritto a mano)", "Someone else (written by hand)");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string FallenName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The text "Who they were (e.g. Human Fighter 5)", in the reader's language.</summary>
		public static string FallenSummary(LanguageCode lang) => T(lang, "Chi era (es. Umano Guerriero 5)", "Who they were (e.g. Human Fighter 5)");

		///	<summary>The text "How they fell", in the reader's language.</summary>
		public static string FallenCause(LanguageCode lang) => T(lang, "Come è caduto", "How they fell");

		///	<summary>The text "Epitaph", in the reader's language.</summary>
		public static string FallenEpitaph(LanguageCode lang) => T(lang, "Epitaffio", "Epitaph");

		///	<summary>The text "Take the character off the table (inactive)", in the reader's language.</summary>
		public static string FallenBench(LanguageCode lang) => T(lang, "Togli il personaggio dal tavolo (inattivo)", "Take the character off the table (inactive)");

		///	<summary>The text "Fell on day {day}", with the game day, in the reader's language.</summary>
		public static string FallenOn(long minutes, LanguageCode lang) => T(lang, $"Caduto il giorno {GameClock.Day(minutes)}", $"Fell on day {GameClock.Day(minutes)}");

		///	<summary>The text "That didn't work.", in the reader's language.</summary>
		public static string FallenFailed(LanguageCode lang) => T(lang, "Operazione non riuscita.", "That didn't work.");
	}
}
