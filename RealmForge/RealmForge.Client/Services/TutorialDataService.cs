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

		///	<summary>Reads the tutorial (GET api/tutorial).</summary>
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

		//	The guide at the table: a demo hero of the account and an allied NPC on that map of the tutorial campaign
		public async Task<bool> AddDemoAsync(Guid mapId, LanguageCode language)
		{
			try
			{
				return (await _http.PostAsync($"api/tutorial/demo?mapId={mapId}&lang={(int)language}", null)).IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to add the tutorial demo");
				return false;
			}
		}

		//	The guide leaves the table: the demo hero and its tokens go away
		public async Task<bool> RemoveDemoAsync()
		{
			try
			{
				return (await _http.DeleteAsync("api/tutorial/demo")).IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to remove the tutorial demo");
				return false;
			}
		}

		///	<summary>Hides or shows the tutorial campaign in the lists (PUT api/tutorial/hidden).</summary>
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
