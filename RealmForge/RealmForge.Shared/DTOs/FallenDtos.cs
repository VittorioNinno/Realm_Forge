namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A hero of the hall of the fallen: the character it was (if it is still there), name, who it was, portrait, the game
	///	time it fell (minutes of the clock), how it fell, its epitaph and when it entered the hall.
	///	</summary>
	public record FallenHeroDto(Guid Id, Guid? CharacterId, string Name, string Summary, string? Portrait, long? GameMinutes, string Cause, string Epitaph, DateTimeOffset At);

	///	<summary>A hero as it enters the hall of the fallen, or is written again.</summary>
	public class SaveFallenHeroDto
	{
		//	The character it was; null for a hero written by hand
		public Guid? CharacterId { get; set; }

		//	Its name
		public string Name { get; set; } = string.Empty;

		//	Who it was (species, class and level)
		public string Summary { get; set; } = string.Empty;

		//	Its portrait (a data URL)
		public string? Portrait { get; set; }

		//	How it fell
		public string Cause { get; set; } = string.Empty;

		//	Its epitaph
		public string Epitaph { get; set; } = string.Empty;

		//	Whether its character leaves the table (marked inactive)
		public bool Bench { get; set; } = true;
	}
}
