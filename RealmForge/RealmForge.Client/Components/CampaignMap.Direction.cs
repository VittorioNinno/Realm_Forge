using Microsoft.JSInterop;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The direction of the narrative passages at the table: when the masters show a new map or start a scene, every
	///	screen raises a curtain for a moment with the name of the location (and its atmospheric line), over the table
	///	and without stopping it. It follows the level of the visual effects: none when they are off.
	///	</summary>
	public partial class CampaignMap
	{
		///	<summary>The scene curtain on screen: when it was raised and the title and subtitle it shows.</summary>
		private sealed record CurtainShown(DateTimeOffset At, string Title, string? Subtitle);

		private CurtainShown? curtain;
		private DateTimeOffset? curtainSeen;

		//	The atmospheric line of the map, in the settings of the masters
		private string mapSubtitle = string.Empty;

		private void ApplyCurtain(MapCurtainDto? raised)
		{
			if (!Table || raised is null || raised.At == curtainSeen)
			{
				return;
			}
			curtainSeen = raised.At;
			_ = RaiseCurtainAsync(raised);
		}

		private async Task RaiseCurtainAsync(MapCurtainDto raised)
		{
			try
			{
				if (await JS.InvokeAsync<string>("rfFx.level") == "off")
				{
					return;
				}
			}
			catch (JSException)
			{
				return;
			}
			var title = raised.Title;
			if (raised.HandoutId is { } handoutId)
			{
				var handout = sceneHandout?.Id == handoutId ? sceneHandout : await Campaigns.GetHandoutAsync(CampaignId, handoutId, Lang);
				title = handout?.Title;
			}
			if (string.IsNullOrWhiteSpace(title) || raised.At != curtainSeen)
			{
				return;
			}
			var shown = new CurtainShown(raised.At, title, raised.Subtitle);
			curtain = shown;
			await InvokeAsync(StateHasChanged);
			await Task.Delay(TableDirection.CurtainShown);
			if (curtain == shown)
			{
				curtain = null;
				await InvokeAsync(StateHasChanged);
			}
		}
	}
}
