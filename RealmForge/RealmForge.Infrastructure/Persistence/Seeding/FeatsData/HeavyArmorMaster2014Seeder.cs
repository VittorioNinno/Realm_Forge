using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.FeatsData;

///	<summary>
///	Provides deterministic database seeding for the Heavy Armor Master feat (2014 ruleset).
///	</summary>
public static class HeavyArmorMaster2014Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid FeatId = Guid.Parse("11111111-2222-3333-4444-555555555516");
	public static readonly Guid TranslationEnId = Guid.Parse("11111111-2222-3333-4444-555555555661");
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid TranslationItId = Guid.Parse("11111111-2222-3333-4444-555555555662");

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
			PrerequisiteFeature = FeatFeatureRequirement.HeavyArmor,
			Translations = new List<FeatTranslation>
			{
				new FeatTranslation
				{
					Id = TranslationEnId,
					Language = LanguageCode.En,
					Name = "Heavy Armor Master",
					Description = "Your armor shrugs off blows that would fell others.\n- Increase your Strength score by 1, to a maximum of 20.\n- While you wear heavy armor, bludgeoning, piercing, and slashing damage you take from nonmagical weapons is reduced by 3."
				},
				new FeatTranslation
				{
					Id = TranslationItId,
					Language = LanguageCode.It,
					Name = "Maestro delle Armature Pesanti",
					Description = "L'armatura del personaggio respinge colpi che abbatterebbero chiunque altro.\n- Il punteggio di Forza aumenta di 1, fino a un massimo di 20.\n- Mentre indossa un'armatura pesante, i danni contundenti, perforanti e taglienti che subisce da armi non magiche sono ridotti di 3."
				}
			}
		};
	}
}