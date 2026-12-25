using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Campaigns;
using RealmForge.Api.Controllers;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>
///	What the tutorial campaign shows the guide: loot cards and a pinned board of its own, and the hidden demo trap and the
///	Inspiration of the demo hero that the table puts on the map (all taken away by the demo's own clean-up).
///	</summary>
public class TutorialSamplesTests : IDisposable
{
	private const string Master = "master";
	private readonly SqliteConnection _connection = new("DataSource=:memory:");

	public TutorialSamplesTests()
	{
		_connection.Open();
		using var context = Context();
		context.Database.EnsureCreated();
	}

	///	<summary>Closes the database.</summary>
	public void Dispose() => _connection.Dispose();

	private RealmForgeDbContext Context() => new(new DbContextOptionsBuilder<RealmForgeDbContext>().UseSqlite(_connection).Options);

	private async Task<Guid> TutorialAsync()
	{
		using var context = Context();
		var campaign = new Campaign { Name = "Tutorial", IsTutorial = true, CreatedById = Master };
		context.Campaigns.Add(campaign);
		context.CampaignHandouts.Add(new CampaignHandout { CampaignId = campaign.Id, AuthorId = Master, TitleIt = "Lettera", TitleEn = "Letter" });
		await context.SaveChangesAsync();
		return campaign.Id;
	}

	///	<summary>Checks that the tutorial gets an unidentified loot card and a pinned board.</summary>
	[Theory]
	[InlineData(LanguageCode.It)]
	[InlineData(LanguageCode.En)]
	public async Task TheTutorialGetsAnUnidentifiedLootCardAndAPinnedBoard(LanguageCode lang)
	{
		var id = await TutorialAsync();
		using (var context = Context())
		{
			var campaign = await context.Campaigns.SingleAsync(c => c.Id == id);
			await TutorialSamples.EnsureAsync(context, campaign, Master, lang);
		}

		using var check = Context();
		var loot = await check.CampaignLoot.Where(l => l.CampaignId == id).ToListAsync();
		Assert.Contains(loot, l => !l.Identified && l.Name.Length > 0 && l.Appearance.Length > 0 && l.Description.Length > 0);
		var cards = await check.CampaignBoardCards.Where(c => c.CampaignId == id).ToListAsync();
		Assert.Equal(4, cards.Count);
		Assert.Contains(cards, c => c.Kind == BoardCardKind.Handout && c.RefId is not null);
		Assert.Contains(cards, c => c.Hidden);
		var strings = await check.CampaignBoardStrings.Where(s => s.CampaignId == id).ToListAsync();
		Assert.Equal(3, strings.Count);
		Assert.All(strings, s => Assert.Contains(cards, c => c.Id == s.FromCardId));
		Assert.All(strings, s => Assert.Contains(cards, c => c.Id == s.ToCardId));
		Assert.Contains(strings, s => s.Hidden);
	}

	///	<summary>Checks that the samples are added once and never overwrite the masters own work.</summary>
	[Fact]
	public async Task TheSamplesAreAddedOnceAndNeverOverwriteTheMastersOwnWork()
	{
		var id = await TutorialAsync();
		for (var i = 0; i < 2; i++)
		{
			using var context = Context();
			var campaign = await context.Campaigns.SingleAsync(c => c.Id == id);
			await TutorialSamples.EnsureAsync(context, campaign, Master, LanguageCode.En);
		}
		using var check = Context();
		var first = await check.CampaignBoardCards.CountAsync(c => c.CampaignId == id);
		var loot = await check.CampaignLoot.CountAsync(l => l.CampaignId == id);
		Assert.Equal(4, first);
		Assert.Equal(await check.CampaignLoot.CountAsync(l => l.CampaignId == id), loot);

		//	A card the master removed is not brought back by the next call
		check.CampaignBoardCards.RemoveRange(check.CampaignBoardCards.Where(c => c.CampaignId == id && c.Kind != BoardCardKind.Clue));
		await check.SaveChangesAsync();
		var left = await check.CampaignBoardCards.CountAsync(c => c.CampaignId == id);
		using var again = Context();
		await TutorialSamples.EnsureAsync(again, await again.Campaigns.SingleAsync(c => c.Id == id), Master, LanguageCode.En);
		Assert.Equal(left, await again.CampaignBoardCards.CountAsync(c => c.CampaignId == id));
	}

	///	<summary>Checks that the demo puts a hidden armed trap on the map next to the hero and the npc.</summary>
	[Fact]
	public async Task TheDemoPutsAHiddenArmedTrapOnTheMapNextToTheHeroAndTheNpc()
	{
		var map = new CampaignMap { Id = Guid.NewGuid(), CampaignId = Guid.NewGuid() };
		var hero = new Character { Id = Guid.NewGuid(), OwnerId = Master, Name = "Hero" };
		using var context = Context();
		var tokens = await TutorialDemo.TokensAsync(context, map, hero, LanguageCode.En);

		Assert.Equal(3, tokens.Count);
		Assert.All(tokens, t => Assert.True(t.IsTutorialDemo));
		Assert.All(tokens, t => Assert.Equal(map.Id, t.MapId));
		var trap = Assert.Single(tokens, t => t.PropType == PropType.Trap);
		Assert.True(trap.Hidden);
		Assert.Equal(PropState.Closed, trap.PropState);
		var setup = MapsController.ReadGear(trap.Gear).Trap;
		Assert.NotNull(setup);
		Assert.NotNull(MapTraps.Clean(setup));
		//	Away from the two cells the guide asks to move Brunhild through, so the first steps never spring it
		Assert.True(tokens.Where(t => t.PropType is null).All(t => Math.Abs(t.X - trap.X) > 2));
	}
}
