using System.Text.Json;
using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>The climate of the region the party is in.</summary>
	public enum Climate
	{
		Temperate = 1,
		Cold = 2,
		Hot = 3,
		Desert = 4,
		Tropical = 5
	}

	///	<summary>The season of the year.</summary>
	public enum Season
	{
		Spring = 1,
		Summer = 2,
		Autumn = 3,
		Winter = 4
	}

	///	<summary>The weather of the day.</summary>
	public enum WeatherKind
	{
		Clear = 1,
		Cloudy = 2,
		Fog = 3,
		Rain = 4,
		HeavyRain = 5,
		Storm = 6,
		Snow = 7,
		Blizzard = 8,
		Wind = 9,
		Heatwave = 10,
		Sandstorm = 11
	}

	///	<summary>What the weather does at the table.</summary>
	public enum WeatherEffect
	{
		LightlyObscured = 1,
		HeavilyObscured = 2,
		PerceptionDisadvantage = 3,
		RangedDisadvantage = 4,
		FlyingHindered = 5,
		ExtinguishesFlames = 6,
		SlowTravel = 7,
		ExtremeCold = 8,
		ExtremeHeat = 9
	}

	///	<summary>
	///	The weather of a campaign: a roll on a table of the climate and the season (with a temperature in degrees Celsius),
	///	the effects it has on the rules, and its storage on the campaign (JSON).
	///	</summary>
	public static class WeatherRules
	{
		//	At or below this temperature the cold is extreme (about 0 degrees Fahrenheit)
		public const int ExtremeColdCelsius = -18;

		//	At or above this temperature the heat is extreme (about 100 degrees Fahrenheit)
		public const int ExtremeHeatCelsius = 38;

		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		private static readonly WeatherKind[] Kinds = Enum.GetValues<WeatherKind>();

		//	The chances of each weather (in the order of WeatherKind), by climate and season
		private static readonly Dictionary<(Climate, Season), int[]> Chances = new()
		{
			[(Climate.Temperate, Season.Spring)] = new[] { 30, 25, 8, 20, 6, 4, 0, 0, 7, 0, 0 },
			[(Climate.Temperate, Season.Summer)] = new[] { 40, 20, 3, 12, 5, 8, 0, 0, 5, 7, 0 },
			[(Climate.Temperate, Season.Autumn)] = new[] { 20, 28, 12, 20, 8, 4, 0, 0, 8, 0, 0 },
			[(Climate.Temperate, Season.Winter)] = new[] { 18, 28, 12, 10, 2, 0, 20, 4, 6, 0, 0 },
			[(Climate.Cold, Season.Spring)] = new[] { 20, 30, 10, 10, 0, 0, 20, 4, 6, 0, 0 },
			[(Climate.Cold, Season.Summer)] = new[] { 30, 30, 8, 20, 5, 3, 0, 0, 4, 0, 0 },
			[(Climate.Cold, Season.Autumn)] = new[] { 15, 30, 10, 10, 0, 0, 25, 4, 6, 0, 0 },
			[(Climate.Cold, Season.Winter)] = new[] { 15, 20, 5, 0, 0, 0, 35, 20, 5, 0, 0 },
			[(Climate.Hot, Season.Spring)] = new[] { 45, 20, 3, 12, 5, 5, 0, 0, 5, 5, 0 },
			[(Climate.Hot, Season.Summer)] = new[] { 40, 10, 0, 10, 10, 10, 0, 0, 5, 15, 0 },
			[(Climate.Hot, Season.Autumn)] = new[] { 40, 25, 3, 15, 6, 5, 0, 0, 6, 0, 0 },
			[(Climate.Hot, Season.Winter)] = new[] { 45, 30, 5, 15, 0, 0, 0, 0, 5, 0, 0 },
			[(Climate.Desert, Season.Spring)] = new[] { 55, 10, 0, 3, 0, 2, 0, 0, 15, 5, 10 },
			[(Climate.Desert, Season.Summer)] = new[] { 45, 5, 0, 2, 0, 2, 0, 0, 10, 24, 12 },
			[(Climate.Desert, Season.Autumn)] = new[] { 55, 10, 0, 3, 0, 2, 0, 0, 15, 5, 10 },
			[(Climate.Desert, Season.Winter)] = new[] { 60, 15, 2, 5, 0, 0, 0, 0, 15, 0, 3 },
			[(Climate.Tropical, Season.Spring)] = new[] { 25, 25, 5, 25, 10, 8, 0, 0, 2, 0, 0 },
			[(Climate.Tropical, Season.Summer)] = new[] { 15, 20, 3, 25, 17, 18, 0, 0, 2, 0, 0 },
			[(Climate.Tropical, Season.Autumn)] = new[] { 25, 25, 5, 25, 10, 8, 0, 0, 2, 0, 0 },
			[(Climate.Tropical, Season.Winter)] = new[] { 40, 25, 5, 18, 5, 5, 0, 0, 2, 0, 0 }
		};

		///	<summary>The usual temperature (degrees Celsius) of a climate in a season.</summary>
		public static int BaseCelsius(Climate climate, Season season) => (climate, season) switch
		{
			(Climate.Cold, Season.Spring) => 2,
			(Climate.Cold, Season.Summer) => 10,
			(Climate.Cold, Season.Autumn) => 0,
			(Climate.Cold, Season.Winter) => -15,
			(Climate.Hot, Season.Spring) => 24,
			(Climate.Hot, Season.Summer) => 32,
			(Climate.Hot, Season.Autumn) => 25,
			(Climate.Hot, Season.Winter) => 18,
			(Climate.Desert, Season.Spring) => 26,
			(Climate.Desert, Season.Summer) => 38,
			(Climate.Desert, Season.Autumn) => 27,
			(Climate.Desert, Season.Winter) => 15,
			(Climate.Tropical, Season.Winter) => 26,
			(Climate.Tropical, Season.Summer) => 30,
			(Climate.Tropical, _) => 28,
			(_, Season.Summer) => 23,
			(_, Season.Autumn) => 12,
			(_, Season.Winter) => 2,
			_ => 13
		};

		///	<summary>The weather of a day, rolled on the table of the climate and the season.</summary>
		public static WeatherDto Roll(Climate climate, Season season, bool auto, Random random)
		{
			var chances = Chances.TryGetValue((climate, season), out var found) ? found : Chances[(Climate.Temperate, Season.Spring)];
			var roll = random.Next(chances.Sum());
			var kind = WeatherKind.Clear;
			for (var i = 0; i < chances.Length; i++)
			{
				if (roll < chances[i])
				{
					kind = Kinds[i];
					break;
				}
				roll -= chances[i];
			}
			return Make(climate, season, kind, Celsius(climate, season, kind, random.Next(-4, 5)), auto);
		}

		///	<summary>The temperature of a weather: the usual one of the season, moved by the weather and by a swing.</summary>
		public static int Celsius(Climate climate, Season season, WeatherKind kind, int swing)
		{
			var celsius = BaseCelsius(climate, season) + swing + kind switch
			{
				WeatherKind.Rain or WeatherKind.HeavyRain or WeatherKind.Storm => -3,
				WeatherKind.Wind => -2,
				WeatherKind.Heatwave => 8,
				WeatherKind.Sandstorm => 3,
				_ => 0
			};
			return kind switch
			{
				WeatherKind.Snow => Math.Min(celsius, -1),
				WeatherKind.Blizzard => Math.Min(celsius, -8),
				_ => celsius
			};
		}

		///	<summary>A weather with its effects worked out.</summary>
		public static WeatherDto Make(Climate climate, Season season, WeatherKind kind, int celsius, bool auto) =>
			new(climate, season, kind, Math.Clamp(celsius, -60, 60), auto, Effects(kind, celsius));

		///	<summary>The effects of a weather and of its temperature on the rules.</summary>
		public static List<WeatherEffect> Effects(WeatherKind kind, int celsius)
		{
			var effects = kind switch
			{
				WeatherKind.Fog => new List<WeatherEffect> { WeatherEffect.HeavilyObscured },
				WeatherKind.HeavyRain => new() { WeatherEffect.LightlyObscured, WeatherEffect.PerceptionDisadvantage, WeatherEffect.ExtinguishesFlames },
				WeatherKind.Storm => new() { WeatherEffect.LightlyObscured, WeatherEffect.PerceptionDisadvantage, WeatherEffect.RangedDisadvantage, WeatherEffect.FlyingHindered, WeatherEffect.ExtinguishesFlames },
				WeatherKind.Snow => new() { WeatherEffect.LightlyObscured, WeatherEffect.SlowTravel },
				WeatherKind.Blizzard => new() { WeatherEffect.HeavilyObscured, WeatherEffect.PerceptionDisadvantage, WeatherEffect.RangedDisadvantage, WeatherEffect.FlyingHindered, WeatherEffect.ExtinguishesFlames, WeatherEffect.SlowTravel },
				WeatherKind.Wind => new() { WeatherEffect.RangedDisadvantage, WeatherEffect.FlyingHindered, WeatherEffect.ExtinguishesFlames },
				WeatherKind.Sandstorm => new() { WeatherEffect.HeavilyObscured, WeatherEffect.PerceptionDisadvantage, WeatherEffect.RangedDisadvantage, WeatherEffect.SlowTravel },
				_ => new List<WeatherEffect>()
			};
			if (celsius <= ExtremeColdCelsius)
			{
				effects.Add(WeatherEffect.ExtremeCold);
			}
			if (celsius >= ExtremeHeatCelsius)
			{
				effects.Add(WeatherEffect.ExtremeHeat);
			}
			return effects;
		}

		///	<summary>The weather as it is stored on the campaign (JSON).</summary>
		public static string Write(WeatherDto weather) => JsonSerializer.Serialize(weather, Json);

		///	<summary>
		///	The stored weather read back, with its effects worked out again; null when there is none or the text is not valid.
		///	</summary>
		public static WeatherDto? Read(string? stored)
		{
			if (string.IsNullOrWhiteSpace(stored))
			{
				return null;
			}
			try
			{
				var weather = JsonSerializer.Deserialize<WeatherDto>(stored, Json);
				return weather is null || !Enum.IsDefined(weather.Climate) || !Enum.IsDefined(weather.Season) || !Enum.IsDefined(weather.Kind)
					? null
					: Make(weather.Climate, weather.Season, weather.Kind, weather.Celsius, weather.Auto);
			}
			catch (JsonException)
			{
				return null;
			}
		}

		///	<summary>The temperature in degrees Fahrenheit.</summary>
		public static int Fahrenheit(int celsius) => (int)Math.Round(celsius * 9 / 5.0 + 32);
	}
}
