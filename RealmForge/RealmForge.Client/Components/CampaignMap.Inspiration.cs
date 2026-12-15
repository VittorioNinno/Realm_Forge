using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The Inspiration token of the characters at the table (InspirationRules, decided by the server): its owner lights it
	///	up for the next d20 test or gives it to another character on the map; a master gives or takes it from the token's
	///	pop-up or the initiative order. Every move shows on every screen: the token flies from a character to the other,
	///	appears, fades or bursts, with a notice (a browser notice too when the tab is in the background).
	///	</summary>
	public partial class CampaignMap
	{
		private DateTimeOffset? inspirationSeen;

		//	The token whose "give to…" list is open, and the notice of the last move
		private Guid? givingFrom;
		private string? inspirationNotice;
		private bool inspirationNoticeError;
		private int inspirationNoticeId;

		//	Whose Inspiration the account handles: its own characters (lit up, given), everybody's for a master (given, taken)
		private bool OwnsInspiration(MapTokenDto t) => t.CharacterId is not null && CharacterOf(t) is { IsMine: true };

		private bool CanArmInspiration(MapTokenDto t) => t.Inspired && InspirationRules.CanUse(Role, OwnsInspiration(t));

		private bool CanGrantInspiration(MapTokenDto t) => t.CharacterId is not null && InspirationRules.CanGrant(Role);

		//	The other characters on the map who could receive it (none holds two)
		private IEnumerable<MapTokenDto> InspirationReceivers(MapTokenDto from) => tokens
			.Where(t => t.Id != from.Id && t.CharacterId is { } id && id != from.CharacterId && !t.Hidden && !t.Inspired && t.PropType is null)
			.GroupBy(t => t.CharacterId)
			.Select(g => g.First())
			.OrderBy(t => t.Label, StringComparer.CurrentCultureIgnoreCase);

		private Task ToggleArmAsync(MapTokenDto t) =>
			InspireAsync(t, t.InspirationArmed ? InspirationAction.Disarm : InspirationAction.Arm, null);

		private Task ToggleGrantAsync(MapTokenDto t) =>
			InspireAsync(t, t.Inspired ? InspirationAction.Take : InspirationAction.Grant, null);

		private void ToggleGiving(MapTokenDto t) => givingFrom = givingFrom == t.Id ? null : t.Id;

		private async Task GiveInspirationAsync(MapTokenDto from, MapTokenDto to)
		{
			givingFrom = null;
			await InspireAsync(from, InspirationAction.Give, to.Id);
		}

		private async Task InspireAsync(MapTokenDto t, InspirationAction action, Guid? toTokenId)
		{
			if (map is null || busy)
			{
				return;
			}
			busy = true;
			localEdits++;
			var (move, error) = await Campaigns.InspirationAsync(CampaignId, map.Id, t.Id, new InspirationActionDto { Action = action, ToTokenId = toTokenId }, Lang);
			busy = false;
			if (error is not null)
			{
				_ = NoticeAsync(error.Length > 0 ? error : UiText.MapSaveFailed(Lang), true);
			}
			else if (move is { Kind: not InspirationMove.None })
			{
				//	Shown here at once; the other screens see it with the next state of the map
				inspirationSeen = move.At;
				await ShowInspirationAsync(move, false);
			}
			await RefreshAsync();
		}

		//	A roll that spent the token (the server says so): the token goes dark here at once; the burst comes with the next
		//	state of the map, as on every other screen
		private async Task NoteInspiredRollAsync(CampaignRollDto roll)
		{
			if (roll.Inspired)
			{
				await RefreshAsync();
			}
		}

		//	The last move kept on the map, from the state polled: shown once, not when the table is first opened
		private void ApplyInspiration(MapInspirationDto? move, bool first)
		{
			if (move is null || move.At == inspirationSeen)
			{
				return;
			}
			inspirationSeen = move.At;
			if (!first)
			{
				_ = ShowInspirationAsync(move, true);
			}
		}

		private async Task ShowInspirationAsync(MapInspirationDto move, bool fromOthers)
		{
			var from = move.FromTokenId is { } f ? tokens.FirstOrDefault(t => t.Id == f) : null;
			var to = move.ToTokenId is { } d ? tokens.FirstOrDefault(t => t.Id == d) : null;
			var kind = move.Kind switch
			{
				InspirationMove.Given => "give",
				InspirationMove.Granted => "grant",
				InspirationMove.Taken => "take",
				InspirationMove.Spent => "spend",
				_ => null
			};
			if (kind is null)
			{
				return;
			}
			var text = UiText.VttInspirationMoved(move.Kind, from?.Label, to?.Label, Lang);
			_ = NoticeAsync(text, false);
			try
			{
				//	A spent token waits for the dice to rest, as the strike of an attack
				if (move.Kind == InspirationMove.Spent)
				{
					await DiceActivity.WhenIdleAsync(TimeSpan.FromMilliseconds(350), TimeSpan.FromSeconds(12));
				}
				await JS.InvokeVoidAsync("rfVtt.inspire", stageElement, move.FromTokenId?.ToString(), move.ToTokenId?.ToString(), kind);
				if (fromOthers)
				{
					await JS.InvokeVoidAsync("rfLive.notify", UiText.VttInspiration(Lang), text,
						$"campaigns/{CampaignId}/vtt", $"inspiration:{move.At.UtcTicks}");
				}
			}
			catch (JSException)
			{
			}
			catch (InvalidOperationException)
			{
				//	Prerendering or the table already closed
			}
		}

		//	The notice over the table, for a few seconds (the last one wins)
		private async Task NoticeAsync(string text, bool error)
		{
			inspirationNotice = text;
			inspirationNoticeError = error;
			var id = ++inspirationNoticeId;
			await InvokeAsync(StateHasChanged);
			await Task.Delay(TimeSpan.FromSeconds(4));
			if (id == inspirationNoticeId)
			{
				inspirationNotice = null;
				await InvokeAsync(StateHasChanged);
			}
		}
	}
}
