using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Services
{
	///	<summary>Client for /api/campaigns/{id}/bonds: the map of the party's relationships.</summary>
	public class BondDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<BondDataService> _logger;

		public BondDataService(HttpClient http, ILogger<BondDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		///	<summary>Reads the bonds (GET api/campaigns/{campaignId}/bonds).</summary>
		public async Task<CampaignBondsDto?> GetAsync(Guid campaignId)
		{
			try
			{
				return await _http.GetFromJsonAsync<CampaignBondsDto>($"api/campaigns/{campaignId}/bonds");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the bonds of {Campaign}", campaignId);
				return null;
			}
		}

		///	<summary>Saves the bond (PUT api/campaigns/{campaignId}/bonds/{existing}).</summary>
		public async Task<bool> SaveAsync(Guid campaignId, Guid? id, SaveBondDto dto)
		{
			try
			{
				var response = id is { } existing
					? await _http.PutAsJsonAsync($"api/campaigns/{campaignId}/bonds/{existing}", dto)
					: await _http.PostAsJsonAsync($"api/campaigns/{campaignId}/bonds", dto);
				return response.IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to save a bond");
				return false;
			}
		}

		///	<summary>Deletes the bond (DELETE api/campaigns/{campaignId}/bonds/{id}).</summary>
		public async Task<bool> DeleteAsync(Guid campaignId, Guid id)
		{
			try
			{
				return (await _http.DeleteAsync($"api/campaigns/{campaignId}/bonds/{id}")).IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to delete a bond");
				return false;
			}
		}
	}
}
