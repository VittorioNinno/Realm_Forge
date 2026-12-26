namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	The clock of a campaign (game minutes from the start of day 1) and the effects of the characters running on it.
	///	</summary>
	public record CampaignClockDto(long Minutes, List<ClockEffectDto> Effects, WeatherDto? Weather = null);

	///	<summary>An effect on a character that ends at a game time (Until, in minutes of the clock).</summary>
	public record ClockEffectDto(Guid CharacterId, string Character, string Name, long Until);

	///	<summary>
	///	A step of the clock: Minutes on from now, or Set to a time; Rations: each day that begins eats a ration.
	///	</summary>
	public class MoveClockDto
	{
		//	Game minutes to move on
		public int Minutes { get; set; }

		//	The game time to set; null to move on instead
		public long? Set { get; set; }

		//	Whether each day that begins eats a ration
		public bool Rations { get; set; }
	}

	///	<summary>
	///	What the step did: the time now, the days begun, the effects ended, the characters without rations for some days
	///	</summary>
	public record ClockMovedDto(long Minutes, int Days, List<ClockEffectDto> Expired, List<ClockHungerDto> Hungry);

	///	<summary>A character that has gone without rations, and for how many days.</summary>
	public record ClockHungerDto(Guid CharacterId, string Character, int Days);
}
