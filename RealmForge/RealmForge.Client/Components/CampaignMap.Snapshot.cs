using System.Net;
using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The Snapshot button of the table: a clean picture of the map and its tokens (rfSnap composes it from the layers of
	///	the board, with no bars, tooltips, hints, aim tags or rulers), kept with the session being played. A master's
	///	snapshot is made with the board switched to the players' view (restored whatever happens): the picture is read by
	///	every member in the recap, so it must not show what is behind the screen.
	///	</summary>
	public partial class CampaignMap
	{
		///	<summary>
		///	What the browser returns for a snapshot of the table: the picture and its thumbnail as data URLs, the size, or an error.
		///	</summary>
		private sealed record SnapResult(string? Image, string? Thumb, int Width, int Height, string? Error);

		private bool snapOpen;
		private bool snapBusy;
		private bool snapWholeMap;
		private string snapCaption = string.Empty;
		private string? snapError;

		//	On the table, with a map on show (not a scene, not the phone used as a controller)
		private bool CanSnapshot => Table && map is not null && sceneHandout is null && !ControllerShown && SessionSnapshots.CanTake(Role);

		private void OpenSnapshot()
		{
			snapError = null;
			snapCaption = string.Empty;
			snapOpen = true;
		}

		private async Task TakeSnapshotAsync()
		{
			if (snapBusy || map is null)
			{
				return;
			}
			var caption = SessionSnapshots.CleanCaption(snapCaption);
			if (caption is null)
			{
				snapError = UiText.SnapFailed(Lang);
				return;
			}
			snapBusy = true;
			snapError = null;
			var master = SessionSnapshots.NeedsPlayerView(Role);
			var before = previewPlayers;
			SnapResult? shot = null;
			try
			{
				if (master && !previewPlayers)
				{
					//	The masters' board as the players see it: hidden tokens gone, the fog solid
					previewPlayers = true;
					await InvokeAsync(StateHasChanged);
					await Task.Delay(250);
				}
				shot = await JS.InvokeAsync<SnapResult>("rfSnap.capture", new
				{
					mode = snapWholeMap ? "map" : "view",
					maxEdge = SessionSnapshots.MaxEdge,
					thumbEdge = SessionSnapshots.ThumbEdge,
					playerView = master
				});
			}
			catch (JSException)
			{
			}
			catch (InvalidOperationException)
			{
			}
			finally
			{
				//	Whatever happened, the board is as it was
				previewPlayers = before;
				await InvokeAsync(StateHasChanged);
			}

			if (shot is not { Image: { Length: > 0 } image, Thumb: { Length: > 0 } thumb, Error: null })
			{
				snapError = shot?.Error == "too-big" ? UiText.SnapTooBig(Lang) : UiText.SnapFailed(Lang);
				snapBusy = false;
				return;
			}
			_ = JS.InvokeVoidAsync("rfSnap.flash");
			var (saved, status) = await Campaigns.AddSnapshotAsync(CampaignId, new NewSessionSnapshotDto
			{
				Image = image, Thumb = thumb, Width = shot.Width, Height = shot.Height, Caption = caption, MapName = map.Name
			});
			snapBusy = false;
			if (saved is null)
			{
				snapError = status switch
				{
					HttpStatusCode.Conflict => UiText.SnapNoSession(Lang),
					HttpStatusCode.BadRequest => UiText.SnapTooMany(Lang),
					_ => UiText.SnapFailed(Lang)
				};
				return;
			}
			snapOpen = false;
			await NoticeAsync(UiText.SnapSaved(Lang), false);
		}
	}
}
