using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Client for /api/species: list, detail with traits and subspecies, and Homebrew create/update/delete.
	///	</summary>
	public class SpeciesDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<SpeciesDataService> _logger;

		public SpeciesDataService(HttpClient http, ILogger<SpeciesDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		///	<summary>The species in a language, optionally by edition and origin (GET api/species).</summary>
		public async Task<List<SpeciesResponseDto>> GetSpeciesAsync(
			LanguageCode language,
			RulesetVersion? ruleset = null,
			bool? isOfficial = null)
		{
			try
			{
				var url = $"api/species?lang={(int)language}";
				if (ruleset.HasValue)
				{
					url += $"&ruleset={(int)ruleset.Value}";
				}
				if (isOfficial.HasValue)
				{
					url += $"&isOfficial={isOfficial.Value.ToString().ToLower()}";
				}

				var response = await _http.GetFromJsonAsync<List<SpeciesResponseDto>>(url);
				return response ?? new List<SpeciesResponseDto>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load species from API for language {Language}", language);
				return new List<SpeciesResponseDto>();
			}
		}

		///	<summary>Reads the species detail (GET api/species/{id}).</summary>
		public async Task<SpeciesDetailResponseDto?> GetSpeciesDetailAsync(Guid id, LanguageCode language)
		{
			try
			{
				var url = $"api/species/{id}?lang={(int)language}";
				return await _http.GetFromJsonAsync<SpeciesDetailResponseDto>(url);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load species detail from API for ID {SpeciesId} and language {Language}", id, language);
				return null;
			}
		}

		///	<summary>Creates a species (POST api/species).</summary>
		public async Task<bool> CreateSpeciesAsync(CreateSpeciesDto dto)
		{
			try
			{
				var response = await _http.PostAsJsonAsync("api/species", dto);
				return response.IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating species");
				return false;
			}
		}

		///	<summary>Changes the species (PUT api/species/{id}).</summary>
		public async Task<bool> UpdateSpeciesAsync(Guid id, UpdateSpeciesDto dto)
		{
			try
			{
				var response = await _http.PutAsJsonAsync($"api/species/{id}", dto);
				return response.IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to update species with ID {SpeciesId}", id);
				return false;
			}
		}

		///	<summary>Deletes the species (DELETE api/species/{id}).</summary>
		public async Task<bool> DeleteSpeciesAsync(Guid id)
		{
			try
			{
				var response = await _http.DeleteAsync($"api/species/{id}");
				return response.IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to delete species with ID {SpeciesId}", id);
				return false;
			}
		}
	}
}