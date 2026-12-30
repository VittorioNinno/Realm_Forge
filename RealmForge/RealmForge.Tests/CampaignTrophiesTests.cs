using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Achievements;
using RealmForge.Api.Campaigns;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using AchievementRules = RealmForge.Shared.Dice.Achievements;

namespace RealmForge.Tests;

///	<summary>Campaign trophies (their rules, the tutorial left out) and the token frames they and the account trophies unlock.</summary>
public class CampaignTrophiesTests
{
	private const string Player = "player-1";
	private const string Friend = "player-2";

	// ===== The rules =====

	///	<summary>Checks that the trophies are defined once.</summary>
	[Fact]
	public void TheTrophiesAreDefinedOnce()
	{
		Assert.Equal(CampaignTrophies.All.Count, CampaignTrophies.All.Select(t => t.Key).Distinct().Count());
		Assert.All(CampaignTrophies.All, t => Assert.True(t.Target > 0));
		Assert.Contains(CampaignTrophies.All, t => t.Key == "tpk-survivor");
		Assert.Contains(CampaignTrophies.All, t => t.Key == "boss-slayer");
		Assert.Contains(CampaignTrophies.All, t => t.Key == "mastermind");
		Assert.Contains(CampaignTrophies.All, t => t.Key == "veteran");
		//	A campaign trophy never shares a key with an account trophy (they live side by side in the same page)
		Assert.DoesNotContain(CampaignTrophies.All, t => AchievementRules.Find(t.Key) is not null);
	}

	///	<summary>Checks that every frame has one real trophy.</summary>
	[Fact]
	public void EveryFrameHasOneRealTrophy()
	{
		Assert.Equal(TokenFrames.All.Count, TokenFrames.All.Select(f => f.Frame).Distinct().Count());
		foreach (var source in TokenFrames.All)
		{
			Assert.True(source.AccountKey is null ^ source.CampaignKey is null, source.Frame);
			Assert.True(source.AccountKey is null || AchievementRules.Find(source.AccountKey) is not null, source.Frame);
			Assert.True(source.CampaignKey is null || CampaignTrophies.Find(source.CampaignKey)?.Frame == source.Frame, source.Frame);
		}
		//	Global and per-campaign trophies both unlock some, and the flame is the only one that moves
		Assert.Contains(TokenFrames.All, f => f.AccountKey is not null);
		Assert.Contains(TokenFrames.All, f => f.CampaignKey is not null);
		Assert.Equal(new[] { TokenFrames.ArcaneFlame }, TokenFrames.Animated.ToArray());
		Assert.All(CampaignTrophies.All.Where(t => t.Frame is not null), t => Assert.Equal(t.Key, TokenFrames.Find(t.Frame)?.CampaignKey));
	}

	///	<summary>Checks that the tutorial never counts.</summary>
	[Fact]
	public void TheTutorialNeverCounts()
	{
		Assert.False(CampaignTrophies.Counts(isTutorial: true));
		Assert.True(CampaignTrophies.Counts(isTutorial: false));
	}

	///	<summary>Checks that each trophy is reached at its target.</summary>
	[Fact]
	public void EachTrophyIsReachedAtItsTarget()
	{
		Assert.Empty(CampaignTrophies.ReachedBy(new CampaignCounters()));
		Assert.Contains(CampaignTrophies.ReachedBy(new CampaignCounters(SessionsPlayed: 10)), t => t.Key == "veteran");
		Assert.DoesNotContain(CampaignTrophies.ReachedBy(new CampaignCounters(SessionsPlayed: 9)), t => t.Key == "veteran");
		Assert.Contains(CampaignTrophies.ReachedBy(new CampaignCounters(BossesDefeated: 3)), t => t.Key == "boss-slayer");
		Assert.DoesNotContain(CampaignTrophies.ReachedBy(new CampaignCounters(BossesDefeated: 2)), t => t.Key == "boss-slayer");
		Assert.Contains(CampaignTrophies.ReachedBy(new CampaignCounters(BoardContributions: 10)), t => t.Key == "mastermind");
		Assert.Contains(CampaignTrophies.ReachedBy(new CampaignCounters(FinishingBlows: 10)), t => t.Key == "finisher");
		Assert.Contains(CampaignTrophies.ReachedBy(new CampaignCounters(NaturalTwenties: 10)), t => t.Key == "lucky");
	}

	///	<summary>Checks that surviving a party wipe needs the wipe and rolls after it.</summary>
	[Fact]
	public void SurvivingAPartyWipeNeedsTheWipeAndRollsAfterIt()
	{
		Assert.DoesNotContain(CampaignTrophies.ReachedBy(new CampaignCounters(PartyWipes: 1, RollsSinceWipe: CampaignTrophies.RollsToSurvive - 1)), t => t.Key == "tpk-survivor");
		Assert.Contains(CampaignTrophies.ReachedBy(new CampaignCounters(PartyWipes: 1, RollsSinceWipe: CampaignTrophies.RollsToSurvive)), t => t.Key == "tpk-survivor");
		Assert.DoesNotContain(CampaignTrophies.ReachedBy(new CampaignCounters(PartyWipes: 0, RollsSinceWipe: 50)), t => t.Key == "tpk-survivor");
	}

	///	<summary>Checks that a fight reads as a wipe or as bosses.</summary>
	[Fact]
	public void AFightReadsAsAWipeOrAsBosses()
	{
		static (CombatantKind, int, int, decimal?) Pc(int hp) => (CombatantKind.Character, hp, 20, null);
		static (CombatantKind, int, int, decimal?) Foe(int hp, decimal cr) => (CombatantKind.Monster, hp, 50, cr);

		//	Everyone down: a wipe (and no boss counts)
		var wipe = CampaignTrophies.Read([Pc(0), Pc(0), Foe(0, 10), Foe(30, 1)]);
		Assert.True(wipe.PartyWiped);
		Assert.Equal(0, wipe.BossesDefeated);
		//	One still standing: no wipe
		Assert.False(CampaignTrophies.Read([Pc(0), Pc(4), Foe(20, 1)]).PartyWiped);
		//	A lone character is not a party
		Assert.False(CampaignTrophies.Read([Pc(0), Foe(20, 1)]).PartyWiped);
		//	Bosses: challenge rating 5 or more, left down; a weak one or a standing one does not count
		var won = CampaignTrophies.Read([Pc(10), Pc(5), Foe(0, 5), Foe(0, 4.5m), Foe(0, 1), Foe(12, 9)]);
		Assert.False(won.PartyWiped);
		Assert.Equal(1, won.BossesDefeated);
	}

	///	<summary>Checks that the day before joining still counts for sessions.</summary>
	[Fact]
	public void TheDayBeforeJoiningStillCountsForSessions()
	{
		var joined = new DateTimeOffset(2026, 6, 10, 18, 0, 0, TimeSpan.Zero);
		Assert.Equal(2, CampaignTrophyRules.PlayedSince([joined.AddHours(-20), joined.AddDays(3), joined.AddDays(-2)], joined));
	}

	///	<summary>Checks that a roll counts its kept twenties and finishing blows.</summary>
	[Fact]
	public void ARollCountsItsKeptTwentiesAndFinishingBlows()
	{
		var stat = new CampaignTrophyStat();
		CampaignTrophyRules.ApplyRoll(stat, [new(20, 20), new(20, 5, true)], finishingBlow: true);
		CampaignTrophyRules.ApplyRoll(stat, [new(20, 3), new(20, 20, true)], finishingBlow: false);
		Assert.Equal(2, stat.Rolls);
		Assert.Equal(1, stat.NaturalTwenties);
		Assert.Equal(1, stat.FinishingBlows);
		Assert.Equal(0, stat.RollsSinceWipe);
		stat.PartyWipes = 1;
		CampaignTrophyRules.ApplyRoll(stat, [new(20, 9)], false);
		Assert.Equal(1, stat.RollsSinceWipe);
		CampaignTrophyRules.ApplyFight(stat, new CampaignTrophies.FightOutcome(true, 0));
		Assert.Equal(2, stat.PartyWipes);
		Assert.Equal(0, stat.RollsSinceWipe);
	}

	///	<summary>Checks that a frame is picked only when unlocked.</summary>
	[Fact]
	public void AFrameIsPickedOnlyWhenUnlocked()
	{
		var none = TokenFrames.Unlocked([], []);
		Assert.Empty(none);
		Assert.True(TokenFrames.CanUse(null, none));
		Assert.True(TokenFrames.CanUse("", none));
		Assert.False(TokenFrames.CanUse(TokenFrames.RunicBronze, none));
		Assert.False(TokenFrames.CanUse("made-up", none));

		var some = TokenFrames.Unlocked(["hero", "regular"], ["tpk-survivor"]);
		Assert.Equal(new[] { TokenFrames.ArcaneFlame, TokenFrames.RunicBronze }, some.OrderBy(f => f).ToArray());
		Assert.True(TokenFrames.CanUse(TokenFrames.ArcaneFlame, some));
		Assert.False(TokenFrames.CanUse(TokenFrames.RoyalGold, some));
		//	Even a known frame cannot be forced in when the set of unlocked ones is tampered with: unknown ones never pass
		Assert.False(TokenFrames.CanUse("made-up", new HashSet<string> { "made-up" }));
	}

	// ===== Counting at the table (the interceptor, on a real database) =====

	///	<summary>Checks that rolls and fights count in a campaign but not in the tutorial.</summary>
	[Fact]
	public async Task RollsAndFightsCountInACampaignButNotInTheTutorial()
	{
		using var world = await World.CreateAsync();
		var play = world.Campaign;
		var tutorial = world.Tutorial;

		await world.RollAsync(play, 20, finishingBlow: true);
		await world.RollAsync(play, 7);
		await world.RollAsync(tutorial, 20, finishingBlow: true);
		await world.RollAsync(tutorial, 20);

		using (var context = world.Context())
		{
			var stat = await context.CampaignTrophyStats.AsNoTracking().SingleAsync();
			Assert.Equal((Player, play), (stat.UserId, stat.CampaignId));
			Assert.Equal((2, 1, 1), (stat.Rolls, stat.NaturalTwenties, stat.FinishingBlows));
		}

		//	A won fight in the tutorial leaves no trace either
		await world.EndFightAsync(tutorial, world.Fight(partyDown: true));
		using (var context = world.Context())
		{
			Assert.DoesNotContain(await context.CampaignTrophyStats.AsNoTracking().ToListAsync(), s => s.CampaignId == tutorial);
		}
	}

	///	<summary>Checks that surviving a wipe earns its trophy and frame only after playing on.</summary>
	[Fact]
	public async Task SurvivingAWipeEarnsItsTrophyAndFrameOnlyAfterPlayingOn()
	{
		using var world = await World.CreateAsync();
		await world.EndFightAsync(world.Campaign, world.Fight(partyDown: true));

		using (var context = world.Context())
		{
			var stat = await context.CampaignTrophyStats.AsNoTracking().SingleAsync(s => s.UserId == Player);
			Assert.Equal((1, 0), (stat.PartyWipes, stat.RollsSinceWipe));
			//	Someone with no character in the fight is not part of its party
			Assert.DoesNotContain(await context.CampaignTrophyStats.AsNoTracking().ToListAsync(), s => s.UserId == Friend);
		}
		Assert.DoesNotContain(await world.EarnedAsync(Player), t => t.Key == "tpk-survivor");

		for (var i = 0; i < CampaignTrophies.RollsToSurvive; i++)
		{
			await world.RollAsync(world.Campaign, 10);
		}
		Assert.Contains(await world.EarnedAsync(Player), t => t.CampaignId == world.Campaign && t.Key == "tpk-survivor");
		Assert.Contains(TokenFrames.ArcaneFlame, await world.FramesAsync(Player));
	}

	///	<summary>Checks that bosses of a won fight count.</summary>
	[Fact]
	public async Task BossesOfAWonFightCount()
	{
		using var world = await World.CreateAsync();
		for (var i = 0; i < 3; i++)
		{
			await world.EndFightAsync(world.Campaign, world.Fight(partyDown: false));
		}
		using var context = world.Context();
		Assert.Equal(3, (await context.CampaignTrophyStats.AsNoTracking().SingleAsync(s => s.UserId == Player)).BossesDefeated);
		Assert.Contains(await world.EarnedAsync(Player), t => t.Key == "boss-slayer");
	}

	///	<summary>Checks that played sessions of the tutorial do not earn the veteran trophy.</summary>
	[Fact]
	public async Task PlayedSessionsOfTheTutorialDoNotEarnTheVeteranTrophy()
	{
		using var world = await World.CreateAsync();
		await world.PlaySessionsAsync(world.Tutorial, 12);
		Assert.Empty(await world.EarnedAsync(Player));
		Assert.DoesNotContain(await world.ListAsync(Player), t => t.CampaignId == world.Tutorial);

		await world.PlaySessionsAsync(world.Campaign, 10);
		var earned = await world.EarnedAsync(Player);
		Assert.Equal(new[] { (world.Campaign, "veteran") }, earned.Select(t => (t.CampaignId, t.Key)).ToArray());
	}

	// ===== Picking a frame (the server decides) =====

	///	<summary>Checks that an administrator gives a frame without its trophy, and takes back one in spite of it.</summary>
	[Fact]
	public async Task AnAdministratorGivesAndTakesBackAFrame()
	{
		using var world = await World.CreateAsync();
		await world.DecideFrameAsync(Friend, TokenFrames.DragonScale, grant: true);
		Assert.True(await world.PickAsync(Friend, TokenFrames.DragonScale));
		var given = (await world.AdminFramesAsync(Friend)).Single(f => f.Frame == TokenFrames.DragonScale);
		Assert.Equal((true, true, false), (given.Unlocked, given.Given, given.Revoked));

		//	The bronze one comes with the first character: taken back, the trophy does not bring it again
		Assert.True(await world.PickAsync(Player, TokenFrames.RunicBronze));
		await world.DecideFrameAsync(Player, TokenFrames.RunicBronze, grant: false);
		Assert.Null((await world.GetFramesAsync(Player)).Selected);
		Assert.False(await world.PickAsync(Player, TokenFrames.RunicBronze));
		await world.DecideFrameAsync(Player, TokenFrames.RunicBronze, grant: true);
		Assert.True(await world.PickAsync(Player, TokenFrames.RunicBronze));
		Assert.Null(TokenFrames.OfGrantKey("hero"));
		Assert.All(TokenFrames.All, f => Assert.True(TokenFrames.GrantKey(f.Frame).Length <= 30));
	}

	///	<summary>Checks that a locked frame cannot be picked but an unlocked one can.</summary>
	[Fact]
	public async Task ALockedFrameCannotBePickedButAnUnlockedOneCan()
	{
		using var world = await World.CreateAsync();
		//	Nothing unlocked yet (no character, no campaign trophy): nothing can be picked, even by asking the server directly
		Assert.False(await world.PickAsync(Friend, TokenFrames.AncientStone));
		Assert.False(await world.PickAsync(Friend, TokenFrames.RunicBronze));
		Assert.False(await world.PickAsync(Friend, "made-up"));
		Assert.Null((await world.GetFramesAsync(Friend)).Selected);
		Assert.All((await world.GetFramesAsync(Friend)).Options, o => Assert.False(o.Unlocked));
		Assert.Null((await world.GetFramesAsync(Player)).Selected);

		//	The first character earns the account trophy "hero" and with it the bronze frame
		Assert.True(await world.PickAsync(Player, TokenFrames.RunicBronze));
		Assert.Equal(TokenFrames.RunicBronze, (await world.GetFramesAsync(Player)).Selected);
		//	Still not the stone one, and a failed pick keeps the old choice
		Assert.False(await world.PickAsync(Player, TokenFrames.AncientStone));
		Assert.Equal(TokenFrames.RunicBronze, (await world.GetFramesAsync(Player)).Selected);

		//	A campaign trophy (ten sessions) unlocks the stone one
		await world.PlaySessionsAsync(world.Campaign, 10);
		Assert.True(await world.PickAsync(Player, TokenFrames.AncientStone));
		var options = (await world.GetFramesAsync(Player)).Options;
		Assert.Equal(new[] { TokenFrames.AncientStone, TokenFrames.RunicBronze }, options.Where(o => o.Unlocked).Select(o => o.Frame).OrderBy(f => f).ToArray());
		Assert.Equal(TokenFrames.All.Count, options.Count);

		//	None again; the friend still has nothing
		Assert.True(await world.PickAsync(Player, null));
		Assert.Null((await world.GetFramesAsync(Player)).Selected);
		Assert.False(await world.PickAsync(Friend, TokenFrames.RunicBronze));
	}

	///	<summary>Checks that revoking the trophy takes the frame back.</summary>
	[Fact]
	public async Task RevokingTheTrophyTakesTheFrameBack()
	{
		using var world = await World.CreateAsync();
		Assert.True(await world.PickAsync(Player, TokenFrames.RunicBronze));
		using var context = world.Context();
		var service = new AchievementService(context, new HomebrewLookup(context));
		await service.RevokeAsync(Player, AchievementRules.Find("hero")!, "admin");
		Assert.Null((await world.GetFramesAsync(Player)).Selected);
		Assert.False(await world.PickAsync(Player, TokenFrames.RunicBronze));
	}

	///	<summary>Checks that picking a frame wakes the tables of their characters.</summary>
	[Fact]
	public async Task PickingAFrameWakesTheTablesOfTheirCharacters()
	{
		using var world = await World.CreateAsync();
		var before = DateTimeOffset.UtcNow.AddMinutes(-5);
		using (var context = world.Context())
		{
			await context.CampaignMaps.ExecuteUpdateAsync(s => s.SetProperty(m => m.UpdatedAt, before));
		}
		Assert.True(await world.PickAsync(Player, TokenFrames.RunicBronze));
		using var check = world.Context();
		Assert.All(await check.CampaignMaps.AsNoTracking().ToListAsync(), m => Assert.True(m.UpdatedAt > before.AddMinutes(1)));
	}

	// ===== A small world: a campaign, the tutorial, a player with a character, a friend =====

	///	<summary>
	///	A small in-memory world for the trophy tests: a campaign, the tutorial, a player with a character and a friend, on a SQLite
	///	database that lives as long as the test.
	///	</summary>
	private sealed class World : IDisposable
	{
		private readonly SqliteConnection _connection = new("DataSource=:memory:;Foreign Keys=False");
		private readonly CampaignTrophyInterceptor _interceptor = new();
		private Guid _characterId;

		//	The campaign
		public Guid Campaign { get; private set; }

		//	The tutorial campaign
		public Guid Tutorial { get; private set; }

		///	<summary>Creates the world: the database, the campaigns, the people and the character.</summary>
		public static async Task<World> CreateAsync()
		{
			var world = new World();
			world._connection.Open();
			using var context = world.Context();
			await context.Database.EnsureCreatedAsync();
			var play = new Campaign { Name = "Strahd" };
			var practice = new Campaign { Name = "Tutorial", IsTutorial = true };
			var hero = new Character { OwnerId = Player, Name = "Hero" };
			var ally = new Character { OwnerId = Player, Name = "Ally" };
			var map = new CampaignMap { CampaignId = play.Id, Name = "Crypt" };
			context.AddRange(play, practice, hero, ally, map,
				new CampaignToken { MapId = map.Id, Label = "Hero", Kind = TokenKind.Character, CharacterId = hero.Id },
				new CampaignMember { CampaignId = play.Id, UserId = Player, Role = CampaignRole.Player, JoinedAt = DateTimeOffset.UtcNow.AddDays(-30) },
				new CampaignMember { CampaignId = play.Id, UserId = Friend, Role = CampaignRole.Player, JoinedAt = DateTimeOffset.UtcNow.AddDays(-30) },
				new CampaignMember { CampaignId = practice.Id, UserId = Player, Role = CampaignRole.Player, JoinedAt = DateTimeOffset.UtcNow.AddDays(-30) });
			await context.SaveChangesAsync();
			world.Campaign = play.Id;
			world.Tutorial = practice.Id;
			world._characterId = hero.Id;
			world.AllyId = ally.Id;
			return world;
		}

		//	The id of a second character of the player, an ally
		public Guid AllyId { get; private set; }

		///	<summary>A database context on the world, with the trophy interceptor.</summary>
		public RealmForgeDbContext Context() => new(new DbContextOptionsBuilder<RealmForgeDbContext>().UseSqlite(_connection).AddInterceptors(_interceptor).Options);

		///	<summary>Saves a roll of the player's character with a d20, optionally a finishing blow.</summary>
		public async Task RollAsync(Guid campaign, int d20, bool finishingBlow = false)
		{
			using var context = Context();
			context.CampaignRolls.Add(new CampaignRoll
			{
				CampaignId = campaign,
				UserId = Player,
				Roller = "Hero",
				Dice = JsonSerializer.Serialize(new[] { new RollDieDto(20, d20) }, new JsonSerializerOptions(JsonSerializerDefaults.Web)),
				Total = d20,
				FinishingBlow = finishingBlow
			});
			await context.SaveChangesAsync();
		}

		//	The combatants of an ended fight: the two characters of the player, a boss and a minion
		public List<EncounterCombatant> Fight(bool partyDown) =>
		[
			new() { Kind = CombatantKind.Character, CharacterId = _characterId, Name = "Hero", MaxHp = 20, Hp = partyDown ? 0 : 5 },
			new() { Kind = CombatantKind.Character, CharacterId = AllyId, Name = "Ally", MaxHp = 20, Hp = 0 },
			new() { Kind = CombatantKind.Monster, Name = "Dragon", MaxHp = 200, Hp = partyDown ? 80 : 0, ChallengeRating = 10 },
			new() { Kind = CombatantKind.Monster, Name = "Rat", MaxHp = 2, Hp = 0, ChallengeRating = 0.125m }
		];

		///	<summary>Ends a fight with these combatants.</summary>
		public async Task EndFightAsync(Guid campaign, List<EncounterCombatant> combatants)
		{
			using var context = Context();
			var encounter = new CampaignEncounter
			{
				CampaignId = campaign,
				Status = EncounterStatus.Running,
				Combatants = JsonSerializer.Serialize(combatants, new JsonSerializerOptions(JsonSerializerDefaults.Web))
			};
			context.CampaignEncounters.Add(encounter);
			await context.SaveChangesAsync();
			//	The fight ends: the same save carries its status
			encounter.Status = EncounterStatus.Finished;
			await context.SaveChangesAsync();
		}

		///	<summary>Plays a number of sessions in a campaign.</summary>
		public async Task PlaySessionsAsync(Guid campaign, int count)
		{
			using var context = Context();
			for (var i = 1; i <= count; i++)
			{
				context.CampaignSessions.Add(new CampaignSession { CampaignId = campaign, Number = i, Title = $"Session {i}", Status = CampaignSessionStatus.Played, ScheduledAt = DateTimeOffset.UtcNow.AddDays(-i) });
			}
			await context.SaveChangesAsync();
		}

		///	<summary>The campaign trophies an account has earned.</summary>
		public async Task<List<UserCampaignTrophy>> EarnedAsync(string user)
		{
			using var context = Context();
			return await new CampaignTrophyService(context).EvaluateAsync(user);
		}

		///	<summary>The campaign trophies of an account, as the API lists them.</summary>
		public async Task<List<CampaignTrophyDto>> ListAsync(string user)
		{
			using var context = Context();
			return await new CampaignTrophyService(context).ListAsync(user);
		}

		private TokenFrameService Frames(RealmForgeDbContext context) =>
			new(context, new AchievementService(context, new HomebrewLookup(context)), new CampaignTrophyService(context));

		///	<summary>The token frames an account has unlocked.</summary>
		public async Task<HashSet<string>> FramesAsync(string user)
		{
			using var context = Context();
			return await Frames(context).UnlockedAsync(user);
		}

		///	<summary>The token frames of an account, as the API gives them.</summary>
		public async Task<TokenFramesDto> GetFramesAsync(string user)
		{
			using var context = Context();
			return await Frames(context).GetAsync(user);
		}

		///	<summary>Picks a token frame for an account; false when it is refused.</summary>
		public async Task<bool> PickAsync(string user, string? frame)
		{
			using var context = Context();
			return await Frames(context).PickAsync(user, frame);
		}

		///	<summary>Gives a frame to an account, or takes it back, as an administrator.</summary>
		public async Task DecideFrameAsync(string user, string frame, bool grant)
		{
			using var context = Context();
			await Frames(context).DecideAsync(user, frame, grant, "admin");
		}

		///	<summary>The frames of an account as an administrator sees them.</summary>
		public async Task<List<AdminFrameDto>> AdminFramesAsync(string user)
		{
			using var context = Context();
			return await Frames(context).ListForAdminAsync(user);
		}

		///	<summary>Closes the database.</summary>
		public void Dispose() => _connection.Dispose();
	}
}
