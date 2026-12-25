using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The short effects of a fight counted in rounds (RoundTimers, run by the server): a condition turned on with a
	///	duration, an effect named by hand (a spell, a feature) and the spells cast at the table that last rounds or a
	///	minute or two start one, tied to the turn of the target or of the caster; the badge on the token and the chips of
	///	the initiative order count the rounds left; when one ends every table gets a notice (a browser one too when the
	///	tab is in the background).
	///	</summary>
	public partial class CampaignMap
	{
		//	The duration of the next condition or effect in rounds (0: until removed), whose turn moves it, the name of a
		//	free effect, and the effects already announced
		private int timerRounds;
		private bool timerOnCaster;
		private string timerName = string.Empty;
		private readonly HashSet<Guid> timersSeen = new();
		private string? timerNotice;
		private int timerNoticeId;

		//	A fight under way (past the initiative phase) with this token in it
		private bool InRoundFight(MapTokenDto t) => combat is { Round: > 0 } && t.CombatantId is { } id && combat.Order.Any(o => o.Id == id);

		//	The token whose turn it is (the caster of what is started now), when it is not this one
		private MapTokenDto? CasterFor(MapTokenDto t)
		{
			var tokenId = combat?.Order.FirstOrDefault(o => o.Id == combat.CurrentId)?.TokenId;
			return tokenId is { } id && id != t.Id ? tokens.FirstOrDefault(k => k.Id == id) : null;
		}

		private string TimerName(TokenTimerDto t) => t.Condition is { } key ? UiText.ConditionName(key, Lang) : t.Name;

		private string TimerTitle(TokenTimerDto t) =>
			$"{UiText.TimerTitle(TimerName(t), t.Rounds, t.Total, Lang)} · {UiText.TimerAnchor(t.AnchorName, t.Tick == RoundTick.TurnStart, Lang)}";

		//	The badge on the board: the fewest rounds left among the effects of the token
		private static TokenTimerDto? NextToEnd(MapTokenDto t) => t.Timers?.OrderBy(x => x.Rounds).FirstOrDefault();

		///	<summary>
		///	A condition turned on with a duration in a fight: the server puts it on (on the sheet for a character) with its
		///	counter, tied to the target's turn (it ends at the end of its N-th turn) or to the caster's (whose turn it is).
		///	</summary>
		private async Task<bool> StartTimedConditionAsync(MapTokenDto t, string key)
		{
			if (map is null || timerRounds <= 0 || !InRoundFight(t) || key == EncounterRules.Concentrating)
			{
				return false;
			}
			var caster = timerOnCaster ? CasterFor(t) : null;
			await StartTimerAsync(t, new StartTimerDto { Condition = key, Rounds = timerRounds, AnchorTokenId = caster?.Id });
			return true;
		}

		//	A named effect (a spell or a feature not cast from the table) started by hand on the token
		private async Task StartNamedTimerAsync(MapTokenDto t)
		{
			var name = timerName.Trim();
			if (name.Length == 0)
			{
				return;
			}
			if (timerRounds <= 0)
			{
				castNote = UiText.TimerNeedsDuration(Lang);
				return;
			}
			var caster = timerOnCaster ? CasterFor(t) : null;
			await StartTimerAsync(t, new StartTimerDto
			{
				Name = name.Length > RoundTimers.MaxNameLength ? name[..RoundTimers.MaxNameLength] : name,
				Rounds = timerRounds,
				AnchorTokenId = caster?.Id
			});
			timerName = string.Empty;
		}

		///	<summary>
		///	A spell cast at the table in a fight whose duration is counted in rounds (1 round, up to 9 minutes): an effect
		///	on its caster, tied to the start of its turn (doubled by Extended Spell). Longer ones go on the game clock.
		///	</summary>
		private async Task StartSpellTimerAsync(MapTokenDto caster, SheetSpell spell, string? duration, bool extended)
		{
			if (map is null || !InRoundFight(caster) || RoundTimers.RoundsOf(duration) is not { } rounds)
			{
				return;
			}
			if (extended)
			{
				rounds = Math.Min(RoundTimers.MaxRounds, rounds * 2);
			}
			await StartTimerAsync(caster, new StartTimerDto
			{
				Name = spell.Name.Length > RoundTimers.MaxNameLength ? spell.Name[..RoundTimers.MaxNameLength] : spell.Name,
				SpellId = spell.Id,
				Concentration = spell.Concentration,
				Rounds = rounds,
				AnchorTokenId = caster.Id,
				Tick = RoundTick.TurnStart
			}, refresh: false);
		}

		private async Task StartTimerAsync(MapTokenDto t, StartTimerDto dto, bool refresh = true)
		{
			if (map is null)
			{
				return;
			}
			busy = true;
			localEdits++;
			var (_, error) = await Campaigns.StartTimerAsync(CampaignId, map.Id, t.Id, dto, Lang);
			busy = false;
			if (error is not null)
			{
				castNote = error.Length > 0 ? error : UiText.MapSaveFailed(Lang);
			}
			if (refresh)
			{
				await RefreshAsync();
			}
		}

		private async Task StopTimerAsync(TokenTimerDto timer)
		{
			if (map is null)
			{
				return;
			}
			busy = true;
			localEdits++;
			var result = await Campaigns.StopTimerAsync(CampaignId, map.Id, timer.Id, Lang);
			busy = false;
			if (!result.Ok)
			{
				message = UiText.MapSaveFailed(Lang);
			}
			await RefreshAsync();
		}

		//	The effects that ended at the last step of the initiative: a notice once each (not those found on opening)
		private void ApplyTimerEnds(MapCombatDto? fight, bool first)
		{
			if (fight?.Ended is not { Count: > 0 } ended)
			{
				return;
			}
			var fresh = ended.Where(e => timersSeen.Add(e.Id)).ToList();
			if (first || fresh.Count == 0)
			{
				return;
			}
			var text = string.Join(" · ", fresh.Select(e => UiText.TimerEnded(e.Condition is { } key ? UiText.ConditionName(key, Lang) : e.Name, e.Carrier, Lang)));
			_ = TimerNoticeAsync(text, fresh[0].Id);
		}

		private async Task TimerNoticeAsync(string text, Guid id)
		{
			timerNotice = text;
			var mine = ++timerNoticeId;
			await InvokeAsync(StateHasChanged);
			try
			{
				await JS.InvokeVoidAsync("rfLive.notify", UiText.TimerEndedTitle(Lang), text, $"campaigns/{CampaignId}/vtt", $"timer:{id}");
			}
			catch (JSException)
			{
			}
			catch (InvalidOperationException)
			{
				//	Prerendering or the table already closed
			}
			await Task.Delay(TimeSpan.FromSeconds(5));
			if (mine == timerNoticeId)
			{
				timerNotice = null;
				await InvokeAsync(StateHasChanged);
			}
		}
	}
}
