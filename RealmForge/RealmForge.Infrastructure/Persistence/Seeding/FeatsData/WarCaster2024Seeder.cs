using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.FeatsData;

///	<summary>
///	Provides deterministic database seeding for the War Caster feat (2024 ruleset).
///	</summary>
public static class WarCaster2024Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid FeatId = Guid.Parse("11111111-2222-3333-4444-555555555595");
	public static readonly Guid TranslationEnId = Guid.Parse("11111111-2222-3333-4444-555555551451");
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid TranslationItId = Guid.Parse("11111111-2222-3333-4444-555555551452");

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
			PrerequisiteFeature = FeatFeatureRequirement.SpellcastingOrPactMagic,
			Translations = new List<FeatTranslation>
			{
				new FeatTranslation
				{
					Id = TranslationEnId,
					Language = LanguageCode.En,
					Name = "War Caster",
					Description = "You cast spells calmly even in the thick of battle.\n- **Ability Score Increase.** Increase your Intelligence, Wisdom, or Charisma score by 1, to a maximum of 20.\n- **Concentration.** You have Advantage on Constitution saving throws to maintain Concentration.\n- **Reactive Spell.** When a creature provokes an Opportunity Attack from you by leaving your reach, you can use your Reaction to cast a spell at it instead. The spell must have a casting time of one action and must target only that creature.\n- **Somatic Components.** You can perform Somatic components even with weapons or a Shield in one or both hands."
				},
				new FeatTranslation
				{
					Id = TranslationItId,
					Language = LanguageCode.It,
					Name = "Incantatore da Guerra",
					Description = "Il personaggio lancia incantesimi con calma anche nel pieno della battaglia.\n- **Incremento dei Punteggi di Caratteristica.** Il punteggio di Intelligenza, Saggezza o Carisma aumenta di 1, fino a un massimo di 20.\n- **Concentrazione.** Ha Vantaggio ai Tiri Salvezza su Costituzione per mantenere la Concentrazione.\n- **Incantesimo Reattivo.** Quando una creatura provoca un suo Attacco di Opportunità uscendo dalla sua portata, può invece usare la Reazione per lanciarle contro un incantesimo. L'incantesimo deve avere un tempo di lancio di un'azione e bersagliare solo quella creatura.\n- **Componenti Somatiche.** Può eseguire le Componenti Somatiche anche con armi o uno scudo in una o entrambe le mani."
				}
			}
		};
	}
}