using RealmForge.Shared.Campaigns;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the weather and of the journeys: the rolls stay inside the table of the climate, the effects follow the
///	weather and the temperature, and a journey takes the days of the rules with the nights of rest.
///	</summary>
public class WeatherTravelTests
{
	///	<summary>Checks that a desert summer never rolls snow, and that the weather is stored and read back.</summary>
	[Fact]
	public void The_weather_is_rolled_from_the_table()
	{
		var random = new Random(7);
		for (var i = 0; i < 300; i++)
		{
			var weather = WeatherRules.Roll(Climate.Desert, Season.Summer, true, random);
			Assert.DoesNotContain(weather.Kind, new[] { WeatherKind.Snow, WeatherKind.Blizzard, WeatherKind.Fog });
		}
		var stored = WeatherRules.Make(Climate.Cold, Season.Winter, WeatherKind.Blizzard, -25, false);
		Assert.Equal(stored, WeatherRules.Read(WeatherRules.Write(stored)), new WeatherComparer());
		Assert.Null(WeatherRules.Read("{oops"));
	}

	///	<summary>Checks the effects of a blizzard and of the extreme temperatures.</summary>
	[Fact]
	public void The_effects_follow_the_weather()
	{
		var blizzard = WeatherRules.Effects(WeatherKind.Blizzard, -25);
		Assert.Contains(WeatherEffect.HeavilyObscured, blizzard);
		Assert.Contains(WeatherEffect.SlowTravel, blizzard);
		Assert.Contains(WeatherEffect.ExtremeCold, blizzard);
		Assert.Contains(WeatherEffect.ExtremeHeat, WeatherRules.Effects(WeatherKind.Heatwave, 41));
		Assert.Empty(WeatherRules.Effects(WeatherKind.Clear, 20));
		Assert.Equal(-1, WeatherRules.Celsius(Climate.Temperate, Season.Summer, WeatherKind.Snow, 0));
		Assert.Equal(212, WeatherRules.Fahrenheit(100));
	}

	///	<summary>Checks that a journey keeps the daily distances and counts the nights of rest on the clock.</summary>
	[Fact]
	public void A_journey_takes_the_days_of_the_rules()
	{
		var oneDay = TravelRules.Plan(24, TravelPace.Normal, false, 8);
		Assert.Equal(8, oneDay.Hours, 3);
		Assert.Equal(1, oneDay.Days);
		Assert.Equal(8 * 60, oneDay.Minutes);
		var twoDays = TravelRules.Plan(48, TravelPace.Normal, false, 8);
		Assert.Equal(2, twoDays.Days);
		Assert.Equal(GameClock.MinutesPerDay + 8 * 60, twoDays.Minutes);
		Assert.Equal(2, TravelRules.Plan(30, TravelPace.Fast, true, 8).Days);
		Assert.Equal(2, TravelRules.Plan(10, TravelPace.Normal, false, 10).ForcedHours);
		Assert.Equal(0, TravelRules.Plan(0, TravelPace.Slow, false, 8).Minutes);
		Assert.Equal(12, TravelRules.ForcedMarchDc(2));
	}

	///	<summary>Compares two weathers by value, effects included.</summary>
	private sealed class WeatherComparer : IEqualityComparer<RealmForge.Shared.DTOs.WeatherDto?>
	{
		///	<summary>Whether the two weathers are the same.</summary>
		public bool Equals(RealmForge.Shared.DTOs.WeatherDto? x, RealmForge.Shared.DTOs.WeatherDto? y) =>
			x is not null && y is not null && x.Climate == y.Climate && x.Season == y.Season && x.Kind == y.Kind && x.Celsius == y.Celsius
			&& x.Auto == y.Auto && x.Effects.SequenceEqual(y.Effects);

		///	<summary>A hash of the weather.</summary>
		public int GetHashCode(RealmForge.Shared.DTOs.WeatherDto? obj) => obj?.Kind.GetHashCode() ?? 0;
	}
}
