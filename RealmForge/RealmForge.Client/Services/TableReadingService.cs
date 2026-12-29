using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Reads a text aloud to the whole table: the server tells every screen. With the voices of the browsers it sends the
	///	words only; with ElevenLabs this browser makes the audio with its own key and sends that, a piece after the other,
	///	so that the key stays here and the credits are spent once.
	///	</summary>
	public class TableReadingService
	{
		private readonly CampaignDataService _campaigns;
		private readonly IJSRuntime _js;

		public TableReadingService(CampaignDataService campaigns, IJSRuntime js)
		{
			_campaigns = campaigns;
			_js = js;
		}

		///	<summary>A reading started from this browser: its own table plays it without waiting for the next poll.</summary>
		public event Action<Guid, MapReadingDto>? Started;

		private sealed record Plan(int Pieces, double Rate);

		///	<summary>Starts the reading; null when the table hears it, otherwise what went wrong, in the reader's language.</summary>
		public async Task<string?> StartAsync(Guid campaignId, string title, string markdown, LanguageCode lang)
		{
			var text = NarrationText.Of(markdown);
			if (text.Length > TableReadings.MaxText)
			{
				return UiText.ReadingTooLong(lang);
			}
			try
			{
				var plan = await _js.InvokeAsync<Plan>("rfNarrator.tablePlan", text);
				//	The first piece is made before anything is announced: a refused key or voice stops here
				byte[]? first = null;
				if (plan.Pieces > 0 && (first = await MakeAsync(text, 0)) is null)
				{
					return UiText.NarratorReadError(await _js.InvokeAsync<string>("rfNarrator.tableFailure"), lang);
				}
				var (started, error) = await _campaigns.StartReadingAsync(campaignId, new StartReadingDto
				{
					Title = title.Length > TableReadings.MaxTitle ? title[..TableReadings.MaxTitle] : title,
					Text = text,
					Language = lang == LanguageCode.It ? "it" : "en",
					Pieces = plan.Pieces,
					Rate = plan.Rate
				});
				if (started is not null && first is not null)
				{
					var sent = await _campaigns.SendReadingAudioAsync(campaignId, started.Id, 0, first);
					started = sent.Value;
					error = sent.Error;
				}
				if (started?.Reading is not { } reading)
				{
					return error == "no-map" ? UiText.ReadingNoMap(lang) : UiText.ReadingFailed(lang);
				}
				Started?.Invoke(campaignId, reading);
				if (plan.Pieces > 1)
				{
					_ = SendRestAsync(campaignId, reading, text);
				}
				return null;
			}
			catch (JSException)
			{
				return UiText.ReadingFailed(lang);
			}
		}

		private Task<byte[]?> MakeAsync(string text, int piece) =>
			_js.InvokeAsync<byte[]?>("rfNarrator.tableMake", TimeSpan.FromMinutes(3), text, piece).AsTask();

		//	The other pieces, while the table hears the first; it ends when the reading was stopped or a piece cannot be made
		private async Task SendRestAsync(Guid campaignId, MapReadingDto reading, string text)
		{
			try
			{
				for (var piece = 1; piece < reading.Pieces; piece++)
				{
					if (await MakeAsync(text, piece) is not { } audio)
					{
						return;
					}
					var (sent, _) = await _campaigns.SendReadingAudioAsync(campaignId, reading.Id, piece, audio);
					if (sent is null)
					{
						return;
					}
				}
			}
			catch (Exception ex) when (ex is JSException or TaskCanceledException)
			{
				//	The page is going away, or the voice took too long: the table hears what arrived
			}
		}
	}
}
