using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>Client for /api/campaigns/{id}/board: the investigation board shared by the group.</summary>
	public class BoardDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<BoardDataService> _logger;

		public BoardDataService(HttpClient http, ILogger<BoardDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		///	<summary>Reads the board (GET api/campaigns/{campaignId}/board).</summary>
		public async Task<CampaignBoardDto?> GetAsync(Guid campaignId, LanguageCode lang)
		{
			try
			{
				return await _http.GetFromJsonAsync<CampaignBoardDto>($"api/campaigns/{campaignId}/board?lang={(int)lang}");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the board of {Campaign}", campaignId);
				return null;
			}
		}

		//	The board as soon as it moves past a revision (the API waits up to 20 seconds). Reached false: the API did not
		//	answer (try again a bit later); a null board that was reached: the campaign is gone for the reader.
		public async Task<(CampaignBoardDto? Board, bool Reached)> WaitAsync(Guid campaignId, long after, LanguageCode lang, CancellationToken cancel)
		{
			try
			{
				var response = await _http.GetAsync($"api/campaigns/{campaignId}/board?after={after}&lang={(int)lang}", cancel);
				if (response.StatusCode is System.Net.HttpStatusCode.NotFound or System.Net.HttpStatusCode.Forbidden)
				{
					return (null, true);
				}
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<CampaignBoardDto>(cancel), true) : (null, false);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Waiting for the board of {Campaign} failed", campaignId);
				return (null, false);
			}
		}

		//	The answer of a change: the revision and the id made, or the status code when refused (0: not reached)
		public async Task<(BoardChangeDto? Change, int Status)> AddCardAsync(Guid campaignId, SaveBoardCardDto dto) =>
			await SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{campaignId}/board/cards", dto));

		///	<summary>Changes the card (PUT api/campaigns/{campaignId}/board/cards/{id}).</summary>
		public async Task<(BoardChangeDto? Change, int Status)> UpdateCardAsync(Guid campaignId, Guid id, SaveBoardCardDto dto) =>
			await SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{campaignId}/board/cards/{id}", dto));

		///	<summary>Moves the card (PUT api/campaigns/{campaignId}/board/cards/{id}/position).</summary>
		public async Task<(BoardChangeDto? Change, int Status)> MoveCardAsync(Guid campaignId, Guid id, int x, int y) =>
			await SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{campaignId}/board/cards/{id}/position", new MoveBoardCardDto { X = x, Y = y }));

		///	<summary>Deletes the card (DELETE api/campaigns/{campaignId}/board/cards/{id}).</summary>
		public async Task<(BoardChangeDto? Change, int Status)> DeleteCardAsync(Guid campaignId, Guid id) =>
			await SendAsync(() => _http.DeleteAsync($"api/campaigns/{campaignId}/board/cards/{id}"));

		///	<summary>Adds the string (POST api/campaigns/{campaignId}/board/strings).</summary>
		public async Task<(BoardChangeDto? Change, int Status)> AddStringAsync(Guid campaignId, SaveBoardStringDto dto) =>
			await SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{campaignId}/board/strings", dto));

		///	<summary>Changes the string (PUT api/campaigns/{campaignId}/board/strings/{id}).</summary>
		public async Task<(BoardChangeDto? Change, int Status)> UpdateStringAsync(Guid campaignId, Guid id, SaveBoardStringDto dto) =>
			await SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{campaignId}/board/strings/{id}", dto));

		///	<summary>Deletes the string (DELETE api/campaigns/{campaignId}/board/strings/{id}).</summary>
		public async Task<(BoardChangeDto? Change, int Status)> DeleteStringAsync(Guid campaignId, Guid id) =>
			await SendAsync(() => _http.DeleteAsync($"api/campaigns/{campaignId}/board/strings/{id}"));

		private async Task<(BoardChangeDto? Change, int Status)> SendAsync(Func<Task<HttpResponseMessage>> send)
		{
			try
			{
				var response = await send();
				return response.IsSuccessStatusCode
					? (await response.Content.ReadFromJsonAsync<BoardChangeDto>(), (int)response.StatusCode)
					: (null, (int)response.StatusCode);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "A change of the board failed");
				return (null, 0);
			}
		}
	}
}
