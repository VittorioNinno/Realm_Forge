using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Characters;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	What the guide of the tutorial campaign puts at the table while it shows it: a level 1 hero of the account (a dwarf
	///	fighter, kept out of its lists and counts) with its token, and an allied priestess (an NPC token), next to the
	///	entrance of the crypt. All of it is taken away when the guide leaves the table.
	///	</summary>
	public static class TutorialDemo
	{
		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		///	<summary>The ready-made hero of the tutorial for an account, created when it is not there yet.</summary>
		public static async Task<Character> HeroAsync(RealmForgeDbContext context, CharacterContextBuilder builder, ClaimsPrincipal user, string userId,
			LanguageCode lang, ILogger logger)
		{
			var existing = await context.Characters.FirstOrDefaultAsync(c => c.OwnerId == userId && c.IsTutorialDemo);
			if (existing is not null)
			{
				return existing;
			}

			var ruleset = RulesetVersion.Dnd5e_2024;
			var rules = await builder.BuildAsync(ruleset, lang, user);
			var fighter = rules.Classes.FirstOrDefault(c => c.Key == "fighter") ?? rules.Classes.First();
			var species = rules.Species.FirstOrDefault(s => s.Key == "dwarf") ?? rules.Species.First();
			var background = rules.Backgrounds.FirstOrDefault(b => b.Key == "soldier") ?? rules.Backgrounds.First();

			var build = new CharacterBuild
			{
				//	Strength, Dexterity, Constitution, Intelligence, Wisdom, Charisma
				BaseScores = new List<int> { 15, 13, 14, 8, 12, 10 },
				BonusMode = AbilityBonusMode.TwoAndOne,
				BonusChoices = background.AbilityOptions.Take(2).ToList(),
				Languages = new List<string> { "dwarvish", "goblin" }.Take(Math.Max(0, background.LanguageChoices + CharacterRules.SpeciesLanguages(ruleset, species, null).Choices)).ToList(),
				BackgroundEquipment = background.Equipment.Kits.FirstOrDefault()?.Letter,
				ClassEquipment = fighter.Equipment.Kits.Take(1).Select(k => k.Letter).ToList()
			};
			var classBuild = new CharacterClassBuild
			{
				ClassId = fighter.Id,
				Skills = fighter.SkillOptions.Where(s => !background.Skills.Contains(s)).Take(fighter.SkillChoiceCount).ToList(),
				FightingStyleFeatId = rules.Feats.Where(f => f.Category == FeatCategory.FightingStyle).OrderBy(f => f.Key == "defense" ? 0 : 1).FirstOrDefault()?.Id,
				WeaponMasteries = rules.Items
					.Where(i => i.Mastery is not null)
					.OrderBy(i => i.EnglishName is "Longsword" or "Handaxe" or "Javelin" or "Greataxe" ? 0 : 1)
					.Take(CharacterRules.WeaponMasteries(fighter, ruleset, 1))
					.Select(i => i.Id)
					.ToList()
			};
			build.Classes.Add(classBuild);
			build.Levels.Add(new CharacterLevelBuild { ClassId = fighter.Id });

			var (inventory, coins) = StartingEquipment.Build(build, rules, background.Id);
			StartingEquipment.Equip(inventory, rules.Items.ToDictionary(i => i.Id), null);
			//	A figurine that calls a steed to the map and can go wrong: the guide shows summons and the coin of the risks with it
			const string steed = "figurine-of-wondrous-power-obsidian-steed";
			inventory.Add(new InventoryItem
			{
				Name = lang == LanguageCode.It ? "Destriero d'ossidiana" : "Obsidian steed", Quantity = 1,
				Magic = new MagicItemProperties
				{
					Rarity = ItemRarity.VeryRare, Template = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "magic-item", steed).ToString(),
					Risks = MagicItemSeeder.ItemRisks.TryGetValue(steed, out var risk) ? new List<ItemRisk> { risk } : null
				}
			});
			//	Holding Inspiration, so the guide can show the token on the hero and how it is spent or given
			var sheet = new CharacterSheetState { Inventory = inventory, Coins = coins, Inspiration = true };
			var name = lang == LanguageCode.It ? "Brunilde (eroina demo)" : "Brunhild (demo hero)";
			var input = new CharacterInput { Name = name, Ruleset = ruleset, SpeciesId = species.Id, BackgroundId = background.Id, Build = build, Sheet = sheet };
			var computed = CharacterCalculator.Compute(input, rules);
			if (!computed.CanSave)
			{
				//	A demo hero all the same: the table needs its numbers, not a perfect build
				logger.LogInformation("Tutorial demo hero has open choices: {Issues}",
					string.Join("; ", computed.Issues.Where(i => i.Blocking).Select(i => i.ToString()).Distinct()));
			}
			CharacterVitals.Normalize(sheet, computed.MaxHitPoints);

			var hero = new Character
			{
				OwnerId = userId,
				UpdatedById = userId,
				IsTutorialDemo = true,
				Name = name,
				Ruleset = ruleset,
				Level = computed.Level,
				SpeciesId = species.Id,
				BackgroundId = background.Id,
				ClassId = fighter.Id,
				Build = JsonSerializer.Serialize(build, Json),
				Sheet = JsonSerializer.Serialize(sheet, Json),
				MaxHitPoints = computed.MaxHitPoints,
				ArmorClass = computed.ArmorClass,
				Defenses = DamageDefenses.Write(computed.Resistances, computed.Immunities),
				Darkvision = computed.Darkvision
			};
			context.Characters.Add(hero);
			return hero;
		}

		///	<summary>The hero's token and the priestess's on the map, inside the door of the crypt.</summary>
		public static async Task<List<CampaignToken>> TokensAsync(RealmForgeDbContext context, CampaignMap map, Character hero, LanguageCode lang)
		{
			var it = lang == LanguageCode.It;
			var priest = await context.Monsters.AsNoTracking().FirstOrDefaultAsync(m => m.Id == DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "monster", "priest"))
				?? await context.Monsters.AsNoTracking().FirstOrDefaultAsync(m => m.Id == DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "monster", "acolyte"));
			var color = await context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == map.CampaignId && m.UserId == hero.OwnerId)
				.Select(m => m.Color).FirstOrDefaultAsync();
			return new List<CampaignToken>
			{
				new()
				{
					MapId = map.Id, Label = hero.Name, Kind = TokenKind.Character, CharacterId = hero.Id, X = 3, Y = 5,
					Color = color ?? PlayerColors.Master, IsTutorialDemo = true
				},
				new()
				{
					MapId = map.Id, Label = it ? "Sacerdotessa Mirela" : "Priestess Mirela", Kind = TokenKind.Npc, MonsterId = priest?.Id, X = 3, Y = 6,
					Color = "#2e7d32", Hp = priest?.HitPoints ?? 27, MaxHp = priest?.HitPoints ?? 27, ArmorClass = priest is null ? 13 : null,
					ShowHp = true, IsTutorialDemo = true
				},
				Trap(map.Id, it)
			};
		}

		///	<summary>A hidden trap off to the right of the entrance: it springs when a creature steps on its cell.</summary>
		private static CampaignToken Trap(Guid mapId, bool it)
		{
			var trap = new CampaignToken
			{
				MapId = mapId, Label = it ? "Trappola a scatto (demo)" : "Pressure plate (demo)", Kind = TokenKind.Prop, PropType = PropType.Trap, PropState = PropState.Closed,
				Hidden = true, PlayersInteract = false, Layer = TokenLayer.Below, Color = "#8b5e3c", X = 8, Y = 5, IsTutorialDemo = true
			};
			Controllers.MapsController.WriteGear(trap, new TokenGear
			{
				Trap = new TrapSetup
				{
					Notes = it ? "Dardi dal muro: una lastra premuta li fa partire." : "Darts from the wall: a pressed slab fires them.",
					SpotDc = 13, SpotSkill = TrapSpot.Perception, SaveAbility = 2, SaveDc = 12, Damage = "1d6", DamageType = it ? "perforante" : "piercing", Half = false,
					Stops = true, Reveal = true
				}
			});
			return trap;
		}
	}
}
