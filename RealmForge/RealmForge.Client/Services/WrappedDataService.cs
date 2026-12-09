using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>Client for /api/wrapped: a person's year on RealmForge.</summary>
	public class WrappedDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<WrappedDataService> _logger;

		public WrappedDataService(HttpClient http, ILogger<WrappedDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		//	Every year counted, with its title (the page shows those out on its day)
		public async Task<List<WrappedSummaryDto>> GetArchiveAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<List<WrappedSummaryDto>>("api/wrapped/archive") ?? new();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the archive of the Wrapped");
				return new();
			}
		}

		//	The names (class, species) in the language of the page
		public async Task<WrappedDto?> GetAsync(int? year = null, LanguageCode lang = LanguageCode.It)
		{
			try
			{
				return await _http.GetFromJsonAsync<WrappedDto>($"api/wrapped?lang={lang}{(year is { } y ? $"&year={y}" : null)}");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the Wrapped");
				return null;
			}
		}
	}
}
