using RealmForge.Shared.DTOs;

namespace RealmForge.Shared.Campaigns;

///	<summary>
///	The tabs of the phone used as a controller: actions and dice, hit points with resources and conditions, handouts
///	with the party's treasure.
///	</summary>
public enum ControllerTab
{
	Actions = 0,
	Vitals = 1,
	Loot = 2
}

///	<summary>A change of hit points seen between two states of the table: the token and how much it gained or lost.</summary>
public sealed record HpChange(Guid TokenId, int Delta);

///	<summary>
///	The table in person: the map shown on the shared screen (a TV, a projector), each player's phone a board of its
///	own, without the map. The rules of that board: when it is offered and shown, which token it plays, the dice it rolls,
///	and the changes of hit points the other screens make visible.
///	</summary>
public static class TableController
{
	//	The value of ?mode= that opens the table as a controller, and the key the browser keeps the choice under
	public const string ModeQuery = "controller";

	//	The key the browser keeps the choice under
	public const string StorageKey = "rf-table-controller";

	//	The dice of the board, how many at once, and the modifier it adds
	public static readonly int[] Dice = { 4, 6, 8, 10, 12, 20, 100 };

	//	The most dice rolled at once
	public const int MaxCount = 10;

	//	The largest modifier
	public const int MaxModifier = 20;

	//	The quick amounts of healing and damage
	public static readonly int[] QuickAmounts = { 1, 5, 10 };

	///	<summary>A player at the table on their own device: the master and the shared screen keep the map.</summary>
	public static bool Offered(CampaignRole role, bool screen) => !screen && role == CampaignRole.Player;

	///	<summary>The board replaces the map on a phone only, when chosen; a wide screen keeps the usual table.</summary>
	public static bool Shows(bool chosen, bool phone, CampaignRole role, bool screen) => chosen && phone && Offered(role, screen);

	///	<summary>Whether the address asks for the controller (?mode=controller).</summary>
	public static bool Asked(string? mode) => string.Equals(mode?.Trim(), ModeQuery, StringComparison.OrdinalIgnoreCase);

	///	<summary>A tab from its name (the board remembers it as text); the actions when unknown.</summary>
	public static ControllerTab Tab(string? name) =>
		Enum.TryParse<ControllerTab>(name, ignoreCase: true, out var tab) && Enum.IsDefined(tab) ? tab : ControllerTab.Actions;

	///	<summary>
	///	The token the board plays: the one chosen while it is still one of the account's, else its first character, else
	///	the first token it controls; null when it has none on the map.
	///	</summary>
	public static MapTokenDto? Pick(IEnumerable<MapTokenDto> mine, Guid? chosen)
	{
		var list = mine.Where(t => t.PropType is null && t.Kind != TokenKind.Marker).ToList();
		return list.FirstOrDefault(t => t.Id == chosen)
			?? list.FirstOrDefault(t => t.CharacterId is not null)
			?? list.FirstOrDefault();
	}

	///	<summary>The roll of the board: "2d6+3"; the count and the modifier kept within bounds, an unknown die a d20.</summary>
	public static string Expression(int count, int sides, int modifier)
	{
		var n = Math.Clamp(count, 1, MaxCount);
		var die = Dice.Contains(sides) ? sides : 20;
		var plus = Math.Clamp(modifier, -MaxModifier, MaxModifier);
		return plus switch
		{
			> 0 => $"{n}d{die}+{plus}",
			< 0 => $"{n}d{die}{plus}",
			_ => $"{n}d{die}"
		};
	}

	///	<summary>The hit points a token shows the table: a character's from its sheet, a creature's its own.</summary>
	public static int? HpOf(MapTokenDto t) => t.CharacterId is not null ? t.SheetHp : t.Hp;

	///	<summary>The hit points of the tokens that show them, to compare with the next state.</summary>
	public static Dictionary<Guid, int> Snapshot(IEnumerable<MapTokenDto> tokens) =>
		tokens.Where(t => t.PropType is null).Select(t => (t.Id, Hp: HpOf(t))).Where(x => x.Hp is not null)
			.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First().Hp!.Value);

	///	<summary>
	///	What changed between two states: the tokens in both whose hit points moved, except those whose change is shown
	///	another way already (a strike of the server, a change made on this screen). A token that came or went is no change.
	///	</summary>
	public static List<HpChange> Changes(IReadOnlyDictionary<Guid, int> before, IReadOnlyDictionary<Guid, int> after, IReadOnlyCollection<Guid>? skip = null) =>
		after.Where(a => before.TryGetValue(a.Key, out var was) && was != a.Value && skip?.Contains(a.Key) != true)
			.Select(a => new HpChange(a.Key, a.Value - before[a.Key]))
			.OrderBy(c => c.TokenId)
			.ToList();

	///	<summary>What a change shows over its token: "+5" for healing, "−3" (a true minus sign) for damage.</summary>
	public static string Label(HpChange change) => change.Delta > 0 ? $"+{change.Delta}" : $"−{-change.Delta}";

	///	<summary>The words shown over the token when an ability is used from the board (an emote of its own kind).</summary>
	public static string? AbilityText(string? name) => MapSignals.CleanText(name);
}
