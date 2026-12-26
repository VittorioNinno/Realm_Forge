namespace RealmForge.Shared.Campaigns
{
	///	<summary>The pace of a journey on foot.</summary>
	public enum TravelPace
	{
		Slow = 1,
		Normal = 2,
		Fast = 3
	}

	///	<summary>A journey worked out: the hours of march, the days it takes and the game minutes it moves the clock on.</summary>
	public record TravelPlan(double Hours, int Days, double LastDayHours, int ForcedHours, int Minutes);

	///	<summary>
	///	The journeys over land: miles a day of each pace (halved on difficult terrain), the hours of march in a day before
	///	it becomes a forced march, and the time on the clock a journey takes, nights of rest included.
	///	</summary>
	public static class TravelRules
	{
		//	The hours of march in a day before it becomes a forced march
		public const int MarchHours = 8;

		//	The most hours of march in a day
		public const int MaxMarchHours = 16;

		//	The longest journey worked out, in miles
		public const int MaxMiles = 3000;

		//	Kilometres in a mile, as the Italian editions count them
		public const double KilometresPerMile = 1.5;

		///	<summary>The miles an hour of a pace.</summary>
		public static int MilesPerHour(TravelPace pace) => pace switch
		{
			TravelPace.Slow => 2,
			TravelPace.Fast => 4,
			_ => 3
		};

		///	<summary>The miles a day of a pace, for eight hours of march.</summary>
		public static int MilesPerDay(TravelPace pace) => pace switch
		{
			TravelPace.Slow => 18,
			TravelPace.Fast => 30,
			_ => 24
		};

		///	<summary>
		///	A journey of so many miles: the hours of march, the full days and the hours of the last one, the hours of forced
		///	march a day calls for, and the game minutes from the start to the arrival (each night of rest included).
		///	</summary>
		public static TravelPlan Plan(double miles, TravelPace pace, bool difficult, int hoursPerDay)
		{
			var perDay = Math.Clamp(hoursPerDay, 1, MaxMarchHours);
			//	The day's miles spread over its eight hours, so that a long journey keeps the daily distances of the rules
			var speed = MilesPerDay(pace) / (double)MarchHours * (difficult ? 0.5 : 1);
			var hours = Math.Ceiling(Math.Clamp(miles, 0, MaxMiles) / speed * 6) / 6;
			if (hours <= 0)
			{
				return new TravelPlan(0, 0, 0, 0, 0);
			}
			var days = (int)Math.Ceiling(hours / perDay - 1e-9);
			var last = hours - (days - 1) * perDay;
			var minutes = (days - 1) * GameClock.MinutesPerDay + (int)Math.Round(last * 60);
			return new TravelPlan(hours, days, last, Math.Max(0, perDay - MarchHours), Math.Min(minutes, GameClock.MaxStep));
		}

		///	<summary>The save against exhaustion at the end of an hour of forced march (the first hour past the eighth is 1).</summary>
		public static int ForcedMarchDc(int extraHour) => 10 + Math.Max(1, extraHour);
	}
}
