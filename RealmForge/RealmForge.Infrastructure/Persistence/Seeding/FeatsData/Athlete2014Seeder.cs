using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.FeatsData;

///	<summary>
///	Provides deterministic database seeding for the Athlete feat (2014 ruleset).
///	</summary>
public static class Athlete2014Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid FeatId = Guid.Parse("11111111-2222-3333-4444-555555555503");
	public static readonly Guid TranslationEnId = Guid.Parse("11111111-2222-3333-4444-555555555531");
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid TranslationItId = Guid.Parse("11111111-2222-3333-4444-555555555532");

	///	<summary>
	///	Builds the canonical SRD definition of this feat. Persistence is handled by FeatSeeder.
	///	</summary>
	public static Feat Build()
	{
		return new Feat
		{
			Id = FeatId,
			Ruleset = RulesetVersion.Dnd5e_2014,
			IsOfficialSRD = true,
			Category = FeatCategory.General,
			Translations = new List<FeatTranslation>
			{
				new FeatTranslation
				{
					Id = TranslationEnId,
					Language = LanguageCode.En,
					Name = "Athlete",
					Description = "Hard training has made your body agile and powerful.\n- Increase your Strength or Dexterity score by 1, to a maximum of 20.\n- Getting up from prone uses only 5 feet of your movement.\n- Climbing doesn't halve your speed.\n- A running long jump or high jump needs only a 5-foot run-up on foot instead of 10 feet."
				},
				new FeatTranslation
				{
					Id = TranslationItId,
					Language = LanguageCode.It,
					Name = "Atleta",
					Description = "Un duro allenamento ha reso il corpo del personaggio agile e potente.\n- Il punteggio di Forza o Destrezza aumenta di 1, fino a un massimo di 20.\n- Rialzarsi da prono costa solo 1,5 metri di movimento.\n- Arrampicarsi non dimezza la velocità.\n- Per un salto in lungo o in alto con rincorsa bastano 1,5 metri di corsa a piedi invece di 3."
				}
			}
		};
	}
}