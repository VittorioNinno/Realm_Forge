using System.Net;
using System.Net.Http.Json;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	The Obsidian vault of a campaign (/api/campaigns/{id}/vault): its index, the notes and pictures (kept in memory once
	///	read), search and backlinks, the upload that replaces it.
	///	</summary>
	public sealed class VaultDataService
	{
		private readonly HttpClient _http;
		private readonly Dictionary<(Guid, string), string> notes = new();
		private readonly Dictionary<(Guid, string), string> pictures = new();

		public VaultDataService(HttpClient http) => _http = http;

		private static string Path(Guid id) => $"api/campaigns/{id}/vault";

		///	<summary>The files of a vault.</summary>
		public async Task<VaultIndexDto?> IndexAsync(Guid id)
		{
			try
			{
				return await _http.GetFromJsonAsync<VaultIndexDto>(Path(id));
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>A note already read; null when it is not.</summary>
		public string? CachedNote(Guid id, string path) => notes.GetValueOrDefault((id, path));

		///	<summary>A picture already read; null when it is not.</summary>
		public string? CachedPicture(Guid id, string path) => pictures.GetValueOrDefault((id, path));

		///	<summary>The text of a note, read once.</summary>
		public async Task<string?> NoteAsync(Guid id, string path)
		{
			if (notes.TryGetValue((id, path), out var known))
			{
				return known;
			}
			try
			{
				var note = await _http.GetFromJsonAsync<VaultNoteDto>($"{Path(id)}/note?path={Uri.EscapeDataString(path)}");
				if (note is not null)
				{
					notes[(id, path)] = note.Text;
				}
				return note?.Text;
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>A picture of the notes, as a data URL (the API wants the account's token, which an img cannot send).</summary>
		public async Task<string?> PictureAsync(Guid id, string path)
		{
			if (pictures.TryGetValue((id, path), out var known))
			{
				return known;
			}
			try
			{
				var response = await _http.GetAsync($"{Path(id)}/image?path={Uri.EscapeDataString(path)}");
				if (!response.IsSuccessStatusCode)
				{
					return null;
				}
				var type = response.Content.Headers.ContentType?.MediaType ?? "image/png";
				var url = $"data:{type};base64,{Convert.ToBase64String(await response.Content.ReadAsByteArrayAsync())}";
				pictures[(id, path)] = url;
				return url;
			}
			catch (Exception)
			{
				return null;
			}
		}

		///	<summary>Searches the notes of a vault.</summary>
		public async Task<List<VaultHitDto>> SearchAsync(Guid id, string query)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<VaultHitDto>>($"{Path(id)}/search?q={Uri.EscapeDataString(query)}") ?? new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		///	<summary>The notes that link to a note.</summary>
		public async Task<List<VaultHitDto>> BacklinksAsync(Guid id, string path)
		{
			try
			{
				return await _http.GetFromJsonAsync<List<VaultHitDto>>($"{Path(id)}/backlinks?path={Uri.EscapeDataString(path)}") ?? new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		///	<summary>Deletes every file of a vault.</summary>
		public async Task<bool> ClearAsync(Guid id)
		{
			Forget(id);
			try
			{
				return (await _http.DeleteAsync(Path(id))).IsSuccessStatusCode;
			}
			catch (Exception)
			{
				return false;
			}
		}

		///	<summary>Some files of the vault; the status says why not (413: the vault is full).</summary>
		public async Task<HttpStatusCode?> UploadAsync(Guid id, VaultUploadDto batch)
		{
			try
			{
				var response = await _http.PostAsJsonAsync($"{Path(id)}/files", batch);
				return response.IsSuccessStatusCode ? null : response.StatusCode;
			}
			catch (Exception)
			{
				return HttpStatusCode.ServiceUnavailable;
			}
		}

		///	<summary>Forgets the notes and pictures read of a vault.</summary>
		public void Forget(Guid id)
		{
			foreach (var key in notes.Keys.Where(k => k.Item1 == id).ToList())
			{
				notes.Remove(key);
			}
			foreach (var key in pictures.Keys.Where(k => k.Item1 == id).ToList())
			{
				pictures.Remove(key);
			}
		}
	}
}
