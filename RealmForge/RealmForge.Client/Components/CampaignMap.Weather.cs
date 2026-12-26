using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RealmForge.Shared.Campaigns;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The weather of the day over the table (js/weather.js): rain, snow, fog, wind, sand or heat drawn over the map, on
	///	the screen of whoever keeps it on; the choice is of each browser, and nothing is drawn with the visual effects off.
	///	</summary>
	public partial class CampaignMap
	{
		//	The layer the weather is drawn in, the weather of the day and whether this browser shows it
		private ElementReference weatherLayer;
		private WeatherKind? weatherNow;
		private bool weatherFx = true;
		private bool weatherFxRead;

		//	What was last handed to the drawing (the name of the weather, or empty for none)
		private string? weatherSent;

		//	The weather that draws something over the table (a clear sky draws nothing)
		private bool WeatherDrawn => weatherNow is { } kind && kind != WeatherKind.Clear;

		private void ApplyWeather(WeatherKind? kind)
		{
			if (!Table)
			{
				return;
			}
			weatherNow = kind;
			_ = SyncWeatherAsync();
		}

		private async Task SyncWeatherAsync()
		{
			try
			{
				if (!weatherFxRead)
				{
					weatherFxRead = true;
					weatherFx = await JS.InvokeAsync<bool>("rfWeather.isOn");
					await InvokeAsync(StateHasChanged);
				}
				var wanted = weatherFx && weatherNow is { } drawn && WeatherDrawn ? drawn.ToString() : string.Empty;
				if (weatherLayer.Context is not null && wanted != weatherSent)
				{
					weatherSent = wanted;
					await JS.InvokeVoidAsync("rfWeather.show", weatherLayer, wanted.Length > 0 ? wanted : null);
				}
			}
			catch (JSException)
			{
			}
			catch (InvalidOperationException)
			{
				//	Before the first render
			}
		}

		private async Task ToggleWeatherFxAsync()
		{
			weatherFx = !weatherFx;
			try
			{
				await JS.InvokeVoidAsync("rfWeather.setOn", weatherFx);
			}
			catch (JSException)
			{
			}
			await SyncWeatherAsync();
		}

		private async Task StopWeatherAsync()
		{
			try
			{
				await JS.InvokeVoidAsync("rfWeather.stop");
			}
			catch (Exception)
			{
				//	The page is going away
			}
		}
	}
}
