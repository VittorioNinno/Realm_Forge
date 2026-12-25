using System.Net.Http.Json;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Client for the ready-made heroes: the ones of an edition for the wizard, and the admins' list, check, change and
	///	reset.
	///	</summary>
	public class HeroDataService
	{
		private readonly HttpClient _http;

		public HeroDataService(HttpClient http)
		{
			_http = http;
		}

		///	<summary>The ready-made heroes of an edition in a language (GET api/heroes); empty on failure.</summary>
		public async Task<List<HeroDto>> ListAsync(RulesetVersion ruleset, LanguageCode lang)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<HeroDto>>($"api/heroes?ruleset={(int)ruleset}&lang={(int)lang}") ?? new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		///	<summary>The ready-made heroes for the admins (GET api/admin/heroes).</summary>
		public async Task<List<AdminHeroDto>?> AdminListAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<List<AdminHeroDto>>("api/admin/heroes");
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>Checks a ready-made hero before saving it (GET api/admin/heroes/check).</summary>
		public async Task<List<HeroCheckDto>> CheckAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<List<HeroCheckDto>>("api/admin/heroes/check") ?? new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		//	The hero saved, or the reason it was not
		public async Task<(AdminHeroDto? Hero, string? Error)> SaveAsync(Guid id, SaveHeroDto dto) =>
			await SendAsync(() => _http.PutAsJsonAsync($"api/admin/heroes/{id}", dto));

		///	<summary>Brings a ready-made hero back to the one the code ships (POST api/admin/heroes/{id}/reset).</summary>
		public async Task<(AdminHeroDto? Hero, string? Error)> ResetAsync(Guid id, string confirm) =>
			await SendAsync(() => _http.PostAsJsonAsync($"api/admin/heroes/{id}/reset", new SaveHeroDto { Confirm = confirm }));

		private static async Task<(AdminHeroDto?, string?)> SendAsync(Func<Task<HttpResponseMessage>> send)
		{
			try
			{
				var response = await send();
				if (response.IsSuccessStatusCode)
				{
					return (await response.Content.ReadFromJsonAsync<AdminHeroDto>(), null);
				}
				return (null, await ApiProblem.TitleAsync(response) ?? response.ReasonPhrase);
			}
			catch (Exception e)
			{
				return (null, e.Message);
			}
		}
	}
}
