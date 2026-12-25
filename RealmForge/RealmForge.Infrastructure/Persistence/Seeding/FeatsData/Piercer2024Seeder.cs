using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.FeatsData;

///	<summary>
///	Provides deterministic database seeding for the Piercer feat (2024 ruleset).
///	</summary>
public static class Piercer2024Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid FeatId = Guid.Parse("11111111-2222-3333-4444-555555555579");
	public static readonly Guid TranslationEnId = Guid.Parse("11111111-2222-3333-4444-555555551291");
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid TranslationItId = Guid.Parse("11111111-2222-3333-4444-555555551292");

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
			Translations = new List<FeatTranslation>
			{
				new FeatTranslation
				{
					Id = TranslationEnId,
					Language = LanguageCode.En,
					Name = "Piercer",
					Description = "Your thrusts find the gaps in any defense.\n- **Ability Score Increase.** Increase your Strength or Dexterity score by 1, to a maximum of 20.\n- **Puncture.** Once per turn, when an attack of yours hits a creature and deals Piercing damage, you can reroll one of the attack's damage dice; you must use the new result.\n- **Enhanced Critical.** When you score a Critical Hit that deals Piercing damage to a creature, you roll one additional damage die for the extra Piercing damage."
				},
				new FeatTranslation
				{
					Id = TranslationItId,
					Language = LanguageCode.It,
					Name = "Stile Penetrante",
					Description = "Gli affondi del personaggio trovano i punti deboli di qualsiasi difesa.\n- **Incremento dei Punteggi di Caratteristica.** Il punteggio di Forza o Destrezza aumenta di 1, fino a un massimo di 20.\n- **Perforazione.** Una volta per turno, quando un suo attacco colpisce una creatura e infligge danni perforanti, può ritirare uno dei dadi di danno dell'attacco; deve usare il nuovo risultato.\n- **Critico Migliorato.** Quando mette a segno un Colpo Critico che infligge danni perforanti a una creatura, tira un dado di danno aggiuntivo per i danni perforanti extra."
				}
			}
		};
	}
}