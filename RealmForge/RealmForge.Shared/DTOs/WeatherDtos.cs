using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	The weather of the campaign: the climate and the season it was rolled for, the weather, the temperature in degrees
	///	Celsius, whether it is rolled again at the start of each day, and its effects on the rules.
	///	</summary>
	public record WeatherDto(Climate Climate, Season Season, WeatherKind Kind, int Celsius, bool Auto, List<WeatherEffect> Effects);

	///	<summary>
	///	The weather as a master sets it: Roll rolls it on the table of the climate and the season, otherwise Kind and
	///	Celsius are kept as given.
	///	</summary>
	public class SetWeatherDto
	{
		//	The climate of the region
		public Climate Climate { get; set; } = Climate.Temperate;

		//	The season
		public Season Season { get; set; } = Season.Spring;

		//	Whether the weather is rolled on the table
		public bool Roll { get; set; } = true;

		//	The weather chosen (without Roll)
		public WeatherKind Kind { get; set; } = WeatherKind.Clear;

		//	The temperature chosen, in degrees Celsius (without Roll)
		public int Celsius { get; set; } = 15;

		//	Whether it is rolled again at the start of each day of the clock
		public bool Auto { get; set; } = true;
	}
}
