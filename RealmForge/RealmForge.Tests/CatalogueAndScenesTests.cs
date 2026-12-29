using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>The order of the Homebrew catalogue, the scenes of the masters and the coins put in the chest.</summary>
public class CatalogueAndScenesTests
{
	private static ShowcaseEntryDto Entry(string name, int votes, int recent, int uses) =>
		new(Guid.NewGuid(), "spell", name, "spells", RulesetVersion.Dnd5e_2014, "a", votes, recent, uses, false, false);

	///	<summary>Each order looks at its own number first.</summary>
	[Fact]
	public void TheCatalogueIsOrdered()
	{
		var entries = new[] { Entry("Classic", 9, 0, 2), Entry("Rising", 4, 4, 0), Entry("Used", 1, 1, 8), Entry("Another", 1, 1, 8) };
		string Names(ShowcaseSort sort) => string.Join(",", ShowcaseRules.Order(entries, sort).Select(e => e.Name));
		Assert.Equal("Rising,Another,Used,Classic", Names(ShowcaseSort.Trending));
		Assert.Equal("Classic,Rising,Another,Used", Names(ShowcaseSort.Votes));
		Assert.Equal("Another,Used,Classic,Rising", Names(ShowcaseSort.Uses));
		Assert.Equal("Another,Classic,Rising,Used", Names(ShowcaseSort.Name));
	}

	private static CampaignSceneDto Scene(Guid? map = null, Guid? handout = null, bool full = false, Guid? fight = null, Guid? sounds = null) =>
		new(Guid.NewGuid(), " Il ponte ", "", map, handout, full, fight, sounds);

	///	<summary>A scene needs a name and something to start; a fight needs its map.</summary>
	[Fact]
	public void ASceneIsChecked()
	{
		var id = Guid.NewGuid();
		Assert.Null(CampaignScenes.Clean(Scene()));
		Assert.Null(CampaignScenes.Clean(Scene(fight: id)));
		Assert.Null(CampaignScenes.Clean(Scene(map: id) with { Name = " " }));
		Assert.Equal("Il ponte", CampaignScenes.Clean(Scene(map: id))!.Name);
		var kept = CampaignScenes.Read(CampaignScenes.Write([CampaignScenes.Clean(Scene(map: id, fight: id))!]));
		Assert.Equal(id, Assert.Single(kept).EncounterId);
		Assert.Empty(CampaignScenes.Read("broken"));
	}

	///	<summary>What a scene starts, in order: nothing left over the map, the sounds last.</summary>
	[Fact]
	public void ASceneStartsInOrder()
	{
		var id = Guid.NewGuid();
		Assert.Equal([SceneStep.ClearHandout, SceneStep.Map, SceneStep.Handout, SceneStep.Encounter, SceneStep.Sounds], CampaignScenes.Steps(Scene(id, id, false, id, id)));
		Assert.Equal([SceneStep.Map, SceneStep.FullHandout], CampaignScenes.Steps(Scene(id, id, true)));
		Assert.Equal([SceneStep.Handout], CampaignScenes.Steps(Scene(handout: id)));
	}

	///	<summary>Coins leave a purse all together or not at all.</summary>
	[Fact]
	public void CoinsAreTakenAllOrNone()
	{
		var purse = new CoinPurse { Gp = 10, Sp = 3 };
		Assert.False(TreasureRules.Take(purse, new CoinPurse { Gp = 5, Sp = 4 }));
		Assert.False(TreasureRules.Take(purse, new CoinPurse { Gp = -5 }));
		Assert.False(TreasureRules.Take(purse, new CoinPurse()));
		Assert.Equal(10, purse.Gp);
		Assert.True(TreasureRules.Take(purse, new CoinPurse { Gp = 4, Sp = 3 }));
		Assert.Equal((6, 0), (purse.Gp, purse.Sp));
	}
}
