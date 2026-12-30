using System.Net.Http.Json;
using Microsoft.JSInterop;
using RealmForge.Client.Components;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Dice;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	The 3D dice of this device (wwwroot/js/dice3d.js): real dice thrown across the screen that land on the faces of a
	///	roll already decided. The settings (on or off, the look, the colour, sound, the rolls of the others at the table)
	///	stay in the browser; the special dice, unlocked by achievements, belong to the account. Without WebGL or with reduced
	///	motion the flat dice of the tray stay.
	///	</summary>
	public sealed class Dice3dService
	{
		//	The colours of the resin dice
		public static readonly string[] Colors = { "forge", "ivory", "graphite", "ruby", "emerald", "sapphire", "amethyst", "teal" };

		private readonly IJSRuntime _js;
		private readonly HttpClient _http;

		//	The special dice of the account, read once per session and given to the page
		private static Task<List<string>>? unlocked;

		public Dice3dService(IJSRuntime js, HttpClient http)
		{
			_js = js;
			_http = http;
		}

		///	<summary>
		///	The 3D dice preferences of this device: on or off, the die look, its colour, the sound, and whether the rolls of the
		///	other people at the table are shown too.
		///	</summary>
		public sealed class Settings
		{
			//	Whether the 3D dice are on
			public bool Enabled { get; set; } = true;
			//	resin, or a special die unlocked by the account
			public string Skin { get; set; } = DiceSkins.Resin;
			//	A colour of the palette or "#rrggbb" (resin only)
			public string Color { get; set; } = "forge";

			//	Whether the dice make a sound
			public bool Sound { get; set; } = true;

			//	Whether the rolls of the other people at the table are shown too
			public bool Others { get; set; } = true;
		}

		///	<summary>The special dice of the account (read once, then given to the page so the throws use them).</summary>
		public async Task<List<string>> UnlockedAsync(bool reload = false)
		{
			if (reload || unlocked is null || unlocked.IsFaulted)
			{
				unlocked = LoadUnlockedAsync();
			}
			var list = await unlocked;
			try
			{
				await _js.InvokeVoidAsync("rfDice3d.unlocked", list);
			}
			catch (Exception)
			{
			}
			return list;
		}

		private async Task<List<string>> LoadUnlockedAsync()
		{
			try
			{
				var response = await _http.GetAsync("api/account/dice");
				return response.IsSuccessStatusCode ? (await response.Content.ReadFromJsonAsync<DiceSkinsDto>())?.Unlocked ?? new() : new();
			}
			catch (Exception)
			{
				return new();
			}
		}

		///	<summary>The preferences of this device.</summary>
		public async Task<Settings> GetAsync()
		{
			try
			{
				return await _js.InvokeAsync<Settings>("rfDice3d.settings");
			}
			catch (Exception)
			{
				return new Settings { Enabled = false };
			}
		}

		///	<summary>Saves the preferences of this device.</summary>
		public async Task<Settings> SaveAsync(Settings settings)
		{
			try
			{
				return await _js.InvokeAsync<Settings>("rfDice3d.save", settings);
			}
			catch (Exception)
			{
				return settings;
			}
		}

		///	<summary>
		///	The look chosen made ready (its colours or texture, the faces of every die painted once) before it is thrown:
		///	a throw asked meanwhile waits for it. False when the dice are not shown.
		///	</summary>
		public async Task<bool> ReadyAsync()
		{
			try
			{
				return await _js.InvokeAsync<bool>("rfDice3d.ready");
			}
			catch (Exception)
			{
				return false;
			}
		}

		//	Whether this browser can show them (WebGL, no reduced motion)
		public async Task<bool> AvailableAsync()
		{
			try
			{
				return await _js.InvokeAsync<bool>("rfDice3d.available");
			}
			catch (Exception)
			{
				return false;
			}
		}

		///	<summary>
		///	Throws the dice of a roll and waits until they rest: false when they are not shown (switched off, not
		///	available, a die it cannot draw), and the tray animates as before. A roll of someone else at the table
		///	(Remote) follows the reader's setting for those, in its own colour when given.
		///	</summary>
		public async Task<bool> RollAsync(IEnumerable<DieFace> dice, bool remote = false, string? color = null, CancellationToken cancel = default)
		{
			using var rolling = DiceActivity.Hold();
			try
			{
				//	The first throw of the session learns the special dice of the account (not the dice of others)
				if (!remote && unlocked is null)
				{
					await Task.WhenAny(UnlockedAsync(), Task.Delay(1500, cancel));
				}
				var list = dice.Select(d => new { sides = d.Sides, value = d.Value, dropped = d.Dropped }).ToList();
				return list.Count > 0 && await _js.InvokeAsync<bool>("rfDice3d.roll", cancel, list, new { remote, color });
			}
			catch (Exception)
			{
				return false;
			}
		}

		///	<summary>
		///	Tosses the coin of a risk on the side already decided (wwwroot/js/coin3d.js) and waits until it rests; false when
		///	it is not shown, as for the dice.
		///	</summary>
		public async Task<bool> CoinAsync(CoinFace face, bool remote = false, CancellationToken cancel = default)
		{
			using var rolling = DiceActivity.Hold();
			try
			{
				return await _js.InvokeAsync<bool>("rfCoin.toss", cancel, face.ToString().ToLowerInvariant(), new { remote });
			}
			catch (Exception)
			{
				return false;
			}
		}

		///	<summary>Clears the dice from the screen.</summary>
		public async Task ClearAsync()
		{
			try
			{
				await _js.InvokeVoidAsync("rfDice3d.clear");
			}
			catch (Exception)
			{
			}
		}
	}
}
