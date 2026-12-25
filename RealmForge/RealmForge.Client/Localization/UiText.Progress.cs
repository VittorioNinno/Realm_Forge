using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the progress clocks and of the factions.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Clocks and factions", in the reader's language.</summary>
		public static string CampaignTabProgress(LanguageCode lang) => T(lang, "Orologi e fazioni", "Clocks and factions");

		///	<summary>
		///	The text "Clocks track a threat or a project that moves on: fill a segment at each…", in the reader's
		///	language.
		///	</summary>
		public static string ProgressHintMaster(LanguageCode lang) => T(lang,
			"Gli orologi segnano una minaccia o un progetto che avanza: riempi un segmento a ogni fallimento o lascia che si riempiano da soli con il tempo di gioco. La reputazione con una fazione cambia i prezzi dei negozi collegati.",
			"Clocks track a threat or a project that moves on: fill a segment at each failure or let them fill by themselves with the game time. The standing with a faction changes the prices of the shops tied to it.");

		///	<summary>
		///	The text "The clocks and the factions the master has shown.", in the reader's language.
		///	</summary>
		public static string ProgressHintPlayer(LanguageCode lang) => T(lang,
			"Gli orologi e le fazioni che il master ha reso visibili.",
			"The clocks and the factions the master has shown.");

		///	<summary>The text "Progress clocks", in the reader's language.</summary>
		public static string ProgressClocks(LanguageCode lang) => T(lang, "Orologi di progresso", "Progress clocks");

		///	<summary>The text "Clock name (e.g. The ritual is completed)", in the reader's language.</summary>
		public static string ProgressClockName(LanguageCode lang) => T(lang, "Nome dell'orologio (es. Il rituale si compie)", "Clock name (e.g. The ritual is completed)");

		///	<summary>The text "Segments", in the reader's language.</summary>
		public static string ProgressSegments(LanguageCode lang) => T(lang, "Segmenti", "Segments");

		///	<summary>The text "{n} segments", with n, in the reader's language.</summary>
		public static string ProgressSegmentsOption(int n, LanguageCode lang) => T(lang, $"{n} segmenti", $"{n} segments");

		///	<summary>The text "Advances", in the reader's language.</summary>
		public static string ProgressTick(LanguageCode lang) => T(lang, "Avanzamento", "Advances");

		///	<summary>The text "By hand", in the reader's language.</summary>
		public static string ProgressByHand(LanguageCode lang) => T(lang, "A mano", "By hand");

		///	<summary>How often a clock ticks, in hours or days, in the reader's language.</summary>
		public static string ProgressEvery(int hours, LanguageCode lang) => hours % 24 == 0
			? T(lang, hours == 24 ? "Ogni giorno di gioco" : $"Ogni {hours / 24} giorni di gioco", hours == 24 ? "Every game day" : $"Every {hours / 24} game days")
			: T(lang, hours == 1 ? "Ogni ora di gioco" : $"Ogni {hours} ore di gioco", hours == 1 ? "Every game hour" : $"Every {hours} game hours");

		///	<summary>The text "Colour", in the reader's language.</summary>
		public static string ProgressColor(LanguageCode lang) => T(lang, "Colore", "Colour");

		///	<summary>The text "Shown to the players", in the reader's language.</summary>
		public static string ProgressShown(LanguageCode lang) => T(lang, "Visibile ai giocatori", "Shown to the players");

		///	<summary>The text "Hidden", in the reader's language.</summary>
		public static string ProgressHidden(LanguageCode lang) => T(lang, "Nascosto", "Hidden");

		///	<summary>The text "Show to the players", in the reader's language.</summary>
		public static string ProgressShow(LanguageCode lang) => T(lang, "Mostra ai giocatori", "Show to the players");

		///	<summary>The text "Hide from the players", in the reader's language.</summary>
		public static string ProgressHide(LanguageCode lang) => T(lang, "Nascondi ai giocatori", "Hide from the players");

		///	<summary>The text "Add clock", in the reader's language.</summary>
		public static string ProgressAddClock(LanguageCode lang) => T(lang, "Aggiungi orologio", "Add clock");

		///	<summary>The text "No clocks.", in the reader's language.</summary>
		public static string ProgressNoClocks(LanguageCode lang) => T(lang, "Nessun orologio.", "No clocks.");

		///	<summary>
		///	The label "{name}: {filled} of {segments} segments", with name, filled and segments, in the reader's
		///	language.
		///	</summary>
		public static string ProgressClockLabel(string name, int filled, int segments, LanguageCode lang) => T(lang, $"{name}: {filled} segmenti su {segments}", $"{name}: {filled} of {segments} segments");

		///	<summary>The text "Fill a segment", in the reader's language.</summary>
		public static string ProgressMore(LanguageCode lang) => T(lang, "Riempi un segmento", "Fill a segment");

		///	<summary>The text "Empty a segment", in the reader's language.</summary>
		public static string ProgressLess(LanguageCode lang) => T(lang, "Svuota un segmento", "Empty a segment");

		///	<summary>The text "Factions", in the reader's language.</summary>
		public static string ProgressFactions(LanguageCode lang) => T(lang, "Fazioni", "Factions");

		///	<summary>The text "Faction name", in the reader's language.</summary>
		public static string ProgressFactionName(LanguageCode lang) => T(lang, "Nome della fazione", "Faction name");

		///	<summary>The text "Description (optional)", in the reader's language.</summary>
		public static string ProgressFactionDescription(LanguageCode lang) => T(lang, "Descrizione (facoltativa)", "Description (optional)");

		///	<summary>The text "Add faction", in the reader's language.</summary>
		public static string ProgressAddFaction(LanguageCode lang) => T(lang, "Aggiungi fazione", "Add faction");

		///	<summary>The text "No factions.", in the reader's language.</summary>
		public static string ProgressNoFactions(LanguageCode lang) => T(lang, "Nessuna fazione.", "No factions.");

		///	<summary>The text "Improve the standing", in the reader's language.</summary>
		public static string ProgressBetter(LanguageCode lang) => T(lang, "Migliora la reputazione", "Improve the standing");

		///	<summary>The text "Worsen the standing", in the reader's language.</summary>
		public static string ProgressWorse(LanguageCode lang) => T(lang, "Peggiora la reputazione", "Worsen the standing");

		///	<summary>The text of each value of standing, in the reader's language.</summary>
		public static string ProgressStanding(int standing, LanguageCode lang) => standing switch
		{
			<= -3 => T(lang, "Ostile", "Hostile"),
			-2 => T(lang, "Avversa", "Unfriendly"),
			-1 => T(lang, "Diffidente", "Wary"),
			0 => T(lang, "Neutrale", "Neutral"),
			1 => T(lang, "Cordiale", "Friendly"),
			2 => T(lang, "Fidata", "Trusted"),
			_ => T(lang, "Alleata", "Allied")
		};

		///	<summary>The text "Prices in its shops: {+}{percent}%", with percent, in the reader's language.</summary>
		public static string ProgressPrices(int percent, LanguageCode lang) => T(lang,
			$"Prezzi nei suoi negozi: {(percent > 100 ? "+" : string.Empty)}{percent - 100}%",
			$"Prices in its shops: {(percent > 100 ? "+" : string.Empty)}{percent - 100}%");

		///	<summary>The text "Prices {+}{percent}%", with percent, in the reader's language.</summary>
		public static string ProgressPricesShort(int percent, LanguageCode lang) => T(lang,
			$"Prezzi {(percent > 100 ? "+" : string.Empty)}{percent - 100}%", $"Prices {(percent > 100 ? "+" : string.Empty)}{percent - 100}%");

		///	<summary>The text "List prices", in the reader's language.</summary>
		public static string ProgressPricesStandard(LanguageCode lang) => T(lang, "Prezzi standard", "List prices");

		///	<summary>The text "Clocks", in the reader's language.</summary>
		public static string ProgressClocksShort(LanguageCode lang) => T(lang, "Orologi", "Clocks");

		///	<summary>The text "Click the dial or use + / −", in the reader's language.</summary>
		public static string ProgressClocksSub(LanguageCode lang) => T(lang, "Clicca sul quadrante o usa + / −", "Click the dial or use + / −");

		///	<summary>The text "Standing and shop prices", in the reader's language.</summary>
		public static string ProgressFactionsSub(LanguageCode lang) => T(lang, "Reputazione e prezzi dei negozi", "Standing and shop prices");

		///	<summary>The text "Shown", in the reader's language.</summary>
		public static string ProgressShownShort(LanguageCode lang) => T(lang, "Visibile", "Shown");

		///	<summary>The error "That didn't work.", in the reader's language.</summary>
		public static string ProgressFailed(LanguageCode lang) => T(lang, "Operazione non riuscita.", "That didn't work.");

		///	<summary>The text "Faction", in the reader's language.</summary>
		public static string ShopFaction(LanguageCode lang) => T(lang, "Fazione", "Faction");

		///	<summary>The text "None", in the reader's language.</summary>
		public static string ShopNoFaction(LanguageCode lang) => T(lang, "Nessuna", "None");
	}
}
