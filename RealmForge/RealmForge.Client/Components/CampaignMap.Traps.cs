using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	Traps at the table: the masters set what a trap does (its cells are its area, hidden from the players), and when a
	///	creature springs one every master's screen tells it, with what is needed to run it; the save it calls for waits in
	///	the saves panel, one click away. The players hear of it once the trap is revealed.
	///	</summary>
	public partial class CampaignMap
	{
		//	The setup being edited, and the trap it is for
		private TrapSetup? trapDraft;
		private Guid? trapDraftFor;
		private string? trapError;

		//	The sprung trap shown in the notice, and the ones already told on this screen
		private MapTrapSprungDto? trapNotice;
		private DateTimeOffset? trapSeen;
		private int trapNoticeId;

		private static readonly int[] SaveAbilities = { 0, 1, 2, 3, 4, 5, 6 };

		//	The draft of the trap open in the toolbar, made from what it does now
		private TrapSetup TrapDraftOf(MapTokenDto trap)
		{
			if (trapDraft is null || trapDraftFor != trap.Id)
			{
				var now = trap.Trap ?? new TrapSetup();
				trapDraft = new TrapSetup
				{
					Notes = now.Notes,
					SpotDc = now.SpotDc,
					SpotSkill = now.SpotSkill,
					SaveAbility = now.SaveAbility,
					SaveDc = now.SaveDc == 0 ? 12 : now.SaveDc,
					Damage = now.Damage,
					DamageType = now.DamageType,
					Half = now.Half,
					Condition = now.Condition,
					Stops = now.Stops,
					Reveal = now.Reveal
				};
				trapDraftFor = trap.Id;
				trapError = null;
			}
			return trapDraft;
		}

		private async Task SaveTrapAsync(MapTokenDto trap)
		{
			if (map is null || trapDraft is null)
			{
				return;
			}
			//	No save: nothing that depends on it
			if (trapDraft.SaveAbility == 0)
			{
				trapDraft.Damage = null;
				trapDraft.Condition = null;
			}
			if (MapTraps.Clean(trapDraft) is not { } clean)
			{
				trapError = UiText.TrapInvalid(Lang);
				return;
			}
			busy = true;
			localEdits++;
			var result = await Campaigns.SaveTrapAsync(CampaignId, map.Id, trap.Id, clean);
			busy = false;
			if (!result.Ok)
			{
				trapError = UiText.TrapInvalid(Lang);
				return;
			}
			trapError = null;
			trapDraft = null;
			trapDraftFor = null;
			toolTab = null;
			await RefreshAsync();
		}

		private void SetTrapAbility(string? value)
		{
			if (trapDraft is not null && int.TryParse(value, out var ability) && ability is >= 0 and <= 6)
			{
				trapDraft.SaveAbility = ability;
			}
		}

		private void SetTrapSpot(string? value)
		{
			if (trapDraft is not null)
			{
				trapDraft.SpotSkill = value == nameof(TrapSpot.Investigation) ? TrapSpot.Investigation : TrapSpot.Perception;
			}
		}

		//	A trap sprung since this screen last looked: a notice (and a browser notification), once
		private void ApplyTrap(MapTrapSprungDto? sprung, bool first)
		{
			if (!Table || sprung is null || sprung.At == trapSeen)
			{
				return;
			}
			trapSeen = sprung.At;
			if (first)
			{
				return;
			}
			_ = TrapNoticeAsync(sprung);
		}

		private async Task TrapNoticeAsync(MapTrapSprungDto sprung)
		{
			trapNotice = sprung;
			var mine = ++trapNoticeId;
			await InvokeAsync(StateHasChanged);
			try
			{
				await JS.InvokeVoidAsync("rfLive.notify", UiText.TrapSprungTitle(Lang), UiText.TrapSprung(sprung.Trap, sprung.Token, Lang), $"campaigns/{CampaignId}/vtt", $"trap:{sprung.At:O}");
			}
			catch (JSException)
			{
			}
			catch (InvalidOperationException)
			{
				//	Prerendering or the table already closed
			}
			//	The masters keep it until they close it or a while passes; the players for a moment
			await Task.Delay(RunsTheTable ? TimeSpan.FromSeconds(30) : TimeSpan.FromSeconds(6));
			if (mine == trapNoticeId)
			{
				trapNotice = null;
				await InvokeAsync(StateHasChanged);
			}
		}

		private void CloseTrapNotice()
		{
			trapNotice = null;
			trapNoticeId++;
		}

		//	A master reveals the trap to the players from the notice
		private async Task RevealTrapAsync(MapTrapSprungDto sprung)
		{
			if (tokens.FirstOrDefault(t => t.Id == sprung.TrapId) is { } trap && trap.Hidden)
			{
				await SaveTokenAsync(trap, trap with { Hidden = false });
			}
			trapNotice = sprung with { Revealed = true };
		}
	}
}
