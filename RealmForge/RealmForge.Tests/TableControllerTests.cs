using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Rules;

namespace RealmForge.Tests;

public class TableControllerTests
{
	private static MapTokenDto Token(Guid? id = null, Guid? character = null, int? sheetHp = null, int? hp = null,
		TokenKind kind = TokenKind.Character, PropType? prop = null) =>
		new(id ?? Guid.NewGuid(), "T", "#ff8c00", kind, character, null, 0, 0, 1, false, true, Hp: hp, SheetHp: sheetHp, PropType: prop);

	[Theory]
	[InlineData(CampaignRole.Player, false, true)]
	[InlineData(CampaignRole.Player, true, false)]
	[InlineData(CampaignRole.Master, false, false)]
	[InlineData(CampaignRole.CoMaster, false, false)]
	public void Offered_ToAPlayerOnTheirOwnDevice(CampaignRole role, bool screen, bool expected) =>
		Assert.Equal(expected, TableController.Offered(role, screen));

	[Theory]
	[InlineData(true, true, true)]
	[InlineData(true, false, false)]
	[InlineData(false, true, false)]
	public void Shows_OnlyChosenAndOnAPhone(bool chosen, bool phone, bool expected) =>
		Assert.Equal(expected, TableController.Shows(chosen, phone, CampaignRole.Player, screen: false));

	[Theory]
	[InlineData("controller", true)]
	[InlineData(" Controller ", true)]
	[InlineData("table", false)]
	[InlineData(null, false)]
	public void Asked_ByTheModeOfTheAddress(string? mode, bool expected) =>
		Assert.Equal(expected, TableController.Asked(mode));

	[Theory]
	[InlineData("vitals", ControllerTab.Vitals)]
	[InlineData("Loot", ControllerTab.Loot)]
	[InlineData("nonsense", ControllerTab.Actions)]
	[InlineData("7", ControllerTab.Actions)]
	[InlineData(null, ControllerTab.Actions)]
	public void Tab_FromItsName(string? name, ControllerTab expected) =>
		Assert.Equal(expected, TableController.Tab(name));

	[Fact]
	public void Pick_KeepsTheChosenTokenWhileItIsStillMine()
	{
		var npc = Token(kind: TokenKind.Npc);
		var hero = Token(character: Guid.NewGuid());
		Assert.Equal(npc.Id, TableController.Pick(new[] { hero, npc }, npc.Id)!.Id);
		Assert.Equal(hero.Id, TableController.Pick(new[] { npc, hero }, Guid.NewGuid())!.Id);
	}

	[Fact]
	public void Pick_PrefersACharacterAndSkipsPropsAndMarkers()
	{
		var door = Token(kind: TokenKind.Prop, prop: PropType.Door);
		var marker = Token(kind: TokenKind.Marker);
		var npc = Token(kind: TokenKind.Npc);
		Assert.Equal(npc.Id, TableController.Pick(new[] { door, marker, npc }, door.Id)!.Id);
		Assert.Null(TableController.Pick(new[] { door, marker }, null));
		Assert.Null(TableController.Pick(Array.Empty<MapTokenDto>(), null));
	}

	[Theory]
	[InlineData(1, 20, 0, "1d20")]
	[InlineData(2, 6, 3, "2d6+3")]
	[InlineData(1, 8, -2, "1d8-2")]
	[InlineData(0, 4, 0, "1d4")]
	[InlineData(99, 100, 99, "10d100+20")]
	[InlineData(1, 7, -99, "1d20-20")]
	public void Expression_IsAValidRollWithinBounds(int count, int sides, int modifier, string expected)
	{
		var expression = TableController.Expression(count, sides, modifier);
		Assert.Equal(expected, expression);
		Assert.True(DiceNotation.TryParse(expression, out _));
	}

	[Fact]
	public void HpOf_ACharacterFromItsSheetACreatureItsOwn()
	{
		Assert.Equal(12, TableController.HpOf(Token(character: Guid.NewGuid(), sheetHp: 12, hp: 3)));
		Assert.Equal(3, TableController.HpOf(Token(kind: TokenKind.Monster, hp: 3)));
		Assert.Null(TableController.HpOf(Token(kind: TokenKind.Monster)));
	}

	[Fact]
	public void Changes_OnlyTokensInBothStatesWhoseHitPointsMoved()
	{
		var hurt = Guid.NewGuid();
		var healed = Guid.NewGuid();
		var same = Guid.NewGuid();
		var gone = Guid.NewGuid();
		var come = Guid.NewGuid();
		var before = TableController.Snapshot(new[]
		{
			Token(hurt, Guid.NewGuid(), sheetHp: 20), Token(healed, kind: TokenKind.Monster, hp: 4), Token(same, kind: TokenKind.Monster, hp: 9),
			Token(gone, kind: TokenKind.Monster, hp: 7)
		});
		var after = TableController.Snapshot(new[]
		{
			Token(hurt, Guid.NewGuid(), sheetHp: 13), Token(healed, kind: TokenKind.Monster, hp: 10), Token(same, kind: TokenKind.Monster, hp: 9),
			Token(come, kind: TokenKind.Monster, hp: 5)
		});
		var changes = TableController.Changes(before, after);
		Assert.Equal(2, changes.Count);
		Assert.Contains(new HpChange(hurt, -7), changes);
		Assert.Contains(new HpChange(healed, 6), changes);
	}

	[Fact]
	public void Changes_SkipsWhatIsShownAnotherWay()
	{
		var struck = Guid.NewGuid();
		var before = new Dictionary<Guid, int> { [struck] = 10 };
		var after = new Dictionary<Guid, int> { [struck] = 2 };
		Assert.Empty(TableController.Changes(before, after, new[] { struck }));
		Assert.Single(TableController.Changes(before, after, Array.Empty<Guid>()));
	}

	[Fact]
	public void Snapshot_LeavesOutPropsAndTokensWithoutHitPoints()
	{
		var snapshot = TableController.Snapshot(new[] { Token(kind: TokenKind.Prop, prop: PropType.Chest, hp: 5), Token(kind: TokenKind.Monster) });
		Assert.Empty(snapshot);
	}

	[Theory]
	[InlineData(5, "+5")]
	[InlineData(-3, "−3")]
	public void Label_SignedWithATrueMinus(int delta, string expected) =>
		Assert.Equal(expected, TableController.Label(new HpChange(Guid.Empty, delta)));

	[Fact]
	public void AbilityText_IsAValidAbilityEmote()
	{
		var text = TableController.AbilityText("  Second   Wind ");
		Assert.Equal("Second Wind", text);
		Assert.True(MapSignals.Valid(EmoteKind.Ability, text));
		Assert.Null(TableController.AbilityText("   "));
	}
}
