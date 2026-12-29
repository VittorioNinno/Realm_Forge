using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RealmForge.Client.Services;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	A text read aloud to the whole table (see TableReadings): this screen plays it when it starts, lowers the music
	///	under it, and shows a small card to silence it here or, for the masters, to stop it for everyone. A player's phone
	///	used as a board stays silent unless asked, since the shared screen is in the same room.
	///	</summary>
	public partial class CampaignMap
	{
		[Inject] private TableReadingService TableReading { get; set; } = default!;

		//	A screen that opens the table this long after the start does not begin a reading halfway through
		private static readonly TimeSpan ReadingLate = TimeSpan.FromSeconds(20);

		private MapReadingDto? readingNow;
		private Guid? readingSeen;
		private bool readingPlays;
		private bool readingBlocked;
		private bool? readingListens;
		private bool readingChoiceRead;
		private CancellationTokenSource? readingStop;

		private bool ReadingHeard => readingListens ?? !ControllerShown;

		private void OnReadingStarted(Guid campaignId, MapReadingDto reading)
		{
			if (campaignId == CampaignId)
			{
				_ = InvokeAsync(() => ApplyReading(reading, false));
			}
		}

		private void ApplyReading(MapReadingDto? reading, bool first)
		{
			if (!Table)
			{
				return;
			}
			if (reading is null)
			{
				//	Stopped for everyone, or long over
				if (readingNow is not null)
				{
					_ = EndReadingAsync();
				}
				return;
			}
			if (reading.Id == readingSeen)
			{
				return;
			}
			readingSeen = reading.Id;
			if (first && DateTimeOffset.UtcNow - reading.At > ReadingLate)
			{
				return;
			}
			_ = BeginReadingAsync(reading);
		}

		private async Task BeginReadingAsync(MapReadingDto reading)
		{
			await SilenceReadingAsync();
			readingNow = reading;
			readingBlocked = false;
			if (!readingChoiceRead)
			{
				readingChoiceRead = true;
				try
				{
					readingListens = await JS.InvokeAsync<bool?>("rfNarrator.tableListens");
				}
				catch (JSException)
				{
				}
			}
			if (readingNow != reading)
			{
				return;
			}
			if (ReadingHeard)
			{
				await PlayReadingAsync(reading);
				return;
			}
			await InvokeAsync(StateHasChanged);
			//	Silent here: the card stays about as long as the reading
			await Task.Delay(TimeSpan.FromSeconds(reading.Seconds));
			if (readingNow == reading && !readingPlays)
			{
				readingNow = null;
				await InvokeAsync(StateHasChanged);
			}
		}

		private async Task PlayReadingAsync(MapReadingDto reading)
		{
			var stopHere = new CancellationTokenSource();
			readingStop = stopHere;
			readingPlays = true;
			readingBlocked = false;
			await InvokeAsync(StateHasChanged);
			var result = "failed";
			try
			{
				await JS.InvokeVoidAsync("rfSound.duck", true);
				result = reading.Pieces == 0 ? await SpeakReadingAsync(reading) : await PlayPiecesAsync(reading, stopHere.Token);
			}
			catch (Exception ex) when (ex is JSException or TaskCanceledException)
			{
			}
			if (readingStop != stopHere)
			{
				//	Another reading, or a tap, took over: it looks after the music and the card
				return;
			}
			readingStop = null;
			readingPlays = false;
			await DuckAsync(false);
			if (result == "blocked")
			{
				//	The browser waits for a tap on the page: the card offers it
				readingBlocked = true;
			}
			else if (readingNow == reading)
			{
				readingNow = null;
			}
			await InvokeAsync(StateHasChanged);
		}

		private async Task<string> SpeakReadingAsync(MapReadingDto reading) =>
			await Campaigns.GetReadingTextAsync(CampaignId, reading.Id) is { Length: > 0 } text
				? await JS.InvokeAsync<string>("rfNarrator.tableSpeak", TimeSpan.FromMinutes(40), text, reading.Language) : "failed";

		//	The pieces one after the other, each asked for while the one before plays
		private async Task<string> PlayPiecesAsync(MapReadingDto reading, CancellationToken token)
		{
			var next = PieceAsync(reading, 0, token);
			for (var piece = 0; piece < reading.Pieces; piece++)
			{
				if (await next is not { } audio || token.IsCancellationRequested)
				{
					return "failed";
				}
				next = piece + 1 < reading.Pieces ? PieceAsync(reading, piece + 1, token) : Task.FromResult<byte[]?>(null);
				var result = await JS.InvokeAsync<string>("rfNarrator.tablePlay", TimeSpan.FromMinutes(20), audio, reading.Rate);
				if (result != "ok")
				{
					return result;
				}
			}
			return "ok";
		}

		//	A piece may still be on its way from the master's browser: asked again for a while
		private async Task<byte[]?> PieceAsync(MapReadingDto reading, int piece, CancellationToken token)
		{
			for (var tries = 0; tries < 45 && !token.IsCancellationRequested; tries++)
			{
				var (audio, wait) = await Campaigns.GetReadingAudioAsync(CampaignId, reading.Id, piece, token);
				if (!wait)
				{
					return audio;
				}
				await Task.Delay(TimeSpan.FromSeconds(1), CancellationToken.None);
			}
			return null;
		}

		//	The voice of this screen stops; the card stays as it is
		private async Task SilenceReadingAsync()
		{
			var playing = readingStop;
			readingStop = null;
			readingPlays = false;
			if (playing is null)
			{
				return;
			}
			playing.Cancel();
			try
			{
				await JS.InvokeVoidAsync("rfNarrator.stop");
			}
			catch (Exception ex) when (ex is JSException or JSDisconnectedException)
			{
			}
			await DuckAsync(false);
		}

		private async Task DuckAsync(bool on)
		{
			try
			{
				await JS.InvokeVoidAsync("rfSound.duck", on);
			}
			catch (Exception ex) when (ex is JSException or JSDisconnectedException)
			{
			}
		}

		private async Task EndReadingAsync()
		{
			readingNow = null;
			await SilenceReadingAsync();
			await InvokeAsync(StateHasChanged);
		}

		//	Heard or not on this screen, now and for the next readings
		private async Task ToggleReadingAsync()
		{
			if (readingNow is not { } reading)
			{
				return;
			}
			if (readingBlocked)
			{
				await PlayReadingAsync(reading);
				return;
			}
			var listen = !readingPlays;
			readingListens = listen;
			try
			{
				await JS.InvokeVoidAsync("rfNarrator.setTableListens", listen);
			}
			catch (JSException)
			{
			}
			if (listen)
			{
				await PlayReadingAsync(reading);
			}
			else
			{
				await SilenceReadingAsync();
			}
		}

		private async Task StopReadingForAllAsync()
		{
			if (readingNow is not { } reading)
			{
				return;
			}
			await EndReadingAsync();
			await Campaigns.StopReadingAsync(CampaignId, reading.Id);
		}
	}
}
