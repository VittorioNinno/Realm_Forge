using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the legendary and lair actions in the encounter tracker: the counter of a monster, its options, and the
	///	reminder of the lair at initiative 20.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The title "Legendary actions", in the reader's language.</summary>
		public static string LegendaryTitle(LanguageCode lang) => T(lang, "Azioni leggendarie", "Legendary actions");

		///	<summary>The hint of the chip that gives a monster legendary actions, in the reader's language.</summary>
		public static string LegendaryAddHint(LanguageCode lang) => T(lang,
			"Dai a questa creatura il contatore delle azioni leggendarie (3 per round).",
			"Give this creature the legendary actions counter (3 per round).");

		///	<summary>How many legendary actions are left out of the total, in the reader's language.</summary>
		public static string LegendaryLeft(int left, int max, LanguageCode lang) => T(lang,
			$"{left} azioni leggendarie su {max} disponibili",
			$"{left} of {max} legendary actions left");

		///	<summary>The tooltip of a lit pip, in the reader's language.</summary>
		public static string LegendarySpendOne(LanguageCode lang) => T(lang, "Spendi un'azione leggendaria", "Spend a legendary action");

		///	<summary>The tooltip of a spent pip, in the reader's language.</summary>
		public static string LegendaryRestoreOne(LanguageCode lang) => T(lang, "Restituisci un'azione leggendaria", "Give back a legendary action");

		///	<summary>The tooltip of an option, with its cost, in the reader's language.</summary>
		public static string LegendaryCost(int cost, LanguageCode lang) => cost == 1
			? T(lang, "Costa 1 azione leggendaria", "Costs 1 legendary action")
			: T(lang, $"Costa {cost} azioni leggendarie", $"Costs {cost} legendary actions");

		///	<summary>The tooltip of the button that lowers the actions per round, in the reader's language.</summary>
		public static string LegendaryFewer(LanguageCode lang) => T(lang, "Un'azione leggendaria in meno per round", "One legendary action fewer per round");

		///	<summary>The tooltip of the button that raises the actions per round, in the reader's language.</summary>
		public static string LegendaryMore(LanguageCode lang) => T(lang, "Un'azione leggendaria in più per round", "One more legendary action per round");

		///	<summary>The label of the chip "Lair", in the reader's language.</summary>
		public static string LairChip(LanguageCode lang) => T(lang, "Nella tana", "In its lair");

		///	<summary>The hint of the lair chip, in the reader's language.</summary>
		public static string LairHint(LanguageCode lang) => T(lang,
			"La creatura combatte nella sua tana: a iniziativa 20 di ogni round ricorda la sua azione di tana.",
			"The creature fights in its lair: at initiative 20 of every round, its lair action is recalled.");

		///	<summary>The text "Lair action", in the reader's language.</summary>
		public static string LairActionDue(LanguageCode lang) => T(lang, "Azione di tana", "Lair action");

		///	<summary>The text of the lair reminder, with name, in the reader's language.</summary>
		public static string LairActionOf(string name, LanguageCode lang) => T(lang,
			$"· iniziativa 20: tocca all'azione di tana di {name}.",
			$"· initiative 20: time for the lair action of {name}.");

		///	<summary>The label of the button "Done", in the reader's language.</summary>
		public static string LairActionDone(LanguageCode lang) => T(lang, "Fatta", "Done");
	}
}
