using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	The tutorial campaign: the same model for every account, made for the account alone (it is its master, nobody else
	///	joins): a crypt with goblins and a hidden skeleton, a door and a chest, an encounter ready, two sessions (one
	///	played, with its recap), a handout with a riddle that opens the door, a clock and a faction, a shop, a journal
	///	note. What the account does in it stays in its copy.
	///	</summary>
	public static class TutorialBuilder
	{
		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		///	<summary>
		///	Creates the tutorial campaign of an account, with its maps, encounters, handouts and the rest of its
		///	content.
		///	</summary>
		public static async Task<Campaign> BuildAsync(RealmForgeDbContext context, string userId, LanguageCode lang)
		{
			var it = lang == LanguageCode.It;
			string T(string i, string e) => it ? i : e;
			var now = DateTimeOffset.UtcNow;

			var campaign = new Campaign
			{
				Name = T("Tutorial · La cripta di Valdombra", "Tutorial · The Crypt of Valdombra"),
				Description = T(
					"Questa è la **tua campagna tutorial**: è solo tua, nessun altro può entrarci, e puoi provare ogni strumento da master senza paura di rompere nulla. La guida ti accompagna scheda per scheda; puoi riprenderla, ricominciare la campagna da capo o nasconderla quando hai finito.\n\nGli eroi sono arrivati a Valdombra, dove i morti non riposano più: qualcuno sta compiendo un rituale nella vecchia cripta sotto il tempio.",
					"This is **your tutorial campaign**: it is yours alone, nobody else can join, and you can try every master's tool without fear of breaking anything. The guide takes you through it tab by tab; you can resume it, start the campaign over or hide it when you are done.\n\nThe heroes have reached Valdombra, where the dead no longer rest: someone is performing a ritual in the old crypt under the temple."),
				Ruleset = RulesetVersion.Dnd5e_2024,
				CreatedById = userId,
				InviteCode = null,
				IsTutorial = true,
				//	A foggy autumn night over Valdombra, and the lines and veils of the table, to show the safety tools
				Weather = WeatherRules.Write(WeatherRules.Make(Climate.Temperate, Season.Autumn, WeatherKind.Fog, 9, false)),
				SafetyTools = SafetyRules.Write(new[]
				{
					new SafetyEntryDto(Guid.NewGuid(), SafetyKind.Line, T("Violenza sui bambini", "Harm to children")),
					new SafetyEntryDto(Guid.NewGuid(), SafetyKind.Veil, T("Torture", "Torture"))
				})
			};
			campaign.Members.Add(new CampaignMember { UserId = userId, Role = CampaignRole.Master, Color = PlayerColors.Pick(Array.Empty<string>()) });

			//	The crypt: goblins by the pillars, a skeleton hidden by the altar, a door at the entrance, a chest on the altar
			var goblin = await context.Monsters.AsNoTracking().FirstOrDefaultAsync(m => m.Id == DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "monster", "goblin"));
			var skeleton = await context.Monsters.AsNoTracking().FirstOrDefaultAsync(m => m.Id == DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "monster", "skeleton"));
			var map = new CampaignMap
			{
				Name = T("La cripta", "The crypt"),
				Image = TutorialMapImage.DataUrl,
				Width = TutorialMapImage.Width,
				Height = TutorialMapImage.Height,
				GridType = GridType.Square,
				GridSize = TutorialMapImage.Grid,
				Shown = true,
				CreatedById = userId
			};
			CampaignToken Monster(Monster? m, string label, int x, int y, bool hidden = false) => new()
			{
				Label = label, Kind = TokenKind.Monster, MonsterId = m?.Id, X = x, Y = y, Hidden = hidden, Color = "#c0392b",
				Hp = m?.HitPoints, MaxHp = m?.HitPoints
			};
			var door = new CampaignToken
			{
				Label = T("Porta della cripta", "Crypt door"), Kind = TokenKind.Prop, PropType = PropType.Door, PropState = PropState.Locked,
				X = 2, Y = 5, Color = "#8d6e63"
			};
			map.Tokens.Add(door);
			map.Tokens.Add(new CampaignToken
			{
				Label = T("Scrigno sull'altare", "Chest on the altar"), Kind = TokenKind.Prop, PropType = PropType.Chest, PropState = PropState.Closed,
				X = 12, Y = 4, Color = "#d4a017", PlayersInteract = true
			});
			map.Tokens.Add(new CampaignToken { Label = T("Ingresso", "Entrance"), Kind = TokenKind.Marker, X = 0, Y = 5, Color = "#4fb3ff" });
			if (goblin is not null)
			{
				map.Tokens.Add(Monster(goblin, "Goblin 1", 5, 3));
				map.Tokens.Add(Monster(goblin, "Goblin 2", 5, 8));
			}
			if (skeleton is not null)
			{
				map.Tokens.Add(Monster(skeleton, T("Scheletro", "Skeleton"), 13, 6, hidden: true));
			}
			campaign.Maps.Add(map);

			//	The encounter of the crypt, ready to start from the map
			var combatants = new List<EncounterCombatant>();
			void Add(Monster? m, string name, bool hidden = false)
			{
				if (m is null)
				{
					return;
				}
				combatants.Add(new EncounterCombatant
				{
					Kind = CombatantKind.Monster, MonsterId = m.Id, Name = name, ArmorClass = m.ArmorClass, MaxHp = m.HitPoints, Hp = m.HitPoints,
					Xp = m.Xp, ChallengeRating = m.ChallengeRating, Hidden = hidden
				});
			}
			Add(goblin, "Goblin 1");
			Add(goblin, "Goblin 2");
			Add(skeleton, T("Scheletro", "Skeleton"), hidden: true);
			campaign.Encounters.Add(new CampaignEncounter
			{
				Name = T("Agguato nella cripta", "Ambush in the crypt"),
				Notes = T("Lo scheletro resta nascosto finché qualcuno non tocca lo scrigno.", "The skeleton stays hidden until someone touches the chest."),
				Combatants = JsonSerializer.Serialize(combatants, Json),
				MapId = map.Id,
				CreatedById = userId
			});

			//	Two sessions: the first played (its recap feeds "Nella puntata precedente…"), the second coming
			campaign.Sessions.Add(new CampaignSession
			{
				Number = 1,
				Title = T("L'arrivo a Valdombra", "Arrival in Valdombra"),
				ScheduledAt = now.AddDays(-7),
				Status = CampaignSessionStatus.Played,
				Recap = T(
					"- Gli eroi arrivano a Valdombra e scoprono che i morti del cimitero sono spariti dalle tombe.\n- La sacerdotessa Mirela confessa di aver visto luci azzurre sotto il tempio.\n- Nella locanda un goblin ubriaco tradisce il suo capo e rivela l'ingresso della cripta.",
					"- The heroes reach Valdombra and discover that the dead of the graveyard have vanished from their graves.\n- The priestess Mirela confesses she saw blue lights under the temple.\n- At the inn a drunk goblin betrays his boss and reveals the entrance to the crypt."),
				UpdatedById = userId
			});
			campaign.Sessions.Add(new CampaignSession
			{
				Number = 2,
				Title = T("Nella cripta", "Into the crypt"),
				ScheduledAt = new DateTimeOffset(now.UtcDateTime.Date.AddDays(7).AddHours(20), TimeSpan.Zero),
				Status = CampaignSessionStatus.Planned,
				Plan = T("Si scende nella cripta: portate torce e coraggio.", "Down into the crypt: bring torches and courage."),
				MasterNotes = T("Il rituale finisce quando l'orologio si riempie.", "The ritual ends when the clock fills up."),
				UpdatedById = userId
			});

			campaign.Notes.Add(new CampaignNote
			{
				Kind = CampaignNoteKind.Journal,
				AuthorId = userId,
				Title = T("Diario: la prima notte", "Journal: the first night"),
				Body = T("Nessuno dorme bene a Valdombra. Qualcuno ha lasciato una lettera strappata sotto la porta della locanda.",
					"Nobody sleeps well in Valdombra. Someone left a torn letter under the door of the inn.")
			});

			context.Campaigns.Add(campaign);
			await context.SaveChangesAsync();

			//	What hangs on the campaign by its id: the handout with the riddle that opens the door, a clock and a faction, a shop
			context.CampaignHandouts.Add(new CampaignHandout
			{
				CampaignId = campaign.Id,
				AuthorId = userId,
				TitleIt = "Una lettera strappata",
				TitleEn = "A torn letter",
				BodyIt = "*…la porta della cripta si apre a chi pronuncia ciò che illumina la notte senza bruciare…*",
				BodyEn = "*…the crypt door opens to whoever names what lights the night without burning…*",
				PuzzleAnswer = "luna|la luna|moon|the moon",
				PuzzleDoorId = door.Id
			});
			context.CampaignProgressClocks.Add(new CampaignProgressClock
			{
				CampaignId = campaign.Id, Name = T("Il rituale del negromante", "The necromancer's ritual"), Segments = 6, Filled = 2, Shown = true, Color = "#8e44ad"
			});
			context.CampaignQuests.Add(new CampaignQuest
			{
				CampaignId = campaign.Id,
				Title = T("Fermare il rituale", "Stop the ritual"),
				Giver = T("Il capitano della Guardia", "The captain of the Watch"),
				Reward = T("50 mo e la gratitudine di Valdombra", "50 gp and the gratitude of Valdombra"),
				Summary = T("Qualcuno risveglia i morti nella cripta sotto il tempio: trovatelo prima che l'orologio del rituale si riempia.",
					"Someone is waking the dead in the crypt under the temple: find them before the ritual's clock fills up."),
				Status = QuestStatus.Active,
				Shown = true,
				Objectives = QuestRules.Write(new[]
				{
					new QuestObjectiveDto(T("Leggere la lettera strappata", "Read the torn letter"), true),
					new QuestObjectiveDto(T("Aprire la porta della cripta", "Open the crypt door"), false),
					new QuestObjectiveDto(T("Interrompere il rituale", "Interrupt the ritual"), false)
				}),
				Secret = T("Il negromante è il sagrestano del tempio.", "The necromancer is the sexton of the temple.")
			});
			context.CampaignFactions.Add(new CampaignFaction
			{
				CampaignId = campaign.Id, Name = T("Guardia di Valdombra", "Valdombra Watch"),
				Description = T("Pochi uomini stanchi che sperano in un aiuto.", "A few tired men hoping for help."), Standing = 1, Shown = true
			});
			var shop = new CampaignShop
			{
				CampaignId = campaign.Id, AuthorId = userId, NameIt = "Bottega di Mastro Orsolo", NameEn = "Master Orsolo's Shop",
				DescriptionIt = "Torce, corde e qualche pozione: Orsolo fa lo sconto a chi gli racconta una storia vera.",
				DescriptionEn = "Torches, ropes and a few potions: Orsolo gives a discount to whoever tells him a true story.",
				Open = true
			};
			shop.Items.Add(new CampaignShopItem { Name = T("Torcia", "Torch"), PriceInCopper = 1, Stock = 10 });
			shop.Items.Add(new CampaignShopItem { Name = T("Corda di canapa (15 m)", "Hempen rope (50 ft)"), PriceInCopper = 100, Stock = 3 });
			shop.Items.Add(new CampaignShopItem { Name = T("Acqua santa (ampolla)", "Holy water (flask)"), PriceInCopper = 2500, Stock = 2 });
			context.CampaignShops.Add(shop);
			await context.SaveChangesAsync();
			await TutorialSamples.EnsureAsync(context, campaign, userId, lang);
			return campaign;
		}
	}
}
