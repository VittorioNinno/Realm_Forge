using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>Client for /api/tutorial: the account's tutorial campaign (made, started over, hidden or shown).</summary>
	public class TutorialDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<TutorialDataService> _logger;

		public TutorialDataService(HttpClient http, ILogger<TutorialDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		public async Task<TutorialStateDto?> GetAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<TutorialStateDto>("api/tutorial");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to read the tutorial");
				return null;
			}
		}

		//	Made (or given back); restart: a fresh copy in place of the one there is
		public async Task<Guid?> StartAsync(LanguageCode language, bool restart = false)
		{
			try
			{
				var response = await _http.PostAsync($"api/tutorial?lang={(int)language}{(restart ? "&restart=true" : null)}", null);
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<TutorialStateDto>())?.CampaignId : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to start the tutorial");
				return null;
			}
		}

		public async Task<bool> HideAsync(bool hidden)
		{
			try
			{
				return (await _http.PutAsJsonAsync("api/tutorial/hidden", new TutorialHiddenDto { Hidden = hidden })).IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to hide the tutorial");
				return false;
			}
		}
	}
}
