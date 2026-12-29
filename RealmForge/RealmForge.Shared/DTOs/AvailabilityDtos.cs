namespace RealmForge.Shared.DTOs
{
	///	<summary>A time someone is free, in minutes from midnight, and whether they could also come in person.</summary>
	public record AvailableSlotDto(int Start, int End, bool InPerson = false);

	///	<summary>
	///	Someone the search for a date waits for. The id is there for whoever answered without an account: the masters can
	///	take them away.
	///	</summary>
	public record AvailabilityPersonDto(string Name, bool Answered, bool Member, Guid? Id = null);

	///	<summary>
	///	The search for the date of the next session as the members of the campaign see it: the link, the period, the
	///	deadline, the date chosen (if any) and who answered.
	///	</summary>
	public record CampaignAvailabilityDto(
		string Token,
		bool Monthly,
		DateOnly StartsOn,
		DateTimeOffset? DueAt,
		bool Closed,
		DateTimeOffset? ChosenAt,
		bool Answered,
		DateTimeOffset? NudgedAt,
		List<AvailabilityPersonDto> People);

	///	<summary>The free times someone gave, for the masters: the minutes between UTC and their time, and the times by day.</summary>
	public record AvailabilityAnswerDto(string Name, int Offset, Dictionary<string, List<AvailableSlotDto>> Days);

	///	<summary>The answer of whoever opens the link: their name, whether it is the one of their account, and what they gave.</summary>
	public record MyAvailabilityDto(string? Name, bool Member, bool Answered, Dictionary<string, List<AvailableSlotDto>> Days);

	///	<summary>
	///	The search for a date behind its link. Only a member of the campaign gets its id, only a master the answers of the
	///	others.
	///	</summary>
	public record AvailabilityLinkDto(
		Guid? CampaignId,
		string CampaignName,
		bool Runs,
		bool Monthly,
		DateOnly StartsOn,
		DateTimeOffset? DueAt,
		bool Closed,
		DateTimeOffset? ChosenAt,
		MyAvailabilityDto Me,
		List<AvailabilityPersonDto> People,
		List<AvailabilityAnswerDto>? Answers);

	///	<summary>The period a master asks about and its deadline: the same period keeps the answers, a new one starts over.</summary>
	public class StartAvailabilityDto
	{
		//	A whole month, or a week
		public bool Monthly { get; set; }

		//	The first day of the period
		public DateOnly StartsOn { get; set; }

		//	Until when it can be answered; null for no deadline
		public DateTimeOffset? DueAt { get; set; }
	}

	///	<summary>The answer of a person: for which period (the one asked about may have changed meanwhile) and when they are free.</summary>
	public class SaveAvailabilityDto
	{
		//	The name of someone without an account
		public string? Name { get; set; }

		//	The period answered for
		public bool Monthly { get; set; }
		public DateOnly StartsOn { get; set; }

		//	The minutes between UTC and their time, as browsers give them
		public int Offset { get; set; }

		//	The free times by day ("2027-01-09"); none when they can never play
		public Dictionary<string, List<AvailableSlotDto>> Days { get; set; } = new();
	}
}
