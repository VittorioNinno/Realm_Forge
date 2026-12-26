namespace RealmForge.Shared.Characters;

///	<summary>What a character does between adventures.</summary>
public enum DowntimeKind
{
	Training = 1,
	Crafting = 2,
	Research = 3,
	Work = 4,
	Carousing = 5,
	Recuperating = 6,
	Religious = 7,
	Other = 8
}

///	<summary>
///	A downtime activity of a character: what it is, the days spent on it out of those it takes, and what a day of it costs
///	(in copper pieces, paid from the purse at each day spent).
///	</summary>
public sealed class DowntimeProject
{
	//	Its identity on the sheet
	public Guid Id { get; set; } = Guid.NewGuid();

	//	What kind of activity it is
	public DowntimeKind Kind { get; set; } = DowntimeKind.Training;

	//	Its name (e.g. Learn Elvish)
	public string Name { get; set; } = string.Empty;

	//	The days already spent on it
	public int DaysDone { get; set; }

	//	The days it takes; 0 for an activity with no end (work, carousing)
	public int DaysNeeded { get; set; }

	//	What a day of it costs, in copper pieces
	public int CopperPerDay { get; set; }

	//	Notes of the player or of the master
	public string Notes { get; set; } = string.Empty;
}

///	<summary>
///	The downtime activities of a sheet: their limits, a starting point for each kind (to be changed by the master), the
///	days spent on them paid from the purse, and their cleaning before they are stored.
///	</summary>
public static class DowntimeRules
{
	//	The most activities on a sheet
	public const int MaxProjects = 12;

	//	The longest name of an activity
	public const int MaxName = 60;

	//	The longest notes of an activity
	public const int MaxNotes = 300;

	//	The most days an activity can take
	public const int MaxDays = 2000;

	//	The most a day of an activity can cost, in copper pieces
	public const int MaxCopperPerDay = 1_000_000;

	///	<summary>
	///	The days and the cost a day to start from for a kind of activity; the master changes them to the rules of the table.
	///	</summary>
	public static (int Days, int CopperPerDay) StartingPoint(DowntimeKind kind) => kind switch
	{
		DowntimeKind.Training => (250, 100),
		DowntimeKind.Crafting => (10, 500),
		DowntimeKind.Research => (5, 100),
		DowntimeKind.Recuperating => (3, 0),
		DowntimeKind.Religious => (5, 0),
		DowntimeKind.Work or DowntimeKind.Carousing => (0, 0),
		_ => (5, 0)
	};

	///	<summary>Whether an activity with an end has reached it.</summary>
	public static bool Done(DowntimeProject project) => project.DaysNeeded > 0 && project.DaysDone >= project.DaysNeeded;

	///	<summary>The days an activity can still take (all asked for, when it has no end).</summary>
	public static int Left(DowntimeProject project, int asked) =>
		project.DaysNeeded <= 0 ? asked : Math.Clamp(project.DaysNeeded - project.DaysDone, 0, asked);

	///	<summary>
	///	Spends days on an activity: the days it can still take, each paid from the purse. Returns the days spent, 0 when
	///	the purse cannot pay them (and then nothing changes).
	///	</summary>
	public static int Spend(DowntimeProject project, CoinPurse purse, int days)
	{
		var spent = Left(project, Math.Max(0, days));
		if (spent == 0 || !InventoryRules.Pay(purse, (int)Math.Min(int.MaxValue, (long)project.CopperPerDay * spent)))
		{
			return 0;
		}
		project.DaysDone = Math.Min(MaxDays * 10, project.DaysDone + spent);
		return spent;
	}

	///	<summary>
	///	The activities as they are stored: named, with their numbers in range, at most MaxProjects of them.
	///	</summary>
	public static List<DowntimeProject> Clean(IEnumerable<DowntimeProject?>? projects) => (projects ?? Enumerable.Empty<DowntimeProject?>())
		.Where(p => p is not null && !string.IsNullOrWhiteSpace(p.Name))
		.Select(p => new DowntimeProject
		{
			Id = p!.Id == Guid.Empty ? Guid.NewGuid() : p.Id,
			Kind = Enum.IsDefined(p.Kind) ? p.Kind : DowntimeKind.Other,
			Name = Cut(p.Name.Trim(), MaxName),
			DaysNeeded = Math.Clamp(p.DaysNeeded, 0, MaxDays),
			DaysDone = Math.Clamp(p.DaysDone, 0, MaxDays * 10),
			CopperPerDay = Math.Clamp(p.CopperPerDay, 0, MaxCopperPerDay),
			Notes = Cut((p.Notes ?? string.Empty).Trim(), MaxNotes)
		})
		.Take(MaxProjects)
		.ToList();

	private static string Cut(string text, int max) => text.Length <= max ? text : text[..max];
}
