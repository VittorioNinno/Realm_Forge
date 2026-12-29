namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A text being read aloud to the table (see TableReadings): its title, when the screens started, how many pieces of
	///	audio it has (none: each browser reads the words by itself), the speed and about how long it takes.
	///	</summary>
	public record MapReadingDto(Guid Id, string Title, DateTimeOffset At, string Language, int Pieces, double Rate, int Seconds);

	///	<summary>The words of a reading, for the browsers that read by themselves.</summary>
	public record ReadingTextDto(string Text);

	///	<summary>The id of a reading just made: its audio is sent with it.</summary>
	public record ReadingStartedDto(Guid Id, MapReadingDto? Reading);

	///	<summary>
	///	A reading a master starts for the whole table
	///	</summary>
	public class StartReadingDto
	{
		//	The title shown while it is read
		public string? Title { get; set; }

		//	The words, without Markdown
		public string Text { get; set; } = string.Empty;

		//	The language of the words ("it", "en")
		public string? Language { get; set; }

		//	How many pieces of audio will be sent; none when the browsers read by themselves
		public int Pieces { get; set; }

		//	The speed of the audio
		public double Rate { get; set; } = 1;
	}
}
