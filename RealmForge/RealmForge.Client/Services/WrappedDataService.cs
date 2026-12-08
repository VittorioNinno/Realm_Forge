using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;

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

		public async Task<WrappedDto?> GetAsync(int? year = null)
		{
			try
			{
				return await _http.GetFromJsonAsync<WrappedDto>($"api/wrapped{(year is { } y ? $"?year={y}" : null)}");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the Wrapped");
				return null;
			}
		}
	}
}
