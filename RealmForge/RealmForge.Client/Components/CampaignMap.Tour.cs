using Microsoft.AspNetCore.Components;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	The guide of the tutorial campaign at the table: it is drawn inside the table (so that it stays on screen when the
	///	table goes full screen) and its steps open what they talk about before it is lit: a panel of the masters, the
	///	dice, the log, the initiative, a tool, the lights, a token's card or its quick sheet on a tab. Leaving the step,
	///	the table goes back to how it was (what was opened for the step closes again).
	///	</summary>
	public partial class CampaignMap
	{
		//	Drawn over the table, inside it
		[Parameter] public RenderFragment? Overlay { get; set; }

		///	<summary>
		///	How the table looked before a step of the guide opened something
		///	</summary>
		private sealed record TourState(string Tool, string? Panel, List<string> Tools, List<Guid> Sheets, Guid? SheetId, bool Folded,
			bool DiceOpen, bool DiceMin, bool LogOpen, bool LogMin, bool InitCollapsed, bool LightBar, Guid? Info, string? ToolTab, bool MoreDock,
			Dictionary<Guid, string> QsTabs);

		private TourState? beforeTour;

		//	A fight the guide started to show the turns (ended when the guide leaves the table)
		private bool tourFight;

		//	The map on the table, for the guide's demo tokens
		public Guid? TourMapId => map?.Id;

		//	The map read again (the guide added or took away its demo tokens)
		public Task TourRefreshAsync() => map is null ? Task.CompletedTask : RefreshAsync();

		//	The guide leaves the table: the fight it started ends
		public async Task TourCleanupAsync()
		{
			if (tourFight && combat is not null && map is not null)
			{
				await Campaigns.EndCombatAsync(CampaignId, map.Id, Lang);
				combat = null;
			}
			tourFight = false;
		}

		//	What a step of the guide asks to see: none, hub, dice, log, init, light, a panel of the masters (tokens,
		//	encounters…), tool:<name>, card:<monster|prop>[:conditions|more], sheet:monster[:<tab>]
		public async Task TourAction(string action)
		{
			beforeTour ??= new TourState(tool, panel, openTools.ToList(), openSheets.ToList(), sheetTokenId, drawerFolded,
				diceOpen, diceMin, logOpen, logMin, initCollapsed, lightBar, infoToken, toolTab, moreDock, new Dictionary<Guid, string>(qsTabs));
			//	A creature called in the step before and not placed yet: let go
			if (summoning is not null)
			{
				summoning.Placed.Clear();
				await StopSummonAsync();
			}
			//	Several at once: "fight+sheet:hero:actions"
			foreach (var one in action.Split('+', StringSplitOptions.RemoveEmptyEntries))
			{
				await TourOneAsync(one);
			}
			StateHasChanged();
		}

		private async Task TourOneAsync(string action)
		{
			var parts = action.Split(':');
			switch (parts[0])
			{
				case "none":
					panel = null;
					break;
				case "hub":
					//	The panels of the masters: on a phone behind their own button, else the bar of tools shows them
					panel = phone ? "hub" : null;
					break;
				case "dice":
					if (diceDocked || phone)
					{
						OpenDrawer("dice");
					}
					else
					{
						diceOpen = true;
						diceMin = false;
					}
					break;
				case "log":
					unreadRolls = 0;
					if (logDocked || phone)
					{
						OpenDrawer("log");
					}
					else
					{
						logOpen = true;
						logMin = false;
					}
					break;
				case "init":
					initCollapsed = false;
					if (phone)
					{
						panel = null;
					}
					break;
				case "light" when RunsTheTable && map is not null:
					lightBar = true;
					panel = phone ? null : panel;
					break;
				case "tool" when parts.Length > 1:
					await SetToolAsync(parts[1]);
					break;
				case "card" when TourToken(parts.ElementAtOrDefault(1)) is { } carded:
					//	card:<who>[:more | :<tab of the dock>]
					panel = phone ? null : panel;
					if (infoToken != carded.Id)
					{
						await TokenClicked(carded.Id.ToString());
					}
					var dockTab = parts.ElementAtOrDefault(2);
					moreDock = dockTab == "more";
					toolTab = null;
					if (dockTab is { Length: > 0 } and not "more")
					{
						Tab(dockTab);
					}
					break;
				case "fight" when RunsTheTable:
					await TourFightAsync();
					break;
				case "give" when TourToken("hero") is { Inspired: true } giver:
					//	The Inspiration token's list of companions to give it to
					givingFrom = giver.Id;
					break;
				case "snapshot" when CanSnapshot:
					OpenSnapshot();
					break;
				case "aim" when TourToken("hero") is { } archer && StatsOf(archer)?.Sheet is { Attacks.Count: > 0 } archerSheet:
					//	The attack with the longest reach, aimed: every target carries its distance, cover and range
					await StartAimAsync(archer, archerSheet.Attacks.OrderByDescending(a => a.Reach?.Range ?? 0).First());
					//	The line of fire to the first foe, as if the pointer were over it
					aimHover = TourToken(null)?.Id;
					break;
				case "sheet" when TourToken(parts.ElementAtOrDefault(1)) is { } sheeted && HasSheet(sheeted):
					infoToken = null;
					OpenSheet(sheeted);
					if (parts.ElementAtOrDefault(2) is { } tab)
					{
						qsTabs[sheeted.Id] = tab;
					}
					break;
				default:
					if (IsToolPanel(action) && RunsTheTable)
					{
						OpenDrawer(action);
					}
					break;
			}
		}

		//	A fight under way on the hero's turn, to show the turn, the attacks and the next turn: started (initiative
		//	rolled for everyone) when there is none
		private async Task TourFightAsync()
		{
			if (map is null)
			{
				return;
			}
			if (combat is null)
			{
				var chosen = FightableTokens.Where(t => !t.Hidden).Select(t => t.Id).ToList();
				if (chosen.Count == 0 || !(await Campaigns.QuickCombatAsync(CampaignId, map.Id, chosen)).Ok)
				{
					return;
				}
				tourFight = true;
				await RefreshAsync();
			}
			//	A fight already under way (left from before): the hero joins it
			if (TourToken("hero") is { } joining && !InFight(joining))
			{
				await CombatCallAsync(() => Campaigns.JoinFightAsync(CampaignId, map.Id, joining.Id));
			}
			if (combat is { Round: <= 0 })
			{
				await RollAllAsync();
				await BeginCombatAsync();
				await RefreshAsync();
			}
			//	On to the hero's turn (once round the order at most)
			var hero = TourToken("hero");
			for (var i = 0; hero is not null && combat is not null && i < combat.Order.Count && combat.CurrentId is { } current
				&& combat.Order.FirstOrDefault(o => o.Id == current)?.TokenId != hero.Id; i++)
			{
				await Campaigns.NextTurnAsync(CampaignId, map.Id, Lang);
				await RefreshAsync();
			}
		}

		//	The step left: the table as it was before the guide opened anything
		public async Task TourRestore()
		{
			if (beforeTour is not { } was)
			{
				return;
			}
			beforeTour = null;
			//	What the guide aimed, gave or opened for a step goes away with it
			CancelAim();
			givingFrom = null;
			snapOpen = false;
			if (tool != was.Tool)
			{
				await SetToolAsync(was.Tool);
			}
			panel = was.Panel;
			openTools.Clear();
			openTools.AddRange(was.Tools);
			openSheets.Clear();
			openSheets.AddRange(was.Sheets);
			sheetTokenId = was.SheetId;
			drawerFolded = was.Folded;
			(diceOpen, diceMin, logOpen, logMin) = (was.DiceOpen, was.DiceMin, was.LogOpen, was.LogMin);
			initCollapsed = was.InitCollapsed;
			lightBar = was.LightBar;
			infoToken = was.Info;
			toolTab = was.ToolTab;
			moreDock = was.MoreDock;
			qsTabs.Clear();
			foreach (var (id, tab) in was.QsTabs)
			{
				qsTabs[id] = tab;
			}
			StateHasChanged();
		}

		//	The token a step talks about: a monster on the map (the one the master looks at first, if any), or an object
		//	(a door, a chest)
		private MapTokenDto? TourToken(string? what) => what switch
		{
			"trap" => tokens.FirstOrDefault(t => t.PropType == PropType.Trap),
			"hero" => tokens.Where(t => t.Kind == TokenKind.Character && !t.Hidden).OrderBy(t => t.Y).ThenBy(t => t.X).FirstOrDefault(),
			"ally" => tokens.Where(t => t.Kind == TokenKind.Npc && !t.Hidden).OrderBy(t => t.Y).ThenBy(t => t.X).FirstOrDefault(),
			"prop" => tokens.Where(t => t.PropType is not null && t.PropType != PropType.Item && !t.Hidden)
				.OrderBy(t => t.PropType == PropType.Chest ? 0 : 1).ThenBy(t => t.Y).ThenBy(t => t.X).FirstOrDefault(),
			_ => tokens.FirstOrDefault(t => t.Id == infoToken && IsTourCreature(t))
				?? tokens.Where(t => IsTourCreature(t) && !t.Hidden).OrderBy(t => t.Y).ThenBy(t => t.X).FirstOrDefault()
		};

		private static bool IsTourCreature(MapTokenDto t) => t.PropType is null && t.Kind == TokenKind.Monster;
	}
}
