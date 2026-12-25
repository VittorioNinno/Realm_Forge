using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the phone used as a controller at the table in person: the map on the shared screen, the phone a board
	///	of its own (actions and dice, hit points with resources and conditions, handouts and treasure).
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The text "Use as Controller", in the reader's language.</summary>
		public static string ControllerUse(LanguageCode lang) => T(lang, "Usa come Controller", "Use as Controller");

		///	<summary>
		///	The hint "Your phone becomes your board: the map stays on the shared screen, and your…", in the reader's
		///	language.
		///	</summary>
		public static string ControllerUseHint(LanguageCode lang) => T(lang,
			"Il telefono diventa la tua plancia: la mappa resta sullo schermo condiviso, i tuoi tiri e i tuoi punti ferita arrivano lì all'istante.",
			"Your phone becomes your board: the map stays on the shared screen, and your rolls and hit points reach it at once.");

		///	<summary>The text "Map", in the reader's language.</summary>
		public static string ControllerMap(LanguageCode lang) => T(lang, "Mappa", "Map");

		///	<summary>The hint "Back to the map on this phone", in the reader's language.</summary>
		public static string ControllerMapHint(LanguageCode lang) => T(lang, "Torna alla mappa su questo telefono", "Back to the map on this phone");

		///	<summary>The title "Player board", in the reader's language.</summary>
		public static string ControllerTitle(LanguageCode lang) => T(lang, "Plancia del giocatore", "Player board");

		///	<summary>The name of each controller tab, in the reader's language.</summary>
		public static string ControllerTabName(ControllerTab tab, LanguageCode lang) => tab switch
		{
			ControllerTab.Vitals => T(lang, "PF e stato", "HP & status"),
			ControllerTab.Loot => T(lang, "Oggetti", "Loot"),
			_ => T(lang, "Azioni", "Actions")
		};

		///	<summary>The hint of each controller tab, in the reader's language.</summary>
		public static string ControllerTabHint(ControllerTab tab, LanguageCode lang) => tab switch
		{
			ControllerTab.Vitals => T(lang, "Punti ferita, risorse e condizioni", "Hit points, resources and conditions"),
			ControllerTab.Loot => T(lang, "Dispense e tesoro del gruppo", "Handouts and the party's treasure"),
			_ => T(lang, "Azioni e dadi 3D, tirati sullo schermo condiviso", "Actions and 3D dice, rolled on the shared screen")
		};

		///	<summary>
		///	The text "Your character is not on the map shown: you can still roll the dice, and the…", in the reader's
		///	language.
		///	</summary>
		public static string ControllerNoToken(LanguageCode lang) => T(lang,
			"Il tuo personaggio non è sulla mappa mostrata: puoi comunque tirare i dadi, il Master lo metterà in gioco.",
			"Your character is not on the map shown: you can still roll the dice, and the Master will bring them in.");

		///	<summary>The text "Playing", in the reader's language.</summary>
		public static string ControllerPlaying(LanguageCode lang) => T(lang, "Giochi con", "Playing");

		///	<summary>The text "Dice", in the reader's language.</summary>
		public static string ControllerDice(LanguageCode lang) => T(lang, "Dadi", "Dice");

		///	<summary>
		///	The hint "The roll tumbles on the shared screen and in everyone's log.", in the reader's language.
		///	</summary>
		public static string ControllerDiceHint(LanguageCode lang) => T(lang, "Il tiro rotola sullo schermo condiviso e nel registro di tutti.", "The roll tumbles on the shared screen and in everyone's log.");

		///	<summary>The text "How many", in the reader's language.</summary>
		public static string ControllerCount(LanguageCode lang) => T(lang, "Quanti", "How many");

		///	<summary>The text "Modifier", in the reader's language.</summary>
		public static string ControllerModifier(LanguageCode lang) => T(lang, "Modificatore", "Modifier");

		///	<summary>The text "One less", in the reader's language.</summary>
		public static string ControllerLess(LanguageCode lang) => T(lang, "Uno in meno", "One less");

		///	<summary>The text "One more", in the reader's language.</summary>
		public static string ControllerMore(LanguageCode lang) => T(lang, "Uno in più", "One more");

		///	<summary>The text "Roll {expression}", with expression, in the reader's language.</summary>
		public static string ControllerRoll(string expression, LanguageCode lang) => T(lang, $"Tira {expression}", $"Roll {expression}");

		///	<summary>The text "Last roll", in the reader's language.</summary>
		public static string ControllerRolled(LanguageCode lang) => T(lang, "Ultimo tiro", "Last roll");

		///	<summary>The error "The roll did not go through: try again.", in the reader's language.</summary>
		public static string ControllerRollFailed(LanguageCode lang) => T(lang, "Tiro non riuscito: riprova.", "The roll did not go through: try again.");

		///	<summary>The text "Hit points", in the reader's language.</summary>
		public static string ControllerHp(LanguageCode lang) => T(lang, "Punti ferita", "Hit points");

		///	<summary>The text "Amount", in the reader's language.</summary>
		public static string ControllerAmount(LanguageCode lang) => T(lang, "Quantità", "Amount");

		///	<summary>The text "Resources", in the reader's language.</summary>
		public static string ControllerResources(LanguageCode lang) => T(lang, "Risorse", "Resources");

		///	<summary>The text "No resources to count.", in the reader's language.</summary>
		public static string ControllerNoResources(LanguageCode lang) => T(lang, "Nessuna risorsa da contare.", "No resources to count.");

		///	<summary>The text "{left} of {max}", with left and max, in the reader's language.</summary>
		public static string ControllerResourceLeft(int left, int max, LanguageCode lang) => T(lang, $"{left} su {max}", $"{left} of {max}");

		///	<summary>The text "Conditions", in the reader's language.</summary>
		public static string ControllerConditions(LanguageCode lang) => T(lang, "Condizioni", "Conditions");

		///	<summary>The loading message "Reading the sheet…", in the reader's language.</summary>
		public static string ControllerSheetLoading(LanguageCode lang) => T(lang, "Lettura della scheda…", "Reading the sheet…");
	}
}
