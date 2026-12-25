using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The table in person: the map on the shared screen (a TV, a projector), the phone of each player a board of its own
	///	(TableController). Chosen from the address (?mode=controller) or from the phone's header, and kept by the browser
	///	for the campaign; on a wide screen the usual table shows whatever was chosen. The heavy map is not drawn on the
	///	board: its state still comes with the table's long poll, so the board follows every change, and what it does (a
	///	roll, hit points, an ability used) reaches the shared screen and the masters the same way, at once.
	///	The other side: the shared screen and the masters' table show over a token the hit points it gained or lost on
	///	another device, and the name of an ability used from a board.
	///	</summary>
	public partial class CampaignMap
	{
		//	?mode=controller: open this table as the player's board
		[Parameter] public bool ControllerAsked { get; set; }

		private bool controllerChosen;
		private ControllerTab controllerTab = ControllerTab.Actions;
		private Guid? controllerTokenId;

		//	The dice of the board: the die, how many, the modifier, the last roll made here
		private int ctrlSides = 20;
		private int ctrlCount = 1;
		private int ctrlModifier;
		private bool ctrlRolling;
		private CampaignRollDto? ctrlLast;
		private string? ctrlError;

		private bool ControllerOffered => Table && TableController.Offered(Role, Screen);

		private bool ControllerShown => Table && TableController.Shows(controllerChosen, phone, Role, Screen);

		private string ControllerKey => $"{TableController.StorageKey}:{CampaignId:N}";

		//	The tokens of the account on this map, and the one the board plays
		private IEnumerable<MapTokenDto> MyTokens => tokens.Where(t => t.Controlled || CharacterOf(t)?.IsMine == true);

		private MapTokenDto? ControllerToken => TableController.Pick(MyTokens, controllerTokenId);

		private string CtrlExpression => TableController.Expression(ctrlCount, ctrlSides, ctrlModifier);

		//	Asked by the address, or chosen before on this browser
		private async Task LoadControllerAsync()
		{
			if (!ControllerOffered)
			{
				return;
			}
			try
			{
				controllerChosen = ControllerAsked || await JS.InvokeAsync<string?>("localStorage.getItem", ControllerKey) == "1";
			}
			catch (JSException)
			{
				controllerChosen = ControllerAsked;
			}
			if (controllerChosen)
			{
				await SaveControllerAsync();
			}
		}

		private async Task SaveControllerAsync()
		{
			try
			{
				await JS.InvokeVoidAsync("localStorage.setItem", ControllerKey, controllerChosen ? "1" : "0");
			}
			catch (JSException)
			{
			}
		}

		private async Task SetControllerAsync(bool on)
		{
			if (on == controllerChosen)
			{
				return;
			}
			if (on)
			{
				//	The map leaves the page: its listeners with it
				await DetachStageAsync();
				infoToken = null;
				panel = null;
				CancelAim();
				CancelCast();
			}
			else
			{
				fitPending = true;
				autoFit = true;
			}
			controllerChosen = on;
			await SaveControllerAsync();
			StateHasChanged();
		}

		private async Task DetachStageAsync()
		{
			if (string.IsNullOrEmpty(stageElement.Id) || attachedTo is null)
			{
				return;
			}
			try
			{
				await JS.InvokeVoidAsync("rfVtt.detach", stageElement);
			}
			catch (JSException)
			{
			}
			attachedTo = null;
		}

		private void PickControllerToken(Guid id)
		{
			controllerTokenId = id;
			hpAmount = null;
			featureNote = null;
		}

		//	What the board shows needs the numbers of its token (the quick sheet) and, for a character, its vitals
		private void LoadControllerData()
		{
			if (!ControllerShown || ControllerToken is not { } t)
			{
				return;
			}
			if (CanRoll(t) || HasSheet(t))
			{
				_ = LoadStatsAsync(t);
				//	The quick sheet of the board opens on what the character can do
				qsTabs.TryAdd(t.Id, "actions");
			}
			if (t.CharacterId is { } id && !charVitals.ContainsKey(id))
			{
				_ = LoadVitalsAsync(id);
			}
		}

		private void StepCount(int by) => ctrlCount = Math.Clamp(ctrlCount + by, 1, TableController.MaxCount);

		private void StepModifier(int by) => ctrlModifier = Math.Clamp(ctrlModifier + by, -TableController.MaxModifier, TableController.MaxModifier);

		//	A roll of the board: in the open, as the character played (or the account's first one); it tumbles on the
		//	shared screen and in everyone's log with the next answer of their long poll
		private async Task ControllerRollAsync()
		{
			if (ctrlRolling)
			{
				return;
			}
			ctrlRolling = true;
			ctrlError = null;
			var character = ControllerToken?.CharacterId ?? Characters.FirstOrDefault(c => c.IsMine && c.Active)?.Character.Id;
			var (roll, _) = await Campaigns.RollAsync(CampaignId, new NewCampaignRollDto { Expression = CtrlExpression, CharacterId = character });
			ctrlRolling = false;
			if (roll is null)
			{
				ctrlError = UiText.ControllerRollFailed(Lang);
				return;
			}
			ctrlLast = roll;
			rollLog?.Add(roll);
			_ = NoteInspiredRollAsync(roll);
		}

		//	An ability used from the board: its name over the token for the shared screen and the masters (best effort: a
		//	quiet table or a second use in the same moment shows nothing more)
		private async Task AnnounceAbilityAsync(MapTokenDto t, string name)
		{
			if (!ControllerShown || map is null || !CanEmote(t) || TableController.AbilityText(name) is not { } text)
			{
				return;
			}
			if (DateTimeOffset.UtcNow - lastEmote < MapSignals.EmoteEvery)
			{
				return;
			}
			lastEmote = DateTimeOffset.UtcNow;
			ShowEmote(new MapEmoteDto(t.Id, EmoteKind.Ability, text, DateTimeOffset.UtcNow));
			await Campaigns.EmoteAsync(CampaignId, map.Id, t.Id, EmoteKind.Ability, text);
		}

		// ----- The hit points that changed elsewhere, shown over their tokens -----

		//	The tokens whose hit points this screen changed itself (it showed them already), and when
		private readonly Dictionary<Guid, DateTime> hpChangedHere = new();

		private void NoteHpHere(Guid tokenId) => hpChangedHere[tokenId] = DateTime.UtcNow;

		//	The shared screen and the masters see over a token what it gained or lost on another device (a phone)
		private void ShowHpChanges(Dictionary<Guid, int> before, Guid? struck)
		{
			if (!Table || !(Screen || RunsTheTable) || before.Count == 0)
			{
				return;
			}
			foreach (var old in hpChangedHere.Where(h => DateTime.UtcNow - h.Value > TimeSpan.FromSeconds(6)).Select(h => h.Key).ToList())
			{
				hpChangedHere.Remove(old);
			}
			var skip = hpChangedHere.Keys.ToHashSet();
			if (struck is { } s)
			{
				skip.Add(s);
			}
			foreach (var change in TableController.Changes(before, TableController.Snapshot(tokens), skip))
			{
				_ = ShowStrikeAsync(change.TokenId, change.Delta > 0 ? "heal" : "hit", TableController.Label(change));
			}
		}
	}
}
