using Microsoft.EntityFrameworkCore;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	What the tutorial campaign keeps in its treasure and on its investigation board, so the guide has something to show:
	///	a few loot cards (one still unidentified, to turn) and a handful of pinned cards tied by coloured strings. Added once
	///	(a campaign that has any of it already is left as it is); "Start over" brings the campaign back to this.
	///	</summary>
	public static class TutorialSamples
	{
		///	<summary>Adds the sample content the tutorial campaign shows, when it is missing.</summary>
		public static async Task EnsureAsync(RealmForgeDbContext context, Campaign campaign, string userId, LanguageCode lang)
		{
			string T(string it, string en) => lang == LanguageCode.It ? it : en;
			var changed = false;

			if (!await context.CampaignLoot.AnyAsync(l => l.CampaignId == campaign.Id))
			{
				var potion = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "equipment", "potion-of-healing");
				var sword = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "equipment", "longsword");
				var known = await context.Equipment.AsNoTracking().Where(e => e.Id == potion || e.Id == sword).Select(e => e.Id).ToListAsync();
				if (known.Contains(potion))
				{
					//	A compendium item the party has not identified yet: its front is a mystery, its back the real card
					context.CampaignLoot.Add(new CampaignLoot
					{
						CampaignId = campaign.Id, EquipmentId = potion, Identified = false, Quantity = 2,
						Appearance = T("Due fiale di vetro con un liquido rosso che brilla appena.", "Two glass vials of a faintly glowing red liquid."),
						ValueInCopper = 5000
					});
				}
				if (known.Contains(sword))
				{
					context.CampaignLoot.Add(new CampaignLoot { CampaignId = campaign.Id, EquipmentId = sword, Identified = true, Quantity = 1, ValueInCopper = 1500 });
				}
				context.CampaignLoot.Add(new CampaignLoot
				{
					CampaignId = campaign.Id, Name = T("Amuleto del tempio", "Temple amulet"), Identified = false, Quantity = 1,
					Appearance = T("Un medaglione di osso inciso con una luna.", "A bone medallion carved with a moon."),
					Description = T("Apre la botola dietro l'altare se lo si tiene in mano.", "Opens the trapdoor behind the altar when held in the hand.")
				});
				changed = true;
			}

			if (!await context.CampaignBoardCards.AnyAsync(c => c.CampaignId == campaign.Id))
			{
				var handout = await context.CampaignHandouts.AsNoTracking().Where(h => h.CampaignId == campaign.Id).Select(h => h.Id).FirstOrDefaultAsync();
				var rumour = new CampaignBoardCard { CampaignId = campaign.Id, Kind = BoardCardKind.Clue, CreatedById = userId, X = 80, Y = 80,
					Title = T("Luci azzurre sotto il tempio", "Blue lights under the temple"), Body = T("Le ha viste Mirela, di notte.", "Mirela saw them at night.") };
				var place = new CampaignBoardCard { CampaignId = campaign.Id, Kind = BoardCardKind.Location, CreatedById = userId, X = 420, Y = 80,
					Title = T("La cripta di Valdombra", "The crypt of Valdombra"), Body = T("L'ingresso è dietro il cimitero.", "The entrance is behind the graveyard.") };
				var secret = new CampaignBoardCard { CampaignId = campaign.Id, Kind = BoardCardKind.Clue, CreatedById = userId, X = 420, Y = 300, Hidden = true,
					Title = T("Il negromante è il sagrestano", "The necromancer is the sexton"), Body = T("Solo il master lo sa.", "Only the master knows.") };
				var cards = new List<CampaignBoardCard> { rumour, place, secret };
				if (handout != Guid.Empty)
				{
					cards.Add(new CampaignBoardCard { CampaignId = campaign.Id, Kind = BoardCardKind.Handout, RefId = handout, CreatedById = userId, X = 80, Y = 300 });
				}
				context.CampaignBoardCards.AddRange(cards);
				context.CampaignBoardStrings.Add(new CampaignBoardString
				{
					CampaignId = campaign.Id, FromCardId = rumour.Id, ToCardId = place.Id, Label = T("porta a", "leads to"), Color = BoardStringColor.Blue, CreatedById = userId
				});
				context.CampaignBoardStrings.Add(new CampaignBoardString
				{
					CampaignId = campaign.Id, FromCardId = place.Id, ToCardId = secret.Id, Label = T("sospetto", "suspect"), Color = BoardStringColor.Red, Hidden = true, CreatedById = userId
				});
				if (handout != Guid.Empty)
				{
					context.CampaignBoardStrings.Add(new CampaignBoardString
					{
						CampaignId = campaign.Id, FromCardId = cards[3].Id, ToCardId = place.Id, Label = T("indizio", "clue"), Color = BoardStringColor.Yellow, CreatedById = userId
					});
				}
				changed = true;
			}

			if (changed)
			{
				campaign.TreasureRevision++;
				campaign.BoardRevision++;
				await context.SaveChangesAsync();
			}
		}
	}
}
