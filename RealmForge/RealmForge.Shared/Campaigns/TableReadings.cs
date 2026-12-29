namespace RealmForge.Shared.Campaigns;

///	<summary>
///	A text read aloud to the whole table: started by a master, heard on every screen. With the voices of the browsers
///	each screen reads the words by itself; with a voice of the master's own service the master's browser makes the audio,
///	piece by piece, and the screens play it (the master's key never leaves their browser).
///	</summary>
public sealed class TableReading
{
	public required Guid Id { get; init; }
	public required string Title { get; init; }
	public required string Text { get; init; }

	//	The language of the text ("it", "en"), for the voices of the browsers
	public required string Language { get; init; }

	//	How many pieces of audio there will be; none when the browsers read by themselves
	public required int Pieces { get; init; }

	//	The speed the audio is played at
	public required double Rate { get; init; }

	//	When it was asked for, and when the screens could start (with audio: the first piece is there)
	public required DateTimeOffset CreatedAt { get; init; }
	public DateTimeOffset? At { get; set; }

	//	The audio that arrived so far, by number
	public Dictionary<int, byte[]> Audio { get; } = new();
}

///	<summary>
///	The readings going on, one for each campaign, kept in memory only: a reading lasts a few minutes and is worth nothing
///	after it. A new one takes the place of the one before.
///	</summary>
public sealed class TableReadings
{
	//	The longest text, and the longest title
	public const int MaxText = 10000;
	public const int MaxTitle = 200;

	//	The pieces of a reading, the largest of them and all of them together, in bytes
	public const int MaxPieces = 12;
	public const int MaxPieceBytes = 6 * 1024 * 1024;
	public const int MaxBytes = 24 * 1024 * 1024;

	//	How many campaigns can keep a reading at once: the oldest gives way
	public const int MaxReadings = 8;

	//	How long a reading is kept
	public static readonly TimeSpan Kept = TimeSpan.FromMinutes(40);

	private readonly object gate = new();
	private readonly Dictionary<Guid, TableReading> readings = new();

	///	<summary>Whether a reading can be started with this text and these pieces.</summary>
	public static bool Valid(string? title, string? text, int pieces) =>
		!string.IsNullOrWhiteSpace(text) && text.Length <= MaxText && (title?.Length ?? 0) <= MaxTitle && pieces is >= 0 and <= MaxPieces;

	///	<summary>About how many seconds a text takes to be read.</summary>
	public static int Seconds(string text, double rate) => (int)Math.Ceiling(text.Length / 14.0 / Speed(rate)) + 5;

	///	<summary>A speed within what the voices allow.</summary>
	public static double Speed(double rate) => double.IsFinite(rate) ? Math.Clamp(rate, 0.5, 2) : 1;

	///	<summary>Starts a reading in place of the one before; without audio to wait for, the screens can start at once.</summary>
	public TableReading Start(Guid campaignId, string? title, string text, string? language, int pieces, double rate, DateTimeOffset now)
	{
		var reading = new TableReading
		{
			Id = Guid.NewGuid(),
			Title = (title ?? string.Empty).Trim(),
			Text = text.Trim(),
			Language = language == "en" ? "en" : "it",
			Pieces = pieces,
			Rate = Speed(rate),
			CreatedAt = now,
			At = pieces == 0 ? now : null
		};
		lock (gate)
		{
			foreach (var old in readings.Where(r => now - r.Value.CreatedAt > Kept).Select(r => r.Key).ToList())
			{
				readings.Remove(old);
			}
			readings.Remove(campaignId);
			while (readings.Count >= MaxReadings)
			{
				readings.Remove(readings.MinBy(r => r.Value.CreatedAt).Key);
			}
			readings[campaignId] = reading;
		}
		return reading;
	}

	///	<summary>
	///	Adds a piece of audio. Null when the reading is gone (stopped, or another took its place) or the piece does not fit;
	///	otherwise whether the screens can start now because of it.
	///	</summary>
	public bool? AddAudio(Guid campaignId, Guid id, int piece, byte[] audio, DateTimeOffset now)
	{
		lock (gate)
		{
			if (Find(campaignId, id, now) is not { } reading || piece < 0 || piece >= reading.Pieces || audio.Length is 0 or > MaxPieceBytes
				|| reading.Audio.Where(a => a.Key != piece).Sum(a => (long)a.Value.Length) + audio.Length > MaxBytes)
			{
				return null;
			}
			reading.Audio[piece] = audio;
			if (reading.At is not null || !reading.Audio.ContainsKey(0))
			{
				return false;
			}
			reading.At = now;
			return true;
		}
	}

	///	<summary>The reading the screens play now, if there is one.</summary>
	public TableReading? Current(Guid campaignId, DateTimeOffset now)
	{
		lock (gate)
		{
			return readings.TryGetValue(campaignId, out var reading) && reading.At is not null && now - reading.CreatedAt <= Kept ? reading : null;
		}
	}

	///	<summary>A reading by its id, when it is still the one of the campaign.</summary>
	public TableReading? Get(Guid campaignId, Guid id, DateTimeOffset now)
	{
		lock (gate)
		{
			return Find(campaignId, id, now);
		}
	}

	///	<summary>A piece of the audio of a reading, if it arrived.</summary>
	public byte[]? Piece(Guid campaignId, Guid id, int piece, DateTimeOffset now)
	{
		lock (gate)
		{
			return Find(campaignId, id, now)?.Audio.GetValueOrDefault(piece);
		}
	}

	///	<summary>Stops a reading for everyone; false when it was already gone.</summary>
	public bool Stop(Guid campaignId, Guid id)
	{
		lock (gate)
		{
			return readings.TryGetValue(campaignId, out var reading) && reading.Id == id && readings.Remove(campaignId);
		}
	}

	private TableReading? Find(Guid campaignId, Guid id, DateTimeOffset now) =>
		readings.TryGetValue(campaignId, out var reading) && reading.Id == id && now - reading.CreatedAt <= Kept ? reading : null;
}
