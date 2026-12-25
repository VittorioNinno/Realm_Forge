using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The quick signs at the table (MapSignals): pings of four kinds (look here, danger, go there with its way, a point
	///	of interest) picked in the bar of the ping tool or in a radial menu (held press, Alt+Shift+click), and emotes over
	///	a token of the account for a few seconds. Both reach the other screens with the table's state; the ruler stays
	///	personal.
	///	</summary>
	public partial class CampaignMap
	{
		//	The kind the ping tool sends, and the radial menu open at a point of the picture
		private PingKind pingKind = PingKind.Look;
		private (double X, double Y)? pingMenu;

		//	The emotes shown over the tokens: the newest of each token, until it fades
		private readonly Dictionary<Guid, MapEmoteDto> emotesShown = new();
		private readonly HashSet<(Guid, DateTimeOffset)> emotesSeen = new();
		private string emoteText = string.Empty;
		private DateTimeOffset lastEmote;

		private static readonly PingKind[] PingKinds = { PingKind.Look, PingKind.Danger, PingKind.Move, PingKind.Interest };
		private static readonly EmoteKind[] QuickEmotes = { EmoteKind.Alert, EmoteKind.Question, EmoteKind.Sleep };

		private static string PingIcon(PingKind kind) => kind switch
		{
			PingKind.Danger => "warning",
			PingKind.Move => "chevron-double-right",
			PingKind.Interest => "search",
			_ => "geo-alt"
		};

		private void SetPingKind(PingKind kind) => pingKind = kind;

		//	A ping from the map: kind -1 is the one picked in the ping tool's bar; for a "go there" ping the way comes from
		//	the drag (from → to) or else from the account's token to the point
		[JSInvokable]
		public Task Pinged(double x, double y, int kind, double? fromX, double? fromY)
		{
			var picked = kind < 0 ? pingKind : Enum.IsDefined((PingKind)kind) ? (PingKind)kind : PingKind.Look;
			double? angle = null;
			if (picked == PingKind.Move)
			{
				angle = fromX is { } fx && fromY is { } fy ? MapSignals.Heading(fx, fy, x, y) : null;
				if (angle is null && OwnTokenCenter() is { } own)
				{
					angle = MapSignals.Heading(own.X, own.Y, x, y);
				}
			}
			return SendPingAsync(x, y, picked, angle);
		}

		///	<summary>Opens the ping menu at a point of the map (a long press), unless the masters stopped the players.</summary>
		[JSInvokable]
		public Task PingMenuAt(double x, double y)
		{
			if (map is null || PlayersStopped)
			{
				return Task.CompletedTask;
			}
			pingMenu = (x, y);
			StateHasChanged();
			return Task.CompletedTask;
		}

		private Task PickPingAsync(PingKind kind)
		{
			if (pingMenu is not { } at)
			{
				return Task.CompletedTask;
			}
			pingMenu = null;
			return Pinged(at.X, at.Y, (int)kind, null, null);
		}

		private void ClosePingMenu() => pingMenu = null;

		private async Task SendPingAsync(double x, double y, PingKind kind, double? angle)
		{
			if (map is null || PlayersStopped)
			{
				return;
			}
			//	A player pings once every few seconds
			if (!RunsTheTable && DateTimeOffset.UtcNow - lastPing < MapRules.PingEvery)
			{
				return;
			}
			lastPing = DateTimeOffset.UtcNow;
			ShowPing(new MapPingDto(x, y, RunsTheTable ? PlayerColors.Master : MyColor, DateTimeOffset.UtcNow, kind, angle));
			StateHasChanged();
			await Campaigns.PingAsync(CampaignId, map.Id, x, y, kind, angle);
		}

		//	The middle of the token the account plays: the one open in the toolbar if it moves it, else its first one
		private (double X, double Y)? OwnTokenCenter()
		{
			var own = InfoToken is { } open && (open.Controlled || RunsTheTable) ? open : tokens.FirstOrDefault(t => t.Controlled && !t.Hidden);
			return own is null ? null : MapGeometry.Center(gridType, grid, offsetX, offsetY, own.X, own.Y, own.Size);
		}

		// ===== Emotes =====

		//	Whoever moves the token (a master: any of them), not while the masters keep the table quiet
		private bool CanEmote(MapTokenDto t) =>
			Table && t.PropType is null && t.Kind != TokenKind.Marker && (RunsTheTable || (t.Controlled && !t.Hidden && !PlayersStopped));

		private MapEmoteDto? EmoteOn(Guid tokenId) => emotesShown.GetValueOrDefault(tokenId);

		private async Task SendEmoteAsync(MapTokenDto t, EmoteKind kind)
		{
			if (map is null || !CanEmote(t))
			{
				return;
			}
			var text = kind == EmoteKind.Text ? MapSignals.CleanText(emoteText) : null;
			if (!MapSignals.Valid(kind, text) || (!RunsTheTable && DateTimeOffset.UtcNow - lastEmote < MapSignals.EmoteEvery))
			{
				return;
			}
			lastEmote = DateTimeOffset.UtcNow;
			var mine = new MapEmoteDto(t.Id, kind, text, DateTimeOffset.UtcNow);
			ShowEmote(mine);
			if (kind == EmoteKind.Text)
			{
				emoteText = string.Empty;
			}
			toolTab = null;
			var result = await Campaigns.EmoteAsync(CampaignId, map.Id, t.Id, kind, text);
			if (!result.Ok)
			{
				message = UiText.EmoteFailed(Lang);
			}
		}

		private Task EmoteKeyAsync(Microsoft.AspNetCore.Components.Web.KeyboardEventArgs e, MapTokenDto t) =>
			e.Key == "Enter" ? SendEmoteAsync(t, EmoteKind.Text) : Task.CompletedTask;

		//	What the table's state brought: the emotes not seen yet are shown (on the first load they are only noted)
		private void ApplyEmotes(List<MapEmoteDto>? emotes, bool first)
		{
			foreach (var e in emotes ?? new())
			{
				if (!emotesSeen.Add((e.TokenId, e.At)))
				{
					continue;
				}
				//	The account's own emote, back from the server with the server's time, is already on the token
				var shown = emotesShown.GetValueOrDefault(e.TokenId);
				var same = shown is not null && shown.Kind == e.Kind && shown.Text == e.Text && (e.At - shown.At).Duration() < MapSignals.EmoteKept;
				if (!first && !same && (shown is null || shown.At < e.At))
				{
					ShowEmote(e);
				}
			}
			if (emotesSeen.Count > 500)
			{
				emotesSeen.Clear();
				foreach (var e in emotes ?? new())
				{
					emotesSeen.Add((e.TokenId, e.At));
				}
			}
		}

		private void ShowEmote(MapEmoteDto emote)
		{
			emotesShown[emote.TokenId] = emote;
			emotesSeen.Add((emote.TokenId, emote.At));
			_ = Task.Delay(MapSignals.EmoteShown).ContinueWith(_ => InvokeAsync(() =>
			{
				if (emotesShown.TryGetValue(emote.TokenId, out var now) && now == emote)
				{
					emotesShown.Remove(emote.TokenId);
					StateHasChanged();
				}
			}));
		}
	}
}
