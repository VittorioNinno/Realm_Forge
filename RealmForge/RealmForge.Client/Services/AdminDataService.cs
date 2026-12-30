using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Client for /api/admin (figures, accounts, Homebrew moderation) and for the global search of the compendium.
	///	</summary>
	public class AdminDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<AdminDataService> _logger;

		public AdminDataService(HttpClient http, ILogger<AdminDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		private async Task<(T? Value, HttpStatusCode? Status)> GetAsync<T>(string url) where T : class
		{
			try
			{
				var response = await _http.GetAsync(url);
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<T>(), null) : (null, response.StatusCode);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Request {Url} failed", url);
				return (null, null);
			}
		}

		private async Task<HttpStatusCode?> SendAsync(Func<Task<HttpResponseMessage>> send, string what)
		{
			try
			{
				var response = await send();
				return response.IsSuccessStatusCode ? null : response.StatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Admin request {What} failed", what);
				return HttpStatusCode.ServiceUnavailable;
			}
		}

		///	<summary>Reads the stats (GET api/admin/stats).</summary>
		public Task<(AdminStatsDto? Value, HttpStatusCode? Status)> GetStatsAsync() => GetAsync<AdminStatsDto>("api/admin/stats");

		///	<summary>Reads the users (GET api/admin/users).</summary>
		public Task<(List<AdminUserDto>? Value, HttpStatusCode? Status)> GetUsersAsync(string? query) =>
			GetAsync<List<AdminUserDto>>("api/admin/users" + (string.IsNullOrWhiteSpace(query) ? string.Empty : $"?q={Uri.EscapeDataString(query.Trim())}"));

		///	<summary>Reads the homebrew (GET api/admin/homebrew).</summary>
		public Task<(List<AdminHomebrewDto>? Value, HttpStatusCode? Status)> GetHomebrewAsync(ContentVisibility? visibility, LanguageCode lang) =>
			GetAsync<List<AdminHomebrewDto>>($"api/admin/homebrew?lang={(int)lang}" + (visibility is { } v ? $"&visibility={(int)v}" : string.Empty));

		//	null when it worked, otherwise the status of the failure
		public Task<HttpStatusCode?> LockAsync(string userId, int days) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/admin/users/{Uri.EscapeDataString(userId)}/lock", new AdminLockDto { Days = days }), "lock");

		///	<summary>Deletes the user (DELETE api/admin/users/{userId}).</summary>
		public Task<HttpStatusCode?> DeleteUserAsync(string userId) =>
			SendAsync(() => _http.DeleteAsync($"api/admin/users/{Uri.EscapeDataString(userId)}"), "delete user");

		///	<summary>Sets the visibility (PUT api/admin/homebrew/{id}/visibility).</summary>
		public Task<HttpStatusCode?> SetVisibilityAsync(Guid id, ContentVisibility visibility) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/admin/homebrew/{id}/visibility", new AdminVisibilityDto { Visibility = visibility }), "visibility");

		///	<summary>Reads the achievements (GET api/admin/users/{userId}/achievements).</summary>
		public Task<(List<AchievementDto>? Value, HttpStatusCode? Status)> GetAchievementsAsync(string userId) =>
			GetAsync<List<AchievementDto>>($"api/admin/users/{Uri.EscapeDataString(userId)}/achievements");

		///	<summary>Sets the achievement (PUT api/admin/users/{userId}/achievements/{key}).</summary>
		public Task<HttpStatusCode?> SetAchievementAsync(string userId, string key, bool grant) =>
			SendAsync(() => grant
				? _http.PutAsync($"api/admin/users/{Uri.EscapeDataString(userId)}/achievements/{Uri.EscapeDataString(key)}", null)
				: _http.DeleteAsync($"api/admin/users/{Uri.EscapeDataString(userId)}/achievements/{Uri.EscapeDataString(key)}"), "achievement");

		///	<summary>Reads the frames for the tokens (GET api/admin/users/{userId}/frames).</summary>
		public Task<(List<AdminFrameDto>? Value, HttpStatusCode? Status)> GetFramesAsync(string userId) =>
			GetAsync<List<AdminFrameDto>>($"api/admin/users/{Uri.EscapeDataString(userId)}/frames");

		///	<summary>Gives a frame or takes it back (PUT or DELETE api/admin/users/{userId}/frames/{frame}).</summary>
		public Task<HttpStatusCode?> SetFrameAsync(string userId, string frame, bool grant) =>
			SendAsync(() => grant
				? _http.PutAsync($"api/admin/users/{Uri.EscapeDataString(userId)}/frames/{Uri.EscapeDataString(frame)}", null)
				: _http.DeleteAsync($"api/admin/users/{Uri.EscapeDataString(userId)}/frames/{Uri.EscapeDataString(frame)}"), "frame");

		private static string KindsQuery(IReadOnlyCollection<string>? kinds) =>
			kinds is { Count: > 0 } ? $"&kinds={Uri.EscapeDataString(string.Join(',', kinds))}" : string.Empty;

		///	<summary>A random entry of the compendium, optionally of some kinds (GET api/compendium/random).</summary>
		public async Task<SearchResultDto?> RandomAsync(LanguageCode lang, IReadOnlyCollection<string>? kinds = null)
		{
			try
			{
				return await _http.GetFromJsonAsync<SearchResultDto>($"api/compendium/random?lang={(int)lang}{KindsQuery(kinds)}");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Random entry failed");
				return null;
			}
		}

		///	<summary>How many entries each section of the compendium has (GET api/compendium/counts).</summary>
		public async Task<List<CompendiumSectionCountDto>?> CountsAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<List<CompendiumSectionCountDto>>("api/compendium/counts");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Compendium counts failed");
				return null;
			}
		}

		///	<summary>Searches the compendium (GET api/compendium/search).</summary>
		public async Task<List<SearchResultDto>?> SearchAsync(string text, LanguageCode lang, IReadOnlyCollection<string>? kinds = null, CancellationToken token = default)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<SearchResultDto>>(
					$"api/compendium/search?q={Uri.EscapeDataString(text.Trim())}&lang={(int)lang}{KindsQuery(kinds)}", token);
			}
			catch (OperationCanceledException)
			{
				return null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Search failed");
				return null;
			}
		}
	}
}
