using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Client for /api/characters: the rules context of an edition (kept for a few minutes), the characters of the
	///	signed-in user, creation, rules updates (edit, level up), sheet state and deletion.
	///	</summary>
	public class CharacterDataService
	{
		private static readonly TimeSpan ContextLifetime = TimeSpan.FromMinutes(5);

		private readonly HttpClient _http;
		private readonly ILogger<CharacterDataService> _logger;
		private readonly IJSRuntime _js;
		private static readonly JsonSerializerOptions PendingJson = new(JsonSerializerDefaults.Web);
		private readonly Dictionary<(RulesetVersion, LanguageCode, Guid?), (DateTime Loaded, Task<CharacterContextDto?> Load)> _contexts = new();

		public CharacterDataService(HttpClient http, ILogger<CharacterDataService> logger, IJSRuntime js)
		{
			_http = http;
			_logger = logger;
			_js = js;
		}

		// ----- Offline: the sheet kept on the device until the server can take it -----

		//	The last save of a sheet could not reach the server: it waits on this device
		public bool SavedOffline { get; private set; }

		private static string PendingKey(Guid id) => $"rf-sheet-pending-{id:N}";

		private async Task<CharacterSheetState?> PendingAsync(Guid id)
		{
			try
			{
				var json = await _js.InvokeAsync<string?>("localStorage.getItem", PendingKey(id));
				return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<CharacterSheetState>(json, PendingJson);
			}
			catch (Exception)
			{
				return null;
			}
		}

		private async Task SetPendingAsync(Guid id, CharacterSheetState? sheet)
		{
			try
			{
				if (sheet is null)
				{
					await _js.InvokeVoidAsync("localStorage.removeItem", PendingKey(id));
				}
				else
				{
					await _js.InvokeVoidAsync("localStorage.setItem", PendingKey(id), JsonSerializer.Serialize(sheet, PendingJson));
				}
			}
			catch (Exception)
			{
				//	No storage (a private window): the sheet stays in the page only
			}
		}

		//	Something changed what the user can use (an entry shared or collected): the next context is loaded again
		public void InvalidateContexts() => _contexts.Clear();

		//	campaign: a new character made for one of the account's campaigns (its Homebrew may take the place of Base entries)
		public Task<CharacterContextDto?> GetContextAsync(RulesetVersion ruleset, LanguageCode language, bool refresh = false, Guid? campaign = null)
		{
			var key = (ruleset, language, campaign);
			if (!refresh && _contexts.TryGetValue(key, out var cached) && DateTime.UtcNow - cached.Loaded < ContextLifetime
				&& (!cached.Load.IsCompleted || cached.Load.Result is not null))
			{
				return cached.Load;
			}

			var load = FetchContextAsync(ruleset, language, campaign);
			_contexts[key] = (DateTime.UtcNow, load);
			return load;
		}

		private async Task<CharacterContextDto?> FetchContextAsync(RulesetVersion ruleset, LanguageCode language, Guid? campaign)
		{
			try
			{
				return await _http.GetFromJsonAsync<CharacterContextDto>($"api/characters/context?ruleset={(int)ruleset}&lang={(int)language}"
					+ (campaign is { } c ? $"&campaign={c}" : string.Empty));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the character rules for {Ruleset}", ruleset);
				return null;
			}
		}

		//	Rules of a character shared with the account: the compendium its owner sees (not cached)
		//	campaign: one its owner picks while editing it, whose Homebrew joins that of the campaigns it is in
		public async Task<CharacterContextDto?> GetCharacterContextAsync(Guid characterId, RulesetVersion ruleset, LanguageCode language, Guid? campaign = null)
		{
			try
			{
				return await _http.GetFromJsonAsync<CharacterContextDto>($"api/characters/context?ruleset={(int)ruleset}&lang={(int)language}&character={characterId}"
					+ (campaign is { } c ? $"&campaign={c}" : string.Empty));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the rules of shared character {CharacterId}", characterId);
				return null;
			}
		}

		///	<summary>Reads the shared characters (GET api/characters/shared).</summary>
		public async Task<List<SharedCharacterDto>?> GetSharedCharactersAsync(LanguageCode language)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<SharedCharacterDto>>($"api/characters/shared?lang={(int)language}") ?? new List<SharedCharacterDto>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load the characters shared with me");
				return null;
			}
		}

		///	<summary>Reads the character shares (api/characters/{id}/shares).</summary>
		public Task<List<ShareUserDto>?> GetCharacterSharesAsync(Guid id) => ShareRequests.GetUsersAsync(_http, $"api/characters/{id}/shares", _logger);

		///	<summary>Shares the character (api/characters/{id}/shares).</summary>
		public Task<ShareResult> ShareCharacterAsync(Guid id, string email) => ShareRequests.AddAsync(_http, $"api/characters/{id}/shares", email, _logger);

		///	<summary>Stops sharing a character with an account (DELETE api/characters/{id}/shares/{userId}).</summary>
		public Task<bool> UnshareCharacterAsync(Guid id, string userId) => ShareRequests.RemoveAsync(_http, $"api/characters/{id}/shares/{Uri.EscapeDataString(userId)}", _logger);

		///	<summary>Reads the characters (GET api/characters).</summary>
		public async Task<List<CharacterSummaryDto>?> GetCharactersAsync(LanguageCode language)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<CharacterSummaryDto>>($"api/characters?lang={(int)language}") ?? new List<CharacterSummaryDto>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load characters for language {Language}", language);
				return null;
			}
		}

		///	<summary>Reads the character (GET api/characters/{id}).</summary>
		public async Task<CharacterDto?> GetCharacterAsync(Guid id)
		{
			try
			{
				var character = await _http.GetFromJsonAsync<CharacterDto>($"api/characters/{id}");

				//	A sheet saved on this device while offline: sent now, or shown over the copy read (the cached one offline)
				if (character is not null && !character.ReadOnly && await PendingAsync(id) is { } pending)
				{
					var sent = await SaveSheetAsync(id, pending);
					character = sent is not null ? await _http.GetFromJsonAsync<CharacterDto>($"api/characters/{id}") ?? character : character with { Sheet = pending };
				}
				return character;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to load character {CharacterId}", id);
				return null;
			}
		}

		///	<summary>
		///	Creates (id null) or updates a character. Returns it, or the API message explaining why it was refused.
		///	</summary>
		public async Task<(CharacterDto? Character, string? Error)> SaveCharacterAsync(Guid? id, SaveCharacterDto dto)
		{
			try
			{
				var response = id is { } existing
					? await _http.PutAsJsonAsync($"api/characters/{existing}", dto)
					: await _http.PostAsJsonAsync("api/characters", dto);
				if (response.IsSuccessStatusCode)
				{
					return (await response.Content.ReadFromJsonAsync<CharacterDto>(), null);
				}

				return (null, await ApiProblem.TitleAsync(response) ?? response.ReasonPhrase ?? response.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error saving character");
				return (null, ex.Message);
			}
		}

		//	A character read from the PDF of another site (D&D Beyond), for the wizard: nothing is saved
		public async Task<(RealmForge.Shared.Characters.Import.CharacterImportResult? Result, System.Net.HttpStatusCode? Status, string? Error)> ImportPdfAsync(Stream file, string fileName, LanguageCode lang)
		{
			try
			{
				var form = new MultipartFormDataContent();
				var content = new StreamContent(file);
				content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
				form.Add(content, "file", fileName);
				var response = await _http.PostAsync($"api/characters/import/pdf?lang={(int)lang}", form);
				if (response.IsSuccessStatusCode)
				{
					return (await response.Content.ReadFromJsonAsync<RealmForge.Shared.Characters.Import.CharacterImportResult>(), null, null);
				}
				return (null, response.StatusCode, await ApiProblem.TitleAsync(response));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error importing a character PDF");
				return (null, null, ex.Message);
			}
		}

		//	Hit points and conditions of the sheet (null when they cannot be read)
		public async Task<SheetVitalsDto?> GetVitalsAsync(Guid id)
		{
			try
			{
				return await _http.GetFromJsonAsync<SheetVitalsDto>($"api/characters/{id}/vitals");
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Failed to read the hit points of character {CharacterId}", id);
				return null;
			}
		}

		///	<summary>Saves the sheet (PUT api/characters/{id}/sheet).</summary>
		public async Task<CharacterSavedDto?> SaveSheetAsync(Guid id, CharacterSheetState sheet)
		{
			try
			{
				var response = await _http.PutAsJsonAsync($"api/characters/{id}/sheet", sheet);
				SavedOffline = false;
				if (response.IsSuccessStatusCode)
				{
					await SetPendingAsync(id, null);
					return await response.Content.ReadFromJsonAsync<CharacterSavedDto>();
				}
				return null;
			}
			catch (HttpRequestException ex)
			{
				//	No network: kept on the device, sent at the next save or opening
				_logger.LogWarning(ex, "The sheet of character {CharacterId} waits on the device", id);
				await SetPendingAsync(id, sheet);
				SavedOffline = true;
				return null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to save the sheet of character {CharacterId}", id);
				return null;
			}
		}

		//	Null: not identified (not at that table any more, or no network)
		public async Task<SheetVitalsDto?> IdentifyItemAsync(Guid id, Guid entryId, LanguageCode lang)
		{
			try
			{
				var response = await _http.PostAsync($"api/characters/{id}/inventory/{entryId}/identify?lang={(int)lang}", null);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<SheetVitalsDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to identify an item of character {CharacterId}", id);
				return null;
			}
		}

		///	<summary>Deletes the character (DELETE api/characters/{id}).</summary>
		public async Task<bool> DeleteCharacterAsync(Guid id)
		{
			try
			{
				var response = await _http.DeleteAsync($"api/characters/{id}");
				return response.IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to delete character {CharacterId}", id);
				return false;
			}
		}
	}
}
