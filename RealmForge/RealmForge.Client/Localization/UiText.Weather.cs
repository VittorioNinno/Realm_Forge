using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the weather of the day and of the journeys over land.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Weather", in the reader's language.</summary>
		public static string WeatherTitle(LanguageCode lang) => T(lang, "Meteo", "Weather");

		///	<summary>The text of the switch of the weather over the table (on or off), in the reader's language.</summary>
		public static string WeatherFxToggle(bool on, LanguageCode lang) => on
			? T(lang, "Meteo sul tavolo: attivo (solo sul tuo schermo)", "Weather over the table: on (on your screen only)")
			: T(lang, "Meteo sul tavolo: spento (solo sul tuo schermo)", "Weather over the table: off (on your screen only)");

		///	<summary>The text "Journey", in the reader's language.</summary>
		public static string TravelTitle(LanguageCode lang) => T(lang, "Viaggio", "Journey");

		///	<summary>The text "No weather set.", in the reader's language.</summary>
		public static string WeatherNone(LanguageCode lang) => T(lang, "Nessun meteo impostato.", "No weather set.");

		///	<summary>The text "Climate", in the reader's language.</summary>
		public static string WeatherClimate(LanguageCode lang) => T(lang, "Clima", "Climate");

		///	<summary>The text "Season", in the reader's language.</summary>
		public static string WeatherSeason(LanguageCode lang) => T(lang, "Stagione", "Season");

		///	<summary>The text "Roll the weather", in the reader's language.</summary>
		public static string WeatherRoll(LanguageCode lang) => T(lang, "Tira il meteo", "Roll the weather");

		///	<summary>The text "Set", in the reader's language.</summary>
		public static string WeatherSet(LanguageCode lang) => T(lang, "Imposta", "Set");

		///	<summary>The text "Remove", in the reader's language.</summary>
		public static string WeatherClear(LanguageCode lang) => T(lang, "Togli", "Remove");

		///	<summary>The text "Roll it again at the start of each day", in the reader's language.</summary>
		public static string WeatherAuto(LanguageCode lang) => T(lang, "Tiralo di nuovo all'inizio di ogni giorno", "Roll it again at the start of each day");

		///	<summary>The text "Temperature (°C)", in the reader's language.</summary>
		public static string WeatherCelsius(LanguageCode lang) => T(lang, "Temperatura (°C)", "Temperature (°C)");

		///	<summary>The text "That didn't work.", in the reader's language.</summary>
		public static string WeatherFailed(LanguageCode lang) => T(lang, "Operazione non riuscita.", "That didn't work.");

		///	<summary>A temperature: degrees Celsius in Italian, Fahrenheit and Celsius in English.</summary>
		public static string WeatherTemperature(int celsius, LanguageCode lang) =>
			T(lang, $"{celsius} °C", $"{WeatherRules.Fahrenheit(celsius)} °F ({celsius} °C)");

		///	<summary>The name of a climate, in the reader's language.</summary>
		public static string ClimateName(Climate climate, LanguageCode lang) => climate switch
		{
			Climate.Cold => T(lang, "Freddo", "Cold"),
			Climate.Hot => T(lang, "Caldo", "Hot"),
			Climate.Desert => T(lang, "Desertico", "Desert"),
			Climate.Tropical => T(lang, "Tropicale", "Tropical"),
			_ => T(lang, "Temperato", "Temperate")
		};

		///	<summary>The name of a season, in the reader's language.</summary>
		public static string SeasonName(Season season, LanguageCode lang) => season switch
		{
			Season.Summer => T(lang, "Estate", "Summer"),
			Season.Autumn => T(lang, "Autunno", "Autumn"),
			Season.Winter => T(lang, "Inverno", "Winter"),
			_ => T(lang, "Primavera", "Spring")
		};

		///	<summary>The name of a weather, in the reader's language.</summary>
		public static string WeatherName(WeatherKind kind, LanguageCode lang) => kind switch
		{
			WeatherKind.Cloudy => T(lang, "Nuvoloso", "Cloudy"),
			WeatherKind.Fog => T(lang, "Nebbia fitta", "Thick fog"),
			WeatherKind.Rain => T(lang, "Pioggia", "Rain"),
			WeatherKind.HeavyRain => T(lang, "Pioggia battente", "Heavy rain"),
			WeatherKind.Storm => T(lang, "Temporale", "Storm"),
			WeatherKind.Snow => T(lang, "Neve", "Snow"),
			WeatherKind.Blizzard => T(lang, "Bufera di neve", "Blizzard"),
			WeatherKind.Wind => T(lang, "Vento forte", "Strong wind"),
			WeatherKind.Heatwave => T(lang, "Ondata di caldo", "Heatwave"),
			WeatherKind.Sandstorm => T(lang, "Tempesta di sabbia", "Sandstorm"),
			_ => T(lang, "Sereno", "Clear")
		};

		///	<summary>What a weather effect does at the table, in the reader's language.</summary>
		public static string WeatherEffectText(WeatherEffect effect, LanguageCode lang) => effect switch
		{
			WeatherEffect.LightlyObscured => T(lang, "Area leggermente oscurata: svantaggio alle prove di Saggezza (Percezione) basate sulla vista.", "Lightly obscured: disadvantage on Wisdom (Perception) checks that rely on sight."),
			WeatherEffect.HeavilyObscured => T(lang, "Area pesantemente oscurata: chi cerca di vedere al suo interno è come accecato.", "Heavily obscured: whoever tries to see into it is effectively blinded."),
			WeatherEffect.PerceptionDisadvantage => T(lang, "Svantaggio alle prove di Saggezza (Percezione) basate sull'udito.", "Disadvantage on Wisdom (Perception) checks that rely on hearing."),
			WeatherEffect.RangedDisadvantage => T(lang, "Svantaggio ai tiri per colpire con armi a distanza.", "Disadvantage on ranged weapon attack rolls."),
			WeatherEffect.FlyingHindered => T(lang, "Chi vola senza magia deve atterrare alla fine del proprio turno.", "A creature flying without magic must land at the end of its turn."),
			WeatherEffect.ExtinguishesFlames => T(lang, "Le fiamme libere si spengono.", "Open flames are put out."),
			WeatherEffect.SlowTravel => T(lang, "Il viaggio procede a metà velocità.", "Travel goes at half speed."),
			WeatherEffect.ExtremeCold => T(lang, "Freddo estremo: senza protezioni dal freddo, alla fine di ogni ora un tiro salvezza su Costituzione CD 10 o un livello di indebolimento.", "Extreme cold: without protection from the cold, a DC 10 Constitution saving throw at the end of each hour or one level of exhaustion."),
			_ => T(lang, "Caldo estremo: senza acqua, alla fine di ogni ora un tiro salvezza su Costituzione (CD 5, +1 per ogni ora successiva) o un livello di indebolimento; svantaggio per chi indossa un'armatura media o pesante.", "Extreme heat: without water, a Constitution saving throw at the end of each hour (DC 5, +1 for each further hour) or one level of exhaustion; disadvantage for whoever wears medium or heavy armour.")
		};

		///	<summary>The name of a pace, in the reader's language.</summary>
		public static string TravelPaceName(TravelPace pace, LanguageCode lang) => pace switch
		{
			TravelPace.Slow => T(lang, "Lenta", "Slow"),
			TravelPace.Fast => T(lang, "Veloce", "Fast"),
			_ => T(lang, "Normale", "Normal")
		};

		///	<summary>What a pace means for the party, in the reader's language.</summary>
		public static string TravelPaceText(TravelPace pace, LanguageCode lang) => pace switch
		{
			TravelPace.Slow => T(lang, "Il gruppo può muoversi furtivamente (nel 2024 anche vantaggio a Percezione e Sopravvivenza).", "The party can move stealthily (in 2024 also advantage on Perception and Survival)."),
			TravelPace.Fast => T(lang, "Attenzione ridotta: −5 alla Percezione passiva nel 2014, svantaggio a Percezione e Sopravvivenza nel 2024.", "Less alert: −5 to passive Perception in 2014, disadvantage on Perception and Survival in 2024."),
			_ => T(lang, "Nessun effetto particolare.", "No particular effect.")
		};

		///	<summary>The pace with its distance a day, in the unit of the reader's language.</summary>
		public static string TravelPaceOption(TravelPace pace, LanguageCode lang) =>
			T(lang, $"{TravelPaceName(pace, lang)} · {TravelRules.MilesPerDay(pace) * TravelRules.KilometresPerMile:0} km al giorno", $"{TravelPaceName(pace, lang)} · {TravelRules.MilesPerDay(pace)} miles a day");

		///	<summary>The text "Distance (km)" or "Distance (miles)", in the reader's language.</summary>
		public static string TravelDistance(LanguageCode lang) => T(lang, "Distanza (km)", "Distance (miles)");

		///	<summary>The text "Pace", in the reader's language.</summary>
		public static string TravelPaceLabel(LanguageCode lang) => T(lang, "Andatura", "Pace");

		///	<summary>The text "Hours of march a day", in the reader's language.</summary>
		public static string TravelHoursPerDay(LanguageCode lang) => T(lang, "Ore di marcia al giorno", "Hours of march a day");

		///	<summary>The text "Difficult terrain (half speed)", in the reader's language.</summary>
		public static string TravelDifficult(LanguageCode lang) => T(lang, "Terreno difficile (metà velocità)", "Difficult terrain (half speed)");

		///	<summary>The text "Set out", in the reader's language.</summary>
		public static string TravelGo(LanguageCode lang) => T(lang, "Parti", "Set out");

		///	<summary>The length of a journey: its hours of march and the days it takes, in the reader's language.</summary>
		public static string TravelLength(TravelPlan plan, LanguageCode lang) => plan.Days <= 1
			? T(lang, $"{plan.Hours:0.#} ore di marcia", $"{plan.Hours:0.#} hours of march")
			: T(lang, $"{plan.Hours:0.#} ore di marcia in {plan.Days} giorni (l'ultimo di {plan.LastDayHours:0.#} ore)", $"{plan.Hours:0.#} hours of march over {plan.Days} days (the last of {plan.LastDayHours:0.#} hours)");

		///	<summary>When the party arrives, in the reader's language.</summary>
		public static string TravelArrival(long minutes, LanguageCode lang) => T(lang, $"Arrivo: {ClockText(minutes, lang)}", $"Arrival: {ClockText(minutes, lang)}");

		///	<summary>The forced march of a day longer than eight hours, in the reader's language.</summary>
		public static string TravelForced(int hours, LanguageCode lang) => T(lang,
			$"Marcia forzata: {hours} ore in più al giorno. Alla fine di ognuna, tiro salvezza su Costituzione (CD 11, poi 12…) o un livello di indebolimento.",
			$"Forced march: {hours} extra hours a day. At the end of each, a Constitution saving throw (DC 11, then 12…) or one level of exhaustion.");

		///	<summary>The text "The journey is too long for a single move of the clock.", in the reader's language.</summary>
		public static string TravelTooLong(LanguageCode lang) => T(lang, "Il viaggio è troppo lungo per un solo spostamento dell'orologio.", "The journey is too long for a single move of the clock.");
	}
}
