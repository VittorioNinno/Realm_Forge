using System.Net.Http.Json;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Client for the Lorebinder documents of a campaign: the list, a new one, whether the players read it, removal. The
	///	documents themselves are edited by the Lorebinder page (/lorebinder/), which talks to the API on its own.
	///	</summary>
	public class LoreDataService
	{
		private readonly HttpClient _http;

		public LoreDataService(HttpClient http)
		{
			_http = http;
		}

		//	The Lorebinder page of a document (a page of its own, outside the app's routes)
		public static string EditorUrl(Guid id) => $"lorebinder/index.html?doc={id}";

		///	<summary>The Lorebinder documents of a campaign (GET api/lore).</summary>
		public async Task<List<LoreBookDto>?> ListAsync(Guid campaignId)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<LoreBookDto>>($"api/lore?campaignId={campaignId}");
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>Creates the lore (POST api/lore).</summary>
		public async Task<(LoreBookDto? Book, string? Error)> CreateAsync(Guid campaignId, string title)
		{
			try
			{
				var response = await _http.PostAsJsonAsync("api/lore", new CreateLoreBookDto(title, null, campaignId));
				if (response.IsSuccessStatusCode)
				{
					return (await response.Content.ReadFromJsonAsync<LoreBookDto>(), null);
				}
				return (null, await ApiProblem.TitleAsync(response) ?? response.ReasonPhrase);
			}
			catch (Exception e)
			{
				return (null, e.Message);
			}
		}

		///	<summary>Sets whether a Lorebinder document is shared with the campaign (PUT api/lore/{id}/settings).</summary>
		public async Task<bool> SetSharedAsync(Guid id, bool shared)
		{
			try
			{
				return (await _http.PutAsJsonAsync($"api/lore/{id}/settings", new LoreBookSettingsDto(null, shared))).IsSuccessStatusCode;
			}
			catch (Exception)
			{
				return false;
			}
		}

		///	<summary>Deletes the lore (DELETE api/lore/{id}).</summary>
		public async Task<bool> DeleteAsync(Guid id)
		{
			try
			{
				return (await _http.DeleteAsync($"api/lore/{id}")).IsSuccessStatusCode;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
