namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	The progress clocks and the factions of a campaign (a player: the shown ones).
	///	</summary>
	public record CampaignProgressDto(List<ProgressClockDto> Clocks, List<FactionDto> Factions);

	///	<summary>
	///	A progress clock of the campaign: its name, segments and filled ones, whether the players see it, its colour, and every how
	///	many game hours it ticks by itself.
	///	</summary>
	public record ProgressClockDto(Guid Id, string Name, int Segments, int Filled, bool Shown, string Color, int? TickHours);

	///	<summary>
	///	PricePercent: what the shops tied to it charge, as a percentage of their own prices
	///	</summary>
	public record FactionDto(Guid Id, string Name, string Description, int Standing, bool Shown, int PricePercent);

	///	<summary>A progress clock as it is created or changed.</summary>
	public class SaveProgressClockDto
	{
		//	The name of the clock
		public string Name { get; set; } = string.Empty;

		//	How many segments it has
		public int Segments { get; set; } = 6;

		//	How many are filled
		public int Filled { get; set; }

		//	Whether the players see it
		public bool Shown { get; set; }

		//	Its colour (CSS); null for the default
		public string? Color { get; set; }

		//	Every how many game hours it ticks by itself; null for never
		public int? TickHours { get; set; }
	}

	///	<summary>
	///	A faction as it is created or changed: name, description, the party's standing and whether the players see it.
	///	</summary>
	public class SaveFactionDto
	{
		//	The name of the faction
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	The party's standing, from hostile (-3) to allied (+3)
		public int Standing { get; set; }

		//	Whether the players see it
		public bool Shown { get; set; } = true;
	}

	///	<summary>
	///	A step of a clock or of a standing (+1, -1)
	///	</summary>
	public class StepDto
	{
		//	How many segments or steps to move
		public int Delta { get; set; } = 1;
	}
}
