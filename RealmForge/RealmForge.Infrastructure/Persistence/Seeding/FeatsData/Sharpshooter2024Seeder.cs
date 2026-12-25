using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.FeatsData;

///	<summary>
///	Provides deterministic database seeding for the Sharpshooter feat (2024 ruleset).
///	</summary>
public static class Sharpshooter2024Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid FeatId = Guid.Parse("11111111-2222-3333-4444-555555555586");
	public static readonly Guid TranslationEnId = Guid.Parse("11111111-2222-3333-4444-555555551361");
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid TranslationItId = Guid.Parse("11111111-2222-3333-4444-555555551362");

	///	<summary>
	///	Builds the canonical SRD definition of this feat. Persistence is handled by FeatSeeder.
	///	</summary>
	public static Feat Build()
	{
		return new Feat
		{
			Id = FeatId,
			Ruleset = RulesetVersion.Dnd5e_2024,
			IsOfficialSRD = true,
			Category = FeatCategory.General,
			PrerequisiteMinimumLevel = 4,
			PrerequisiteAbilities = new List<AbilityScore> { AbilityScore.Dexterity },
			PrerequisiteMinimumScore = 13,
			Translations = new List<FeatTranslation>
			{
				new FeatTranslation
				{
					Id = TranslationEnId,
					Language = LanguageCode.En,
					Name = "Sharpshooter",
					Description = "Your shots find their mark where others would miss.\n- **Ability Score Increase.** Increase your Dexterity score by 1, to a maximum of 20.\n- **Bypass Cover.** Your ranged weapon attacks ignore Half Cover and Three-Quarters Cover.\n- **Firing in Melee.** Having an enemy within 5 feet of you doesn't give you Disadvantage on attack rolls with Ranged weapons.\n- **Long Shots.** Attacking at long range doesn't give you Disadvantage on attack rolls with Ranged weapons."
				},
				new FeatTranslation
				{
					Id = TranslationItId,
					Language = LanguageCode.It,
					Name = "Tiratore Scelto",
					Description = "I tiri del personaggio vanno a segno dove altri mancherebbero.\n- **Incremento dei Punteggi di Caratteristica.** Il punteggio di Destrezza aumenta di 1, fino a un massimo di 20.\n- **Ignora Copertura.** I suoi attacchi con armi a distanza ignorano la Mezza Copertura e la Copertura Tre Quarti.\n- **Sparo in Mischia.** Avere un nemico entro 1,5 metri non gli impone Svantaggio ai tiri per colpire con armi a distanza.\n- **Tiri Lunghi.** Attaccare a gittata lunga non gli impone Svantaggio ai tiri per colpire con armi a distanza."
				}
			}
		};
	}
}