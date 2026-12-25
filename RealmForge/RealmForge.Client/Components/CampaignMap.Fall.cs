using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	A token that reaches 0 hit points: a creature is defeated, a character is dying (down, with the death saves). The
	///	state is on the token whatever the visual effects level is (a class, drawn by the stylesheet); the effect of the
	///	fall (rfVtt.fall) plays once, when the token goes from standing to down, and is quiet with the effects off.
	///	</summary>
	public partial class CampaignMap
	{
		private const string FallDefeated = "defeated";
		private const string FallDying = "dying";

		//	What each token looked like the last time we looked: a token that was standing and is down now has just fallen
		private readonly Dictionary<Guid, string?> fallState = new();
		private bool fallKnown;

		//	"defeated" for a creature at 0 hit points, "dying" for a character knocked out, nothing otherwise
		private string? FallOf(MapTokenDto t)
		{
			if (t.PropType is not null || t.Kind is TokenKind.Prop or TokenKind.Marker)
			{
				return null;
			}
			if (t.CharacterId is not null)
			{
				return IsDown(t) || t.SheetHp is <= 0 && t.SheetMaxHp is > 0 || KnockedOut(t) ? FallDying : null;
			}
			return IsDown(t) ? FallDefeated : null;
		}

		private string? FallClass(MapTokenDto t) => FallOf(t) is { } fall ? $"fell-{fall}" : null;

		//	The tokens as they are now: the ones that just fell play their effect (not on the first look, nor for tokens that appear already down)
		private void NoteFalls()
		{
			var fallen = new List<(Guid Id, string Kind)>();
			foreach (var t in tokens)
			{
				var now = FallOf(t);
				if (fallKnown && now is not null && fallState.TryGetValue(t.Id, out var before) && before is null)
				{
					fallen.Add((t.Id, now));
				}
				fallState[t.Id] = now;
			}
			fallKnown = true;
			foreach (var (id, kind) in fallen)
			{
				_ = ShowFallAsync(id, kind);
			}
		}

		private async Task ShowFallAsync(Guid tokenId, string kind)
		{
			await DiceActivity.WhenIdleAsync(TimeSpan.FromMilliseconds(350), TimeSpan.FromSeconds(12));
			try
			{
				await JS.InvokeVoidAsync("rfVtt.fall", stageElement, tokenId, kind, kind == FallDying ? UiText.FallDying(Lang) : UiText.FallDefeated(Lang));
			}
			catch (JSException)
			{
			}
		}
	}
}
