using RealmForge.Shared.Campaigns;

namespace RealmForge.Tests;

///	<summary>
///	The texts read aloud to the whole table: when the screens can start, the audio that arrives, one reading at a time.
///	</summary>
public class TableReadingsTests
{
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 20, 0, 0, TimeSpan.Zero);
	private static readonly Guid Campaign = Guid.NewGuid();

	[Fact]
	public void WithoutAudioTheScreensStartAtOnce()
	{
		var readings = new TableReadings();
		var reading = readings.Start(Campaign, " La cripta ", "Il buio vi osserva.", "it", 0, 1, Now);

		Assert.Equal("La cripta", reading.Title);
		Assert.Equal(reading.Id, readings.Current(Campaign, Now)?.Id);
		Assert.Null(readings.Current(Guid.NewGuid(), Now));
	}

	[Fact]
	public void WithAudioTheyWaitForTheFirstPiece()
	{
		var readings = new TableReadings();
		var reading = readings.Start(Campaign, "x", "y", "en", 2, 1, Now);

		Assert.Null(readings.Current(Campaign, Now));
		Assert.False(readings.AddAudio(Campaign, reading.Id, 1, new byte[] { 2 }, Now));
		Assert.Null(readings.Current(Campaign, Now));
		Assert.True(readings.AddAudio(Campaign, reading.Id, 0, new byte[] { 1 }, Now.AddSeconds(3)));
		Assert.Equal(Now.AddSeconds(3), readings.Current(Campaign, Now)?.At);
		Assert.False(readings.AddAudio(Campaign, reading.Id, 0, new byte[] { 1 }, Now.AddSeconds(9)));
		Assert.Equal(Now.AddSeconds(3), readings.Current(Campaign, Now)?.At);
		Assert.Equal(new byte[] { 2 }, readings.Piece(Campaign, reading.Id, 1, Now));
	}

	[Fact]
	public void AudioThatDoesNotFitIsRefused()
	{
		var readings = new TableReadings();
		var reading = readings.Start(Campaign, "x", "y", "it", 12, 1, Now);

		Assert.Null(readings.AddAudio(Campaign, reading.Id, 12, new byte[] { 1 }, Now));
		Assert.Null(readings.AddAudio(Campaign, reading.Id, -1, new byte[] { 1 }, Now));
		Assert.Null(readings.AddAudio(Campaign, reading.Id, 0, Array.Empty<byte>(), Now));
		Assert.Null(readings.AddAudio(Campaign, reading.Id, 0, new byte[TableReadings.MaxPieceBytes + 1], Now));
		Assert.Null(readings.AddAudio(Campaign, Guid.NewGuid(), 0, new byte[] { 1 }, Now));
		for (var i = 0; i < 4; i++)
		{
			Assert.NotNull(readings.AddAudio(Campaign, reading.Id, i, new byte[TableReadings.MaxPieceBytes], Now));
		}
		Assert.Null(readings.AddAudio(Campaign, reading.Id, 4, new byte[] { 1 }, Now));
	}

	[Fact]
	public void ANewReadingTakesThePlaceOfTheOneBefore()
	{
		var readings = new TableReadings();
		var first = readings.Start(Campaign, "a", "a", "it", 1, 1, Now);
		var second = readings.Start(Campaign, "b", "b", "it", 0, 1, Now);

		Assert.Null(readings.AddAudio(Campaign, first.Id, 0, new byte[] { 1 }, Now));
		Assert.False(readings.Stop(Campaign, first.Id));
		Assert.Equal(second.Id, readings.Current(Campaign, Now)?.Id);
		Assert.True(readings.Stop(Campaign, second.Id));
		Assert.Null(readings.Current(Campaign, Now));
	}

	[Fact]
	public void ReadingsAreForgottenAfterAWhileAndNeverTooMany()
	{
		var readings = new TableReadings();
		readings.Start(Campaign, "a", "a", "it", 0, 1, Now);
		Assert.Null(readings.Current(Campaign, Now + TableReadings.Kept + TimeSpan.FromSeconds(1)));

		for (var i = 1; i <= TableReadings.MaxReadings; i++)
		{
			readings.Start(Guid.NewGuid(), "b", "b", "it", 0, 1, Now.AddSeconds(i));
		}
		Assert.Null(readings.Current(Campaign, Now));
	}

	[Theory]
	[InlineData("t", "x", 0, true)]
	[InlineData(null, "x", 12, true)]
	[InlineData("t", " ", 0, false)]
	[InlineData("t", "x", 13, false)]
	[InlineData("t", "x", -1, false)]
	public void OnlyATextOfAFairLengthCanBeRead(string? title, string text, int pieces, bool valid) =>
		Assert.Equal(valid, TableReadings.Valid(title, text, pieces));

	[Fact]
	public void TheSpeedStaysWithinWhatTheVoicesAllow()
	{
		Assert.Equal(2, TableReadings.Speed(9));
		Assert.Equal(1, TableReadings.Speed(double.NaN));
		Assert.False(TableReadings.Valid("t", new string('x', TableReadings.MaxText + 1), 0));
	}
}
