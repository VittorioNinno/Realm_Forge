using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The X-card at the table: anyone touches it from the dock, and every screen shows for a few seconds that someone did,
	///	without saying who; it does not follow the level of the visual effects, since it must always be seen.
	///	</summary>
	public partial class CampaignMap
	{
		//	The last touch of the X-card handled, and the one on screen
		private DateTimeOffset? xcardSeen;
		private DateTimeOffset? xcardShown;

		//	A touch on its way, and the line that tells the account it went
		private bool xcardBusy;
		private string? xcardNote;

		private void ApplyXCard(DateTimeOffset? touched)
		{
			if (!Table || touched is null || touched == xcardSeen)
			{
				return;
			}
			xcardSeen = touched;
			_ = ShowXCardAsync(touched.Value);
		}

		private async Task ShowXCardAsync(DateTimeOffset at)
		{
			xcardShown = at;
			await InvokeAsync(StateHasChanged);
			await Task.Delay(SafetyRules.XCardFresh);
			if (xcardShown == at)
			{
				xcardShown = null;
				await InvokeAsync(StateHasChanged);
			}
		}

		private void DismissXCard() => xcardShown = null;

		private async Task TouchXCardAsync()
		{
			if (xcardBusy)
			{
				return;
			}
			xcardBusy = true;
			var ok = (await Campaigns.TouchXCardAsync(CampaignId)).Ok;
			xcardBusy = false;
			var note = ok ? UiText.XCardSent(Lang) : UiText.SafetyFailed(Lang);
			xcardNote = note;
			StateHasChanged();
			await Task.Delay(TimeSpan.FromSeconds(4));
			if (xcardNote == note)
			{
				xcardNote = null;
				StateHasChanged();
			}
		}
	}
}
