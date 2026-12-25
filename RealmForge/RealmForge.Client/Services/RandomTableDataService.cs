using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>Client for /api/random-tables: list, detail, create, update, delete and roll.</summary>
	public class RandomTableDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<RandomTableDataService> _logger;

		public RandomTableDataService(HttpClient http, ILogger<RandomTableDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		///	<summary>
		///	The result of a save: the error code (RandomTableRules.Validate, or name, category, limit) when the API refuses it
		///	</summary>
		public sealed record SaveResult(bool Ok, string? Code = null, Guid? Id = null);

		///	<summary>Reads the tables (GET api/random-tables).</summary>
		public async Task<List<RandomTableResponseDto>> GetTablesAsync(LanguageCode language, Guid? campaign = null)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<RandomTableResponseDto>>($"api/random-tables?lang={(int)language}{(campaign is { } c ? $"&campaign={c}" : null)}") ?? new();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the random tables");
				return new();
			}
		}

		///	<summary>Reads the table (GET api/random-tables/{id}).</summary>
		public async Task<RandomTableDetailDto?> GetTableAsync(Guid id, LanguageCode language)
		{
			try
			{
				return await _http.GetFromJsonAsync<RandomTableDetailDto>($"api/random-tables/{id}?lang={(int)language}");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the random table {Id}", id);
				return null;
			}
		}

		///	<summary>Saves the random table (PUT api/random-tables/{existing}).</summary>
		public async Task<SaveResult> SaveAsync(Guid? id, SaveRandomTableDto dto, LanguageCode language)
		{
			try
			{
				var response = id is { } existing
					? await _http.PutAsJsonAsync($"api/random-tables/{existing}", dto)
					: await _http.PostAsJsonAsync($"api/random-tables?lang={(int)language}", dto);
				if (response.IsSuccessStatusCode)
				{
					var created = id is null ? await response.Content.ReadFromJsonAsync<RandomTableDetailDto>() : null;
					return new SaveResult(true, Id: id ?? created?.Id);
				}
				string? code = null;
				try
				{
					using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
					if (problem.RootElement.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
					{
						code = detail.GetString();
					}
				}
				catch (JsonException)
				{
				}
				return new SaveResult(false, code);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to save the random table");
				return new SaveResult(false);
			}
		}

		///	<summary>Deletes the random table (DELETE api/random-tables/{id}).</summary>
		public async Task<bool> DeleteAsync(Guid id)
		{
			try
			{
				return (await _http.DeleteAsync($"api/random-tables/{id}")).IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to delete the random table {Id}", id);
				return false;
			}
		}

		//	In a campaign the roll also goes to the table's dice log
		public async Task<RandomTableRollDto?> RollAsync(Guid id, LanguageCode language, Guid? campaign = null, bool hidden = false)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/random-tables/{id}/roll?lang={(int)language}", new RollRandomTableDto { CampaignId = campaign, Hidden = hidden });
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<RandomTableRollDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to roll the random table {Id}", id);
				return null;
			}
		}
	}
}
