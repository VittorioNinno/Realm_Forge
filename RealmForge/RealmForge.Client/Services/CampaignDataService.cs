using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Outcome of a campaign request: the status code when it failed (null: network error).
	///	</summary>
	public sealed record CampaignResult(bool Ok, HttpStatusCode? Status = null);

	///	<summary>
	///	Client for /api/campaigns: campaigns, invitations (e-mail and link), members and roles, characters, shared content.
	///	</summary>
	public class CampaignDataService
	{
		private readonly HttpClient _http;
		private readonly ILogger<CampaignDataService> _logger;

		public CampaignDataService(HttpClient http, ILogger<CampaignDataService> logger)
		{
			_http = http;
			_logger = logger;
		}

		private async Task<T?> GetAsync<T>(string url) where T : class
		{
			try
			{
				return await _http.GetFromJsonAsync<T>(url);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Campaign request {Url} failed", url);
				return null;
			}
		}

		private async Task<CampaignResult> SendAsync(Func<Task<HttpResponseMessage>> send, string what)
		{
			try
			{
				var response = await send();
				return new CampaignResult(response.IsSuccessStatusCode, response.IsSuccessStatusCode ? null : response.StatusCode);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Campaign request {What} failed", what);
				return new CampaignResult(false);
			}
		}

		///	<summary>Reads the campaigns (GET api/campaigns).</summary>
		public Task<List<CampaignSummaryDto>?> GetCampaignsAsync() => GetAsync<List<CampaignSummaryDto>>("api/campaigns");

		//	The devices linked as table screens (masters), and where a link leads (any device)
		public Task<List<TableScreenLinkDto>?> GetScreensAsync(Guid id) => GetAsync<List<TableScreenLinkDto>>($"api/campaigns/{id}/screens");

		///	<summary>Creates the screen (POST api/campaigns/{id}/screens).</summary>
		public async Task<TableScreenLinkDto?> CreateScreenAsync(Guid id)
		{
			try
			{
				var response = await _http.PostAsync($"api/campaigns/{id}/screens", null);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<TableScreenLinkDto>() : null;
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>Revokes the screen (DELETE api/campaigns/{id}/screens/{linkId}).</summary>
		public async Task<bool> RevokeScreenAsync(Guid id, Guid linkId)
		{
			try
			{
				return (await _http.DeleteAsync($"api/campaigns/{id}/screens/{linkId}")).IsSuccessStatusCode;
			}
			catch (Exception)
			{
				return false;
			}
		}

		///	<summary>Reads the screen target (GET api/screens/{key}).</summary>
		public Task<TableScreenTargetDto?> GetScreenTargetAsync(string key) => GetAsync<TableScreenTargetDto>($"api/screens/{Uri.EscapeDataString(key)}");

		///	<summary>Reads the invitations (GET api/campaigns/invitations).</summary>
		public Task<List<CampaignInvitationDto>?> GetInvitationsAsync() => GetAsync<List<CampaignInvitationDto>>("api/campaigns/invitations");

		///	<summary>Reads the campaign (GET api/campaigns/{id}).</summary>
		public Task<CampaignDetailDto?> GetCampaignAsync(Guid id, LanguageCode lang) => GetAsync<CampaignDetailDto>($"api/campaigns/{id}?lang={(int)lang}");

		///	<summary>Reads the account's Homebrew that could be shared with the campaign (GET api/campaigns/{id}/shareable).</summary>
		public Task<List<ShareableEntryDto>?> GetShareableAsync(Guid id, LanguageCode lang) => GetAsync<List<ShareableEntryDto>>($"api/campaigns/{id}/shareable?lang={(int)lang}");

		///	<summary>Reads the join preview (GET api/campaigns/join/{code}).</summary>
		public Task<CampaignJoinPreviewDto?> GetJoinPreviewAsync(string code) => GetAsync<CampaignJoinPreviewDto>($"api/campaigns/join/{Uri.EscapeDataString(code)}");

		///	<summary>Creates a campaign (POST api/campaigns).</summary>
		public async Task<(CampaignDetailDto? Campaign, HttpStatusCode? Status)> CreateAsync(SaveCampaignDto dto, LanguageCode lang)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns?lang={(int)lang}", dto);
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<CampaignDetailDto>(), null) : (null, response.StatusCode);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Creating a campaign failed");
				return (null, null);
			}
		}

		///	<summary>Changes the campaign (PUT api/campaigns/{id}).</summary>
		public Task<CampaignResult> UpdateAsync(Guid id, SaveCampaignDto dto) => SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}", dto), "update");

		///	<summary>Deletes the campaign (DELETE api/campaigns/{id}).</summary>
		public Task<CampaignResult> DeleteAsync(Guid id) => SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}"), "delete");

		///	<summary>Invites an account to the campaign (POST api/campaigns/{id}/invites).</summary>
		public Task<CampaignResult> InviteAsync(Guid id, string email, CampaignRole role) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/invites", new CampaignInviteRequestDto { Email = email.Trim(), Role = role }), "invite");

		///	<summary>Accepts an invitation (POST api/campaigns/invitations/{inviteId}/accept).</summary>
		public Task<CampaignResult> AcceptAsync(Guid inviteId) => SendAsync(() => _http.PostAsync($"api/campaigns/invitations/{inviteId}/accept", null), "accept");

		///	<summary>Deletes the invite (DELETE api/campaigns/invitations/{inviteId}).</summary>
		public Task<CampaignResult> DeleteInviteAsync(Guid inviteId) => SendAsync(() => _http.DeleteAsync($"api/campaigns/invitations/{inviteId}"), "decline");

		///	<summary>Makes a new invite link (POST api/campaigns/{id}/invite-code).</summary>
		public Task<CampaignResult> NewInviteCodeAsync(Guid id) => SendAsync(() => _http.PostAsync($"api/campaigns/{id}/invite-code", null), "invite code");

		///	<summary>Disables the invite code (DELETE api/campaigns/{id}/invite-code).</summary>
		public Task<CampaignResult> DisableInviteCodeAsync(Guid id) => SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/invite-code"), "disable code");

		///	<summary>Joins a campaign by its invite code (POST api/campaigns/join).</summary>
		public async Task<Guid?> JoinAsync(string code)
		{
			try
			{
				var response = await _http.PostAsJsonAsync("api/campaigns/join", new CampaignJoinRequestDto { Code = code });
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<Guid>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Joining a campaign failed");
				return null;
			}
		}

		///	<summary>Changes the role (PUT api/campaigns/{id}/members/{userId}).</summary>
		public Task<CampaignResult> ChangeRoleAsync(Guid id, string userId, CampaignRole role) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/members/{Uri.EscapeDataString(userId)}", new CampaignRoleRequestDto { Role = role }), "role");

		///	<summary>Removes the member (DELETE api/campaigns/{id}/members/{userId}).</summary>
		public Task<CampaignResult> RemoveMemberAsync(Guid id, string userId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/members/{Uri.EscapeDataString(userId)}"), "remove member");

		///	<summary>
		///	Brings a character to the table. When it does not meet the campaign's requirements, Check lists the reasons.
		///	</summary>
		public async Task<(CampaignResult Result, CampaignCharacterCheckDto? Check)> AddCharacterAsync(Guid id, Guid characterId, LanguageCode lang)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/characters?lang={(int)lang}", new CampaignCharacterRequestDto { CharacterId = characterId });
				if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
				{
					return (new CampaignResult(false, response.StatusCode), await response.Content.ReadFromJsonAsync<CampaignCharacterCheckDto>());
				}
				return (new CampaignResult(response.IsSuccessStatusCode, response.IsSuccessStatusCode ? null : response.StatusCode), null);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Bringing a character failed");
				return (new CampaignResult(false), null);
			}
		}

		///	<summary>Reads the handouts (GET api/campaigns/{id}/handouts).</summary>
		public Task<List<CampaignHandoutDto>?> GetHandoutsAsync(Guid id, LanguageCode lang) =>
			GetAsync<List<CampaignHandoutDto>>($"api/campaigns/{id}/handouts?lang={(int)lang}");

		///	<summary>Reads the handout (GET api/campaigns/{id}/handouts/{handoutId}).</summary>
		public Task<CampaignHandoutDto?> GetHandoutAsync(Guid id, Guid handoutId, LanguageCode lang) =>
			GetAsync<CampaignHandoutDto>($"api/campaigns/{id}/handouts/{handoutId}?lang={(int)lang}");

		///	<summary>Adds the handout (POST api/campaigns/{id}/handouts).</summary>
		public Task<(CampaignHandoutDto? Value, string? Error)> AddHandoutAsync(Guid id, SaveCampaignHandoutDto dto, LanguageCode lang) =>
			TableAsync<CampaignHandoutDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/handouts?lang={(int)lang}", dto), "add handout");

		///	<summary>Reads the puzzle doors (GET api/campaigns/{id}/handouts/doors).</summary>
		public Task<List<PuzzleDoorDto>?> GetPuzzleDoorsAsync(Guid id) => GetAsync<List<PuzzleDoorDto>>($"api/campaigns/{id}/handouts/doors");

		///	<summary>Answers the puzzle (POST api/campaigns/{id}/handouts/{handoutId}/solve).</summary>
		public Task<(PuzzleResultDto? Value, string? Error)> SolvePuzzleAsync(Guid id, Guid handoutId, string answer) =>
			TableAsync<PuzzleResultDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/handouts/{handoutId}/solve", new SolvePuzzleDto { Answer = answer }), "solve puzzle");

		///	<summary>Changes the handout (PUT api/campaigns/{id}/handouts/{handoutId}).</summary>
		public Task<CampaignResult> UpdateHandoutAsync(Guid id, Guid handoutId, SaveCampaignHandoutDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/handouts/{handoutId}", dto), "update handout");

		///	<summary>Deletes the handout (DELETE api/campaigns/{id}/handouts/{handoutId}).</summary>
		public Task<CampaignResult> DeleteHandoutAsync(Guid id, Guid handoutId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/handouts/{handoutId}"), "delete handout");

		///	<summary>Reveals or hides a handout (POST api/campaigns/{id}/handouts/{handoutId}/reveal or /hide).</summary>
		public Task<CampaignResult> RevealHandoutAsync(Guid id, Guid handoutId, bool reveal) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/handouts/{handoutId}/{(reveal ? "reveal" : "hide")}", null), "reveal handout");

		///	<summary>Shows the scene (POST api/campaigns/{id}/handouts/{handoutId}/scene).</summary>
		public Task<CampaignResult> ShowSceneAsync(Guid id, Guid handoutId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/handouts/{handoutId}/scene", null), "show scene");

		///	<summary>Ends the scene (DELETE api/campaigns/{id}/handouts/scene).</summary>
		public Task<CampaignResult> EndSceneAsync(Guid id) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/handouts/scene"), "end scene");

		// ----- Scenes ready to start -----

		///	<summary>The scenes of the masters (GET api/campaigns/{id}/scenes).</summary>
		public Task<List<CampaignSceneDto>?> GetScenesAsync(Guid id) => GetAsync<List<CampaignSceneDto>>($"api/campaigns/{id}/scenes");

		///	<summary>Writes a scene, new or already there (PUT api/campaigns/{id}/scenes/{sceneId}).</summary>
		public Task<CampaignResult> SaveSceneAsync(Guid id, CampaignSceneDto scene) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/scenes/{scene.Id}", scene), "save scene");

		///	<summary>Moves a scene one place (POST api/campaigns/{id}/scenes/{sceneId}/move).</summary>
		public Task<CampaignResult> MoveSceneAsync(Guid id, Guid sceneId, bool up) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/scenes/{sceneId}/move?up={(up ? "true" : "false")}", null), "move scene");

		///	<summary>Takes a scene away (DELETE api/campaigns/{id}/scenes/{sceneId}).</summary>
		public Task<CampaignResult> DeleteSceneAsync(Guid id, Guid sceneId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/scenes/{sceneId}"), "delete scene");

		///	<summary>Starts a scene: everything it sets goes on the table, in order. The steps that did not work (something deleted since).</summary>
		public async Task<List<SceneStep>> StartSceneAsync(Guid id, CampaignSceneDto scene)
		{
			var failed = new List<SceneStep>();
			foreach (var step in CampaignScenes.Steps(scene))
			{
				var result = step switch
				{
					SceneStep.ClearHandout => await EndSceneAsync(id),
					SceneStep.Map => await DisplayMapAsync(id, scene.MapId!.Value),
					SceneStep.Handout => await RevealHandoutAsync(id, scene.HandoutId!.Value, true),
					SceneStep.FullHandout => await ShowSceneAsync(id, scene.HandoutId!.Value),
					SceneStep.Encounter => await StartCombatAsync(id, scene.MapId!.Value, scene.EncounterId!.Value),
					_ => await PlaySoundSceneAsync(id, scene.SoundSceneId!.Value)
				};
				if (!result.Ok && step != SceneStep.ClearHandout)
				{
					failed.Add(step);
				}
			}
			return failed;
		}

		///	<summary>Reads the sounds (GET api/campaigns/{id}/sounds).</summary>
		public Task<CampaignSoundboardDto?> GetSoundsAsync(Guid id) => GetAsync<CampaignSoundboardDto>($"api/campaigns/{id}/sounds");

		///	<summary>Adds the sound (POST api/campaigns/{id}/sounds).</summary>
		public Task<(CampaignSoundDto? Value, string? Error)> AddSoundAsync(Guid id, SaveCampaignSoundDto dto) =>
			TableAsync<CampaignSoundDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/sounds", dto), "add sound");

		//	The address a browser plays a sound from: its link, or the API's for an uploaded file
		public string? SoundUrl(string? url) =>
			SoundFiles.FileId(url) is { } fileId ? new Uri(_http.BaseAddress!, $"api/sound-files/{fileId}").ToString() : url;

		//	A text read aloud to the whole table: started, its audio piece by piece, stopped for everyone. The error is
		//	"no-map" when the players are shown no map
		public Task<(ReadingStartedDto? Value, string? Error)> StartReadingAsync(Guid id, StartReadingDto dto) =>
			TableAsync<ReadingStartedDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/readings", dto), "start reading");

		///	<summary>Sends a piece of the audio of a reading.</summary>
		public Task<(ReadingStartedDto? Value, string? Error)> SendReadingAudioAsync(Guid id, Guid reading, int piece, byte[] audio) =>
			TableAsync<ReadingStartedDto>(() =>
			{
				var content = new ByteArrayContent(audio);
				content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/mpeg");
				return _http.PutAsync($"api/campaigns/{id}/maps/readings/{reading}/audio/{piece}", content);
			}, "reading audio");

		///	<summary>Stops a reading for everyone.</summary>
		public Task<(bool Value, string? Error)> StopReadingAsync(Guid id, Guid reading) =>
			TableAsync<bool>(() => _http.DeleteAsync($"api/campaigns/{id}/maps/readings/{reading}"), "stop reading");

		///	<summary>The words of a reading, or null when it is over.</summary>
		public async Task<string?> GetReadingTextAsync(Guid id, Guid reading) =>
			(await TableAsync<ReadingTextDto>(() => _http.GetAsync($"api/campaigns/{id}/maps/readings/{reading}"), "reading text")).Value?.Text;

		///	<summary>A piece of the audio of a reading: its bytes, or whether to ask again because it is still being made.</summary>
		public async Task<(byte[]? Audio, bool Wait)> GetReadingAudioAsync(Guid id, Guid reading, int piece, CancellationToken token)
		{
			try
			{
				using var response = await _http.GetAsync($"api/campaigns/{id}/maps/readings/{reading}/audio/{piece}", token);
				return response.StatusCode == HttpStatusCode.Accepted ? (null, true)
					: response.StatusCode == HttpStatusCode.OK ? (await response.Content.ReadAsByteArrayAsync(token), false) : (null, false);
			}
			catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
			{
				return (null, !token.IsCancellationRequested);
			}
		}

		//	A sound from an audio file of this device (already checked: type and size)
		public Task<(CampaignSoundDto? Value, string? Error)> UploadSoundAsync(Guid id, Stream file, string fileName, string contentType, string name, bool effect, int volume) =>
			TableAsync<CampaignSoundDto>(() =>
			{
				var form = new MultipartFormDataContent();
				var content = new StreamContent(file);
				content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);
				form.Add(content, "file", fileName);
				form.Add(new StringContent(name), "name");
				form.Add(new StringContent(effect ? "true" : "false"), "effect");
				form.Add(new StringContent(volume.ToString(System.Globalization.CultureInfo.InvariantCulture)), "volume");
				return _http.PostAsync($"api/campaigns/{id}/sounds/file", form);
			}, "upload sound");

		///	<summary>Changes the sound (PUT api/campaigns/{id}/sounds/{soundId}).</summary>
		public Task<CampaignResult> UpdateSoundAsync(Guid id, Guid soundId, SaveCampaignSoundDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/sounds/{soundId}", dto), "update sound");

		///	<summary>Deletes the sound (DELETE api/campaigns/{id}/sounds/{soundId}).</summary>
		public Task<CampaignResult> DeleteSoundAsync(Guid id, Guid soundId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/sounds/{soundId}"), "delete sound");

		///	<summary>Plays the sound (POST api/campaigns/{id}/sounds/{soundId}/play).</summary>
		public Task<CampaignResult> PlaySoundAsync(Guid id, Guid soundId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/sounds/{soundId}/play", null), "play sound");

		///	<summary>Adds the sound scene (POST api/campaigns/{id}/sounds/scenes).</summary>
		public Task<(SoundSceneDto? Value, string? Error)> AddSoundSceneAsync(Guid id, SaveSoundSceneDto dto) =>
			TableAsync<SoundSceneDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/sounds/scenes", dto), "add sound scene");

		///	<summary>Plays the sound scene (POST api/campaigns/{id}/sounds/scenes/{sceneId}/play).</summary>
		public Task<CampaignResult> PlaySoundSceneAsync(Guid id, Guid sceneId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/sounds/scenes/{sceneId}/play", null), "play sound scene");

		///	<summary>Deletes the sound scene (DELETE api/campaigns/{id}/sounds/scenes/{sceneId}).</summary>
		public Task<CampaignResult> DeleteSoundSceneAsync(Guid id, Guid sceneId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/sounds/scenes/{sceneId}"), "delete sound scene");

		///	<summary>Stops the sounds (POST api/campaigns/{id}/sounds/stop).</summary>
		public Task<CampaignResult> StopSoundsAsync(Guid id) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/sounds/stop", null), "stop sounds");

		///	<summary>Reads the clock (GET api/campaigns/{id}/clock).</summary>
		public Task<CampaignClockDto?> GetClockAsync(Guid id) => GetAsync<CampaignClockDto>($"api/campaigns/{id}/clock");

		///	<summary>Moves the clock (POST api/campaigns/{id}/clock).</summary>
		public Task<(ClockMovedDto? Value, string? Error)> MoveClockAsync(Guid id, MoveClockDto dto) =>
			TableAsync<ClockMovedDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/clock", dto), "move clock");

		///	<summary>Sets the weather of the day (PUT api/campaigns/{id}/clock/weather).</summary>
		public Task<(WeatherDto? Value, string? Error)> SetWeatherAsync(Guid id, SetWeatherDto dto) =>
			TableAsync<WeatherDto>(() => _http.PutAsJsonAsync($"api/campaigns/{id}/clock/weather", dto), "set weather");

		///	<summary>Takes the weather away (DELETE api/campaigns/{id}/clock/weather).</summary>
		public Task<CampaignResult> ClearWeatherAsync(Guid id) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/clock/weather"), "clear weather");

		// ----- Progress clocks and factions -----

		///	<summary>Reads the progress (GET api/campaigns/{id}/progress).</summary>
		public Task<CampaignProgressDto?> GetProgressAsync(Guid id) => GetAsync<CampaignProgressDto>($"api/campaigns/{id}/progress");

		///	<summary>Adds the progress clock (POST api/campaigns/{id}/progress/clocks).</summary>
		public Task<(ProgressClockDto? Value, string? Error)> AddProgressClockAsync(Guid id, SaveProgressClockDto dto) =>
			TableAsync<ProgressClockDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/progress/clocks", dto), "add clock");

		///	<summary>Changes the progress clock (PUT api/campaigns/{id}/progress/clocks/{clockId}).</summary>
		public Task<CampaignResult> UpdateProgressClockAsync(Guid id, Guid clockId, SaveProgressClockDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/progress/clocks/{clockId}", dto), "update clock");

		///	<summary>
		///	Moves one step the progress clock (POST api/campaigns/{id}/progress/clocks/{clockId}/step).
		///	</summary>
		public Task<(ProgressClockDto? Value, string? Error)> StepProgressClockAsync(Guid id, Guid clockId, int delta) =>
			TableAsync<ProgressClockDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/progress/clocks/{clockId}/step", new StepDto { Delta = delta }), "step clock");

		///	<summary>Deletes the progress clock (DELETE api/campaigns/{id}/progress/clocks/{clockId}).</summary>
		public Task<CampaignResult> DeleteProgressClockAsync(Guid id, Guid clockId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/progress/clocks/{clockId}"), "delete clock");

		///	<summary>Adds the faction (POST api/campaigns/{id}/progress/factions).</summary>
		public Task<(FactionDto? Value, string? Error)> AddFactionAsync(Guid id, SaveFactionDto dto) =>
			TableAsync<FactionDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/progress/factions", dto), "add faction");

		///	<summary>Changes the faction (PUT api/campaigns/{id}/progress/factions/{factionId}).</summary>
		public Task<CampaignResult> UpdateFactionAsync(Guid id, Guid factionId, SaveFactionDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/progress/factions/{factionId}", dto), "update faction");

		///	<summary>
		///	Moves one step the faction (POST api/campaigns/{id}/progress/factions/{factionId}/step).
		///	</summary>
		public Task<(FactionDto? Value, string? Error)> StepFactionAsync(Guid id, Guid factionId, int delta) =>
			TableAsync<FactionDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/progress/factions/{factionId}/step", new StepDto { Delta = delta }), "step faction");

		///	<summary>Deletes the faction (DELETE api/campaigns/{id}/progress/factions/{factionId}).</summary>
		public Task<CampaignResult> DeleteFactionAsync(Guid id, Guid factionId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/progress/factions/{factionId}"), "delete faction");

		// ----- Safety tools -----

		///	<summary>Reads the lines and veils (GET api/campaigns/{id}/safety).</summary>
		public Task<CampaignSafetyDto?> GetSafetyAsync(Guid id) => GetAsync<CampaignSafetyDto>($"api/campaigns/{id}/safety");

		///	<summary>Adds a line or a veil without a name (POST api/campaigns/{id}/safety/entries).</summary>
		public Task<(CampaignSafetyDto? Value, string? Error)> AddSafetyEntryAsync(Guid id, AddSafetyEntryDto dto) =>
			TableAsync<CampaignSafetyDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/safety/entries", dto), "add safety entry");

		///	<summary>Takes away a line or a veil (DELETE api/campaigns/{id}/safety/entries/{entryId}).</summary>
		public Task<CampaignResult> RemoveSafetyEntryAsync(Guid id, Guid entryId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/safety/entries/{entryId}"), "remove safety entry");

		///	<summary>Touches the X-card, without a name (POST api/campaigns/{id}/safety/xcard).</summary>
		public Task<CampaignResult> TouchXCardAsync(Guid id) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/safety/xcard", null), "x-card");

		// ----- The hall of the fallen heroes -----

		///	<summary>Reads the hall of the fallen heroes (GET api/campaigns/{id}/fallen).</summary>
		public Task<List<FallenHeroDto>?> GetFallenAsync(Guid id) => GetAsync<List<FallenHeroDto>>($"api/campaigns/{id}/fallen");

		///	<summary>Brings a hero into the hall (POST api/campaigns/{id}/fallen).</summary>
		public Task<(FallenHeroDto? Value, string? Error)> AddFallenAsync(Guid id, SaveFallenHeroDto dto) =>
			TableAsync<FallenHeroDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/fallen", dto), "add fallen hero");

		///	<summary>Writes a hero of the hall again (PUT api/campaigns/{id}/fallen/{heroId}).</summary>
		public Task<CampaignResult> UpdateFallenAsync(Guid id, Guid heroId, SaveFallenHeroDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/fallen/{heroId}", dto), "update fallen hero");

		///	<summary>Takes a hero out of the hall (DELETE api/campaigns/{id}/fallen/{heroId}).</summary>
		public Task<CampaignResult> RemoveFallenAsync(Guid id, Guid heroId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/fallen/{heroId}"), "remove fallen hero");

		// ----- Quests -----

		///	<summary>Reads the quest log (GET api/campaigns/{id}/quests).</summary>
		public Task<List<QuestDto>?> GetQuestsAsync(Guid id) => GetAsync<List<QuestDto>>($"api/campaigns/{id}/quests");

		///	<summary>Adds the quest (POST api/campaigns/{id}/quests).</summary>
		public Task<(QuestDto? Value, string? Error)> AddQuestAsync(Guid id, SaveQuestDto dto) =>
			TableAsync<QuestDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/quests", dto), "add quest");

		///	<summary>Changes the quest (PUT api/campaigns/{id}/quests/{questId}).</summary>
		public Task<(QuestDto? Value, string? Error)> UpdateQuestAsync(Guid id, Guid questId, SaveQuestDto dto) =>
			TableAsync<QuestDto>(() => _http.PutAsJsonAsync($"api/campaigns/{id}/quests/{questId}", dto), "update quest");

		///	<summary>
		///	Ticks or clears an objective of the quest (POST api/campaigns/{id}/quests/{questId}/objectives/{index}).
		///	</summary>
		public Task<(QuestDto? Value, string? Error)> ToggleQuestObjectiveAsync(Guid id, Guid questId, int index) =>
			TableAsync<QuestDto>(() => _http.PostAsync($"api/campaigns/{id}/quests/{questId}/objectives/{index}", null), "toggle objective");

		///	<summary>Deletes the quest (DELETE api/campaigns/{id}/quests/{questId}).</summary>
		public Task<CampaignResult> DeleteQuestAsync(Guid id, Guid questId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/quests/{questId}"), "delete quest");

		///	<summary>Reads the treasure (GET api/campaigns/{id}/treasure).</summary>
		public Task<CampaignTreasureDto?> GetTreasureAsync(Guid id, LanguageCode lang) =>
			GetAsync<CampaignTreasureDto>($"api/campaigns/{id}/treasure?lang={(int)lang}");

		//	The chest as soon as it moves past a revision (the API waits up to 20 seconds). Reached false: the API did not
		//	answer (try again a bit later); a null chest that was reached: the campaign is gone for the reader.
		public async Task<(CampaignTreasureDto? Chest, bool Reached)> WaitTreasureAsync(Guid id, long after, LanguageCode lang, CancellationToken cancel)
		{
			try
			{
				var response = await _http.GetAsync($"api/campaigns/{id}/treasure?after={after}&lang={(int)lang}", cancel);
				if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
				{
					return (null, true);
				}
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<CampaignTreasureDto>(cancel), true) : (null, false);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Waiting for the chest of {Campaign} failed", id);
				return (null, false);
			}
		}

		///	<summary>Saves the treasure look (PUT api/campaigns/{id}/treasure/items/{itemId}/look).</summary>
		public Task<CampaignResult> SaveTreasureLookAsync(Guid id, Guid itemId, SaveTreasureLookDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/treasure/items/{itemId}/look", dto), "save treasure look");

		///	<summary>Sets the treasure coins (PUT api/campaigns/{id}/treasure/coins).</summary>
		public Task<CampaignResult> SetTreasureCoinsAsync(Guid id, CoinPurse coins) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/treasure/coins", coins), "treasure coins");

		///	<summary>Shares out the treasure (POST api/campaigns/{id}/treasure/split).</summary>
		public Task<(TreasureSplitDto? Value, string? Error)> SplitTreasureAsync(Guid id, SplitTreasureDto dto) =>
			TableAsync<TreasureSplitDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/treasure/split", dto), "split treasure");

		///	<summary>Rolls a treasure for a challenge band (POST api/campaigns/{id}/treasure/roll).</summary>
		public Task<(TreasureHoardDto? Value, string? Error)> RollTreasureAsync(Guid id, RollTreasureDto dto, LanguageCode lang) =>
			TableAsync<TreasureHoardDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/treasure/roll?lang={(int)lang}", dto), "roll treasure");

		///	<summary>Puts a treasure rolled into the chest (POST api/campaigns/{id}/treasure/hoard).</summary>
		public Task<CampaignResult> AddHoardAsync(Guid id, TreasureHoardDto dto) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/treasure/hoard", dto), "add hoard");

		///	<summary>Adds the treasure item (POST api/campaigns/{id}/treasure/items).</summary>
		public Task<(TreasureItemDto? Value, string? Error)> AddTreasureItemAsync(Guid id, SaveTreasureItemDto dto, LanguageCode lang) =>
			TableAsync<TreasureItemDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/treasure/items?lang={(int)lang}", dto), "add treasure item");

		///	<summary>Changes the treasure item (PUT api/campaigns/{id}/treasure/items/{itemId}).</summary>
		public Task<CampaignResult> UpdateTreasureItemAsync(Guid id, Guid itemId, SaveTreasureItemDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/treasure/items/{itemId}", dto), "update treasure item");

		///	<summary>Deletes the treasure item (DELETE api/campaigns/{id}/treasure/items/{itemId}).</summary>
		public Task<CampaignResult> DeleteTreasureItemAsync(Guid id, Guid itemId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/treasure/items/{itemId}"), "delete treasure item");

		///	<summary>
		///	Identifies the treasure item (POST api/campaigns/{id}/treasure/items/{itemId}/identify).
		///	</summary>
		public Task<CampaignResult> IdentifyTreasureItemAsync(Guid id, Guid itemId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/treasure/items/{itemId}/identify", null), "identify treasure item");

		///	<summary>What a character can put in the chest (GET api/campaigns/{id}/treasure/bag/{characterId}).</summary>
		public Task<TreasureBagDto?> GetTreasureBagAsync(Guid id, Guid characterId, LanguageCode lang) =>
			GetAsync<TreasureBagDto>($"api/campaigns/{id}/treasure/bag/{characterId}?lang={(int)lang}");

		///	<summary>Puts an item or coins of a character in the chest (POST api/campaigns/{id}/treasure/deposit).</summary>
		public Task<CampaignResult> DepositTreasureAsync(Guid id, DepositTreasureDto dto, LanguageCode lang) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/treasure/deposit?lang={(int)lang}", dto), "deposit treasure");

		///	<summary>Gives the treasure item (POST api/campaigns/{id}/treasure/items/{itemId}/give).</summary>
		public Task<CampaignResult> GiveTreasureItemAsync(Guid id, Guid itemId, GiveTreasureDto dto, LanguageCode lang) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/treasure/items/{itemId}/give?lang={(int)lang}", dto), "give treasure item");

		///	<summary>Places the treasure item (POST api/campaigns/{id}/treasure/items/{itemId}/place).</summary>
		public Task<CampaignResult> PlaceTreasureItemAsync(Guid id, Guid itemId, PlaceTreasureDto dto, LanguageCode lang) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/treasure/items/{itemId}/place?lang={(int)lang}", dto), "place treasure item");

		///	<summary>Reads the shops (GET api/campaigns/{id}/shops).</summary>
		public Task<CampaignShopsDto?> GetShopsAsync(Guid id, LanguageCode lang) =>
			GetAsync<CampaignShopsDto>($"api/campaigns/{id}/shops?lang={(int)lang}");

		///	<summary>Generates the shop (POST api/campaigns/{id}/shops/generate).</summary>
		public Task<(CampaignShopDto? Value, string? Error)> GenerateShopAsync(Guid id, GenerateShopDto dto, LanguageCode lang) =>
			TableAsync<CampaignShopDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/shops/generate?lang={(int)lang}", dto), "generate shop");

		///	<summary>Adds the shop (POST api/campaigns/{id}/shops).</summary>
		public Task<(CampaignShopDto? Value, string? Error)> AddShopAsync(Guid id, SaveCampaignShopDto dto, LanguageCode lang) =>
			TableAsync<CampaignShopDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/shops?lang={(int)lang}", dto), "add shop");

		///	<summary>Changes the shop (PUT api/campaigns/{id}/shops/{shopId}).</summary>
		public Task<CampaignResult> UpdateShopAsync(Guid id, Guid shopId, SaveCampaignShopDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/shops/{shopId}", dto), "update shop");

		///	<summary>Deletes the shop (DELETE api/campaigns/{id}/shops/{shopId}).</summary>
		public Task<CampaignResult> DeleteShopAsync(Guid id, Guid shopId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/shops/{shopId}"), "delete shop");

		///	<summary>Adds the shop item (POST api/campaigns/{id}/shops/{shopId}/items).</summary>
		public Task<(ShopItemDto? Value, string? Error)> AddShopItemAsync(Guid id, Guid shopId, SaveShopItemDto dto, LanguageCode lang) =>
			TableAsync<ShopItemDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/shops/{shopId}/items?lang={(int)lang}", dto), "add shop item");

		///	<summary>Changes the shop item (PUT api/campaigns/{id}/shops/{shopId}/items/{itemId}).</summary>
		public Task<CampaignResult> UpdateShopItemAsync(Guid id, Guid shopId, Guid itemId, SaveShopItemDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/shops/{shopId}/items/{itemId}", dto), "update shop item");

		///	<summary>Deletes the shop item (DELETE api/campaigns/{id}/shops/{shopId}/items/{itemId}).</summary>
		public Task<CampaignResult> DeleteShopItemAsync(Guid id, Guid shopId, Guid itemId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/shops/{shopId}/items/{itemId}"), "delete shop item");

		///	<summary>Buys the shop item (POST api/campaigns/{id}/shops/{shopId}/items/{itemId}/buy).</summary>
		public async Task<(ShopPurchaseDto? Value, HttpStatusCode? Status)> BuyShopItemAsync(Guid id, Guid shopId, Guid itemId, BuyShopItemDto dto, LanguageCode lang)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/shops/{shopId}/items/{itemId}/buy?lang={(int)lang}", dto);
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<ShopPurchaseDto>(), null) : (null, response.StatusCode);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Campaign request {What} failed", "buy");
				return (null, null);
			}
		}

		///	<summary>Reads the mentions (GET api/campaigns/{id}/mentions).</summary>
		public Task<List<MentionDto>?> GetMentionsAsync(Guid id, LanguageCode lang) => GetAsync<List<MentionDto>>($"api/campaigns/{id}/mentions?lang={(int)lang}");

		///	<summary>Reads the notes (GET api/campaigns/{id}/notes).</summary>
		public Task<List<CampaignNoteDto>?> GetNotesAsync(Guid id) => GetAsync<List<CampaignNoteDto>>($"api/campaigns/{id}/notes");

		///	<summary>Adds the note (POST api/campaigns/{id}/notes).</summary>
		public Task<CampaignResult> AddNoteAsync(Guid id, SaveCampaignNoteDto note) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/notes", note), "add note");

		///	<summary>Changes the note (PUT api/campaigns/{id}/notes/{noteId}).</summary>
		public Task<CampaignResult> UpdateNoteAsync(Guid id, Guid noteId, SaveCampaignNoteDto note) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/notes/{noteId}", note), "update note");

		///	<summary>Deletes the note (DELETE api/campaigns/{id}/notes/{noteId}).</summary>
		public Task<CampaignResult> DeleteNoteAsync(Guid id, Guid noteId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/notes/{noteId}"), "delete note");

		///	<summary>Removes the character (DELETE api/campaigns/{id}/characters/{characterId}).</summary>
		public Task<CampaignResult> RemoveCharacterAsync(Guid id, Guid characterId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/characters/{characterId}"), "remove character");

		///	<summary>Sets the character active (PUT api/campaigns/{id}/characters/{characterId}/active).</summary>
		public Task<CampaignResult> SetCharacterActiveAsync(Guid id, Guid characterId, bool active) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/characters/{characterId}/active", new CampaignCharacterActiveDto { Active = active }), "set character active");

		///	<summary>Shares a Homebrew entry with the campaign (POST api/campaigns/{id}/contents).</summary>
		public Task<CampaignResult> ShareAsync(Guid id, Guid entityId) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/contents", new CampaignContentRequestDto { EntityId = entityId }), "share");

		///	<summary>Approves an entry shared with the campaign (POST api/campaigns/{id}/contents/{entityId}/approve).</summary>
		public Task<CampaignResult> ApproveAsync(Guid id, Guid entityId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/contents/{entityId}/approve", null), "approve");

		///	<summary>Removes the content (DELETE api/campaigns/{id}/contents/{entityId}).</summary>
		public Task<CampaignResult> RemoveContentAsync(Guid id, Guid entityId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/contents/{entityId}"), "remove content");

		// ===== Sessions =====

		///	<summary>Reads the sessions (GET api/campaigns/{id}/sessions).</summary>
		public Task<List<CampaignSessionDto>?> GetSessionsAsync(Guid id) => GetAsync<List<CampaignSessionDto>>($"api/campaigns/{id}/sessions");

		///	<summary>Saves the session (PUT api/campaigns/{id}/sessions/{existing}).</summary>
		public Task<CampaignResult> SaveSessionAsync(Guid id, Guid? sessionId, SaveCampaignSessionDto session) =>
			SendAsync(() => sessionId is { } existing
				? _http.PutAsJsonAsync($"api/campaigns/{id}/sessions/{existing}", session)
				: _http.PostAsJsonAsync($"api/campaigns/{id}/sessions", session), "save session");

		///	<summary>The search for the date of the next session; null when nothing is asked (GET api/campaigns/{id}/availability).</summary>
		public async Task<CampaignAvailabilityDto?> GetAvailabilityAsync(Guid id) =>
			(await TableAsync<CampaignAvailabilityDto>(() => _http.GetAsync($"api/campaigns/{id}/availability"), "availability")).Value;

		///	<summary>Asks about a period, or changes its deadline (PUT api/campaigns/{id}/availability).</summary>
		public Task<(CampaignAvailabilityDto? Value, string? Error)> StartAvailabilityAsync(Guid id, StartAvailabilityDto dto) =>
			TableAsync<CampaignAvailabilityDto>(() => _http.PutAsJsonAsync($"api/campaigns/{id}/availability", dto), "ask availability");

		///	<summary>Reminds whoever has not answered (POST api/campaigns/{id}/availability/remind).</summary>
		public Task<(CampaignAvailabilityDto? Value, string? Error)> RemindAvailabilityAsync(Guid id) =>
			TableAsync<CampaignAvailabilityDto>(() => _http.PostAsync($"api/campaigns/{id}/availability/remind", null), "remind availability");

		///	<summary>The date is chosen: the search is over (PUT api/campaigns/{id}/availability/session/{sessionId}).</summary>
		public Task<(CampaignAvailabilityDto? Value, string? Error)> ChooseAvailabilityAsync(Guid id, Guid sessionId) =>
			TableAsync<CampaignAvailabilityDto>(() => _http.PutAsync($"api/campaigns/{id}/availability/session/{sessionId}", null), "choose date");

		///	<summary>Takes away a guest who answered (DELETE api/campaigns/{id}/availability/people/{guest}).</summary>
		public Task<(CampaignAvailabilityDto? Value, string? Error)> RemoveGuestAsync(Guid id, Guid guest) =>
			TableAsync<CampaignAvailabilityDto>(() => _http.DeleteAsync($"api/campaigns/{id}/availability/people/{guest}"), "remove guest");

		///	<summary>Deletes the search and its link (DELETE api/campaigns/{id}/availability).</summary>
		public Task<CampaignResult> DeleteAvailabilityAsync(Guid id) => SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/availability"), "delete availability");

		///	<summary>Whether a Discord channel is told about the sessions (GET api/campaigns/{id}/sessions/discord).</summary>
		public Task<DiscordChannelDto?> GetDiscordAsync(Guid id) => GetAsync<DiscordChannelDto>($"api/campaigns/{id}/sessions/discord");

		///	<summary>Connects a Discord channel, or changes the language of its messages (PUT api/campaigns/{id}/sessions/discord).</summary>
		public Task<CampaignResult> SaveDiscordAsync(Guid id, SaveDiscordChannelDto channel) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/sessions/discord", channel), "connect discord");

		///	<summary>Disconnects the Discord channel (DELETE api/campaigns/{id}/sessions/discord).</summary>
		public Task<CampaignResult> RemoveDiscordAsync(Guid id) => SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/sessions/discord"), "disconnect discord");

		//	The draft recap from the table, in a span of time (the session's date when not given) and the browser's time zone
		public Task<SessionSummaryDto?> GetSessionSummaryAsync(Guid id, Guid sessionId, LanguageCode lang, DateTimeOffset? from = null, DateTimeOffset? to = null) =>
			GetAsync<SessionSummaryDto>($"api/campaigns/{id}/sessions/{sessionId}/summary?lang={(int)lang}&tz={Uri.EscapeDataString(TimeZoneInfo.Local.Id)}"
				+ (from is { } f ? $"&from={Uri.EscapeDataString(f.ToUniversalTime().ToString("O"))}" : string.Empty)
				+ (to is { } t ? $"&to={Uri.EscapeDataString(t.ToUniversalTime().ToString("O"))}" : string.Empty));

		///	<summary>Deletes the session (DELETE api/campaigns/{id}/sessions/{sessionId}).</summary>
		public Task<CampaignResult> DeleteSessionAsync(Guid id, Guid sessionId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/sessions/{sessionId}"), "delete session");

		// ===== Snapshots of the map, kept with the sessions =====

		///	<summary>Reads the snapshots (GET api/campaigns/{id}/session-snapshots).</summary>
		public Task<List<SessionSnapshotDto>?> GetSnapshotsAsync(Guid id) => GetAsync<List<SessionSnapshotDto>>($"api/campaigns/{id}/session-snapshots");

		//	The thumbnail or the picture of a snapshot, served by id (an <img> cannot carry the token)
		public string SnapshotUrl(Guid id, Guid snapshotId, bool thumb) =>
			new Uri(_http.BaseAddress!, $"api/campaigns/{id}/session-snapshots/{snapshotId}/{(thumb ? "thumb" : "file")}").ToString();

		///	<summary>Adds the snapshot (POST api/campaigns/{id}/session-snapshots).</summary>
		public async Task<(SessionSnapshotDto? Snapshot, HttpStatusCode? Status)> AddSnapshotAsync(Guid id, NewSessionSnapshotDto snapshot)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/session-snapshots", snapshot);
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<SessionSnapshotDto>(), null) : (null, response.StatusCode);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Campaign request add snapshot failed");
				return (null, null);
			}
		}

		///	<summary>Saves the snapshot caption (PUT api/campaigns/{id}/session-snapshots/{snapshotId}).</summary>
		public Task<CampaignResult> SaveSnapshotCaptionAsync(Guid id, Guid snapshotId, string caption) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/session-snapshots/{snapshotId}", new SaveSnapshotCaptionDto { Caption = caption }), "save snapshot caption");

		///	<summary>Deletes the snapshot (DELETE api/campaigns/{id}/session-snapshots/{snapshotId}).</summary>
		public Task<CampaignResult> DeleteSnapshotAsync(Guid id, Guid snapshotId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/session-snapshots/{snapshotId}"), "delete snapshot");

		// ===== Dice log =====

		///	<summary>Reads the rolls (GET api/campaigns/{id}/rolls).</summary>
		public Task<List<CampaignRollDto>?> GetRollsAsync(Guid id, DateTimeOffset? after = null, bool wait = false) =>
			GetAsync<List<CampaignRollDto>>($"api/campaigns/{id}/rolls" + (after is { } since ? $"?after={Uri.EscapeDataString(since.ToUniversalTime().ToString("O"))}{(wait ? "&wait=true" : string.Empty)}" : string.Empty));

		//	Every roll kept (an export), made in a window of time when given
		public Task<List<CampaignRollDto>?> GetAllRollsAsync(Guid id, DateTimeOffset? from = null, DateTimeOffset? to = null) =>
			GetAsync<List<CampaignRollDto>>($"api/campaigns/{id}/rolls?all=true"
				+ (from is { } f ? $"&after={Uri.EscapeDataString(f.ToUniversalTime().ToString("O"))}" : string.Empty)
				+ (to is { } t ? $"&before={Uri.EscapeDataString(t.ToUniversalTime().ToString("O"))}" : string.Empty));

		///	<summary>A risk the master rolls in secret (POST api/campaigns/{id}/rolls/secret); whether it was sent.</summary>
		public async Task<bool> SecretRiskAsync(Guid id, NewSecretRiskDto risk)
		{
			try
			{
				return (await _http.PostAsJsonAsync($"api/campaigns/{id}/rolls/secret", risk)).IsSuccessStatusCode;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "The secret roll in campaign {CampaignId} failed", id);
				return false;
			}
		}

		///	<summary>Rolls in the dice log (POST api/campaigns/{id}/rolls).</summary>
		public async Task<(CampaignRollDto? Roll, HttpStatusCode? Status)> RollAsync(Guid id, NewCampaignRollDto roll)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/rolls", roll);
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<CampaignRollDto>(), null) : (null, response.StatusCode);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Rolling in campaign {CampaignId} failed", id);
				return (null, null);
			}
		}

		///	<summary>Reveals the roll (POST api/campaigns/{id}/rolls/{rollId}/reveal).</summary>
		public async Task<CampaignRollDto?> RevealRollAsync(Guid id, Guid rollId)
		{
			try
			{
				var response = await _http.PostAsync($"api/campaigns/{id}/rolls/{rollId}/reveal", null);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<CampaignRollDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Revealing roll {RollId} failed", rollId);
				return null;
			}
		}

		// ===== Virtual tabletop =====

		///	<summary>Reads the maps (GET api/campaigns/{id}/maps).</summary>
		public Task<List<CampaignMapSummaryDto>?> GetMapsAsync(Guid id) => GetAsync<List<CampaignMapSummaryDto>>($"api/campaigns/{id}/maps");

		///	<summary>Reads the map (GET api/campaigns/{id}/maps/{mapId}).</summary>
		public Task<CampaignMapDto?> GetMapAsync(Guid id, Guid mapId) => GetAsync<CampaignMapDto>($"api/campaigns/{id}/maps/{mapId}");

		///	<summary>Reads the map state (GET api/campaigns/{id}/maps/{mapId}/state).</summary>
		public Task<MapStateDto?> GetMapStateAsync(Guid id, Guid mapId) => GetAsync<MapStateDto>($"api/campaigns/{id}/maps/{mapId}/state");

		//	The state of a map as soon as it changes after a moment (the API waits up to 20 seconds). Reached false: the
		//	API did not answer (try again a bit later); a null state that was reached: the map is gone or hidden.
		public async Task<(MapStateDto? State, bool Reached)> WaitMapStateAsync(Guid id, Guid mapId, DateTimeOffset after, CancellationToken cancel)
		{
			try
			{
				var response = await _http.GetAsync($"api/campaigns/{id}/maps/{mapId}/state?after={Uri.EscapeDataString(after.ToString("O"))}", cancel);
				if (response.StatusCode is System.Net.HttpStatusCode.NotFound or System.Net.HttpStatusCode.Forbidden)
				{
					return (null, true);
				}
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<MapStateDto>(cancel), true) : (null, false);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Waiting for map {MapId} failed", mapId);
				return (null, false);
			}
		}

		///	<summary>Creates the map (POST api/campaigns/{id}/maps).</summary>
		public async Task<CampaignMapSummaryDto?> CreateMapAsync(Guid id, SaveMapDto map)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/maps", map);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<CampaignMapSummaryDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Creating a map in campaign {CampaignId} failed", id);
				return null;
			}
		}

		///	<summary>Changes the map (PUT api/campaigns/{id}/maps/{mapId}).</summary>
		public Task<CampaignResult> UpdateMapAsync(Guid id, Guid mapId, SaveMapDto map) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}", map), "update map");

		///	<summary>Duplicates the map (POST api/campaigns/{id}/maps/{mapId}/duplicate).</summary>
		public async Task<CampaignMapSummaryDto?> DuplicateMapAsync(Guid id, Guid mapId, string name)
		{
			try
			{
				var response = await _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/duplicate?name={Uri.EscapeDataString(name)}", null);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<CampaignMapSummaryDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Duplicating map {MapId} failed", mapId);
				return null;
			}
		}

		//	The map the players see at the table (the others are hidden from them)
		public Task<CampaignResult> DisplayMapAsync(Guid id, Guid mapId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/display", null), "display map");

		///	<summary>Deletes the map (DELETE api/campaigns/{id}/maps/{mapId}).</summary>
		public Task<CampaignResult> DeleteMapAsync(Guid id, Guid mapId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}"), "delete map");

		///	<summary>Adds the token (POST api/campaigns/{id}/maps/{mapId}/tokens).</summary>
		public async Task<MapTokenDto?> AddTokenAsync(Guid id, Guid mapId, SaveTokenDto token)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens", token);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<MapTokenDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Adding a token to map {MapId} failed", mapId);
				return null;
			}
		}

		///	<summary>Changes the token (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}).</summary>
		public Task<CampaignResult> UpdateTokenAsync(Guid id, Guid mapId, Guid tokenId, SaveTokenDto token) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}", token), "update token");

		//	Where the token ended (a trap on the way may stop it short) with the result
		public async Task<(CampaignResult Result, MoveTokenResultDto? Moved)> MoveTokenAsync(Guid id, Guid mapId, Guid tokenId, int x, int y, LanguageCode lang)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/move?lang={(int)lang}", new MoveTokenDto { X = x, Y = y });
				if (!response.IsSuccessStatusCode)
				{
					return (new CampaignResult(false, response.StatusCode), null);
				}
				var moved = response.Content.Headers.ContentLength is 0 ? null : await response.Content.ReadFromJsonAsync<MoveTokenResultDto>();
				return (new CampaignResult(true), moved);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Campaign request {What} failed", "move token");
				return (new CampaignResult(false), null);
			}
		}

		//	What a trap does when sprung (masters)
		public Task<CampaignResult> SaveTrapAsync(Guid id, Guid mapId, Guid tokenId, TrapSetup setup) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/trap", setup), "save trap");

		///	<summary>Deletes the token (DELETE api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}).</summary>
		public Task<CampaignResult> DeleteTokenAsync(Guid id, Guid mapId, Guid tokenId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}"), "delete token");

		///	<summary>Adds the shape (POST api/campaigns/{id}/maps/{mapId}/shapes).</summary>
		public async Task<MapShapeDto?> AddShapeAsync(Guid id, Guid mapId, SaveShapeDto shape)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/shapes", shape);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<MapShapeDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Drawing on map {MapId} failed", mapId);
				return null;
			}
		}

		///	<summary>Moves the shape (PUT api/campaigns/{id}/maps/{mapId}/shapes/{shapeId}/move).</summary>
		public async Task<MapShapeDto?> MoveShapeAsync(Guid id, Guid mapId, Guid shapeId, List<double> points)
		{
			try
			{
				var response = await _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/shapes/{shapeId}/move", new MoveShapeDto { Points = points });
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<MapShapeDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Moving a text on map {MapId} failed", mapId);
				return null;
			}
		}

		// ===== The table open now =====

		///	<summary>Reads the live tables (GET api/campaigns/live).</summary>
		public Task<List<CampaignLiveTableDto>?> GetLiveTablesAsync() => GetAsync<List<CampaignLiveTableDto>>("api/campaigns/live");

		///	<summary>Opens the table (POST api/campaigns/{id}/table).</summary>
		public async Task<CampaignLiveTableDto?> OpenTableAsync(Guid id)
		{
			try
			{
				var response = await _http.PostAsync($"api/campaigns/{id}/table", null);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<CampaignLiveTableDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Opening the table of campaign {CampaignId} failed", id);
				return null;
			}
		}

		///	<summary>Closes the table (DELETE api/campaigns/{id}/table).</summary>
		public Task<CampaignResult> CloseTableAsync(Guid id) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/table"), "close table");

		///	<summary>Deletes the shape (DELETE api/campaigns/{id}/maps/{mapId}/shapes/{shapeId}).</summary>
		public Task<CampaignResult> DeleteShapeAsync(Guid id, Guid mapId, Guid shapeId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/shapes/{shapeId}"), "delete shape");

		///	<summary>Clears the shapes (DELETE api/campaigns/{id}/maps/{mapId}/shapes).</summary>
		public Task<CampaignResult> ClearShapesAsync(Guid id, Guid mapId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/shapes"), "clear shapes");

		///	<summary>Saves the fog (PUT api/campaigns/{id}/maps/{mapId}/fog).</summary>
		public Task<CampaignResult> SaveFogAsync(Guid id, Guid mapId, bool enabled, List<double> fog) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/fog", new SaveFogDto { Enabled = enabled, Fog = fog }), "save fog");

		///	<summary>Saves the terrain (PUT api/campaigns/{id}/maps/{mapId}/terrain).</summary>
		public async Task<MapTerrainDto?> SaveTerrainAsync(Guid id, Guid mapId, SaveTerrainDto terrain)
		{
			try
			{
				var response = await _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/terrain", terrain);
				return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<MapTerrainDto>() : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Saving the terrain of map {MapId} failed", mapId);
				return null;
			}
		}

		///	<summary>Sets the token height (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/height).</summary>
		public Task<CampaignResult> SetTokenHeightAsync(Guid id, Guid mapId, Guid tokenId, TokenHeightDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/height", dto), "token height");

		///	<summary>Sets the high ground (PUT api/campaigns/{id}/maps/{mapId}/highground).</summary>
		public Task<CampaignResult> SetHighGroundAsync(Guid id, Guid mapId, bool on) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/highground", new HighGroundDto { On = on }), "high ground");

		///	<summary>Locks the players (PUT api/campaigns/{id}/maps/{mapId}/lock).</summary>
		public Task<CampaignResult> LockPlayersAsync(Guid id, Guid mapId, bool locked) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/lock", new PlayersLockDto { Locked = locked }), "lock players");

		///	<summary>Sets the token extras (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/state).</summary>
		public Task<CampaignResult> SetTokenExtrasAsync(Guid id, Guid mapId, Guid tokenId, List<string> conditions, bool? showHp, int? armorClass) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/state", new TokenStateDto { Conditions = conditions, ShowHp = showHp, ArmorClass = armorClass }), "token extras");

		//	A request of the table that may be refused with a reason (out of reach, the action already used): the reason
		private async Task<(T? Value, string? Error)> TableAsync<T>(Func<Task<HttpResponseMessage>> send, string what)
		{
			try
			{
				var response = await send();
				if (response.IsSuccessStatusCode)
				{
					return (response.StatusCode == HttpStatusCode.NoContent || typeof(T) == typeof(bool) ? default : await response.Content.ReadFromJsonAsync<T>(), null);
				}
				string? title = null;
				try
				{
					title = (await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).TryGetProperty("title", out var t) ? t.GetString() : null;
				}
				catch (Exception)
				{
					title = null;
				}
				return (default, response.StatusCode == HttpStatusCode.Conflict && !string.IsNullOrWhiteSpace(title) ? title : string.Empty);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Table request {What} failed", what);
				return (default, string.Empty);
			}
		}

		///	<summary>Makes the attack (POST api/campaigns/{id}/maps/{mapId}/attack).</summary>
		public Task<(MapAttackResultDto? Value, string? Error)> AttackAsync(Guid id, Guid mapId, MapAttackDto dto, LanguageCode lang) =>
			TableAsync<MapAttackResultDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/attack?lang={(int)lang}", dto), "attack");

		///	<summary>Puts on the map what a token calls (POST api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/summon).</summary>
		public Task<(List<MapTokenDto>? Value, string? Error)> SummonAsync(Guid id, Guid mapId, Guid tokenId, SummonDto dto) =>
			TableAsync<List<MapTokenDto>>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/summon", dto), "summon");

		///	<summary>Dismisses a summoned creature (DELETE api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/summon).</summary>
		public Task<CampaignResult> DismissAsync(Guid id, Guid mapId, Guid tokenId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/summon"), "dismiss");

		///	<summary>Mounts a token on another (POST api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/mount).</summary>
		public Task<(bool Value, string? Error)> MountAsync(Guid id, Guid mapId, Guid tokenId, Guid mountId, LanguageCode lang) =>
			TableAsync<bool>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/mount?lang={(int)lang}", new MountDto { MountId = mountId }), "mount");

		///	<summary>Gets a token off its mount (DELETE api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/mount).</summary>
		public Task<CampaignResult> DismountAsync(Guid id, Guid mapId, Guid tokenId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/mount"), "dismount");

		///	<summary>Saves the aura (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/aura).</summary>
		public Task<CampaignResult> SaveAuraAsync(Guid id, Guid mapId, Guid tokenId, SaveAuraDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/aura", dto), "save aura");

		///	<summary>Saves the token vision (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/vision).</summary>
		public Task<CampaignResult> SaveTokenVisionAsync(Guid id, Guid mapId, Guid tokenId, SaveTokenVisionDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/vision", dto), "save token vision");

		///	<summary>Reads the map links (GET api/campaigns/{id}/maps/links).</summary>
		public Task<List<MapLinkDto>?> GetMapLinksAsync(Guid id) => GetAsync<List<MapLinkDto>>($"api/campaigns/{id}/maps/links");

		///	<summary>Saves the link (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/link).</summary>
		public Task<CampaignResult> SaveLinkAsync(Guid id, Guid mapId, Guid tokenId, SaveLinkDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/link", dto), "save link");

		///	<summary>Takes a token through stairs or a portal (POST api/campaigns/{id}/maps/{mapId}/tokens/{wayId}/travel).</summary>
		public Task<(TravelResultDto? Value, string? Error)> TravelAsync(Guid id, Guid mapId, Guid wayId, TravelDto dto) =>
			TableAsync<TravelResultDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{wayId}/travel", dto), "travel");

		///	<summary>Reads the monster groups (GET api/campaigns/{id}/maps/groups).</summary>
		public Task<List<MonsterGroupDto>?> GetMonsterGroupsAsync(Guid id, LanguageCode lang) =>
			GetAsync<List<MonsterGroupDto>>($"api/campaigns/{id}/maps/groups?lang={(int)lang}");

		///	<summary>Saves the monster group (POST api/campaigns/{id}/maps/groups).</summary>
		public Task<(MonsterGroupDto? Value, string? Error)> SaveMonsterGroupAsync(Guid id, SaveMonsterGroupDto dto, LanguageCode lang) =>
			TableAsync<MonsterGroupDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/groups?lang={(int)lang}", dto), "save monster group");

		///	<summary>Deletes the monster group (DELETE api/campaigns/{id}/maps/groups/{groupId}).</summary>
		public Task<CampaignResult> DeleteMonsterGroupAsync(Guid id, Guid groupId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/groups/{groupId}"), "delete monster group");

		///	<summary>Places the monsters (POST api/campaigns/{id}/maps/{mapId}/tokens/monsters).</summary>
		public Task<(List<MapTokenDto>? Value, string? Error)> PlaceMonstersAsync(Guid id, Guid mapId, PlaceMonstersDto dto, LanguageCode lang) =>
			TableAsync<List<MapTokenDto>>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/monsters?lang={(int)lang}", dto), "place monsters");

		///	<summary>Takes back the undo (POST api/campaigns/{id}/maps/{mapId}/undo).</summary>
		public Task<(MapUndoDto? Value, string? Error)> UndoAsync(Guid id, Guid mapId) =>
			TableAsync<MapUndoDto>(() => _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/undo", null), "undo");

		///	<summary>Saves the lighting (PUT api/campaigns/{id}/maps/{mapId}/lighting).</summary>
		public Task<CampaignResult> SaveLightingAsync(Guid id, Guid mapId, SaveLightingDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/lighting", dto), "save lighting");

		///	<summary>Makes a grapple, shove or escape (POST api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/grapple).</summary>
		public Task<(MapAttackResultDto? Value, string? Error)> GrappleAsync(Guid id, Guid mapId, Guid tokenId, GrappleDto dto, LanguageCode lang) =>
			TableAsync<MapAttackResultDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/grapple?lang={(int)lang}", dto), "grapple");

		///	<summary>Calls the saves (POST api/campaigns/{id}/maps/{mapId}/saves).</summary>
		public Task<(MapSaveCallDto? Value, string? Error)> CallSavesAsync(Guid id, Guid mapId, CallSavesDto dto, LanguageCode lang) =>
			TableAsync<MapSaveCallDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/saves?lang={(int)lang}", dto), "call saves");

		///	<summary>
		///	Resolves the save (POST api/campaigns/{id}/maps/{mapId}/saves/{callId}/targets/{tokenId}).
		///	</summary>
		public Task<(MapSaveCallDto? Value, string? Error)> ResolveSaveAsync(Guid id, Guid mapId, Guid callId, Guid tokenId, ResolveSaveDto dto, LanguageCode lang) =>
			TableAsync<MapSaveCallDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/saves/{callId}/targets/{tokenId}?lang={(int)lang}", dto), "resolve save");

		///	<summary>Dismisses the saves (DELETE api/campaigns/{id}/maps/{mapId}/saves/{callId}).</summary>
		public Task<CampaignResult> DismissSavesAsync(Guid id, Guid mapId, Guid callId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/saves/{callId}"), "dismiss saves");

		///	<summary>Takes the action (POST api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/turn).</summary>
		public Task<(bool Value, string? Error)> TurnActionAsync(Guid id, Guid mapId, Guid tokenId, TurnActionDto dto, LanguageCode lang) =>
			TableAsync<bool>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/turn?lang={(int)lang}", dto), "turn action");

		//	The Inspiration token of a character at the table: lit up, given to another token, given or taken by a master
		public Task<(MapInspirationDto? Value, string? Error)> InspirationAsync(Guid id, Guid mapId, Guid tokenId, InspirationActionDto dto, LanguageCode lang) =>
			TableAsync<MapInspirationDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/inspiration?lang={(int)lang}", dto), "inspiration");

		///	<summary>Drops the item (POST api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/drop).</summary>
		public Task<(MapTokenDto? Value, string? Error)> DropItemAsync(Guid id, Guid mapId, Guid tokenId, DropItemDto dto) =>
			TableAsync<MapTokenDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/drop", dto), "drop item");

		///	<summary>Takes the item (POST api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/take).</summary>
		public async Task<string?> TakeItemAsync(Guid id, Guid mapId, Guid tokenId, Guid byTokenId, int index, LanguageCode lang, bool equip = false) =>
			(await TableAsync<bool>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/take?lang={(int)lang}", new TakeItemDto { ByTokenId = byTokenId, Index = index, Equip = equip }), "take item")).Error;

		///	<summary>Saves the loot (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/loot).</summary>
		public Task<CampaignResult> SaveLootAsync(Guid id, Guid mapId, Guid tokenId, SaveLootDto dto) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/loot", dto), "save loot");

		///	<summary>Pings a point of the map (POST api/campaigns/{id}/maps/{mapId}/ping).</summary>
		public Task<CampaignResult> PingAsync(Guid id, Guid mapId, double x, double y, PingKind kind = PingKind.Look, double? angle = null) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/ping", new SendPingDto { X = x, Y = y, Kind = kind, Angle = angle }), "ping");

		//	An emote shown for a few seconds over a token of the account (any token for the masters)
		public Task<CampaignResult> EmoteAsync(Guid id, Guid mapId, Guid tokenId, EmoteKind kind, string? text) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/emote", new SendEmoteDto { Kind = kind, Text = text }), "emote");

		///	<summary>Brings everyone to the focus (POST api/campaigns/{id}/maps/{mapId}/focus).</summary>
		public Task<CampaignResult> FocusAsync(Guid id, Guid mapId, double x, double y, double zoom) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/focus", new MapPointDto { X = x, Y = y, Zoom = zoom }), "focus");

		///	<summary>Starts the combat (POST api/campaigns/{id}/maps/{mapId}/combat).</summary>
		public Task<CampaignResult> StartCombatAsync(Guid id, Guid mapId, Guid encounterId) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/combat", new StartCombatDto { EncounterId = encounterId }), "start combat");

		//	The language names the effects in rounds that end in the shared log
		public Task<CampaignResult> NextTurnAsync(Guid id, Guid mapId, LanguageCode? lang = null) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/combat/next{LangQuery(lang)}", null), "next turn");

		///	<summary>Ends the combat (POST api/campaigns/{id}/maps/{mapId}/combat/end).</summary>
		public Task<CampaignResult> EndCombatAsync(Guid id, Guid mapId, LanguageCode? lang = null) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/combat/end{LangQuery(lang)}", null), "end combat");

		//	A short effect in rounds started on a token in a fight (a condition, a spell, a feature), or taken off
		public Task<(TokenTimerDto? Value, string? Error)> StartTimerAsync(Guid id, Guid mapId, Guid tokenId, StartTimerDto dto, LanguageCode lang) =>
			TableAsync<TokenTimerDto>(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/timers?lang={(int)lang}", dto), "start timer");

		///	<summary>Stops the timer (DELETE api/campaigns/{id}/maps/{mapId}/timers/{timerId}).</summary>
		public Task<CampaignResult> StopTimerAsync(Guid id, Guid mapId, Guid timerId, LanguageCode lang) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/timers/{timerId}?lang={(int)lang}"), "stop timer");

		private static string LangQuery(LanguageCode? lang) => lang is { } l ? $"?lang={(int)l}" : string.Empty;

		///	<summary>Sets the token state (PUT api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/state).</summary>
		public Task<CampaignResult> SetTokenStateAsync(Guid id, Guid mapId, Guid tokenId, List<string> conditions, int? hp, int? tempHp = null, int? maxHp = null) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/state", new TokenStateDto { Conditions = conditions, Hp = hp, TempHp = tempHp, MaxHp = maxHp }), "token state");

		///	<summary>Hides the map (DELETE api/campaigns/{id}/maps/{mapId}/display).</summary>
		public Task<CampaignResult> HideMapAsync(Guid id, Guid mapId) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/display"), "hide map");

		///	<summary>Begins the combat (POST api/campaigns/{id}/maps/{mapId}/combat/begin).</summary>
		public Task<CampaignResult> BeginCombatAsync(Guid id, Guid mapId, LanguageCode? lang = null) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/combat/begin{LangQuery(lang)}", null), "begin combat");

		///	<summary>Goes back to the turn (POST api/campaigns/{id}/maps/{mapId}/combat/previous).</summary>
		public Task<CampaignResult> PreviousTurnAsync(Guid id, Guid mapId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/combat/previous", null), "previous turn");

		///	<summary>Shows the combat health (PUT api/campaigns/{id}/maps/{mapId}/combat/health).</summary>
		public Task<CampaignResult> ShowCombatHealthAsync(Guid id, Guid mapId, bool show) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/combat/health", new CombatHealthDto { Show = show }), "combat health");

		///	<summary>Erases the area (POST api/campaigns/{id}/maps/{mapId}/shapes/erase).</summary>
		public Task<CampaignResult> EraseAreaAsync(Guid id, Guid mapId, double x, double y, double width, double height) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/shapes/erase", new EraseAreaDto { X = x, Y = y, Width = width, Height = height }), "erase area");

		///	<summary>Starts a quick fight with the tokens chosen (POST api/campaigns/{id}/maps/{mapId}/combat/quick).</summary>
		public Task<CampaignResult> QuickCombatAsync(Guid id, Guid mapId, List<Guid> tokenIds) =>
			SendAsync(() => _http.PostAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/combat/quick", new QuickCombatDto { TokenIds = tokenIds }), "quick combat");

		///	<summary>Joins the fight (POST api/campaigns/{id}/maps/{mapId}/combat/tokens/{tokenId}).</summary>
		public Task<CampaignResult> JoinFightAsync(Guid id, Guid mapId, Guid tokenId) =>
			SendAsync(() => _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/combat/tokens/{tokenId}", null), "join fight");

		///	<summary>
		///	Leaves the fight (DELETE api/campaigns/{id}/maps/{mapId}/combat/tokens/{tokenId}).
		///	</summary>
		public Task<CampaignResult> LeaveFightAsync(Guid id, Guid mapId, Guid tokenId, LanguageCode? lang = null) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/maps/{mapId}/combat/tokens/{tokenId}{LangQuery(lang)}"), "leave fight");

		///	<summary>Sets the initiative (PUT api/campaigns/{id}/maps/{mapId}/combat/initiative).</summary>
		public Task<CampaignResult> SetInitiativeAsync(Guid id, Guid mapId, Guid combatantId, int initiative) =>
			SendAsync(() => _http.PutAsJsonAsync($"api/campaigns/{id}/maps/{mapId}/combat/initiative", new SetInitiativeDto { CombatantId = combatantId, Initiative = initiative }), "initiative");

		//	Opens or closes an object; Stuck: it is locked or barred
		public async Task<(MapTokenDto? Token, bool Stuck)> InteractAsync(Guid id, Guid mapId, Guid tokenId)
		{
			try
			{
				var response = await _http.PostAsync($"api/campaigns/{id}/maps/{mapId}/tokens/{tokenId}/interact", null);
				if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
				{
					return (null, true);
				}
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<MapTokenDto>(), false) : (null, false);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Using object {TokenId} failed", tokenId);
				return (null, false);
			}
		}

		///	<summary>Clears the rolls (DELETE api/campaigns/{id}/rolls).</summary>
		public Task<CampaignResult> ClearRollsAsync(Guid id) =>
			SendAsync(() => _http.DeleteAsync($"api/campaigns/{id}/rolls"), "clear rolls");
	}
}
