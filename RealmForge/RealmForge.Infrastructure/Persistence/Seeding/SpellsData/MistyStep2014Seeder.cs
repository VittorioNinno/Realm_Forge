using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.SpellsData;

///	<summary>
///	Misty Step (2014 ruleset). SRD 5.1 text (CC BY 4.0) in English; the Italian text is a RealmForge translation that uses the official Italian game terms.
///	</summary>
public static class MistyStep2014Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid SpellId = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "spell", "misty-step");

	///	<summary>
	///	The spell of this file as Base content: inserted at startup when missing, brought back to this version when
	///	changed.
	///	</summary>
	public static Spell Build()
	{
		return new Spell
		{
			Id = SpellId,
			Ruleset = RulesetVersion.Dnd5e_2014,
			IsOfficialSRD = true,
			Source = ContentSource.Srd51,
			Level = 2,
			School = SpellSchool.Conjuration,
			Classes = new List<SpellcastingClass> { SpellcastingClass.Sorcerer, SpellcastingClass.Warlock, SpellcastingClass.Wizard },
			Ritual = false,
			Concentration = false,
			Verbal = true,
			Somatic = false,
			Material = false,
			Translations = new List<SpellTranslation>
			{
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "spell", "misty-step", "en"),
					Language = LanguageCode.En,
					Name = "Misty Step",
					CastingTime = "1 bonus action",
					Range = "Self",
					Duration = "Instantaneous",
					MaterialComponent = null,
					Description = "Briefly surrounded by silvery mist, you teleport up to 30 feet to an unoccupied space that you can see.",
					HigherLevels = null
				},
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "spell", "misty-step", "it"),
					Language = LanguageCode.It,
					Name = "Passo Velato",
					CastingTime = "1 azione bonus",
					Range = "Incantatore",
					Duration = "Istantanea",
					MaterialComponent = null,
					Description = "Avvolto per un istante da una nebbia argentea, l'incantatore si teletrasporta di un massimo di 9 metri fino a uno spazio libero che è in grado di vedere.",
					HigherLevels = null
				}
			}
		};
	}
}
