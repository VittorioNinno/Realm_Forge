using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	The achievements of the account (/api/account/achievements): the list of the profile, the ones earned and not told
	///	yet, and the person's own clock sent once per visit (for the achievements made at night).
	///	</summary>
	public sealed class AchievementDataService
	{
		private readonly HttpClient _http;
		private readonly IJSRuntime _js;
		private readonly AuthenticationStateProvider _auth;
		private static bool clockSent;

		public AchievementDataService(HttpClient http, IJSRuntime js, AuthenticationStateProvider auth)
		{
			_http = http;
			_js = js;
			_auth = auth;
		}

		///	<summary>An achievement was earned and told: the pages that show the dice read them again.</summary>
		public static event Action? Earned;

		private async Task<bool> SignedInAsync() => (await _auth.GetAuthenticationStateAsync()).User.Identity?.IsAuthenticated == true;

		///	<summary>Reads the achievements (GET api/account/achievements).</summary>
		public async Task<List<AchievementDto>?> GetAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<List<AchievementDto>>("api/account/achievements");
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>Earned and not told yet (nothing for a visitor, or when the server cannot be reached).</summary>
		public async Task<List<AchievementDto>> NewsAsync()
		{
			try
			{
				if (!await SignedInAsync())
				{
					return new();
				}
				await SendClockAsync();
				var response = await _http.GetAsync("api/account/achievements/news");
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<List<AchievementDto>>() ?? new() : new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		///	<summary>Marks as seen (POST api/account/achievements/seen).</summary>
		public async Task SeenAsync(IEnumerable<string> keys)
		{
			try
			{
				await _http.PostAsJsonAsync("api/account/achievements/seen", new AchievementsSeenDto { Keys = keys.ToList() });
				Earned?.Invoke();
			}
			catch (Exception)
			{
			}
		}

		///	<summary>The frame for the tokens was picked: whatever shows it reads it again.</summary>
		public static event Action? FrameChanged;

		///	<summary>The trophies of each campaign the person is in (null when the server cannot be reached).</summary>
		public async Task<List<CampaignTrophyDto>?> GetCampaignTrophiesAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<List<CampaignTrophyDto>>("api/account/campaign-trophies");
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>Campaign trophies earned and not told yet.</summary>
		public async Task<List<CampaignTrophyDto>> CampaignNewsAsync()
		{
			try
			{
				if (!await SignedInAsync())
				{
					return new();
				}
				var response = await _http.GetAsync("api/account/campaign-trophies/news");
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<List<CampaignTrophyDto>>() ?? new() : new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		///	<summary>
		///	Marks the campaign trophies the account has been told about as seen (POST api/account/campaign-
		///	trophies/seen).
		///	</summary>
		public async Task CampaignSeenAsync(IEnumerable<CampaignTrophyDto> told)
		{
			try
			{
				await _http.PostAsJsonAsync("api/account/campaign-trophies/seen", new CampaignTrophiesSeenDto { Trophies = told.Select(t => new CampaignTrophySeenKey(t.CampaignId, t.Key)).ToList() });
				Earned?.Invoke();
			}
			catch (Exception)
			{
			}
		}

		///	<summary>Reads the token frames of the account (GET api/account/token-frame).</summary>
		public async Task<TokenFramesDto?> GetFramesAsync()
		{
			try
			{
				return await _http.GetFromJsonAsync<TokenFramesDto>("api/account/token-frame");
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>Picks a frame (null: none); false when the server refuses it (not unlocked).</summary>
		public async Task<bool> PickFrameAsync(string? frame)
		{
			try
			{
				var response = await _http.PutAsJsonAsync("api/account/token-frame", new TokenFrameChoiceDto { Frame = frame });
				if (response.IsSuccessStatusCode)
				{
					FrameChanged?.Invoke();
				}
				return response.IsSuccessStatusCode;
			}
			catch (Exception)
			{
				return false;
			}
		}

		private async Task SendClockAsync()
		{
			if (clockSent)
			{
				return;
			}
			var zone = await _js.InvokeAsync<string>("rfClock.zone");
			if (!string.IsNullOrEmpty(zone))
			{
				var response = await _http.PutAsJsonAsync("api/account/timezone", new TimeZoneDto { TimeZone = zone });
				clockSent = true;
			}
		}
	}
}
