using System.Net.Http.Json;
using System.Text.Json;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>The outcome of sending a file: the answer, or the reason the server gave (its title and detail).</summary>
	public sealed record TransferResult<T>(T? Value, string? Title, string? Detail);

	///	<summary>
	///	Characters and Homebrew to a JSON file and back (the files of another RealmForge too), and the account's own
	///	Homebrew with the languages of its texts.
	///	</summary>
	public class TransferDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<TransferDataService> _logger;

		public TransferDataService(HttpClient http, ILogger<TransferDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		///	<summary>Exports the character (GET api/characters/{id}/export).</summary>
		public Task<TransferResult<CharacterExportDto>> ExportCharacterAsync(Guid id) =>
			SendAsync<CharacterExportDto>(() => _http.GetAsync($"api/characters/{id}/export"), "export character");

		///	<summary>Imports the character (POST api/characters/import).</summary>
		public Task<TransferResult<CharacterDto>> ImportCharacterAsync(CharacterExportDto file) =>
			SendAsync<CharacterDto>(() => _http.PostAsJsonAsync("api/characters/import", file), "import character");

		///	<summary>The account's Homebrew in a language (GET api/content/mine).</summary>
		public Task<TransferResult<List<MyHomebrewDto>>> MineAsync(LanguageCode lang) =>
			SendAsync<List<MyHomebrewDto>>(() => _http.GetAsync($"api/content/mine?lang={(int)lang}"), "my homebrew");

		///	<summary>Exports the homebrew (POST api/content/export).</summary>
		public Task<TransferResult<HomebrewExportDto>> ExportHomebrewAsync(IEnumerable<HomebrewRefDto> entries, LanguageCode lang) =>
			SendAsync<HomebrewExportDto>(() => _http.PostAsJsonAsync($"api/content/export?lang={(int)lang}", new HomebrewExportRequestDto { Entries = entries.ToList() }), "export homebrew");

		//	preview: nothing is saved, the answer says what each entry would become
		public Task<TransferResult<List<HomebrewImportedDto>>> ImportHomebrewAsync(HomebrewExportDto file, LanguageCode lang, bool update = false, bool preview = false) =>
			SendAsync<List<HomebrewImportedDto>>(() => _http.PostAsJsonAsync($"api/content/import?lang={(int)lang}{(update ? "&update=true" : null)}{(preview ? "&preview=true" : null)}", file), "import homebrew");

		///	<summary>Copies an entry as new private Homebrew of the account (POST api/content/{kind}/{id}/fork).</summary>
		public Task<TransferResult<HomebrewImportedDto>> ForkAsync(string kind, Guid id, LanguageCode lang) =>
			SendAsync<HomebrewImportedDto>(() => _http.PostAsync($"api/content/{kind}/{id}/fork?lang={(int)lang}", null), "fork");

		// ----- The catalogue of the public Homebrew -----

		///	<summary>A page of the catalogue (GET api/showcase).</summary>
		public Task<TransferResult<ShowcasePageDto>> ShowcaseAsync(ShowcaseSort sort, string? kind, RulesetVersion? ruleset, string? text, int page, LanguageCode lang) =>
			SendAsync<ShowcasePageDto>(() => _http.GetAsync($"api/showcase?sort={(int)sort}&page={page}&lang={(int)lang}"
				+ (string.IsNullOrEmpty(kind) ? null : $"&kind={Uri.EscapeDataString(kind)}")
				+ (ruleset is { } edition ? $"&ruleset={(int)edition}" : null)
				+ (string.IsNullOrWhiteSpace(text) ? null : $"&q={Uri.EscapeDataString(text.Trim())}")), "showcase");

		///	<summary>The votes of an entry; no value when it is not public Homebrew (GET api/showcase/{id}).</summary>
		public Task<TransferResult<ShowcaseVoteDto>> VotesAsync(Guid id) =>
			SendAsync<ShowcaseVoteDto>(() => _http.GetAsync($"api/showcase/{id}"), "votes");

		///	<summary>Votes for an entry, or takes the vote back (PUT or DELETE api/showcase/{id}/vote).</summary>
		public Task<TransferResult<ShowcaseVoteDto>> VoteAsync(Guid id, bool on) =>
			SendAsync<ShowcaseVoteDto>(() => on ? _http.PutAsync($"api/showcase/{id}/vote", null) : _http.DeleteAsync($"api/showcase/{id}/vote"), "vote");

		// ----- Collections of Homebrew -----

		///	<summary>The account's collections (GET api/collections).</summary>
		public Task<TransferResult<List<ContentCollectionSummaryDto>>> MyCollectionsAsync() =>
			SendAsync<List<ContentCollectionSummaryDto>>(() => _http.GetAsync("api/collections"), "my collections");

		///	<summary>Saves the collection (PUT api/collections/{existing}).</summary>
		public Task<TransferResult<ContentCollectionSummaryDto>> SaveCollectionAsync(Guid? id, SaveContentCollectionDto dto) =>
			SendAsync<ContentCollectionSummaryDto>(() => id is { } existing ? _http.PutAsJsonAsync($"api/collections/{existing}", dto) : _http.PostAsJsonAsync("api/collections", dto), "save collection");

		///	<summary>Deletes the collection (DELETE api/collections/{id}).</summary>
		public Task<TransferResult<bool>> DeleteCollectionAsync(Guid id) =>
			SendAsync<bool>(() => _http.DeleteAsync($"api/collections/{id}"), "delete collection");

		///	<summary>A collection by its code (GET api/collections/link/{code}).</summary>
		public Task<TransferResult<ContentCollectionDto>> CollectionAsync(string code, LanguageCode lang) =>
			SendAsync<ContentCollectionDto>(() => _http.GetAsync($"api/collections/link/{Uri.EscapeDataString(code)}?lang={(int)lang}"), "collection");

		///	<summary>Adds every entry of a collection to the account's own (POST api/collections/link/{code}/collect).</summary>
		public Task<TransferResult<int>> CollectAllAsync(string code) =>
			SendAsync<int>(() => _http.PostAsync($"api/collections/link/{Uri.EscapeDataString(code)}/collect", null), "collect");

		///	<summary>The collections switched on in a campaign (GET api/campaigns/{campaignId}/collections).</summary>
		public Task<TransferResult<List<CampaignCollectionDto>>> CampaignCollectionsAsync(Guid campaignId) =>
			SendAsync<List<CampaignCollectionDto>>(() => _http.GetAsync($"api/campaigns/{campaignId}/collections"), "campaign collections");

		///	<summary>Switches on the collection (POST api/campaigns/{campaignId}/collections).</summary>
		public Task<TransferResult<CampaignCollectionAddedDto>> EnableCollectionAsync(Guid campaignId, string code, LanguageCode lang) =>
			SendAsync<CampaignCollectionAddedDto>(() => _http.PostAsJsonAsync($"api/campaigns/{campaignId}/collections?lang={(int)lang}", new EnableCollectionDto { Code = code }), "enable collection");

		///	<summary>
		///	Disables the collection (DELETE api/campaigns/{campaignId}/collections/{collectionId}).
		///	</summary>
		public Task<TransferResult<bool>> DisableCollectionAsync(Guid campaignId, Guid collectionId) =>
			SendAsync<bool>(() => _http.DeleteAsync($"api/campaigns/{campaignId}/collections/{collectionId}"), "disable collection");

		///	<summary>
		///	Whether a collection replaces the Base entries in the characters of a campaign (PUT
		///	api/campaigns/{campaignId}/collections/{collectionId}/replace).
		///	</summary>
		public Task<TransferResult<bool>> ReplaceBaseAsync(Guid campaignId, Guid collectionId, bool replace) =>
			SendAsync<bool>(() => _http.PutAsJsonAsync($"api/campaigns/{campaignId}/collections/{collectionId}/replace", new CollectionReplaceDto(replace)), "collection replaces base");

		//	One of the account's Homebrew entries to the bin (through the endpoint of its kind)
		public async Task<bool> DeleteHomebrewAsync(string kind, Guid id)
		{
			var route = kind switch
			{
				"species" => "species", "subspecies" => "subspecies", "class" => "classes", "subclass" => "subclasses",
				"background" => "backgrounds", "feat" => "feats", "spell" => "spells", "equipment" => "equipment",
				"monster" => "monsters", "magic-item" => "magic-items", "module" => "modules", "table" => "random-tables",
				_ => null
			};
			if (route is null)
			{
				return false;
			}
			try
			{
				return (await _http.DeleteAsync($"api/{route}/{id}")).IsSuccessStatusCode;
			}
			catch (Exception)
			{
				return false;
			}
		}

		//	The entry of the other edition (none: no answer)
		public async Task<ContentEquivalentDto?> EquivalentAsync(string kind, Guid id, LanguageCode lang)
		{
			try
			{
				var response = await _http.GetAsync($"api/content/{kind}/{id}/equivalent?lang={(int)lang}");
				return response.StatusCode == System.Net.HttpStatusCode.OK ? await response.Content.ReadFromJsonAsync<ContentEquivalentDto>() : null;
			}
			catch (Exception)
			{
				return null;
			}
		}

		//	The entry this one was cloned from (none: no answer)
		public async Task<TransferResult<ContentOriginDto>> OriginAsync(string kind, Guid id, LanguageCode lang)
		{
			try
			{
				var response = await _http.GetAsync($"api/content/{kind}/{id}/origin?lang={(int)lang}");
				return response.StatusCode == System.Net.HttpStatusCode.OK
					? new TransferResult<ContentOriginDto>(await response.Content.ReadFromJsonAsync<ContentOriginDto>(), null, null)
					: new TransferResult<ContentOriginDto>(default, null, null);
			}
			catch (Exception)
			{
				return new TransferResult<ContentOriginDto>(default, null, "network");
			}
		}

		private async Task<TransferResult<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> send, string what)
		{
			try
			{
				var response = await send();
				if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
				{
					//	Done, nothing to read (a true for the calls that only say so)
					return new TransferResult<T>(typeof(T) == typeof(bool) ? (T)(object)true : default, null, null);
				}
				if (response.IsSuccessStatusCode)
				{
					return new TransferResult<T>(await response.Content.ReadFromJsonAsync<T>(), null, null);
				}
				string? title = null, detail = null;
				try
				{
					var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
					title = problem.TryGetProperty("title", out var t) ? t.GetString() : null;
					detail = problem.TryGetProperty("detail", out var d) ? d.GetString() : null;
				}
				catch (Exception)
				{
				}
				return new TransferResult<T>(default, title ?? $"HTTP {(int)response.StatusCode}", detail);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Transfer {What} failed", what);
				return new TransferResult<T>(default, null, "network");
			}
		}
	}
}
